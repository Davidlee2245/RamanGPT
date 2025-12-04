using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F3 RID: 243
	[Export(typeof(IMarginContextMenuHandlerProvider))]
	[MarginName("Glyph")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	internal sealed class GlyphTextMarkerContextMenuHandlerProvider : IMarginContextMenuHandlerProvider
	{
		// Token: 0x0600084C RID: 2124 RVA: 0x00025C17 File Offset: 0x00023E17
		[ImportingConstructor]
		private GlyphTextMarkerContextMenuHandlerProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00025C28 File Offset: 0x00023E28
		public IMarginContextMenuHandler Create(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin margin)
		{
			return wpfTextViewHost.TextView.Properties.GetOrCreateSingletonProperty<GlyphTextMarkerServiceMouseProcessor>(typeof(GlyphTextMarkerServiceMouseProcessor), () => new GlyphTextMarkerServiceMouseProcessor(this.glyphTextMarkerServiceImpl, wpfTextViewHost, margin));
		}

		// Token: 0x040002BB RID: 699
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;
	}
}
