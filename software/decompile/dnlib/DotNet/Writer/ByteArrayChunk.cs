using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000165 RID: 357
	public sealed class ByteArrayChunk : IReuseChunk, IChunk
	{
		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x000335CD File Offset: 0x000317CD
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x000335D5 File Offset: 0x000317D5
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001351 RID: 4945 RVA: 0x000335DD File Offset: 0x000317DD
		public byte[] Data
		{
			get
			{
				return this.array;
			}
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000335E5 File Offset: 0x000317E5
		public ByteArrayChunk(byte[] array)
		{
			this.array = (array ?? Array2.Empty<byte>());
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x000335FD File Offset: 0x000317FD
		bool IReuseChunk.CanReuse(RVA origRva, uint origSize)
		{
			return this.array.Length <= (int)origSize;
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x0003360D File Offset: 0x0003180D
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0003361D File Offset: 0x0003181D
		public uint GetFileLength()
		{
			return (uint)this.array.Length;
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00033627 File Offset: 0x00031827
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x0003362F File Offset: 0x0003182F
		public void WriteTo(DataWriter writer)
		{
			writer.WriteBytes(this.array);
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x0003363D File Offset: 0x0003183D
		public override int GetHashCode()
		{
			return Utils.GetHashCode(this.array);
		}

		// Token: 0x06001359 RID: 4953 RVA: 0x0003364C File Offset: 0x0003184C
		public override bool Equals(object obj)
		{
			ByteArrayChunk byteArrayChunk = obj as ByteArrayChunk;
			return byteArrayChunk != null && Utils.Equals(this.array, byteArrayChunk.array);
		}

		// Token: 0x040005E8 RID: 1512
		private readonly byte[] array;

		// Token: 0x040005E9 RID: 1513
		private FileOffset offset;

		// Token: 0x040005EA RID: 1514
		private RVA rva;
	}
}
