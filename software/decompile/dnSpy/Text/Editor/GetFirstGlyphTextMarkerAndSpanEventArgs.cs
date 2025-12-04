using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010E RID: 270
	internal sealed class GetFirstGlyphTextMarkerAndSpanEventArgs : EventArgs
	{
		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00028F05 File Offset: 0x00027105
		public ITextView TextView { get; }

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x00028F0D File Offset: 0x0002710D
		public SnapshotSpan Span { get; }

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00028F15 File Offset: 0x00027115
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00028F1D File Offset: 0x0002711D
		public GlyphTextMarkerAndSpan? Result { get; set; }

		// Token: 0x060008F7 RID: 2295 RVA: 0x00028F26 File Offset: 0x00027126
		public GetFirstGlyphTextMarkerAndSpanEventArgs(ITextView textView, SnapshotSpan span)
		{
			if (span.Snapshot == null)
			{
				throw new ArgumentException();
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			this.Span = span;
		}
	}
}
