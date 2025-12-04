using System;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Text.Settings;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x0200064F RID: 1615
	internal sealed class DocumentViewerOptions : CommonEditorOptions, IDocumentViewerOptions, ICommonEditorOptions
	{
		// Token: 0x0600310A RID: 12554 RVA: 0x000C6DC0 File Offset: 0x000C4FC0
		public DocumentViewerOptions(ITextViewOptionsGroup group, IContentType contentType) : base(group, contentType)
		{
		}
	}
}
