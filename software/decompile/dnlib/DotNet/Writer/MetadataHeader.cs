using System;
using System.Collections.Generic;
using System.Text;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018E RID: 398
	public sealed class MetadataHeader : IChunk
	{
		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001598 RID: 5528 RVA: 0x0003EE07 File Offset: 0x0003D007
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0003EE0F File Offset: 0x0003D00F
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x0600159A RID: 5530 RVA: 0x0003EE17 File Offset: 0x0003D017
		// (set) Token: 0x0600159B RID: 5531 RVA: 0x0003EE1F File Offset: 0x0003D01F
		public IList<IHeap> Heaps
		{
			get
			{
				return this.heaps;
			}
			set
			{
				this.heaps = value;
			}
		}

		// Token: 0x0600159C RID: 5532 RVA: 0x0003EE28 File Offset: 0x0003D028
		public MetadataHeader() : this(null)
		{
		}

		// Token: 0x0600159D RID: 5533 RVA: 0x0003EE31 File Offset: 0x0003D031
		public MetadataHeader(MetadataHeaderOptions options)
		{
			this.options = (options ?? new MetadataHeaderOptions());
		}

		// Token: 0x0600159E RID: 5534 RVA: 0x0003EE4C File Offset: 0x0003D04C
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			this.length = 16U;
			this.length += (uint)this.GetVersionString().Length;
			this.length = Utils.AlignUp(this.length, 4U);
			this.length += 4U;
			IList<IHeap> list = this.heaps;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				IHeap heap = list[i];
				this.length += 8U;
				this.length += (uint)this.GetAsciizName(heap.Name).Length;
				this.length = Utils.AlignUp(this.length, 4U);
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0003EF01 File Offset: 0x0003D101
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0003EF09 File Offset: 0x0003D109
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0003EF14 File Offset: 0x0003D114
		public void WriteTo(DataWriter writer)
		{
			writer.WriteUInt32(this.options.Signature ?? 1112167234U);
			writer.WriteUInt16(this.options.MajorVersion ?? 1);
			writer.WriteUInt16(this.options.MinorVersion ?? 1);
			writer.WriteUInt32(this.options.Reserved1.GetValueOrDefault());
			byte[] array = this.GetVersionString();
			writer.WriteInt32(Utils.AlignUp(array.Length, 4U));
			writer.WriteBytes(array);
			writer.WriteZeroes(Utils.AlignUp(array.Length, 4U) - array.Length);
			writer.WriteByte((byte)this.options.StorageFlags.GetValueOrDefault());
			writer.WriteByte(this.options.Reserved2.GetValueOrDefault());
			IList<IHeap> list = this.heaps;
			writer.WriteUInt16((ushort)list.Count);
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				IHeap heap = list[i];
				writer.WriteUInt32(heap.FileOffset - this.offset);
				writer.WriteUInt32(heap.GetFileLength());
				writer.WriteBytes(array = this.GetAsciizName(heap.Name));
				if (array.Length > 32)
				{
					throw new ModuleWriterException("Heap name '" + heap.Name + "' is > 32 bytes");
				}
				writer.WriteZeroes(Utils.AlignUp(array.Length, 4U) - array.Length);
			}
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0003F0AC File Offset: 0x0003D2AC
		private byte[] GetVersionString()
		{
			return Encoding.UTF8.GetBytes((this.options.VersionString ?? "v2.0.50727") + "\0");
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0003F0D6 File Offset: 0x0003D2D6
		private byte[] GetAsciizName(string s)
		{
			return Encoding.ASCII.GetBytes(s + "\0");
		}

		// Token: 0x040006E7 RID: 1767
		private IList<IHeap> heaps;

		// Token: 0x040006E8 RID: 1768
		private readonly MetadataHeaderOptions options;

		// Token: 0x040006E9 RID: 1769
		private uint length;

		// Token: 0x040006EA RID: 1770
		private FileOffset offset;

		// Token: 0x040006EB RID: 1771
		private RVA rva;
	}
}
