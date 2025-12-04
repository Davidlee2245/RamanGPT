using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001B5 RID: 437
	public sealed class UniqueChunkList<T> : ChunkListBase<T> where T : class, IChunk
	{
		// Token: 0x060017DD RID: 6109 RVA: 0x0004B0D1 File Offset: 0x000492D1
		public UniqueChunkList() : this(EqualityComparer<T>.Default)
		{
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0004B0DE File Offset: 0x000492DE
		public UniqueChunkList(IEqualityComparer<T> chunkComparer)
		{
			this.chunks = new List<ChunkListBase<T>.Elem>();
			this.dict = new Dictionary<ChunkListBase<T>.Elem, ChunkListBase<T>.Elem>(new ChunkListBase<T>.ElemEqualityComparer(chunkComparer));
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0004B102 File Offset: 0x00049302
		public override void SetOffset(FileOffset offset, RVA rva)
		{
			this.dict = null;
			base.SetOffset(offset, rva);
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0004B114 File Offset: 0x00049314
		public T Add(T chunk, uint alignment)
		{
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			if (chunk == null)
			{
				return default(T);
			}
			ChunkListBase<T>.Elem elem = new ChunkListBase<T>.Elem(chunk, alignment);
			ChunkListBase<T>.Elem elem2;
			if (this.dict.TryGetValue(elem, out elem2))
			{
				return elem2.chunk;
			}
			this.dict[elem] = elem;
			this.chunks.Add(elem);
			return elem.chunk;
		}

		// Token: 0x04000863 RID: 2147
		private Dictionary<ChunkListBase<T>.Elem, ChunkListBase<T>.Elem> dict;
	}
}
