using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F6 RID: 246
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	[TagType(typeof(IClassificationTag))]
	internal sealed class GlyphTextViewMarkerClassificationTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x0600086B RID: 2155 RVA: 0x00026BF0 File Offset: 0x00024DF0
		[ImportingConstructor]
		private GlyphTextViewMarkerClassificationTaggerProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00026C00 File Offset: 0x00024E00
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			IWpfTextView wpfTextView = textView as IWpfTextView;
			if (wpfTextView == null)
			{
				return null;
			}
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			return GlyphTextViewMarkerClassificationTagger.GetOrCreate(GlyphTextViewMarkerService.GetOrCreate(this.glyphTextMarkerServiceImpl, wpfTextView)) as ITagger<T>;
		}

		// Token: 0x040002C9 RID: 713
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;
	}
}
