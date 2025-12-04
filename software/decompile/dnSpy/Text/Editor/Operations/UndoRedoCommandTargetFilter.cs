using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor.Operations;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor.Operations
{
	// Token: 0x02000198 RID: 408
	internal sealed class UndoRedoCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000E07 RID: 3591 RVA: 0x0003FB0B File Offset: 0x0003DD0B
		private bool IsReadOnly
		{
			get
			{
				return this.textViewUndoManager.TextView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0003FB22 File Offset: 0x0003DD22
		public UndoRedoCommandTargetFilter(ITextViewUndoManager textViewUndoManager)
		{
			if (textViewUndoManager == null)
			{
				throw new ArgumentNullException("textViewUndoManager");
			}
			this.textViewUndoManager = textViewUndoManager;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0003FB40 File Offset: 0x0003DD40
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (group == CommandConstants.StandardGroup)
			{
				if (cmdId != 4)
				{
					if (cmdId == 5)
					{
						if (!this.IsReadOnly && this.textViewUndoManager.TextViewUndoHistory.CanRedo)
						{
							return CommandTargetStatus.Handled;
						}
					}
				}
				else if (!this.IsReadOnly && this.textViewUndoManager.TextViewUndoHistory.CanUndo)
				{
					return CommandTargetStatus.Handled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0003FBA0 File Offset: 0x0003DDA0
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0003FBBC File Offset: 0x0003DDBC
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.StandardGroup)
			{
				if (cmdId != 4)
				{
					if (cmdId == 5)
					{
						if (!this.IsReadOnly && this.textViewUndoManager.TextViewUndoHistory.CanRedo)
						{
							this.textViewUndoManager.TextViewUndoHistory.Redo(1);
							return CommandTargetStatus.Handled;
						}
					}
				}
				else if (!this.IsReadOnly && this.textViewUndoManager.TextViewUndoHistory.CanUndo)
				{
					this.textViewUndoManager.TextViewUndoHistory.Undo(1);
					return CommandTargetStatus.Handled;
				}
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0003FC3D File Offset: 0x0003DE3D
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0003FC3F File Offset: 0x0003DE3F
		public void Dispose()
		{
		}

		// Token: 0x040004DC RID: 1244
		private readonly ITextViewUndoManager textViewUndoManager;
	}
}
