using System;
using System.Collections.Generic;
using dnSpy.Contracts.Decompiler;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200062F RID: 1583
	internal sealed class LineSeparatorCollection
	{
		// Token: 0x0600305C RID: 12380 RVA: 0x000C361C File Offset: 0x000C181C
		public LineSeparatorCollection(LineSeparator[] lineSeparators)
		{
			if (lineSeparators == null)
			{
				throw new ArgumentNullException("lineSeparators");
			}
			this.lineSeparators = lineSeparators;
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000C3639 File Offset: 0x000C1839
		public IEnumerable<int> Find(Span span)
		{
			return this.Find(span.Start, span.Length);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000C364F File Offset: 0x000C184F
		public IEnumerable<int> Find(int position, int length)
		{
			if (position < 0)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (length < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int end = position + length;
			if (end < 0)
			{
				throw new ArgumentOutOfRangeException("length");
			}
			int index = this.GetStartIndex(position);
			if (index < 0)
			{
				yield break;
			}
			LineSeparator[] array = this.lineSeparators;
			while (index < array.Length)
			{
				LineSeparator[] array2 = array;
				int num = index;
				index = num + 1;
				LineSeparator lineSep = array2[num];
				if (end < lineSep.Position)
				{
					break;
				}
				yield return lineSep.Position;
			}
			yield break;
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000C3670 File Offset: 0x000C1870
		private int GetStartIndex(int position)
		{
			LineSeparator[] array = this.lineSeparators;
			int lo = 0;
			int hi = array.Length - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				LineSeparator spanData = array[index];
				if (position < spanData.Position)
				{
					hi = index - 1;
				}
				else
				{
					if (position <= spanData.Position)
					{
						return index;
					}
					lo = index + 1;
				}
			}
			if (lo >= array.Length)
			{
				return -1;
			}
			return lo;
		}

		// Token: 0x04001283 RID: 4739
		public static readonly LineSeparatorCollection Empty = new LineSeparatorCollection(Array.Empty<LineSeparator>());

		// Token: 0x04001284 RID: 4740
		private readonly LineSeparator[] lineSeparators;
	}
}
