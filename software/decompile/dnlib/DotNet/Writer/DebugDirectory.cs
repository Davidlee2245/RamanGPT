using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200016F RID: 367
	public sealed class DebugDirectory : IReuseChunk, IChunk
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x060013B0 RID: 5040 RVA: 0x00035495 File Offset: 0x00033695
		internal int Count
		{
			get
			{
				return this.entries.Count;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060013B1 RID: 5041 RVA: 0x000354A2 File Offset: 0x000336A2
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x000354AA File Offset: 0x000336AA
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x000354B2 File Offset: 0x000336B2
		public DebugDirectory()
		{
			this.entries = new List<DebugDirectoryEntry>();
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x000354C5 File Offset: 0x000336C5
		public DebugDirectoryEntry Add(byte[] data)
		{
			return this.Add(new ByteArrayChunk(data));
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x000354D4 File Offset: 0x000336D4
		public DebugDirectoryEntry Add(IChunk chunk)
		{
			if (this.isReadonly)
			{
				throw new InvalidOperationException("Can't add a new DebugDirectory entry when the DebugDirectory is read-only!");
			}
			DebugDirectoryEntry debugDirectoryEntry = new DebugDirectoryEntry(chunk);
			this.entries.Add(debugDirectoryEntry);
			return debugDirectoryEntry;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00035508 File Offset: 0x00033708
		public DebugDirectoryEntry Add(byte[] data, ImageDebugType type, ushort majorVersion, ushort minorVersion, uint timeDateStamp)
		{
			return this.Add(new ByteArrayChunk(data), type, majorVersion, minorVersion, timeDateStamp);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0003551C File Offset: 0x0003371C
		public DebugDirectoryEntry Add(IChunk chunk, ImageDebugType type, ushort majorVersion, ushort minorVersion, uint timeDateStamp)
		{
			DebugDirectoryEntry debugDirectoryEntry = this.Add(chunk);
			debugDirectoryEntry.DebugDirectory.Type = type;
			debugDirectoryEntry.DebugDirectory.MajorVersion = majorVersion;
			debugDirectoryEntry.DebugDirectory.MinorVersion = minorVersion;
			debugDirectoryEntry.DebugDirectory.TimeDateStamp = timeDateStamp;
			return debugDirectoryEntry;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00035557 File Offset: 0x00033757
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			if (DebugDirectory.GetLength(this.entries, (FileOffset)origRva, origRva) > origSize)
			{
				return false;
			}
			this.isReadonly = true;
			return true;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00035573 File Offset: 0x00033773
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.isReadonly = true;
			this.offset = offset;
			this.rva = rva;
			this.length = DebugDirectory.GetLength(this.entries, offset, rva);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x000355A0 File Offset: 0x000337A0
		private static uint GetLength(List<DebugDirectoryEntry> entries, FileOffset offset, RVA rva)
		{
			uint num = (uint)(28 * entries.Count);
			foreach (DebugDirectoryEntry debugDirectoryEntry in entries)
			{
				num = Utils.AlignUp(num, 4U);
				debugDirectoryEntry.Chunk.SetOffset(offset + num, rva + num);
				num += debugDirectoryEntry.Chunk.GetFileLength();
			}
			return num;
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0003561C File Offset: 0x0003381C
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x00035624 File Offset: 0x00033824
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0003562C File Offset: 0x0003382C
		public void WriteTo(DataWriter writer)
		{
			uint num = 0U;
			foreach (DebugDirectoryEntry debugDirectoryEntry in this.entries)
			{
				writer.WriteUInt32(debugDirectoryEntry.DebugDirectory.Characteristics);
				writer.WriteUInt32(debugDirectoryEntry.DebugDirectory.TimeDateStamp);
				writer.WriteUInt16(debugDirectoryEntry.DebugDirectory.MajorVersion);
				writer.WriteUInt16(debugDirectoryEntry.DebugDirectory.MinorVersion);
				writer.WriteUInt32((uint)debugDirectoryEntry.DebugDirectory.Type);
				uint fileLength = debugDirectoryEntry.Chunk.GetFileLength();
				writer.WriteUInt32(fileLength);
				writer.WriteUInt32((uint)((fileLength == 0U) ? ((RVA)0U) : debugDirectoryEntry.Chunk.RVA));
				writer.WriteUInt32((uint)((fileLength == 0U) ? ((FileOffset)0U) : debugDirectoryEntry.Chunk.FileOffset));
				num += 28U;
			}
			foreach (DebugDirectoryEntry debugDirectoryEntry2 in this.entries)
			{
				DebugDirectory.WriteAlign(writer, ref num);
				debugDirectoryEntry2.Chunk.VerifyWriteTo(writer);
				num += debugDirectoryEntry2.Chunk.GetFileLength();
			}
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0003577C File Offset: 0x0003397C
		private static void WriteAlign(DataWriter writer, ref uint offs)
		{
			uint num = Utils.AlignUp(offs, 4U) - offs;
			offs += num;
			writer.WriteZeroes((int)num);
		}

		// Token: 0x04000609 RID: 1545
		public const uint DEFAULT_DEBUGDIRECTORY_ALIGNMENT = 4U;

		// Token: 0x0400060A RID: 1546
		internal const int HEADER_SIZE = 28;

		// Token: 0x0400060B RID: 1547
		private FileOffset offset;

		// Token: 0x0400060C RID: 1548
		private RVA rva;

		// Token: 0x0400060D RID: 1549
		private uint length;

		// Token: 0x0400060E RID: 1550
		private readonly List<DebugDirectoryEntry> entries;

		// Token: 0x0400060F RID: 1551
		private bool isReadonly;
	}
}
