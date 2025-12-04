using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Formatting;

namespace dnSpy.Hex.Formatting
{
	// Token: 0x020003A0 RID: 928
	internal sealed class PhysicalLineCache
	{
		// Token: 0x06001F92 RID: 8082 RVA: 0x0007B9F4 File Offset: 0x00079BF4
		public PhysicalLineCache(int maxCacheSize)
		{
			if (maxCacheSize < 1)
			{
				throw new ArgumentOutOfRangeException("maxCacheSize");
			}
			this.cache = new List<PhysicalLine>(maxCacheSize);
			this.maxCacheSize = maxCacheSize;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x0007BA20 File Offset: 0x00079C20
		public HexFormattedLine FindFormattedLineByBufferPosition(HexBufferPoint point)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("PhysicalLineCache");
			}
			for (int i = 0; i < this.cache.Count; i++)
			{
				HexFormattedLine line = this.cache[i].FindFormattedLineByBufferPosition(point);
				if (line != null)
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x0007BA70 File Offset: 0x00079C70
		public void Add(PhysicalLine line)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("PhysicalLineCache");
			}
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			if (this.cache.Count == this.maxCacheSize)
			{
				this.cache[0].Dispose();
				this.cache.RemoveAt(0);
			}
			this.cache.Add(line);
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x0007BADC File Offset: 0x00079CDC
		private void Clear()
		{
			foreach (PhysicalLine physicalLine in this.cache)
			{
				physicalLine.Dispose();
			}
			this.cache.Clear();
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x0007BB38 File Offset: 0x00079D38
		public PhysicalLine[] TakeOwnership()
		{
			PhysicalLine[] result = this.cache.ToArray();
			this.cache.Clear();
			return result;
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x0007BB50 File Offset: 0x00079D50
		public void Dispose()
		{
			this.isDisposed = true;
			this.Clear();
		}

		// Token: 0x04000BA8 RID: 2984
		private readonly List<PhysicalLine> cache;

		// Token: 0x04000BA9 RID: 2985
		private readonly int maxCacheSize;

		// Token: 0x04000BAA RID: 2986
		private bool isDisposed;
	}
}
