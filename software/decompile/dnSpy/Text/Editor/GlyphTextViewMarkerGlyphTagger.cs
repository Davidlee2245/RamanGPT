using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F9 RID: 249
	internal sealed class GlyphTextViewMarkerGlyphTagger : ITagger<GlyphTextMarkerGlyphTag>
	{
		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000875 RID: 2165 RVA: 0x00026D98 File Offset: 0x00024F98
		// (remove) Token: 0x06000876 RID: 2166 RVA: 0x00026DD0 File Offset: 0x00024FD0
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x06000877 RID: 2167 RVA: 0x00026E05 File Offset: 0x00025005
		public GlyphTextViewMarkerGlyphTagger(GlyphTextViewMarkerService service)
		{
			this.service = service;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00026E14 File Offset: 0x00025014
		public IEnumerable<ITagSpan<GlyphTextMarkerGlyphTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.service.GetGlyphTextMarkerGlyphTags(spans);
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00026E24 File Offset: 0x00025024
		public static GlyphTextViewMarkerGlyphTagger GetOrCreate(GlyphTextViewMarkerService service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			return service.TextView.TextBuffer.Properties.GetOrCreateSingletonProperty<GlyphTextViewMarkerGlyphTagger>(typeof(GlyphTextViewMarkerGlyphTagger), () => new GlyphTextViewMarkerGlyphTagger(service));
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00026E81 File Offset: 0x00025081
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

		// Token: 0x040002CD RID: 717
		private readonly GlyphTextViewMarkerService service;
	}
}
