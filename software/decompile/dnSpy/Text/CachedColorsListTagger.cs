using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text
{
	// Token: 0x02000030 RID: 48
	internal sealed class CachedColorsListTagger : ITagger<IClassificationTag>
	{
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000D0B1 File Offset: 0x0000B2B1
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000D0B9 File Offset: 0x0000B2B9
		public IThemeClassificationTypeService ThemeClassificationTypeService { get; internal set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000D0C2 File Offset: 0x0000B2C2
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000D0CA File Offset: 0x0000B2CA
		public IClassificationTypeRegistryService ClassificationTypeRegistryService { get; internal set; }

		// Token: 0x0600018A RID: 394 RVA: 0x0000D0D3 File Offset: 0x0000B2D3
		private CachedColorsListTagger(CachedColorsList cachedColorsList)
		{
			this.cachedColorsList = cachedColorsList;
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600018B RID: 395 RVA: 0x0000D0E2 File Offset: 0x0000B2E2
		// (remove) Token: 0x0600018C RID: 396 RVA: 0x0000D0E4 File Offset: 0x0000B2E4
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000D0E6 File Offset: 0x0000B2E6
		internal static CachedColorsListTagger Create(CachedColorsList cachedColorsList)
		{
			return new CachedColorsListTagger(cachedColorsList);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000D0EE File Offset: 0x0000B2EE
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			if (this.ThemeClassificationTypeService == null || this.ClassificationTypeRegistryService == null)
			{
				yield break;
			}
			if (this.textClassificationType == null)
			{
				this.textClassificationType = this.ThemeClassificationTypeService.GetClassificationType(TextColor.Text);
			}
			ITextSnapshot snapshot = spans[0].Snapshot;
			foreach (SnapshotSpan span in spans)
			{
				OffsetAndCachedColors infoPart = this.cachedColorsList.Find(span.Span.Start);
				int offs = infoPart.DocOffsetToRelativeOffset(span.Span.Start);
				int end = infoPart.DocOffsetToRelativeOffset(span.Span.End);
				int index = infoPart.CachedColors.GetStartIndex(offs);
				if (index >= 0)
				{
					int count = infoPart.CachedColors.Count;
					while (index < count)
					{
						SpanData<object> info = infoPart.CachedColors[index];
						if (info.Span.Start > end)
						{
							break;
						}
						Span realSpan = new Span(span.Span.Start - offs + info.Span.Start, info.Span.Length);
						if (realSpan.End > snapshot.Length)
						{
							break;
						}
						IClassificationType ct = ColorUtils.GetClassificationType(this.ClassificationTypeRegistryService, this.ThemeClassificationTypeService, info.Data);
						if (ct != this.textClassificationType)
						{
							yield return new TagSpan<IClassificationTag>(new SnapshotSpan(snapshot, realSpan), new ClassificationTag(ct));
						}
						int num = index;
						index = num + 1;
					}
					infoPart = default(OffsetAndCachedColors);
					span = default(SnapshotSpan);
				}
			}
			IEnumerator<SnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0400007B RID: 123
		private readonly CachedColorsList cachedColorsList;

		// Token: 0x0400007C RID: 124
		private IClassificationType textClassificationType;
	}
}
