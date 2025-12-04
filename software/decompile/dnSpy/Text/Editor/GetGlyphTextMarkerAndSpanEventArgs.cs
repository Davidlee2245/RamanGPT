using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200010D RID: 269
	internal sealed class GetGlyphTextMarkerAndSpanEventArgs : EventArgs
	{
		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060008EE RID: 2286 RVA: 0x00028EB0 File Offset: 0x000270B0
		public ITextView TextView { get; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x00028EB8 File Offset: 0x000270B8
		public SnapshotSpan Span { get; }

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060008F0 RID: 2288 RVA: 0x00028EC0 File Offset: 0x000270C0
		// (set) Token: 0x060008F1 RID: 2289 RVA: 0x00028EC8 File Offset: 0x000270C8
		public GlyphTextMarkerAndSpan[] Result { get; set; }

		// Token: 0x060008F2 RID: 2290 RVA: 0x00028ED1 File Offset: 0x000270D1
		public GetGlyphTextMarkerAndSpanEventArgs(ITextView textView, SnapshotSpan span)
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
