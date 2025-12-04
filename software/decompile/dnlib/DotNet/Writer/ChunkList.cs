using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000167 RID: 359
	public class ChunkList<T> : ChunkListBase<T> where T : class, IChunk
	{
		// Token: 0x0600135A RID: 4954 RVA: 0x00033676 File Offset: 0x00031876
		public ChunkList()
		{
			this.chunks = new List<ChunkListBase<T>.Elem>();
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00033689 File Offset: 0x00031889
		public void Add(T chunk, uint alignment)
		{
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			if (chunk != null)
			{
				this.chunks.Add(new ChunkListBase<T>.Elem(chunk, alignment));
			}
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x000336B8 File Offset: 0x000318B8
		public uint? Remove(T chunk)
		{
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			if (chunk != null)
			{
				List<ChunkListBase<T>.Elem> chunks = this.chunks;
				for (int i = 0; i < chunks.Count; i++)
				{
					if (chunks[i].chunk == chunk)
					{
						uint alignment = chunks[i].alignment;
						chunks.RemoveAt(i);
						return new uint?(alignment);
					}
				}
			}
			return null;
		}
	}
}
