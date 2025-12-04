using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005EA RID: 1514
	internal sealed class BracePairCollection
	{
		// Token: 0x06002EDC RID: 11996 RVA: 0x000BD9DC File Offset: 0x000BBBDC
		public BracePairCollection(CodeBracesRange[] ranges)
		{
			if (ranges == null)
			{
				throw new ArgumentNullException("ranges");
			}
			if (ranges.Length == 0)
			{
				this.leftSorted = SpanDataCollection<Span>.Empty;
				this.rightSorted = SpanDataCollection<Span>.Empty;
				return;
			}
			SpanDataCollectionBuilder<Span> builder = SpanDataCollectionBuilder<Span>.CreateBuilder(ranges.Length);
			Array.Sort<CodeBracesRange>(ranges, BracePairCollection.LeftSorter.Instance);
			int prevEnd = 0;
			foreach (CodeBracesRange p in ranges)
			{
				if (p.Flags.IsBraces() && prevEnd <= p.Left.Start)
				{
					builder.Add(new Span(p.Left.Start, p.Left.Length), new Span(p.Right.Start, p.Right.Length));
					prevEnd = p.Left.End;
				}
			}
			this.leftSorted = builder.Create();
			builder.Clear();
			Array.Sort<CodeBracesRange>(ranges, BracePairCollection.RightSorter.Instance);
			prevEnd = 0;
			foreach (CodeBracesRange p2 in ranges)
			{
				if (p2.Flags.IsBraces() && prevEnd <= p2.Right.Start)
				{
					builder.Add(new Span(p2.Right.Start, p2.Right.Length), new Span(p2.Left.Start, p2.Left.Length));
					prevEnd = p2.Right.End;
				}
			}
			this.rightSorted = builder.Create();
		}

		// Token: 0x06002EDD RID: 11997 RVA: 0x000BDBA0 File Offset: 0x000BBDA0
		public BracePairResultCollection? GetBracePairs(int position)
		{
			SpanData<Span>? left = this.leftSorted.Find(position, true);
			SpanData<Span>? right = this.rightSorted.Find(position, true);
			if (left != null && right != null)
			{
				return new BracePairResultCollection?(new BracePairResultCollection(new BracePairResult(left.Value.Span, left.Value.Data), new BracePairResult?(new BracePairResult(right.Value.Data, right.Value.Span))));
			}
			if (left != null)
			{
				return new BracePairResultCollection?(new BracePairResultCollection(new BracePairResult(left.Value.Span, left.Value.Data), null));
			}
			if (right != null)
			{
				return new BracePairResultCollection?(new BracePairResultCollection(new BracePairResult(right.Value.Data, right.Value.Span), null));
			}
			return null;
		}

		// Token: 0x040011F0 RID: 4592
		public static readonly BracePairCollection Empty = new BracePairCollection(Array.Empty<CodeBracesRange>());

		// Token: 0x040011F1 RID: 4593
		private readonly SpanDataCollection<Span> leftSorted;

		// Token: 0x040011F2 RID: 4594
		private readonly SpanDataCollection<Span> rightSorted;

		// Token: 0x02000BA1 RID: 2977
		private sealed class LeftSorter : IComparer<CodeBracesRange>
		{
			// Token: 0x06004922 RID: 18722 RVA: 0x0010C178 File Offset: 0x0010A378
			public int Compare([AllowNull] CodeBracesRange x, [AllowNull] CodeBracesRange y)
			{
				return x.Left.Start - y.Left.Start;
			}

			// Token: 0x040021BF RID: 8639
			public static readonly BracePairCollection.LeftSorter Instance = new BracePairCollection.LeftSorter();
		}

		// Token: 0x02000BA2 RID: 2978
		private sealed class RightSorter : IComparer<CodeBracesRange>
		{
			// Token: 0x06004925 RID: 18725 RVA: 0x0010C1B8 File Offset: 0x0010A3B8
			public int Compare([AllowNull] CodeBracesRange x, [AllowNull] CodeBracesRange y)
			{
				return x.Right.Start - y.Right.Start;
			}

			// Token: 0x040021C0 RID: 8640
			public static readonly BracePairCollection.RightSorter Instance = new BracePairCollection.RightSorter();
		}
	}
}
