using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x02000643 RID: 1603
	internal sealed class DocumentViewerToolTipServiceCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x060030D3 RID: 12499 RVA: 0x000C5F46 File Offset: 0x000C4146
		public DocumentViewerToolTipServiceCommandTargetFilter(DocumentViewerToolTipServiceProvider documentViewerToolTipServiceProvider, ITextView textView)
		{
			if (documentViewerToolTipServiceProvider == null)
			{
				throw new ArgumentNullException("documentViewerToolTipServiceProvider");
			}
			this.documentViewerToolTipServiceProvider = documentViewerToolTipServiceProvider;
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
		}

		// Token: 0x060030D4 RID: 12500 RVA: 0x000C5F7C File Offset: 0x000C417C
		private DocumentViewerToolTipService TryGetInstance()
		{
			if (this.__documentViewerToolTipService == null)
			{
				IDocumentViewer docViewer = this.textView.TextBuffer.TryGetDocumentViewer();
				if (docViewer != null)
				{
					this.__documentViewerToolTipService = this.documentViewerToolTipServiceProvider.GetService(docViewer);
				}
			}
			return this.__documentViewerToolTipService;
		}

		// Token: 0x060030D5 RID: 12501 RVA: 0x000C5FBD File Offset: 0x000C41BD
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.TryGetInstance() == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.TextEditorGroup && cmdId == 103)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060030D6 RID: 12502 RVA: 0x000C5FE0 File Offset: 0x000C41E0
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060030D7 RID: 12503 RVA: 0x000C5FFC File Offset: 0x000C41FC
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			DocumentViewerToolTipService service = this.TryGetInstance();
			if (service == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.TextEditorGroup && cmdId == 103 && service.TryTriggerQuickInfo())
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060030D8 RID: 12504 RVA: 0x000C6032 File Offset: 0x000C4232
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x060030D9 RID: 12505 RVA: 0x000C6034 File Offset: 0x000C4234
		public void Dispose()
		{
		}

		// Token: 0x040012B2 RID: 4786
		private readonly ITextView textView;

		// Token: 0x040012B3 RID: 4787
		private readonly DocumentViewerToolTipServiceProvider documentViewerToolTipServiceProvider;

		// Token: 0x040012B4 RID: 4788
		private DocumentViewerToolTipService __documentViewerToolTipService;
	}
}
