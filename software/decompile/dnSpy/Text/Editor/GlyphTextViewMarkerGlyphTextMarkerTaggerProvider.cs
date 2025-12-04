using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000FC RID: 252
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[TextViewRole("dnSpy-CanHaveGlyphTextMarkerService")]
	[TagType(typeof(IGlyphTextMarkerTag))]
	internal sealed class GlyphTextViewMarkerGlyphTextMarkerTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06000880 RID: 2176 RVA: 0x00026F32 File Offset: 0x00025132
		[ImportingConstructor]
		private GlyphTextViewMarkerGlyphTextMarkerTaggerProvider(IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl)
		{
			this.glyphTextMarkerServiceImpl = glyphTextMarkerServiceImpl;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00026F44 File Offset: 0x00025144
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
			return GlyphTextViewMarkerGlyphTextMarkerTagger.GetOrCreate(GlyphTextViewMarkerService.GetOrCreate(this.glyphTextMarkerServiceImpl, wpfTextView)) as ITagger<T>;
		}

		// Token: 0x040002D2 RID: 722
		private readonly IGlyphTextMarkerServiceImpl glyphTextMarkerServiceImpl;
	}
}
