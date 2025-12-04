using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D7 RID: 215
	internal sealed class DefaultTextViewCommandTarget : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00022342 File Offset: 0x00020542
		private IEditorOperations EditorOperations { get; }

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0002234A File Offset: 0x0002054A
		private IEditorOperations2 EditorOperations2
		{
			get
			{
				return this.EditorOperations as IEditorOperations2;
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00022357 File Offset: 0x00020557
		public DefaultTextViewCommandTarget(ITextView textView, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			this.EditorOperations = editorOperationsFactoryService.GetEditorOperations(textView);
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00022384 File Offset: 0x00020584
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
				if (!(group == CommandConstants.TextEditorGroup))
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
				case 44:
				case 45:
				case 46:
				case 47:
				case 48:
				case 49:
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
				case 69:
				case 70:
				case 77:
				case 78:
				case 90:
				case 91:
				case 98:
				case 99:
				case 100:
					return true;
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
				case 50:
				case 51:
				case 52:
				case 53:
				case 54:
				case 68:
				case 71:
				case 72:
				case 73:
				case 74:
				case 75:
				case 76:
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
				case 92:
				case 93:
				case 94:
				case 95:
				case 96:
				case 97:
				case 101:
				case 102:
				case 103:
				case 104:
					return false;
				default:
					return true;
				}
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x000225AB File Offset: 0x000207AB
		private bool IsReadOnly
		{
			get
			{
				return this.textView.Options.DoesViewProhibitUserInput();
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x000225C0 File Offset: 0x000207C0
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (this.IsReadOnly && DefaultTextViewCommandTarget.IsEditCommand(group, cmdId))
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
				if (group == CommandConstants.TextEditorGroup)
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
					case 51:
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
					case 73:
					case 74:
					case 76:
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
					case 75:
						if (!this.textView.Selection.IsEmpty)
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

		// Token: 0x060007A5 RID: 1957 RVA: 0x000227D8 File Offset: 0x000209D8
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000227F4 File Offset: 0x000209F4
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (this.IsReadOnly && DefaultTextViewCommandTarget.IsEditCommand(group, cmdId))
			{
				return CommandTargetStatus.NotHandled;
			}
			if (group == CommandConstants.StandardGroup)
			{
				switch (cmdId)
				{
				case 1:
					this.EditorOperations.CopySelection();
					return CommandTargetStatus.Handled;
				case 2:
					this.EditorOperations.CutSelection();
					return CommandTargetStatus.Handled;
				case 3:
					this.EditorOperations.Paste();
					return CommandTargetStatus.Handled;
				default:
					return CommandTargetStatus.NotHandled;
				}
			}
			else
			{
				if (group == CommandConstants.TextEditorGroup)
				{
					switch (cmdId)
					{
					case 0:
						if (args is string)
						{
							this.EditorOperations.InsertText((string)args);
						}
						return CommandTargetStatus.Handled;
					case 1:
						if (this.EditorOperations.ProvisionalCompositionSpan != null)
						{
							this.EditorOperations.InsertText(string.Empty);
						}
						else
						{
							this.EditorOperations.Backspace();
						}
						return CommandTargetStatus.Handled;
					case 2:
						this.EditorOperations.InsertNewLine();
						return CommandTargetStatus.Handled;
					case 3:
						this.EditorOperations.Indent();
						return CommandTargetStatus.Handled;
					case 4:
						this.EditorOperations.Unindent();
						return CommandTargetStatus.Handled;
					case 5:
						this.EditorOperations.Delete();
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
						this.EditorOperations.MoveToHome(false);
						return CommandTargetStatus.Handled;
					case 19:
						this.EditorOperations.MoveToHome(true);
						return CommandTargetStatus.Handled;
					case 20:
						this.EditorOperations.MoveToStartOfLineAfterWhiteSpace(false);
						return CommandTargetStatus.Handled;
					case 21:
						this.EditorOperations.MoveToStartOfLineAfterWhiteSpace(true);
						return CommandTargetStatus.Handled;
					case 22:
						this.EditorOperations.MoveToEndOfLine(false);
						return CommandTargetStatus.Handled;
					case 23:
						this.EditorOperations.MoveToEndOfLine(true);
						return CommandTargetStatus.Handled;
					case 24:
						this.EditorOperations.MoveToLastNonWhiteSpaceCharacter(false);
						return CommandTargetStatus.Handled;
					case 25:
						this.EditorOperations.MoveToLastNonWhiteSpaceCharacter(true);
						return CommandTargetStatus.Handled;
					case 26:
						this.EditorOperations.PageUp(false);
						return CommandTargetStatus.Handled;
					case 27:
						this.EditorOperations.PageUp(true);
						return CommandTargetStatus.Handled;
					case 28:
						this.EditorOperations.PageDown(false);
						return CommandTargetStatus.Handled;
					case 29:
						this.EditorOperations.PageDown(true);
						return CommandTargetStatus.Handled;
					case 30:
						this.EditorOperations.MoveToTopOfView(false);
						return CommandTargetStatus.Handled;
					case 31:
						this.EditorOperations.MoveToTopOfView(true);
						return CommandTargetStatus.Handled;
					case 32:
						this.EditorOperations.MoveToBottomOfView(false);
						return CommandTargetStatus.Handled;
					case 33:
						this.EditorOperations.MoveToBottomOfView(true);
						return CommandTargetStatus.Handled;
					case 34:
						this.EditorOperations.ScrollUpAndMoveCaretIfNecessary();
						return CommandTargetStatus.Handled;
					case 35:
						this.EditorOperations.ScrollDownAndMoveCaretIfNecessary();
						return CommandTargetStatus.Handled;
					case 36:
						this.EditorOperations.ScrollPageUp();
						return CommandTargetStatus.Handled;
					case 37:
						this.EditorOperations.ScrollPageDown();
						return CommandTargetStatus.Handled;
					case 38:
						this.EditorOperations.ScrollColumnLeft();
						return CommandTargetStatus.Handled;
					case 39:
						this.EditorOperations.ScrollColumnRight();
						return CommandTargetStatus.Handled;
					case 40:
						this.EditorOperations.ScrollLineBottom();
						return CommandTargetStatus.Handled;
					case 41:
						this.EditorOperations.ScrollLineCenter();
						return CommandTargetStatus.Handled;
					case 42:
						this.EditorOperations.ScrollLineTop();
						return CommandTargetStatus.Handled;
					case 43:
						this.EditorOperations.SelectAll();
						return CommandTargetStatus.Handled;
					case 44:
						this.EditorOperations.Tabify();
						return CommandTargetStatus.Handled;
					case 45:
						this.EditorOperations.Untabify();
						return CommandTargetStatus.Handled;
					case 46:
						this.EditorOperations.MakeLowercase();
						return CommandTargetStatus.Handled;
					case 47:
						this.EditorOperations.MakeUppercase();
						return CommandTargetStatus.Handled;
					case 48:
						this.EditorOperations.ToggleCase();
						return CommandTargetStatus.Handled;
					case 49:
						this.EditorOperations.Capitalize();
						return CommandTargetStatus.Handled;
					case 50:
						this.EditorOperations.SwapCaretAndAnchor();
						return CommandTargetStatus.Handled;
					case 51:
						if (args is int)
						{
							this.EditorOperations.GotoLine((int)args);
						}
						return CommandTargetStatus.Handled;
					case 54:
						if (this.textView.Options.IsCanChangeOverwriteModeEnabled())
						{
							this.textView.Options.SetOptionValue<bool>(DefaultTextViewOptions.OverwriteModeId, !this.textView.Options.IsOverwriteModeEnabled());
						}
						return CommandTargetStatus.Handled;
					case 55:
						this.EditorOperations.CutFullLine();
						return CommandTargetStatus.Handled;
					case 56:
						this.EditorOperations.DeleteFullLine();
						return CommandTargetStatus.Handled;
					case 57:
						this.EditorOperations.DeleteBlankLines();
						return CommandTargetStatus.Handled;
					case 58:
						this.EditorOperations.DeleteHorizontalWhiteSpace();
						return CommandTargetStatus.Handled;
					case 59:
						this.EditorOperations.DeleteToEndOfLine();
						return CommandTargetStatus.Handled;
					case 60:
						this.EditorOperations.DeleteToBeginningOfLine();
						return CommandTargetStatus.Handled;
					case 61:
						this.EditorOperations.OpenLineAbove();
						return CommandTargetStatus.Handled;
					case 62:
						this.EditorOperations.OpenLineBelow();
						return CommandTargetStatus.Handled;
					case 63:
						this.EditorOperations.IncreaseLineIndent();
						return CommandTargetStatus.Handled;
					case 64:
						this.EditorOperations.DecreaseLineIndent();
						return CommandTargetStatus.Handled;
					case 65:
						this.EditorOperations.TransposeCharacter();
						return CommandTargetStatus.Handled;
					case 66:
						this.EditorOperations.TransposeWord();
						return CommandTargetStatus.Handled;
					case 67:
						this.EditorOperations.TransposeLine();
						return CommandTargetStatus.Handled;
					case 68:
						this.EditorOperations.SelectCurrentWord();
						return CommandTargetStatus.Handled;
					case 69:
						this.EditorOperations.DeleteWordToRight();
						return CommandTargetStatus.Handled;
					case 70:
						this.EditorOperations.DeleteWordToLeft();
						return CommandTargetStatus.Handled;
					case 71:
						this.EditorOperations.MoveToPreviousWord(false);
						return CommandTargetStatus.Handled;
					case 72:
						this.EditorOperations.MoveToPreviousWord(true);
						return CommandTargetStatus.Handled;
					case 73:
						this.EditorOperations.MoveToNextWord(false);
						return CommandTargetStatus.Handled;
					case 74:
						this.EditorOperations.MoveToNextWord(true);
						return CommandTargetStatus.Handled;
					case 75:
						this.EditorOperations.ResetSelection();
						return CommandTargetStatus.Handled;
					case 76:
						if (this.textView.Options.GlobalOptions.IsCanChangeUseVisibleWhitespaceEnabled())
						{
							this.textView.Options.GlobalOptions.SetOptionValue<bool>(DefaultTextViewOptions.UseVisibleWhitespaceId, !this.textView.Options.GlobalOptions.IsVisibleWhitespaceEnabled());
						}
						return CommandTargetStatus.Handled;
					case 79:
						this.EditorOperations.MoveToStartOfPreviousLineAfterWhiteSpace(false);
						return CommandTargetStatus.Handled;
					case 80:
						this.EditorOperations.MoveToStartOfNextLineAfterWhiteSpace(false);
						return CommandTargetStatus.Handled;
					case 81:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToPreviousCharacter(true);
						return CommandTargetStatus.Handled;
					case 82:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToNextCharacter(true);
						return CommandTargetStatus.Handled;
					case 83:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveLineUp(true);
						return CommandTargetStatus.Handled;
					case 84:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveLineDown(true);
						return CommandTargetStatus.Handled;
					case 85:
					{
						IEditorOptions options = DefaultTextViewCommandTarget.UseGlobalWordWrapStyleOption(this.textView) ? this.textView.Options.GlobalOptions : this.textView.Options;
						if (options.IsCanChangeWordWrapStyleEnabled())
						{
							WordWrapStyles newWordwrapStyle = options.WordWrapStyle() ^ WordWrapStyles.WordWrap;
							options.SetOptionValue<WordWrapStyles>(DefaultTextViewOptions.WordWrapStyleId, newWordwrapStyle);
							if ((newWordwrapStyle & WordWrapStyles.WordWrap) != WordWrapStyles.None && this.textView.Options.IsVirtualSpaceEnabled())
							{
								this.textView.Options.SetOptionValue<bool>(DefaultTextViewOptions.UseVirtualSpaceId, false);
							}
						}
						return CommandTargetStatus.Handled;
					}
					case 86:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToHome(true);
						return CommandTargetStatus.Handled;
					case 87:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToEndOfLine(true);
						return CommandTargetStatus.Handled;
					case 88:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToPreviousWord(true);
						return CommandTargetStatus.Handled;
					case 89:
						this.textView.Selection.Mode = TextSelectionMode.Box;
						this.EditorOperations.MoveToNextWord(true);
						return CommandTargetStatus.Handled;
					case 90:
						this.EditorOperations.ConvertTabsToSpaces();
						return CommandTargetStatus.Handled;
					case 91:
						this.EditorOperations.ConvertSpacesToTabs();
						return CommandTargetStatus.Handled;
					case 92:
						this.EditorOperations.MoveToStartOfLine(false);
						return CommandTargetStatus.Handled;
					case 93:
						this.EditorOperations.MoveToStartOfLine(true);
						return CommandTargetStatus.Handled;
					case 95:
						this.EditorOperations.ZoomIn();
						return CommandTargetStatus.Handled;
					case 96:
						this.EditorOperations.ZoomOut();
						return CommandTargetStatus.Handled;
					case 97:
						this.EditorOperations.ZoomTo(100.0);
						return CommandTargetStatus.Handled;
					case 98:
					{
						IEditorOperations2 editorOperations = this.EditorOperations2;
						if (editorOperations != null)
						{
							editorOperations.MoveSelectedLinesUp();
						}
						return CommandTargetStatus.Handled;
					}
					case 99:
					{
						IEditorOperations2 editorOperations2 = this.EditorOperations2;
						if (editorOperations2 != null)
						{
							editorOperations2.MoveSelectedLinesDown();
						}
						return CommandTargetStatus.Handled;
					}
					case 100:
						this.EditorOperations.InsertNewLine();
						return CommandTargetStatus.Handled;
					}
					return CommandTargetStatus.NotHandled;
				}
				return CommandTargetStatus.NotHandled;
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x000230F5 File Offset: 0x000212F5
		private static bool UseGlobalWordWrapStyleOption(ITextView textView)
		{
			return !textView.Options.IsOptionDefined<WordWrapStyles>(DefaultTextViewOptions.WordWrapStyleId, true);
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x0002310B File Offset: 0x0002130B
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002310D File Offset: 0x0002130D
		public void Dispose()
		{
		}

		// Token: 0x04000287 RID: 647
		private readonly ITextView textView;
	}
}
