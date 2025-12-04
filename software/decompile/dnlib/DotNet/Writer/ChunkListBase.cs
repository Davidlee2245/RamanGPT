using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000168 RID: 360
	public abstract class ChunkListBase<T> : IChunk where T : IChunk
	{
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x00033733 File Offset: 0x00031933
		internal bool IsEmpty
		{
			get
			{
				return this.chunks.Count == 0;
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x00033743 File Offset: 0x00031943
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x0003374B File Offset: 0x0003194B
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x00033754 File Offset: 0x00031954
		public virtual void SetOffset(FileOffset offset, RVA rva)
		{
			this.setOffsetCalled = true;
			this.offset = offset;
			this.rva = rva;
			this.length = 0U;
			this.virtualSize = 0U;
			foreach (ChunkListBase<T>.Elem elem in this.chunks)
			{
				uint num = offset.AlignUp(elem.alignment) - offset;
				uint num2 = rva.AlignUp(elem.alignment) - rva;
				offset += num;
				rva += num2;
				T chunk = elem.chunk;
				chunk.SetOffset(offset, rva);
				chunk = elem.chunk;
				if (chunk.GetVirtualSize() == 0U)
				{
					offset -= num;
					rva -= num2;
				}
				else
				{
					chunk = elem.chunk;
					uint fileLength = chunk.GetFileLength();
					chunk = elem.chunk;
					uint num3 = chunk.GetVirtualSize();
					offset += fileLength;
					rva += num3;
					this.length += num + fileLength;
					this.virtualSize += num2 + num3;
				}
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00033888 File Offset: 0x00031A88
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x00033890 File Offset: 0x00031A90
		public uint GetVirtualSize()
		{
			return this.virtualSize;
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x00033898 File Offset: 0x00031A98
		public void WriteTo(DataWriter writer)
		{
			FileOffset fileOffset = this.offset;
			foreach (ChunkListBase<T>.Elem elem in this.chunks)
			{
				T chunk = elem.chunk;
				if (chunk.GetVirtualSize() != 0U)
				{
					int num = (int)(fileOffset.AlignUp(elem.alignment) - fileOffset);
					writer.WriteZeroes(num);
					elem.chunk.VerifyWriteTo(writer);
					FileOffset fileOffset2 = fileOffset;
					uint num2 = (uint)num;
					chunk = elem.chunk;
					fileOffset = fileOffset2 + (num2 + chunk.GetFileLength());
				}
			}
		}

		// Token: 0x040005F0 RID: 1520
		protected List<ChunkListBase<T>.Elem> chunks;

		// Token: 0x040005F1 RID: 1521
		private uint length;

		// Token: 0x040005F2 RID: 1522
		private uint virtualSize;

		// Token: 0x040005F3 RID: 1523
		protected bool setOffsetCalled;

		// Token: 0x040005F4 RID: 1524
		private FileOffset offset;

		// Token: 0x040005F5 RID: 1525
		private RVA rva;

		// Token: 0x0200031A RID: 794
		protected readonly struct Elem
		{
			// Token: 0x060022AC RID: 8876 RVA: 0x0006C393 File Offset: 0x0006A593
			public Elem(T chunk, uint alignment)
			{
				this.chunk = chunk;
				this.alignment = alignment;
			}

			// Token: 0x04001114 RID: 4372
			public readonly T chunk;

			// Token: 0x04001115 RID: 4373
			public readonly uint alignment;
		}

		// Token: 0x0200031B RID: 795
		protected sealed class ElemEqualityComparer : IEqualityComparer<ChunkListBase<T>.Elem>
		{
			// Token: 0x060022AD RID: 8877 RVA: 0x0006C3A3 File Offset: 0x0006A5A3
			public ElemEqualityComparer(IEqualityComparer<T> chunkComparer)
			{
				this.chunkComparer = chunkComparer;
			}

			// Token: 0x060022AE RID: 8878 RVA: 0x0006C3B2 File Offset: 0x0006A5B2
			public bool Equals(ChunkListBase<T>.Elem x, ChunkListBase<T>.Elem y)
			{
				return x.alignment == y.alignment && this.chunkComparer.Equals(x.chunk, y.chunk);
			}

			// Token: 0x060022AF RID: 8879 RVA: 0x0006C3DB File Offset: 0x0006A5DB
			public int GetHashCode(ChunkListBase<T>.Elem obj)
			{
				return (int)(obj.alignment + (uint)this.chunkComparer.GetHashCode(obj.chunk));
			}

			// Token: 0x04001116 RID: 4374
			private IEqualityComparer<T> chunkComparer;
		}
	}
}
