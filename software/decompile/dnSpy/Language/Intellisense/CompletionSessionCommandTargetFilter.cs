using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D6 RID: 726
	internal sealed class CompletionSessionCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06001935 RID: 6453 RVA: 0x00063B34 File Offset: 0x00061D34
		public CompletionSessionCommandTargetFilter(ICompletionSession completionSession)
		{
			if (completionSession == null)
			{
				throw new ArgumentNullException("completionSession");
			}
			this.completionSession = completionSession;
			this.dsWpfTextView = (completionSession.TextView as IDsWpfTextView);
			IDsWpfTextView dsWpfTextView = this.dsWpfTextView;
			if (dsWpfTextView != null)
			{
				dsWpfTextView.CommandTarget.AddFilter(this, 45000.0);
			}
			completionSession.TextView.Caret.PositionChanged += this.Caret_PositionChanged;
			CompletionSet selectedCompletionSet = completionSession.SelectedCompletionSet;
			SnapshotSpan? span = (selectedCompletionSet != null) ? new SnapshotSpan?(selectedCompletionSet.ApplicableTo.GetSpan(completionSession.TextView.TextSnapshot)) : null;
			this.minimumCaretPosition = ((span == null) ? 0 : span.Value.Start.Position);
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x00063C04 File Offset: 0x00061E04
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			if (e.NewPosition.VirtualSpaces > 0)
			{
				this.completionSession.Dismiss();
				return;
			}
			SnapshotPoint pos = e.NewPosition.BufferPosition;
			CompletionSet selectedCompletionSet = this.completionSession.SelectedCompletionSet;
			SnapshotSpan? span = (selectedCompletionSet != null) ? new SnapshotSpan?(selectedCompletionSet.ApplicableTo.GetSpan(pos.Snapshot)) : null;
			if (span == null || pos < this.minimumCaretPosition || pos < span.Value.Start || pos > span.Value.End)
			{
				this.completionSession.Dismiss();
				return;
			}
			if (pos == span.Value.Start.Position)
			{
				CompletionSelectionStatus curr = this.completionSession.SelectedCompletionSet.SelectionStatus;
				this.completionSession.SelectedCompletionSet.SelectionStatus = new CompletionSelectionStatus(curr.Completion, false, curr.IsUnique);
			}
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x00063D18 File Offset: 0x00061F18
		public void Close()
		{
			IDsWpfTextView dsWpfTextView = this.dsWpfTextView;
			if (dsWpfTextView != null)
			{
				dsWpfTextView.CommandTarget.RemoveFilter(this);
			}
			this.completionSession.TextView.Caret.PositionChanged -= this.Caret_PositionChanged;
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x00063D52 File Offset: 0x00061F52
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (group == CommandConstants.TextEditorGroup && cmdId == 3)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x00063D68 File Offset: 0x00061F68
		public CommandTargetStatus Execute(Guid group, int cmdId, object args)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x00063D84 File Offset: 0x00061F84
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.StandardGroup)
			{
				if (cmdId == 3)
				{
					this.completionSession.Dismiss();
					return CommandTargetStatus.NotHandled;
				}
			}
			else if (group == CommandConstants.TextEditorGroup && cmdId == 3)
			{
				CompletionSet selectedCompletionSet = this.completionSession.SelectedCompletionSet;
				if (selectedCompletionSet != null && selectedCompletionSet.SelectionStatus.IsSelected)
				{
					this.completionSession.Commit();
					return CommandTargetStatus.Handled;
				}
				this.completionSession.Dismiss();
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x00063DF7 File Offset: 0x00061FF7
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x00063DF9 File Offset: 0x00061FF9
		void IDisposable.Dispose()
		{
		}

		// Token: 0x04000982 RID: 2434
		private readonly ICompletionSession completionSession;

		// Token: 0x04000983 RID: 2435
		private readonly IDsWpfTextView dsWpfTextView;

		// Token: 0x04000984 RID: 2436
		private readonly int minimumCaretPosition;
	}
}
