using System;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x02000656 RID: 1622
	[ExportTextViewOptionsGroupNameProvider(1.7976931348623157E+308)]
	internal sealed class TextViewOptionsGroupNameProvider : ITextViewOptionsGroupNameProvider
	{
		// Token: 0x0600311A RID: 12570 RVA: 0x000C6E8E File Offset: 0x000C508E
		public string TryGetGroupName(IWpfTextView textView)
		{
			if (textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return "DocumentViewer";
			}
			return null;
		}
	}
}
