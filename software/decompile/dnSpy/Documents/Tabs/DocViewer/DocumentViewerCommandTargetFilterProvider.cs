using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200060E RID: 1550
	[ExportCommandTargetFilterProvider(47000.0)]
	internal sealed class DocumentViewerCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06002FA1 RID: 12193 RVA: 0x000C02BC File Offset: 0x000BE4BC
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return null;
			}
			return new DocumentViewerCommandTargetFilter(textView);
		}
	}
}
