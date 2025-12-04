using System;
using System.Text.RegularExpressions;
using System.Windows;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000102 RID: 258
	internal sealed class GoToCommandTargetFilter : ICommandTargetFilter, ICommandTarget, IDisposable
	{
		// Token: 0x060008BD RID: 2237 RVA: 0x000286F5 File Offset: 0x000268F5
		public GoToCommandTargetFilter(ITextView textView, IMessageBoxService messageBoxService)
		{
			this.textView = textView;
			this.messageBoxService = messageBoxService;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002870B File Offset: 0x0002690B
		public CommandTargetStatus CanExecute(Guid group, int cmdId)
		{
			if (!(group == CommandConstants.TextEditorGroup) || cmdId != 51)
			{
				return CommandTargetStatus.NotHandled;
			}
			return CommandTargetStatus.Handled;
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00028724 File Offset: 0x00026924
		public CommandTargetStatus Execute(Guid group, int cmdId, object args = null)
		{
			object result = null;
			return this.Execute(group, cmdId, args, ref result);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00028740 File Offset: 0x00026940
		public CommandTargetStatus Execute(Guid group, int cmdId, object args, ref object result)
		{
			if (group == CommandConstants.TextEditorGroup && cmdId == 51)
			{
				int lineNumber;
				int? columnNumber;
				if (args is int)
				{
					lineNumber = (int)args;
					columnNumber = null;
				}
				else if (!this.GetLineColumn(out lineNumber, out columnNumber))
				{
					return CommandTargetStatus.Handled;
				}
				if (lineNumber >= this.textView.TextSnapshot.LineCount)
				{
					lineNumber = this.textView.TextSnapshot.LineCount - 1;
				}
				ITextSnapshotLine line = this.textView.TextSnapshot.GetLineFromLineNumber(lineNumber);
				int col;
				if (columnNumber == null)
				{
					col = 0;
					ITextSnapshot snapshot = line.Snapshot;
					while (col < line.Length)
					{
						if (!char.IsWhiteSpace(snapshot[line.Start.Position + col]))
						{
							break;
						}
						col++;
					}
				}
				else
				{
					col = columnNumber.Value;
				}
				if (col > line.Length)
				{
					col = line.Length;
				}
				this.textView.Selection.Clear();
				this.textView.Caret.MoveTo(line.Start + col);
				this.textView.EnsureCaretVisible(false);
				return CommandTargetStatus.Handled;
			}
			return CommandTargetStatus.NotHandled;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0002885C File Offset: 0x00026A5C
		private bool GetLineColumn(out int chosenLine, out int? chosenColumn)
		{
			ITextViewLine viewLine = this.textView.Caret.ContainingTextViewLine;
			ITextSnapshotLine snapshotLine = viewLine.Start.GetContainingLine();
			IWpfTextView wpfTextView = this.textView as IWpfTextView;
			Window ownerWindow = (wpfTextView == null) ? null : Window.GetWindow(wpfTextView.VisualElement);
			int maxLines = snapshotLine.Snapshot.LineCount;
			Tuple<int, int?> res = this.messageBoxService.Ask<Tuple<int, int?>>(dnSpy_Resources.GoToLine_Label, null, dnSpy_Resources.GoToLine_Title, delegate(string s)
			{
				int? line;
				int? column;
				this.TryGetRowCol(s, snapshotLine.LineNumber, maxLines, out line, out column);
				return Tuple.Create<int, int?>(line.Value, column);
			}, delegate(string s)
			{
				int? line;
				int? column;
				return this.TryGetRowCol(s, snapshotLine.LineNumber, maxLines, out line, out column);
			}, ownerWindow);
			if (res == null)
			{
				chosenLine = 0;
				chosenColumn = null;
				return false;
			}
			chosenLine = res.Item1;
			chosenColumn = res.Item2;
			return true;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00028928 File Offset: 0x00026B28
		private string TryGetRowCol(string s, int currentLine, int maxLines, out int? line, out int? column)
		{
			line = null;
			column = null;
			bool columnError = false;
			Match match;
			int? num;
			if ((match = GoToCommandTargetFilter.goToLineRegex1.Match(s)) != null && match.Groups.Count == 4)
			{
				GoToCommandTargetFilter.TryParseOneBasedToZeroBased(match.Groups[1].Value, out line);
				num = line;
				if (num != null && line.Value >= maxLines)
				{
					line = null;
				}
				if (match.Groups[3].Value != string.Empty)
				{
					columnError = !GoToCommandTargetFilter.TryParseOneBasedToZeroBased(match.Groups[3].Value, out column);
				}
			}
			else if ((match = GoToCommandTargetFilter.goToLineRegex2.Match(s)) != null && match.Groups.Count == 2)
			{
				line = new int?(currentLine);
				columnError = !GoToCommandTargetFilter.TryParseOneBasedToZeroBased(match.Groups[1].Value, out column);
			}
			num = line;
			if (num != null && !columnError)
			{
				return string.Empty;
			}
			if (string.IsNullOrWhiteSpace(s))
			{
				return dnSpy_Resources.GoToLine_EnterLineNum;
			}
			return string.Format(dnSpy_Resources.GoToLine_InvalidLine, s);
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00028A5C File Offset: 0x00026C5C
		private static bool TryParseOneBasedToZeroBased(string valText, out int? res)
		{
			int val;
			if (int.TryParse(valText, out val) && val > 0)
			{
				res = new int?(val - 1);
				return true;
			}
			res = null;
			return false;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00028A8F File Offset: 0x00026C8F
		public void SetNextCommandTarget(ICommandTarget commandTarget)
		{
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00028A91 File Offset: 0x00026C91
		public void Dispose()
		{
		}

		// Token: 0x040002E7 RID: 743
		private readonly ITextView textView;

		// Token: 0x040002E8 RID: 744
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x040002E9 RID: 745
		private static readonly Regex goToLineRegex1 = new Regex("^\\s*(\\d+)\\s*(,\\s*(\\d+))?\\s*$");

		// Token: 0x040002EA RID: 746
		private static readonly Regex goToLineRegex2 = new Regex("^\\s*,\\s*(\\d+)\\s*$");
	}
}
