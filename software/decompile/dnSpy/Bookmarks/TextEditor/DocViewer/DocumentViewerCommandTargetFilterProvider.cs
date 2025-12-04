using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.TextEditor.DocViewer
{
	// Token: 0x02000719 RID: 1817
	[ExportCommandTargetFilterProvider(46000.0)]
	internal sealed class DocumentViewerCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06003701 RID: 14081 RVA: 0x000D7E39 File Offset: 0x000D6039
		[ImportingConstructor]
		private DocumentViewerCommandTargetFilterProvider(DocumentViewerBookmarksOperationsProvider documentViewerBookmarksOperationsProvider)
		{
			this.documentViewerBookmarksOperationsProvider = documentViewerBookmarksOperationsProvider;
		}

		// Token: 0x06003702 RID: 14082 RVA: 0x000D7E48 File Offset: 0x000D6048
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return null;
			}
			return new DocumentViewerCommandTargetFilter(this.documentViewerBookmarksOperationsProvider.Create(textView));
		}

		// Token: 0x0400151F RID: 5407
		private readonly DocumentViewerBookmarksOperationsProvider documentViewerBookmarksOperationsProvider;
	}
}
