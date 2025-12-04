using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000F8 RID: 248
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	[TagType(typeof(GlyphTextMarkerGlyphTag))]
	internal sealed class GlyphTextViewMarkerGlyphTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x00026D4D File Offset: 0x00024F4D
		[ImportingConstructor]
		private GlyphTextViewMarkerGlyphTaggerProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00026D5C File Offset: 0x00024F5C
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
			return GlyphTextViewMarkerGlyphTagger.GetOrCreate(GlyphTextViewMarkerService.GetOrCreate(this.glyphTextMarkerServiceImpl, wpfTextView)) as ITagger<T>;
		}

		// Token: 0x040002CC RID: 716
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;
	}
}
