using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FD RID: 253
	internal sealed class GlyphTextViewMarkerGlyphTextMarkerTagger : ITagger<IGlyphTextMarkerTag>
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06000882 RID: 2178 RVA: 0x00026F80 File Offset: 0x00025180
		// (remove) Token: 0x06000883 RID: 2179 RVA: 0x00026FB8 File Offset: 0x000251B8
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000884 RID: 2180 RVA: 0x00026FED File Offset: 0x000251ED
		public GlyphTextViewMarkerGlyphTextMarkerTagger(GlyphTextViewMarkerService service)
		{
			this.service = service;
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00026FFC File Offset: 0x000251FC
		public IEnumerable<ITagSpan<IGlyphTextMarkerTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.service.GetGlyphTextMarkerTags(spans);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x0002700C File Offset: 0x0002520C
		public static GlyphTextViewMarkerGlyphTextMarkerTagger GetOrCreate(GlyphTextViewMarkerService service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			return service.TextView.TextBuffer.Properties.GetOrCreateSingletonProperty<GlyphTextViewMarkerGlyphTextMarkerTagger>(typeof(GlyphTextViewMarkerGlyphTextMarkerTagger), () => new GlyphTextViewMarkerGlyphTextMarkerTagger(service));
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00027069 File Offset: 0x00025269
		public void RaiseTagsChanged(SnapshotSpan span)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			EventHandler<SnapshotSpanEventArgs> tagsChanged = this.TagsChanged;
			if (tagsChanged == null)
			{
				return;
			}
			tagsChanged(this, new SnapshotSpanEventArgs(span));
		}

		// Token: 0x040002D3 RID: 723
		private readonly GlyphTextViewMarkerService service;
	}
}
