using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Operations;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000423 RID: 1059
	internal sealed class DefaultHexViewCommandTarget : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06002329 RID: 9001 RVA: 0x00090AEA File Offset: 0x0008ECEA
		private HexEditorOperations EditorOperations { get; }

		// Token: 0x0600232A RID: 9002 RVA: 0x00090AF2 File Offset: 0x0008ECF2
		public DefaultHexViewCommandTarget(HexView hexView, HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			this.EditorOperations = editorOperationsFactoryService.GetEditorOperations(hexView);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x00090B20 File Offset: 0x0008ED20
		private static bool IsEditCommand(Guid group, int cmdId)
		{
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 0:
				case 1:
				case 6:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
					return false;
				case 2:
				case 3:
				case 4:
				case 5:
				case 7:
					return true;
				default:
					return true;
				}
			}
			else
			{
				if (!(group == CommandConstants.HexEditorGroup))
				{
					return false;
				}
				switch (cmdId)
				{
				case 0:
				case 1:
				case 4:
				case 5:
				case 42:
				case 43:
				case 44:
				case 73:
				case 74:
				case 75:
				case 76:
				case 77:
					return true;
				case 2:
				case 3:
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
				case 12:
				case 13:
				case 14:
				case 15:
				case 16:
				case 17:
				case 18:
				case 19:
				case 20:
				case 21:
				case 22:
				case 23:
				case 24:
				case 25:
				case 26:
				case 27:
				case 28:
				case 29:
				case 30:
				case 31:
				case 32:
				case 33:
				case 34:
				case 35:
				case 36:
				case 37:
				case 38:
				case 39:
				case 40:
				case 41:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 55:
				case 56:
				case 57:
				case 58:
				case 59:
				case 60:
				case 61:
				case 62:
				case 63:
				case 64:
				case 65:
				case 66:
				case 67:
				case 68:
				case 69:
				case 70:
				case 71:
				case 72:
				case 78:
				case 79:
				case 80:
				case 81:
				case 82:
				case 83:
				case 84:
				case 85:
				case 86:
				case 87:
				case 88:
				case 89:
				case 90:
					return false;
				default:
					return true;
				}
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x00090D0F File Offset: 0x0008EF0F
		private bool IsReadOnly
		{
			get
			{
				return this.hexView.Buffer.IsReadOnly || this.hexView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x00090D38 File Offset: 0x0008EF38
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.IsReadOnly && DefaultHexViewCommandTarget.IsEditCommand(group, cmdId))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.StandardGroup)
			{
				if (cmdId - 1 <= 2 || cmdId == 7)
				{
					return CommandTargetStatus.Handled;
				}
				return CommandTargetStatus.NotHandled;
			}
			else
			{
				if (group == CommandConstants.HexEditorGroup)
				{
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
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
					case 41:
					case 42:
					case 43:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 51:
					case 52:
					case 53:
					case 57:
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					case 64:
					case 65:
					case 66:
					case 67:
					case 68:
					case 69:
					case 70:
					case 71:
					case 72:
					case 73:
					case 74:
					case 75:
					case 76:
					case 77:
					case 78:
					case 79:
					case 80:
					case 81:
					case 82:
					case 83:
					case 84:
					case 85:
					case 86:
					case 87:
					case 88:
					case 89:
					case 90:
						return CommandTargetStatus.Handled;
					case 50:
						if (!this.hexView.Selection.IsEmpty)
						{
							return CommandTargetStatus.Handled;
						}
						return CommandTargetStatus.NotHandled;
					}
					return CommandTargetStatus.NotHandled;
				}
				return CommandTargetStatus.NotHandled;
			}
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x00090F18 File Offset: 0x0008F118
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x00090F34 File Offset: 0x0008F134
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (this.IsReadOnly && DefaultHexViewCommandTarget.IsEditCommand(group, cmdId))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.StandardGroup)
			{
				if (cmdId == 1)
				{
					this.EditorOperations.CopySelectionBytes();
					return CommandTargetStatus.Handled;
				}
				if (cmdId != 3)
				{
					return CommandTargetStatus.NotHandled;
				}
				this.EditorOperations.Paste();
				return CommandTargetStatus.Handled;
			}
			else
			{
				if (group == CommandConstants.HexEditorGroup)
				{
					switch (cmdId)
					{
					case 0:
						if (args is string)
						{
							this.EditorOperations.InsertText((string)args);
						}
						return CommandTargetStatus.Handled;
					case 3:
						this.EditorOperations.ToggleColumn();
						return CommandTargetStatus.Handled;
					case 5:
						this.EditorOperations.ClearData();
						return CommandTargetStatus.Handled;
					case 6:
						this.EditorOperations.MoveToPreviousCharacter(false);
						return CommandTargetStatus.Handled;
					case 7:
						this.EditorOperations.MoveToPreviousCharacter(true);
						return CommandTargetStatus.Handled;
					case 8:
						this.EditorOperations.MoveToNextCharacter(false);
						return CommandTargetStatus.Handled;
					case 9:
						this.EditorOperations.MoveToNextCharacter(true);
						return CommandTargetStatus.Handled;
					case 10:
						this.EditorOperations.MoveLineUp(false);
						return CommandTargetStatus.Handled;
					case 11:
						this.EditorOperations.MoveLineUp(true);
						return CommandTargetStatus.Handled;
					case 12:
						this.EditorOperations.MoveLineDown(false);
						return CommandTargetStatus.Handled;
					case 13:
						this.EditorOperations.MoveLineDown(true);
						return CommandTargetStatus.Handled;
					case 14:
						this.EditorOperations.MoveToStartOfDocument(false);
						return CommandTargetStatus.Handled;
					case 15:
						this.EditorOperations.MoveToStartOfDocument(true);
						return CommandTargetStatus.Handled;
					case 16:
						this.EditorOperations.MoveToEndOfDocument(false);
						return CommandTargetStatus.Handled;
					case 17:
						this.EditorOperations.MoveToEndOfDocument(true);
						return CommandTargetStatus.Handled;
					case 18:
						this.EditorOperations.MoveToStartOfLine(false);
						return CommandTargetStatus.Handled;
					case 19:
						this.EditorOperations.MoveToStartOfLine(true);
						return CommandTargetStatus.Handled;
					case 20:
						this.EditorOperations.MoveToEndOfLine(false);
						return CommandTargetStatus.Handled;
					case 21:
						this.EditorOperations.MoveToEndOfLine(true);
						return CommandTargetStatus.Handled;
					case 22:
						this.EditorOperations.PageUp(false);
						return CommandTargetStatus.Handled;
					case 23:
						this.EditorOperations.PageUp(true);
						return CommandTargetStatus.Handled;
					case 24:
						this.EditorOperations.PageDown(false);
						return CommandTargetStatus.Handled;
					case 25:
						this.EditorOperations.PageDown(true);
						return CommandTargetStatus.Handled;
					case 26:
						this.EditorOperations.MoveToTopOfView(false);
						return CommandTargetStatus.Handled;
					case 27:
						this.EditorOperations.MoveToTopOfView(true);
						return CommandTargetStatus.Handled;
					case 28:
						this.EditorOperations.MoveToBottomOfView(false);
						return CommandTargetStatus.Handled;
					case 29:
						this.EditorOperations.MoveToBottomOfView(true);
						return CommandTargetStatus.Handled;
					case 30:
						this.EditorOperations.ScrollUpAndMoveCaretIfNecessary();
						return CommandTargetStatus.Handled;
					case 31:
						this.EditorOperations.ScrollDownAndMoveCaretIfNecessary();
						return CommandTargetStatus.Handled;
					case 32:
						this.EditorOperations.ScrollPageUp();
						return CommandTargetStatus.Handled;
					case 33:
						this.EditorOperations.ScrollPageDown();
						return CommandTargetStatus.Handled;
					case 34:
						this.EditorOperations.ScrollColumnLeft();
						return CommandTargetStatus.Handled;
					case 35:
						this.EditorOperations.ScrollColumnRight();
						return CommandTargetStatus.Handled;
					case 36:
						this.EditorOperations.ScrollLineBottom();
						return CommandTargetStatus.Handled;
					case 37:
						this.EditorOperations.ScrollLineCenter();
						return CommandTargetStatus.Handled;
					case 38:
						this.EditorOperations.ScrollLineTop();
						return CommandTargetStatus.Handled;
					case 39:
						this.EditorOperations.SelectAll();
						return CommandTargetStatus.Handled;
					case 40:
						this.EditorOperations.SwapCaretAndAnchor();
						return CommandTargetStatus.Handled;
					case 45:
						this.EditorOperations.SelectCurrentWord();
						return CommandTargetStatus.Handled;
					case 46:
						this.EditorOperations.MoveToPreviousWord(false);
						return CommandTargetStatus.Handled;
					case 47:
						this.EditorOperations.MoveToPreviousWord(true);
						return CommandTargetStatus.Handled;
					case 48:
						this.EditorOperations.MoveToNextWord(false);
						return CommandTargetStatus.Handled;
					case 49:
						this.EditorOperations.MoveToNextWord(true);
						return CommandTargetStatus.Handled;
					case 50:
						this.EditorOperations.ResetSelection();
						return CommandTargetStatus.Handled;
					case 51:
						this.EditorOperations.ZoomIn();
						return CommandTargetStatus.Handled;
					case 52:
						this.EditorOperations.ZoomOut();
						return CommandTargetStatus.Handled;
					case 53:
						this.EditorOperations.ZoomTo(100.0);
						return CommandTargetStatus.Handled;
					case 57:
						this.EditorOperations.CopySelectionText();
						return CommandTargetStatus.Handled;
					case 58:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.Utf8String);
						return CommandTargetStatus.Handled;
					case 59:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UnicodeString);
						return CommandTargetStatus.Handled;
					case 60:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.CSharpArray);
						return CommandTargetStatus.Handled;
					case 61:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.VisualBasicArray);
						return CommandTargetStatus.Handled;
					case 62:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.Offset);
						return CommandTargetStatus.Handled;
					case 63:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.Value);
						return CommandTargetStatus.Handled;
					case 64:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt16);
						return CommandTargetStatus.Handled;
					case 65:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt16BigEndian);
						return CommandTargetStatus.Handled;
					case 66:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt32);
						return CommandTargetStatus.Handled;
					case 67:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt32BigEndian);
						return CommandTargetStatus.Handled;
					case 68:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt64);
						return CommandTargetStatus.Handled;
					case 69:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.UInt64BigEndian);
						return CommandTargetStatus.Handled;
					case 70:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.FileOffset);
						return CommandTargetStatus.Handled;
					case 71:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.AbsoluteFileOffset);
						return CommandTargetStatus.Handled;
					case 72:
						this.EditorOperations.CopySpecial(HexCopySpecialKind.RVA);
						return CommandTargetStatus.Handled;
					case 73:
						this.EditorOperations.PasteSpecial(HexPasteSpecialKind.Utf8String);
						return CommandTargetStatus.Handled;
					case 74:
						this.EditorOperations.PasteSpecial(HexPasteSpecialKind.Utf8String7BitEncodedLengthPrefix);
						return CommandTargetStatus.Handled;
					case 75:
						this.EditorOperations.PasteSpecial(HexPasteSpecialKind.UnicodeString);
						return CommandTargetStatus.Handled;
					case 76:
						this.EditorOperations.PasteSpecial(HexPasteSpecialKind.UnicodeString7BitEncodedLengthPrefix);
						return CommandTargetStatus.Handled;
					case 77:
						this.EditorOperations.PasteSpecial(HexPasteSpecialKind.Blob);
						return CommandTargetStatus.Handled;
					case 78:
						this.EditorOperations.ShowAllBytes();
						return CommandTargetStatus.Handled;
					case 79:
						this.EditorOperations.ShowOnlySelectedBytes();
						return CommandTargetStatus.Handled;
					case 80:
						this.EditorOperations.Refresh();
						return CommandTargetStatus.Handled;
					case 81:
						this.EditorOperations.SelectAllBytesBlock();
						return CommandTargetStatus.Handled;
					case 82:
						this.EditorOperations.MoveToNextValidStartEnd(false);
						return CommandTargetStatus.Handled;
					case 83:
						this.EditorOperations.MoveToNextValidStartEnd(true);
						return CommandTargetStatus.Handled;
					case 84:
						this.EditorOperations.MoveToPreviousValidStartEnd(false);
						return CommandTargetStatus.Handled;
					case 85:
						this.EditorOperations.MoveToPreviousValidStartEnd(true);
						return CommandTargetStatus.Handled;
					case 86:
						this.EditorOperations.GoToCodeOrStructure();
						return CommandTargetStatus.Handled;
					case 87:
						this.EditorOperations.FollowFieldValueReference();
						return CommandTargetStatus.Handled;
					case 88:
						this.EditorOperations.SelectNestedFile();
						return CommandTargetStatus.Handled;
					case 89:
						this.EditorOperations.SelectFile();
						return CommandTargetStatus.Handled;
					case 90:
						this.EditorOperations.SelectStructure();
						return CommandTargetStatus.Handled;
					}
					return CommandTargetStatus.NotHandled;
				}
				return CommandTargetStatus.NotHandled;
			}
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x0009159C File Offset: 0x0008F79C
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06002331 RID: 9009 RVA: 0x0009159E File Offset: 0x0008F79E
		public void Dispose()
		{
		}

		// Token: 0x04000DA5 RID: 3493
		private readonly HexView hexView;
	}
}
