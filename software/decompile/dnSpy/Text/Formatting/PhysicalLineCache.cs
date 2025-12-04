using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B2 RID: 178
	internal sealed class PhysicalLineCache
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0001D880 File Offset: 0x0001BA80
		public PhysicalLineCache(int maxCacheSize)
		{
			if (maxCacheSize < 1)
			{
				throw new ArgumentOutOfRangeException("maxCacheSize");
			}
			this.cache = new List<PhysicalLine>(maxCacheSize);
			this.maxCacheSize = maxCacheSize;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001D8AC File Offset: 0x0001BAAC
		public IFormattedLine FindFormattedLineByBufferPosition(SnapshotPoint point)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("PhysicalLineCache");
			}
			for (int i = 0; i < this.cache.Count; i++)
			{
				IFormattedLine line = this.cache[i].FindFormattedLineByBufferPosition(point);
				if (line != null)
				{
					return line;
				}
			}
			return null;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001D8FC File Offset: 0x0001BAFC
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

		// Token: 0x06000682 RID: 1666 RVA: 0x0001D968 File Offset: 0x0001BB68
		private void Clear()
		{
			foreach (PhysicalLine physicalLine in this.cache)
			{
				physicalLine.Dispose();
			}
			this.cache.Clear();
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001D9C4 File Offset: 0x0001BBC4
		public PhysicalLine[] TakeOwnership()
		{
			PhysicalLine[] result = this.cache.ToArray();
			this.cache.Clear();
			return result;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001D9DC File Offset: 0x0001BBDC
		public void Dispose()
		{
			this.isDisposed = true;
			this.Clear();
		}

		// Token: 0x0400020F RID: 527
		private readonly List<PhysicalLine> cache;

		// Token: 0x04000210 RID: 528
		private readonly int maxCacheSize;

		// Token: 0x04000211 RID: 529
		private bool isDisposed;
	}
}
