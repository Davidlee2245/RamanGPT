using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.IncrementalSearch;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor.IncrementalSearch
{
	// Token: 0x0200019A RID: 410
	[Export(typeof(IIncrementalSearchFactoryService))]
	internal sealed class IncrementalSearchFactoryService : IIncrementalSearchFactoryService
	{
		// Token: 0x06000E20 RID: 3616 RVA: 0x0003FFDB File Offset: 0x0003E1DB
		[ImportingConstructor]
		private IncrementalSearchFactoryService(ITextSearchService textSearchService, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.textSearchService = textSearchService;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0003FFF4 File Offset: 0x0003E1F4
		public IIncrementalSearch GetIncrementalSearch(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<IncrementalSearch>(typeof(IIncrementalSearch), () => new IncrementalSearch(textView, this.textSearchService, this.editorOperationsFactoryService));
		}

		// Token: 0x040004E5 RID: 1253
		private readonly ITextSearchService textSearchService;

		// Token: 0x040004E6 RID: 1254
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;
	}
}
