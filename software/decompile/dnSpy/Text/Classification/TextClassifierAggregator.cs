using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BD RID: 445
	internal sealed class TextClassifierAggregator : ITextClassifierAggregator, ITextClassifier, IDisposable
	{
		// Token: 0x06000EBE RID: 3774 RVA: 0x000422F6 File Offset: 0x000404F6
		public TextClassifierAggregator(IClassificationTypeRegistryService classificationTypeRegistryService, IEnumerable<ITextClassifier> textClassifiers)
		{
			if (textClassifiers == null)
			{
				throw new ArgumentNullException("textClassifiers");
			}
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.textClassifiers = textClassifiers.ToArray<ITextClassifier>();
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00042330 File Offset: 0x00040530
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			List<TextClassificationTag> list = new List<TextClassificationTag>();
			int textLength = context.Text.Length;
			ITextClassifier[] array = this.textClassifiers;
			for (int j = 0; j < array.Length; j++)
			{
				foreach (TextClassificationTag tag in array[j].GetTags(context))
				{
					if (tag.Span.End > textLength)
					{
						tag = new TextClassificationTag(Span.FromBounds(Math.Min(textLength, tag.Span.Start), Math.Min(textLength, tag.Span.End)), tag.ClassificationType);
					}
					if (tag.Span.Length != 0)
					{
						list.Add(tag);
					}
				}
			}
			if (list.Count <= 1)
			{
				return list;
			}
			list.Sort(TextClassifierAggregator.TextClassificationTagComparer.Instance);
			if (!TextClassifierAggregator.HasOverlaps(list))
			{
				return TextClassifierAggregator.Merge(list);
			}
			int min = 0;
			int minOffset = 0;
			List<TextClassificationTag> newList = new List<TextClassificationTag>();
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
				TextClassificationTag cspan = list[min];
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
				Span newSpan = new Span(minOffset, end - minOffset);
				IClassificationType ct = (ctList.Count == 1) ? ctList[0] : this.classificationTypeRegistryService.CreateTransientClassificationType(ctList);
				newList.Add(new TextClassificationTag(newSpan, ct));
				minOffset = end;
			}
			return TextClassifierAggregator.Merge(newList);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x000425AC File Offset: 0x000407AC
		private static List<TextClassificationTag> Merge(List<TextClassificationTag> list)
		{
			if (list.Count <= 1)
			{
				return list;
			}
			TextClassificationTag prev = list[0];
			int read = 1;
			int write = 0;
			while (read < list.Count)
			{
				TextClassificationTag a = list[read];
				if (prev.ClassificationType == a.ClassificationType && prev.Span.End == a.Span.Start)
				{
					prev = (list[write] = new TextClassificationTag(Span.FromBounds(prev.Span.Start, a.Span.End), prev.ClassificationType));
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

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00042680 File Offset: 0x00040880
		private static bool HasOverlaps(List<TextClassificationTag> sortedList)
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

		// Token: 0x06000EC2 RID: 3778 RVA: 0x000426D0 File Offset: 0x000408D0
		public void Dispose()
		{
			ITextClassifier[] array = this.textClassifiers;
			for (int i = 0; i < array.Length; i++)
			{
				IDisposable disposable = array[i] as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x04000537 RID: 1335
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x04000538 RID: 1336
		private readonly ITextClassifier[] textClassifiers;

		// Token: 0x02000848 RID: 2120
		private sealed class TextClassificationTagComparer : IComparer<TextClassificationTag>
		{
			// Token: 0x06003DE4 RID: 15844 RVA: 0x000EDD80 File Offset: 0x000EBF80
			public int Compare([AllowNull] TextClassificationTag x, [AllowNull] TextClassificationTag y)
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
				return x.Span.Start - y.Span.Start;
			}

			// Token: 0x04001A0D RID: 6669
			public static readonly TextClassifierAggregator.TextClassificationTagComparer Instance = new TextClassifierAggregator.TextClassificationTagComparer();
		}
	}
}
