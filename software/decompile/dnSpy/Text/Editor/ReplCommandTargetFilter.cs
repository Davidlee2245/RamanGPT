using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200013D RID: 317
	internal sealed class ReplCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x06000A31 RID: 2609 RVA: 0x0002F14D File Offset: 0x0002D34D
		public ReplCommandTargetFilter(ITextView textView)
		{
			this.textView = textView;
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x0002F15C File Offset: 0x0002D35C
		private ReplEditor TryGetInstance()
		{
			ReplEditor result;
			if ((result = this.__replEditor) == null)
			{
				result = (this.__replEditor = (ReplEditorUtils.TryGetInstance(this.textView) as ReplEditor));
			}
			return result;
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0002F18C File Offset: 0x0002D38C
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			ReplEditor replEditor = this.TryGetInstance();
			if (replEditor == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 1:
					return CommandTargetStatus.Handled;
				case 2:
					if (replEditor.ReplEditorOperations.CanCut)
					{
						return CommandTargetStatus.Handled;
					}
					return CommandTargetStatus.LetWpfHandleCommand;
				case 3:
					if (replEditor.ReplEditorOperations.CanPaste)
					{
						return CommandTargetStatus.Handled;
					}
					return CommandTargetStatus.LetWpfHandleCommand;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			else if (group == CommandConstants.TextEditorGroup)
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
				case 50:
				case 52:
				case 53:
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
				case 73:
				case 74:
				case 75:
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
				case 91:
				case 92:
				case 93:
				case 95:
				case 96:
				case 97:
				case 98:
				case 99:
				case 100:
					return CommandTargetStatus.Handled;
				case 51:
				case 54:
				case 76:
				case 77:
				case 78:
				case 94:
				case 101:
				case 102:
				case 103:
				case 104:
					return CommandTargetStatus.NotHandled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			else
			{
				if (!(group == CommandConstants.ReplGroup))
				{
					return CommandTargetStatus.NotHandled;
				}
				if (cmdId != 0)
				{
					if (cmdId - 1 > 8)
					{
						return CommandTargetStatus.NotHandled;
					}
					return CommandTargetStatus.Handled;
				}
				else
				{
					if (!replEditor.ReplEditorOperations.CanCopyCode)
					{
						return CommandTargetStatus.NotHandled;
					}
					return CommandTargetStatus.Handled;
				}
			}
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0002F3E4 File Offset: 0x0002D5E4
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0002F400 File Offset: 0x0002D600
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			ReplEditor replEditor = this.TryGetInstance();
			if (replEditor == null)
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 1:
					replEditor.ReplEditorOperations.CopySelection();
					return CommandTargetStatus.Handled;
				case 2:
					replEditor.ReplEditorOperations.CutSelection();
					return CommandTargetStatus.Handled;
				case 3:
					replEditor.ReplEditorOperations.Paste();
					return CommandTargetStatus.Handled;
				case 4:
				case 5:
					replEditor.SearchText = string.Empty;
					return CommandTargetStatus.NotHandled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			else if (group == CommandConstants.TextEditorGroup)
			{
				switch (cmdId)
				{
				case 0:
					if (args is string)
					{
						replEditor.ReplEditorOperations.InsertText((string)args);
					}
					return CommandTargetStatus.Handled;
				case 1:
					if (replEditor.ReplEditorOperations.ProvisionalCompositionSpan != null)
					{
						replEditor.ReplEditorOperations.InsertText(string.Empty);
					}
					else
					{
						replEditor.ReplEditorOperations.Backspace();
					}
					return CommandTargetStatus.Handled;
				case 2:
					replEditor.ReplEditorOperations.InsertNewLine();
					return CommandTargetStatus.Handled;
				case 3:
					replEditor.ReplEditorOperations.Indent();
					return CommandTargetStatus.Handled;
				case 4:
					replEditor.ReplEditorOperations.Unindent();
					return CommandTargetStatus.Handled;
				case 5:
					replEditor.ReplEditorOperations.Delete();
					return CommandTargetStatus.Handled;
				case 6:
					replEditor.ReplEditorOperations.MoveToPreviousCharacter(false);
					return CommandTargetStatus.Handled;
				case 7:
					replEditor.ReplEditorOperations.MoveToPreviousCharacter(true);
					return CommandTargetStatus.Handled;
				case 8:
					replEditor.ReplEditorOperations.MoveToNextCharacter(false);
					return CommandTargetStatus.Handled;
				case 9:
					replEditor.ReplEditorOperations.MoveToNextCharacter(true);
					return CommandTargetStatus.Handled;
				case 10:
					replEditor.ReplEditorOperations.MoveLineUp(false);
					return CommandTargetStatus.Handled;
				case 11:
					replEditor.ReplEditorOperations.MoveLineUp(true);
					return CommandTargetStatus.Handled;
				case 12:
					replEditor.ReplEditorOperations.MoveLineDown(false);
					return CommandTargetStatus.Handled;
				case 13:
					replEditor.ReplEditorOperations.MoveLineDown(true);
					return CommandTargetStatus.Handled;
				case 14:
					replEditor.ReplEditorOperations.MoveToStartOfDocument(false);
					return CommandTargetStatus.Handled;
				case 15:
					replEditor.ReplEditorOperations.MoveToStartOfDocument(true);
					return CommandTargetStatus.Handled;
				case 16:
					replEditor.ReplEditorOperations.MoveToEndOfDocument(false);
					return CommandTargetStatus.Handled;
				case 17:
					replEditor.ReplEditorOperations.MoveToEndOfDocument(true);
					return CommandTargetStatus.Handled;
				case 18:
					replEditor.ReplEditorOperations.MoveToHome(false);
					return CommandTargetStatus.Handled;
				case 19:
					replEditor.ReplEditorOperations.MoveToHome(true);
					return CommandTargetStatus.Handled;
				case 20:
					replEditor.ReplEditorOperations.MoveToStartOfLineAfterWhiteSpace(false);
					return CommandTargetStatus.Handled;
				case 21:
					replEditor.ReplEditorOperations.MoveToStartOfLineAfterWhiteSpace(true);
					return CommandTargetStatus.Handled;
				case 22:
					replEditor.ReplEditorOperations.MoveToEndOfLine(false);
					return CommandTargetStatus.Handled;
				case 23:
					replEditor.ReplEditorOperations.MoveToEndOfLine(true);
					return CommandTargetStatus.Handled;
				case 24:
					replEditor.ReplEditorOperations.MoveToLastNonWhiteSpaceCharacter(false);
					return CommandTargetStatus.Handled;
				case 25:
					replEditor.ReplEditorOperations.MoveToLastNonWhiteSpaceCharacter(true);
					return CommandTargetStatus.Handled;
				case 26:
					replEditor.ReplEditorOperations.PageUp(false);
					return CommandTargetStatus.Handled;
				case 27:
					replEditor.ReplEditorOperations.PageUp(true);
					return CommandTargetStatus.Handled;
				case 28:
					replEditor.ReplEditorOperations.PageDown(false);
					return CommandTargetStatus.Handled;
				case 29:
					replEditor.ReplEditorOperations.PageDown(true);
					return CommandTargetStatus.Handled;
				case 30:
					replEditor.ReplEditorOperations.MoveToTopOfView(false);
					return CommandTargetStatus.Handled;
				case 31:
					replEditor.ReplEditorOperations.MoveToTopOfView(true);
					return CommandTargetStatus.Handled;
				case 32:
					replEditor.ReplEditorOperations.MoveToBottomOfView(false);
					return CommandTargetStatus.Handled;
				case 33:
					replEditor.ReplEditorOperations.MoveToBottomOfView(true);
					return CommandTargetStatus.Handled;
				case 34:
					replEditor.ReplEditorOperations.ScrollUpAndMoveCaretIfNecessary();
					return CommandTargetStatus.Handled;
				case 35:
					replEditor.ReplEditorOperations.ScrollDownAndMoveCaretIfNecessary();
					return CommandTargetStatus.Handled;
				case 36:
					replEditor.ReplEditorOperations.ScrollPageUp();
					return CommandTargetStatus.Handled;
				case 37:
					replEditor.ReplEditorOperations.ScrollPageDown();
					return CommandTargetStatus.Handled;
				case 38:
					replEditor.ReplEditorOperations.ScrollColumnLeft();
					return CommandTargetStatus.Handled;
				case 39:
					replEditor.ReplEditorOperations.ScrollColumnRight();
					return CommandTargetStatus.Handled;
				case 40:
					replEditor.ReplEditorOperations.ScrollLineBottom();
					return CommandTargetStatus.Handled;
				case 41:
					replEditor.ReplEditorOperations.ScrollLineCenter();
					return CommandTargetStatus.Handled;
				case 42:
					replEditor.ReplEditorOperations.ScrollLineTop();
					return CommandTargetStatus.Handled;
				case 43:
					replEditor.ReplEditorOperations.SelectAll();
					return CommandTargetStatus.Handled;
				case 44:
					replEditor.ReplEditorOperations.Tabify();
					return CommandTargetStatus.Handled;
				case 45:
					replEditor.ReplEditorOperations.Untabify();
					return CommandTargetStatus.Handled;
				case 46:
					replEditor.ReplEditorOperations.MakeLowercase();
					return CommandTargetStatus.Handled;
				case 47:
					replEditor.ReplEditorOperations.MakeUppercase();
					return CommandTargetStatus.Handled;
				case 48:
					replEditor.ReplEditorOperations.ToggleCase();
					return CommandTargetStatus.Handled;
				case 49:
					replEditor.ReplEditorOperations.Capitalize();
					return CommandTargetStatus.Handled;
				case 50:
					replEditor.ReplEditorOperations.SwapCaretAndAnchor();
					return CommandTargetStatus.Handled;
				case 51:
				case 54:
				case 76:
				case 77:
				case 78:
				case 94:
				case 101:
				case 102:
				case 103:
				case 104:
					return CommandTargetStatus.NotHandled;
				case 52:
					return CommandTargetStatus.Handled;
				case 53:
					return CommandTargetStatus.Handled;
				case 55:
					replEditor.ReplEditorOperations.CutFullLine();
					return CommandTargetStatus.Handled;
				case 56:
					replEditor.ReplEditorOperations.DeleteFullLine();
					return CommandTargetStatus.Handled;
				case 57:
					replEditor.ReplEditorOperations.DeleteBlankLines();
					return CommandTargetStatus.Handled;
				case 58:
					replEditor.ReplEditorOperations.DeleteHorizontalWhiteSpace();
					return CommandTargetStatus.Handled;
				case 59:
					replEditor.ReplEditorOperations.DeleteToEndOfLine();
					return CommandTargetStatus.Handled;
				case 60:
					replEditor.ReplEditorOperations.DeleteToBeginningOfLine();
					return CommandTargetStatus.Handled;
				case 61:
					replEditor.ReplEditorOperations.OpenLineAbove();
					return CommandTargetStatus.Handled;
				case 62:
					replEditor.ReplEditorOperations.OpenLineBelow();
					return CommandTargetStatus.Handled;
				case 63:
					replEditor.ReplEditorOperations.IncreaseLineIndent();
					return CommandTargetStatus.Handled;
				case 64:
					replEditor.ReplEditorOperations.DecreaseLineIndent();
					return CommandTargetStatus.Handled;
				case 65:
					replEditor.ReplEditorOperations.TransposeCharacter();
					return CommandTargetStatus.Handled;
				case 66:
					replEditor.ReplEditorOperations.TransposeWord();
					return CommandTargetStatus.Handled;
				case 67:
					replEditor.ReplEditorOperations.TransposeLine();
					return CommandTargetStatus.Handled;
				case 68:
					replEditor.ReplEditorOperations.SelectCurrentWord();
					return CommandTargetStatus.Handled;
				case 69:
					replEditor.ReplEditorOperations.DeleteWordToRight();
					return CommandTargetStatus.Handled;
				case 70:
					replEditor.ReplEditorOperations.DeleteWordToLeft();
					return CommandTargetStatus.Handled;
				case 71:
					replEditor.ReplEditorOperations.MoveToPreviousWord(false);
					return CommandTargetStatus.Handled;
				case 72:
					replEditor.ReplEditorOperations.MoveToPreviousWord(true);
					return CommandTargetStatus.Handled;
				case 73:
					replEditor.ReplEditorOperations.MoveToNextWord(false);
					return CommandTargetStatus.Handled;
				case 74:
					replEditor.ReplEditorOperations.MoveToNextWord(true);
					return CommandTargetStatus.Handled;
				case 75:
					replEditor.ReplEditorOperations.ClearInput();
					replEditor.ReplEditorOperations.ResetSelection();
					return CommandTargetStatus.Handled;
				case 79:
					replEditor.ReplEditorOperations.MoveToStartOfPreviousLineAfterWhiteSpace(false);
					return CommandTargetStatus.Handled;
				case 80:
					replEditor.ReplEditorOperations.MoveToStartOfNextLineAfterWhiteSpace(false);
					return CommandTargetStatus.Handled;
				case 81:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToPreviousCharacter(true);
					return CommandTargetStatus.Handled;
				case 82:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToNextCharacter(true);
					return CommandTargetStatus.Handled;
				case 83:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveLineUp(true);
					return CommandTargetStatus.Handled;
				case 84:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveLineDown(true);
					return CommandTargetStatus.Handled;
				case 85:
					this.textView.Options.SetOptionValue<WordWrapStyles>(DefaultTextViewOptions.WordWrapStyleId, this.textView.Options.WordWrapStyle() ^ WordWrapStyles.WordWrap);
					return CommandTargetStatus.Handled;
				case 86:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToHome(true);
					return CommandTargetStatus.Handled;
				case 87:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToEndOfLine(true);
					return CommandTargetStatus.Handled;
				case 88:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToPreviousWord(true);
					return CommandTargetStatus.Handled;
				case 89:
					this.textView.Selection.Mode = TextSelectionMode.Box;
					replEditor.ReplEditorOperations.MoveToNextWord(true);
					return CommandTargetStatus.Handled;
				case 90:
					replEditor.ReplEditorOperations.ConvertTabsToSpaces();
					return CommandTargetStatus.Handled;
				case 91:
					replEditor.ReplEditorOperations.ConvertSpacesToTabs();
					return CommandTargetStatus.Handled;
				case 92:
					replEditor.ReplEditorOperations.MoveToStartOfLine(false);
					return CommandTargetStatus.Handled;
				case 93:
					replEditor.ReplEditorOperations.MoveToStartOfLine(true);
					return CommandTargetStatus.Handled;
				case 95:
					replEditor.ReplEditorOperations.ZoomIn();
					return CommandTargetStatus.Handled;
				case 96:
					replEditor.ReplEditorOperations.ZoomOut();
					return CommandTargetStatus.Handled;
				case 97:
					replEditor.ReplEditorOperations.ZoomTo(100.0);
					return CommandTargetStatus.Handled;
				case 98:
					replEditor.ReplEditorOperations.MoveSelectedLinesUp();
					return CommandTargetStatus.Handled;
				case 99:
					replEditor.ReplEditorOperations.MoveSelectedLinesDown();
					return CommandTargetStatus.Handled;
				case 100:
					replEditor.ReplEditorOperations.InsertNewLine();
					return CommandTargetStatus.Handled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			else
			{
				if (!(group == CommandConstants.ReplGroup))
				{
					return CommandTargetStatus.NotHandled;
				}
				switch (cmdId)
				{
				case 0:
					replEditor.ReplEditorOperations.CopyCode();
					return CommandTargetStatus.Handled;
				case 1:
					replEditor.ReplEditorOperations.Submit();
					return CommandTargetStatus.Handled;
				case 2:
					replEditor.ReplEditorOperations.InsertNewLineDontSubmit();
					return CommandTargetStatus.Handled;
				case 3:
					replEditor.ReplEditorOperations.ClearInput();
					return CommandTargetStatus.Handled;
				case 4:
					replEditor.ReplEditorOperations.ClearScreen();
					return CommandTargetStatus.Handled;
				case 5:
					replEditor.ReplEditorOperations.Reset();
					return CommandTargetStatus.Handled;
				case 6:
					replEditor.ReplEditorOperations.SelectPreviousCommand();
					return CommandTargetStatus.Handled;
				case 7:
					replEditor.ReplEditorOperations.SelectNextCommand();
					return CommandTargetStatus.Handled;
				case 8:
					replEditor.ReplEditorOperations.SelectSameTextPreviousCommand();
					return CommandTargetStatus.Handled;
				case 9:
					replEditor.ReplEditorOperations.SelectSameTextNextCommand();
					return CommandTargetStatus.Handled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0002FCFF File Offset: 0x0002DEFF
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0002FD01 File Offset: 0x0002DF01
		public void Dispose()
		{
		}

		// Token: 0x0400036B RID: 875
		private readonly ITextView textView;

		// Token: 0x0400036C RID: 876
		private ReplEditor __replEditor;
	}
}
