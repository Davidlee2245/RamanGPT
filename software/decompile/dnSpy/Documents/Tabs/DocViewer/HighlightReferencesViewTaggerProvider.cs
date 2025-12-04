using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000615 RID: 1557
	[Export(typeof(IViewTaggerProvider))]
	[ContentType("text")]
	[TextViewRole("dnSpy-DocumentViewer")]
	[TagType(typeof(ITextMarkerTag))]
	internal sealed class HighlightReferencesViewTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06002FD3 RID: 12243 RVA: 0x000C19D0 File Offset: 0x000BFBD0
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			if (!textView.Roles.Contains("INTERACTIVE"))
			{
				return null;
			}
			return DocumentViewerHighlightReferencesTagger.GetOrCreate(textView) as ITagger<T>;
		}
	}
}
