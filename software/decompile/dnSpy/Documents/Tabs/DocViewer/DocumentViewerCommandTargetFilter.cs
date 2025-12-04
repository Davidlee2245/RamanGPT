using System;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200060D RID: 1549
	internal sealed class DocumentViewerCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06002F9A RID: 12186 RVA: 0x000C0166 File Offset: 0x000BE366
		public DocumentViewerCommandTargetFilter(ITextView textView)
		{
			this.textView = textView;
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x000C0178 File Offset: 0x000BE378
		private DocumentViewer TryGetInstance()
		{
			DocumentViewer result;
			if ((result = this.__documentViewer) == null)
			{
				result = (this.__documentViewer = DocumentViewer.TryGetInstance(this.textView));
			}
			return result;
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x000C01A4 File Offset: 0x000BE3A4
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.TryGetInstance() == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.TextEditorGroup)
			{
				if (cmdId == 75)
				{
					return CommandTargetStatus.Handled;
				}
			}
			else if (group == CommandConstants.TextReferenceGroup)
			{
				if (cmdId <= 5)
				{
					return CommandTargetStatus.Handled;
				}
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x000C01E8 File Offset: 0x000BE3E8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000C0204 File Offset: 0x000BE404
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			DocumentViewer documentViewer = this.TryGetInstance();
			if (documentViewer == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.TextEditorGroup)
			{
				if (cmdId == 75)
				{
					DocumentViewerHighlightReferencesTagger.ClearMarkedReferences(documentViewer.TextView);
					documentViewer.TextView.Selection.Clear();
					return CommandTargetStatus.Handled;
				}
			}
			else if (group == CommandConstants.TextReferenceGroup)
			{
				switch (cmdId)
				{
				case 0:
					documentViewer.MoveReference(true);
					return CommandTargetStatus.Handled;
				case 1:
					documentViewer.MoveReference(false);
					return CommandTargetStatus.Handled;
				case 2:
					documentViewer.MoveToNextDefinition(true);
					return CommandTargetStatus.Handled;
				case 3:
					documentViewer.MoveToNextDefinition(false);
					return CommandTargetStatus.Handled;
				case 4:
					documentViewer.FollowReference();
					return CommandTargetStatus.Handled;
				case 5:
					documentViewer.FollowReferenceNewTab();
					return CommandTargetStatus.Handled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x000C02B5 File Offset: 0x000BE4B5
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x000C02B7 File Offset: 0x000BE4B7
		public void Dispose()
		{
		}

		// Token: 0x04001230 RID: 4656
		private readonly ITextView textView;

		// Token: 0x04001231 RID: 4657
		private DocumentViewer __documentViewer;
	}
}
