using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Classification;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Hex.Classification
{
	// Token: 0x020004EB RID: 1259
	internal abstract class HexClassifierAggregator : HexClassifier
	{
		// Token: 0x140000C1 RID: 193
		// (add) Token: 0x060028B9 RID: 10425 RVA: 0x000A9708 File Offset: 0x000A7908
		// (remove) Token: 0x060028BA RID: 10426 RVA: 0x000A9740 File Offset: 0x000A7940
		public override event EventHandler<HexClassificationChangedEventArgs> ClassificationChanged;

		// Token: 0x060028BB RID: 10427 RVA: 0x000A9778 File Offset: 0x000A7978
		protected HexClassifierAggregator(HexTagAggregator<HexClassificationTag> hexTagAggregator, IClassificationTypeRegistryService classificationTypeRegistryService, HexBuffer buffer)
		{
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			if (hexTagAggregator == null)
			{
				throw new ArgumentNullException("hexTagAggregator");
			}
			this.hexTagAggregator = hexTagAggregator;
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			this.buffer = buffer;
			hexTagAggregator.TagsChanged += this.HexTagAggregator_TagsChanged;
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000A97DF File Offset: 0x000A79DF
		private void HexTagAggregator_TagsChanged(object sender, HexTagsChangedEventArgs e)
		{
			EventHandler<HexClassificationChangedEventArgs> classificationChanged = this.ClassificationChanged;
			if (classificationChanged == null)
			{
				return;
			}
			classificationChanged(this, new HexClassificationChangedEventArgs(e.Span));
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000A9800 File Offset: 0x000A7A00
		public override void GetClassificationSpans(List<HexClassificationSpan> result, HexClassificationContext context)
		{
			this.GetClassificationSpansCore(result, context, null);
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x000A981E File Offset: 0x000A7A1E
		public override void GetClassificationSpans(List<HexClassificationSpan> result, HexClassificationContext context, CancellationToken cancellationToken)
		{
			this.GetClassificationSpansCore(result, context, new CancellationToken?(cancellationToken));
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000A9830 File Offset: 0x000A7A30
		private void GetClassificationSpansCore(List<HexClassificationSpan> result, HexClassificationContext context, CancellationToken? cancellationToken)
		{
			if (context.IsDefault)
			{
				throw new ArgumentException();
			}
			Span textSpan = context.LineSpan;
			List<HexClassificationSpan> list = new List<HexClassificationSpan>();
			HexTaggerContext taggerContext = new HexTaggerContext(context.Line, context.LineSpan);
			foreach (IHexTextTagSpan<HexClassificationTag> tagSpan in ((cancellationToken != null) ? this.hexTagAggregator.GetAllTags(taggerContext, cancellationToken.Value) : this.hexTagAggregator.GetAllTags(taggerContext)))
			{
				Span? overlap = textSpan.Overlap(tagSpan.Span);
				if (overlap != null)
				{
					list.Add(new HexClassificationSpan(overlap.Value, tagSpan.Tag.ClassificationType));
				}
			}
			if (list.Count <= 1)
			{
				if (list.Count == 1)
				{
					result.Add(list[0]);
				}
				return;
			}
			list.Sort(HexClassifierAggregator.HexClassificationSpanComparer.Instance);
			if (!HexClassifierAggregator.HasOverlaps(list))
			{
				result.AddRange(HexClassifierAggregator.Merge(list));
				return;
			}
			int min = 0;
			int minOffset = textSpan.Start;
			List<HexClassificationSpan> newList = new List<HexClassificationSpan>();
			List<IClassificationType> ctList = new List<IClassificationType>();
			while (min < list.Count)
			{
				while (min < list.Count && minOffset >= list[min].Span.End)
				{
					min++;
				}
				if (min >= list.Count)
				{
					break;
				}
				HexClassificationSpan cspan = list[min];
				minOffset = Math.Max(minOffset, cspan.Span.Start);
				int end = cspan.Span.End;
				ctList.Clear();
				ctList.Add(cspan.ClassificationType);
				int i = min + 1;
				while (i < list.Count)
				{
					cspan = list[i];
					int cspanStart = cspan.Span.Start;
					if (cspanStart > minOffset)
					{
						if (cspanStart < end)
						{
							end = cspanStart;
							break;
						}
						break;
					}
					else
					{
						int cspanEnd = cspan.Span.End;
						if (minOffset < cspanEnd)
						{
							if (cspanEnd < end)
							{
								end = cspanEnd;
							}
							if (!ctList.Contains(cspan.ClassificationType))
							{
								ctList.Add(cspan.ClassificationType);
							}
						}
						i++;
					}
				}
				IClassificationType ct = (ctList.Count == 1) ? ctList[0] : this.classificationTypeRegistryService.CreateTransientClassificationType(ctList);
				newList.Add(new HexClassificationSpan(Span.FromBounds(minOffset, end), ct));
				minOffset = end;
			}
			result.AddRange(HexClassifierAggregator.Merge(newList));
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000A9AC4 File Offset: 0x000A7CC4
		private static List<HexClassificationSpan> Merge(List<HexClassificationSpan> list)
		{
			if (list.Count <= 1)
			{
				return list;
			}
			HexClassificationSpan prev = list[0];
			int read = 1;
			int write = 0;
			while (read < list.Count)
			{
				HexClassificationSpan a = list[read];
				if (prev.ClassificationType == a.ClassificationType && prev.Span.End == a.Span.Start)
				{
					int index = write;
					prev = new HexClassificationSpan(Span.FromBounds(prev.Span.Start, a.Span.End), prev.ClassificationType);
					list[index] = prev;
				}
				else
				{
					prev = a;
					list[++write] = a;
				}
				read++;
			}
			write++;
			if (list.Count != write)
			{
				list.RemoveRange(write, list.Count - write);
			}
			return list;
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x000A9BA0 File Offset: 0x000A7DA0
		private static bool HasOverlaps(List<HexClassificationSpan> sortedList)
		{
			for (int i = 1; i < sortedList.Count; i++)
			{
				if (sortedList[i - 1].Span.End > sortedList[i].Span.Start)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000A9BF3 File Offset: 0x000A7DF3
		protected override void DisposeCore()
		{
			this.hexTagAggregator.TagsChanged -= this.HexTagAggregator_TagsChanged;
			this.hexTagAggregator.Dispose();
		}

		// Token: 0x04000FBF RID: 4031
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x04000FC0 RID: 4032
		private readonly HexTagAggregator<HexClassificationTag> hexTagAggregator;

		// Token: 0x04000FC1 RID: 4033
		private readonly HexBuffer buffer;

		// Token: 0x02000AE0 RID: 2784
		private sealed class HexClassificationSpanComparer : IComparer<HexClassificationSpan>
		{
			// Token: 0x06004548 RID: 17736 RVA: 0x0010176C File Offset: 0x000FF96C
			public int Compare([AllowNull] HexClassificationSpan x, [AllowNull] HexClassificationSpan y)
			{
				return x.Span.Start - y.Span.Start;
			}

			// Token: 0x04001F03 RID: 7939
			public static readonly HexClassifierAggregator.HexClassificationSpanComparer Instance = new HexClassifierAggregator.HexClassificationSpanComparer();
		}
	}
}
