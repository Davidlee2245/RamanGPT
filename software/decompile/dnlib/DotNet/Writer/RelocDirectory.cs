using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001A9 RID: 425
	public sealed class RelocDirectory : IChunk
	{
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x00048816 File Offset: 0x00046A16
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x0004881E File Offset: 0x00046A1E
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001773 RID: 6003 RVA: 0x00048826 File Offset: 0x00046A26
		internal bool NeedsRelocSection
		{
			get
			{
				return this.allRelocRvas.Count != 0;
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00048836 File Offset: 0x00046A36
		public RelocDirectory(Machine machine)
		{
			this.machine = machine;
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x0004885C File Offset: 0x00046A5C
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.isReadOnly = true;
			this.offset = offset;
			this.rva = rva;
			List<uint> list = new List<uint>(this.allRelocRvas.Count);
			foreach (RelocDirectory.RelocInfo relocInfo in this.allRelocRvas)
			{
				uint item;
				if (relocInfo.Chunk != null)
				{
					item = (uint)(relocInfo.Chunk.RVA + relocInfo.OffsetOrRva);
				}
				else
				{
					item = relocInfo.OffsetOrRva;
				}
				list.Add(item);
			}
			list.Sort();
			uint num = uint.MaxValue;
			List<uint> list2 = null;
			foreach (uint num2 in list)
			{
				uint num3 = num2 & 4294963200U;
				if (num3 != num)
				{
					num = num3;
					if (list2 != null)
					{
						this.totalSize += (uint)(8 + (list2.Count + 1 & -2) * 2);
					}
					list2 = new List<uint>();
					this.relocSections.Add(list2);
				}
				list2.Add(num2);
			}
			if (list2 != null)
			{
				this.totalSize += (uint)(8 + (list2.Count + 1 & -2) * 2);
			}
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000489B0 File Offset: 0x00046BB0
		public uint GetFileLength()
		{
			return this.totalSize;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x000489B8 File Offset: 0x00046BB8
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x000489C0 File Offset: 0x00046BC0
		public void WriteTo(DataWriter writer)
		{
			uint num = this.machine.Is64Bit() ? 40960U : 12288U;
			foreach (List<uint> list in this.relocSections)
			{
				writer.WriteUInt32(list[0] & 4294963200U);
				writer.WriteUInt32((uint)(8 + (list.Count + 1 & -2) * 2));
				foreach (uint num2 in list)
				{
					writer.WriteUInt16((ushort)(num | (num2 & 4095U)));
				}
				if ((list.Count & 1) != 0)
				{
					writer.WriteUInt16(0);
				}
			}
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00048AAC File Offset: 0x00046CAC
		public void Add(RVA rva)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException("Can't add a relocation when the relocs section is read-only");
			}
			this.allRelocRvas.Add(new RelocDirectory.RelocInfo(null, (uint)rva));
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00048AD3 File Offset: 0x00046CD3
		public void Add(IChunk chunk, uint offset)
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException("Can't add a relocation when the relocs section is read-only");
			}
			this.allRelocRvas.Add(new RelocDirectory.RelocInfo(chunk, offset));
		}

		// Token: 0x040007E8 RID: 2024
		private readonly Machine machine;

		// Token: 0x040007E9 RID: 2025
		private readonly List<RelocDirectory.RelocInfo> allRelocRvas = new List<RelocDirectory.RelocInfo>();

		// Token: 0x040007EA RID: 2026
		private readonly List<List<uint>> relocSections = new List<List<uint>>();

		// Token: 0x040007EB RID: 2027
		private bool isReadOnly;

		// Token: 0x040007EC RID: 2028
		private FileOffset offset;

		// Token: 0x040007ED RID: 2029
		private RVA rva;

		// Token: 0x040007EE RID: 2030
		private uint totalSize;

		// Token: 0x02000335 RID: 821
		private readonly struct RelocInfo
		{
			// Token: 0x0600233C RID: 9020 RVA: 0x0006D8FC File Offset: 0x0006BAFC
			public RelocInfo(IChunk chunk, uint offset)
			{
				this.Chunk = chunk;
				this.OffsetOrRva = offset;
			}

			// Token: 0x0400118E RID: 4494
			public readonly IChunk Chunk;

			// Token: 0x0400118F RID: 4495
			public readonly uint OffsetOrRva;
		}
	}
}
