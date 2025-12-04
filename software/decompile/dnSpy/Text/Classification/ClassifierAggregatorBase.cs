using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Tagging;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B1 RID: 433
	internal abstract class ClassifierAggregatorBase : ISynchronousClassifier, IClassifier, IDisposable
	{
		// Token: 0x1400004B RID: 75
		// (add) Token: 0x06000E90 RID: 3728 RVA: 0x000417A0 File Offset: 0x0003F9A0
		// (remove) Token: 0x06000E91 RID: 3729 RVA: 0x000417D8 File Offset: 0x0003F9D8
		public event EventHandler<ClassificationChangedEventArgs> ClassificationChanged;

		// Token: 0x06000E92 RID: 3730 RVA: 0x00041810 File Offset: 0x0003FA10
		protected ClassifierAggregatorBase(ISynchronousTagAggregator<IClassificationTag> tagAggregator, IClassificationTypeRegistryService classificationTypeRegistryService, ITextBuffer textBuffer)
		{
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			if (tagAggregator == null)
			{
				throw new ArgumentNullException("tagAggregator");
			}
			this.tagAggregator = tagAggregator;
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			this.textBuffer = textBuffer;
			tagAggregator.TagsChanged += this.TagAggregator_TagsChanged;
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00041878 File Offset: 0x0003FA78
		private void TagAggregator_TagsChanged(object sender, TagsChangedEventArgs e)
		{
			if (this.ClassificationChanged == null)
			{
				return;
			}
			foreach (SnapshotSpan span in e.Span.GetSpans(this.textBuffer))
			{
				EventHandler<ClassificationChangedEventArgs> classificationChanged = this.ClassificationChanged;
				if (classificationChanged != null)
				{
					classificationChanged(this, new ClassificationChangedEventArgs(span));
				}
			}
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x000418EC File Offset: 0x0003FAEC
		public IList<ClassificationSpan> GetClassificationSpans(SnapshotSpan span)
		{
			return this.GetClassificationSpansCore(span, null);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00041909 File Offset: 0x0003FB09
		public IList<ClassificationSpan> GetClassificationSpans(SnapshotSpan span, CancellationToken cancellationToken)
		{
			return this.GetClassificationSpansCore(span, new CancellationToken?(cancellationToken));
		}

		// Token: 0x06000E96 RID: 3734 RVA: 0x00041918 File Offset: 0x0003FB18
		private IList<ClassificationSpan> GetClassificationSpansCore(SnapshotSpan span, CancellationToken? cancellationToken)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (span.Length == 0)
			{
				return Array.Empty<ClassificationSpan>();
			}
			List<ClassificationSpan> list = new List<ClassificationSpan>();
			ITextSnapshot targetSnapshot = span.Snapshot;
			IEnumerable<IMappingTagSpan<IClassificationTag>> enumerable;
			if (cancellationToken == null)
			{
				enumerable = this.tagAggregator.GetTags(span);
			}
			else
			{
				IEnumerable<IMappingTagSpan<IClassificationTag>> tags = this.tagAggregator.GetTags(span, cancellationToken.Value);
				enumerable = tags;
			}
			foreach (IMappingTagSpan<IClassificationTag> mspan in enumerable)
			{
				foreach (SnapshotSpan s in mspan.Span.GetSpans(this.textBuffer))
				{
					SnapshotSpan? overlap = span.Overlap(s.TranslateTo(targetSnapshot, SpanTrackingMode.EdgeExclusive));
					if (overlap != null)
					{
						list.Add(new ClassificationSpan(overlap.Value, mspan.Tag.ClassificationType));
					}
				}
			}
			if (list.Count <= 1)
			{
				return list;
			}
			list.Sort(ClassifierAggregatorBase.ClassificationSpanComparer.Instance);
			if (!ClassifierAggregatorBase.HasOverlaps(list))
			{
				return ClassifierAggregatorBase.Merge(list);
			}
			int min = 0;
			int minOffset = span.Start.Position;
			List<ClassificationSpan> newList = new List<ClassificationSpan>();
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
				ClassificationSpan cspan = list[min];
				minOffset = Math.Max(minOffset, cspan.Span.Start.Position);
				int end = cspan.Span.End.Position;
				ctList.Clear();
				ctList.Add(cspan.ClassificationType);
				int i = min + 1;
				while (i < list.Count)
				{
					cspan = list[i];
					int cspanStart = cspan.Span.Start.Position;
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
						int cspanEnd = cspan.Span.End.Position;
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
				SnapshotSpan newSnapshotSpan = new SnapshotSpan(targetSnapshot, minOffset, end - minOffset);
				IClassificationType ct = (ctList.Count == 1) ? ctList[0] : this.classificationTypeRegistryService.CreateTransientClassificationType(ctList);
				newList.Add(new ClassificationSpan(newSnapshotSpan, ct));
				minOffset = end;
			}
			return ClassifierAggregatorBase.Merge(newList);
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00041C08 File Offset: 0x0003FE08
		private static List<ClassificationSpan> Merge(List<ClassificationSpan> list)
		{
			if (list.Count <= 1)
			{
				return list;
			}
			ClassificationSpan prev = list[0];
			int read = 1;
			int write = 0;
			while (read < list.Count)
			{
				ClassificationSpan a = list[read];
				if (prev.ClassificationType == a.ClassificationType && prev.Span.End == a.Span.Start)
				{
					prev = (list[write] = new ClassificationSpan(new SnapshotSpan(prev.Span.Start, a.Span.End), prev.ClassificationType));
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

		// Token: 0x06000E98 RID: 3736 RVA: 0x00041CE0 File Offset: 0x0003FEE0
		private static bool HasOverlaps(List<ClassificationSpan> sortedList)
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

		// Token: 0x06000E99 RID: 3737 RVA: 0x00041D32 File Offset: 0x0003FF32
		public void Dispose()
		{
			this.tagAggregator.TagsChanged -= this.TagAggregator_TagsChanged;
			this.tagAggregator.Dispose();
		}

		// Token: 0x0400051F RID: 1311
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x04000520 RID: 1312
		private readonly ISynchronousTagAggregator<IClassificationTag> tagAggregator;

		// Token: 0x04000521 RID: 1313
		private readonly ITextBuffer textBuffer;

		// Token: 0x02000842 RID: 2114
		private sealed class ClassificationSpanComparer : IComparer<ClassificationSpan>
		{
			// Token: 0x06003DBF RID: 15807 RVA: 0x000ED648 File Offset: 0x000EB848
			public int Compare([AllowNull] ClassificationSpan x, [AllowNull] ClassificationSpan y)
			{
				if (x == y)
				{
					return 0;
				}
				if (x == null)
				{
					return -1;
				}
				if (y == null)
				{
					return 1;
				}
				return x.Span.Start.Position - y.Span.Start.Position;
			}

			// Token: 0x040019EB RID: 6635
			public static readonly ClassifierAggregatorBase.ClassificationSpanComparer Instance = new ClassifierAggregatorBase.ClassificationSpanComparer();
		}
	}
}
