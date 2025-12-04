using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F4 RID: 244
	[Export(typeof(IGlyphMouseProcessorProvider))]
	[Name("GlyphTextMarkerService")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	internal sealed class GlyphTextMarkerServiceMouseProcessorProvider : IGlyphMouseProcessorProvider
	{
		// Token: 0x0600084E RID: 2126 RVA: 0x00025C7B File Offset: 0x00023E7B
		[ImportingConstructor]
		private GlyphTextMarkerServiceMouseProcessorProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00025C8C File Offset: 0x00023E8C
		public IMouseProcessor GetAssociatedMouseProcessor(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin margin)
		{
			if (margin.GetTextViewMargin("Glyph") == margin)
			{
				return wpfTextViewHost.TextView.Properties.GetOrCreateSingletonProperty<GlyphTextMarkerServiceMouseProcessor>(typeof(GlyphTextMarkerServiceMouseProcessor), () => new GlyphTextMarkerServiceMouseProcessor(this.glyphTextMarkerServiceImpl, wpfTextViewHost, margin));
			}
			return null;
		}

		// Token: 0x040002BC RID: 700
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;
	}
}
