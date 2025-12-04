using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000623 RID: 1571
	[Export(typeof(IViewTaggerProvider))]
	[TagType(typeof(IntraTextAdornmentTag))]
	[ContentType("any")]
	internal sealed class DocumentViewerUIElementTaggerProvider : IViewTaggerProvider
	{
		// Token: 0x06003038 RID: 12344 RVA: 0x000C3079 File Offset: 0x000C1279
		[ImportingConstructor]
		private DocumentViewerUIElementTaggerProvider(IDocumentViewerUIElementServiceProvider documentViewerUIElementServiceProvider)
		{
			this.documentViewerUIElementServiceProvider = documentViewerUIElementServiceProvider;
		}

		// Token: 0x06003039 RID: 12345 RVA: 0x000C3088 File Offset: 0x000C1288
		public ITagger<T> CreateTagger<T>(ITextView textView, ITextBuffer buffer) where T : ITag
		{
			if (textView.TextBuffer != buffer)
			{
				return null;
			}
			if (!textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return null;
			}
			return textView.Properties.GetOrCreateSingletonProperty<DocumentViewerUIElementTagger>(typeof(DocumentViewerUIElementTagger), () => new DocumentViewerUIElementTagger(this.documentViewerUIElementServiceProvider.GetService(textView))) as ITagger<T>;
		}

		// Token: 0x04001271 RID: 4721
		private readonly IDocumentViewerUIElementServiceProvider documentViewerUIElementServiceProvider;
	}
}
