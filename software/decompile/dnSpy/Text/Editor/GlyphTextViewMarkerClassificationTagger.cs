using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Tagging;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F7 RID: 247
	internal sealed class GlyphTextViewMarkerClassificationTagger : ITagger<IClassificationTag>
	{
		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600086D RID: 2157 RVA: 0x00026C3C File Offset: 0x00024E3C
		// (remove) Token: 0x0600086E RID: 2158 RVA: 0x00026C74 File Offset: 0x00024E74
		public event EventHandler<SnapshotSpanEventArgs> TagsChanged;

		// Token: 0x0600086F RID: 2159 RVA: 0x00026CA9 File Offset: 0x00024EA9
		public GlyphTextViewMarkerClassificationTagger(GlyphTextViewMarkerService service)
		{
			this.service = service;
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00026CB8 File Offset: 0x00024EB8
		public IEnumerable<ITagSpan<IClassificationTag>> GetTags(NormalizedSnapshotSpanCollection spans)
		{
			return this.service.GetClassificationTags(spans);
		}

		// Token: 0x06000871 RID: 2161 RVA: 0x00026CC8 File Offset: 0x00024EC8
		public static GlyphTextViewMarkerClassificationTagger GetOrCreate(GlyphTextViewMarkerService service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			return service.TextView.TextBuffer.Properties.GetOrCreateSingletonProperty<GlyphTextViewMarkerClassificationTagger>(typeof(GlyphTextViewMarkerClassificationTagger), () => new GlyphTextViewMarkerClassificationTagger(service));
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00026D25 File Offset: 0x00024F25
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

		// Token: 0x040002CA RID: 714
		private readonly GlyphTextViewMarkerService service;
	}
}
