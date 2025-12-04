using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004CF RID: 1231
	internal sealed class CommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x060027EC RID: 10220 RVA: 0x000A6ACB File Offset: 0x000A4CCB
		public CommandTargetFilter(HexView hexView, HexCommandOperations hexCommandOperations)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			if (hexCommandOperations == null)
			{
				throw new ArgumentNullException("hexCommandOperations");
			}
			this.hexCommandOperations = hexCommandOperations;
		}

		// Token: 0x060027ED RID: 10221 RVA: 0x000A6B00 File Offset: 0x000A4D00
		private static bool IsEditCommand(Guid group, int cmdId)
		{
			if (!(group == HexCommandConstants.HexCommandGroup))
			{
				return false;
			}
			switch (cmdId)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 13:
			case 14:
			case 15:
				return false;
			case 12:
				return true;
			default:
				return true;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x000A6B6B File Offset: 0x000A4D6B
		private bool IsReadOnly
		{
			get
			{
				return this.hexView.Buffer.IsReadOnly || this.hexView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000A6B94 File Offset: 0x000A4D94
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.IsReadOnly && CommandTargetFilter.IsEditCommand(group, cmdId))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == HexCommandConstants.HexCommandGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (cmdId <= 15)
			{
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060027F0 RID: 10224 RVA: 0x000A6BD0 File Offset: 0x000A4DD0
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000A6BEC File Offset: 0x000A4DEC
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (this.IsReadOnly && CommandTargetFilter.IsEditCommand(group, cmdId))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (!(group == HexCommandConstants.HexCommandGroup))
			{
				return CommandTargetStatus.NotHandled;
			}
			switch (cmdId)
			{
			case 0:
				this.hexCommandOperations.GoToPosition(PositionKind.Absolute);
				return CommandTargetStatus.Handled;
			case 1:
				this.hexCommandOperations.GoToPosition(PositionKind.File);
				return CommandTargetStatus.Handled;
			case 2:
				this.hexCommandOperations.GoToPosition(PositionKind.RVA);
				return CommandTargetStatus.Handled;
			case 3:
				this.hexCommandOperations.GoToPosition(PositionKind.CurrentPosition);
				return CommandTargetStatus.Handled;
			case 4:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.Blob);
				return CommandTargetStatus.Handled;
			case 5:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.Strings);
				return CommandTargetStatus.Handled;
			case 6:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.US);
				return CommandTargetStatus.Handled;
			case 7:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.GUID);
				return CommandTargetStatus.Handled;
			case 8:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.Table);
				return CommandTargetStatus.Handled;
			case 9:
				this.hexCommandOperations.GoToMetadata(GoToMetadataKind.MemberRva);
				return CommandTargetStatus.Handled;
			case 10:
				this.hexCommandOperations.Select();
				return CommandTargetStatus.Handled;
			case 11:
				this.hexCommandOperations.SaveSelection();
				return CommandTargetStatus.Handled;
			case 12:
				this.hexCommandOperations.FillSelection();
				return CommandTargetStatus.Handled;
			case 13:
				this.hexCommandOperations.EditLocalSettings();
				return CommandTargetStatus.Handled;
			case 14:
				this.hexCommandOperations.ResetLocalSettings();
				return CommandTargetStatus.Handled;
			case 15:
				this.hexCommandOperations.ToggleUseRelativePositions();
				return CommandTargetStatus.Handled;
			default:
				return CommandTargetStatus.NotHandled;
			}
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000A6D46 File Offset: 0x000A4F46
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x000A6D48 File Offset: 0x000A4F48
		public void Dispose()
		{
		}

		// Token: 0x04000F5A RID: 3930
		private readonly HexView hexView;

		// Token: 0x04000F5B RID: 3931
		private readonly HexCommandOperations hexCommandOperations;
	}
}
