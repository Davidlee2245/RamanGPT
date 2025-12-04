using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000642 RID: 1602
	[ExportCommandTargetFilterProvider(46999.0)]
	internal sealed class DocumentViewerToolTipServiceCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x060030D1 RID: 12497 RVA: 0x000C5EF5 File Offset: 0x000C40F5
		[ImportingConstructor]
		private DocumentViewerToolTipServiceCommandTargetFilterProvider(Lazy<DocumentViewerToolTipServiceProvider> documentViewerToolTipServiceProvider)
		{
			this.documentViewerToolTipServiceProvider = documentViewerToolTipServiceProvider;
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x000C5F04 File Offset: 0x000C4104
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView == null || !textView.Roles.Contains("dnSpy-DocumentViewer"))
			{
				return null;
			}
			return new DocumentViewerToolTipServiceCommandTargetFilter(this.documentViewerToolTipServiceProvider.Value, textView);
		}

		// Token: 0x040012B1 RID: 4785
		private readonly Lazy<DocumentViewerToolTipServiceProvider> documentViewerToolTipServiceProvider;
	}
}
