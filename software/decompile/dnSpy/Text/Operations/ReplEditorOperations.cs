using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Operations;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007D RID: 125
	internal sealed class ReplEditorOperations : IReplEditorOperations, IEditorOperations3, IEditorOperations2, IEditorOperations
	{
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x000179D2 File Offset: 0x00015BD2
		public IReplEditor ReplEditor
		{
			get
			{
				return this.replEditor;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000179DA File Offset: 0x00015BDA
		private IEditorOperations EditorOperations { get; }

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x000179E2 File Offset: 0x00015BE2
		public bool CanCut
		{
			get
			{
				return this.replEditor.IsAtEditingPosition && !this.wpfTextView.Selection.IsEmpty;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00017A08 File Offset: 0x00015C08
		public bool CanPaste
		{
			get
			{
				if (!this.replEditor.IsAtEditingPosition)
				{
					return false;
				}
				bool result;
				try
				{
					result = Clipboard.ContainsText();
				}
				catch (ExternalException)
				{
					result = false;
				}
				return result;
			}
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00017A44 File Offset: 0x00015C44
		public ReplEditorOperations(IReplEditor2 replEditor, IWpfTextView wpfTextView, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.replEditor = replEditor;
			this.wpfTextView = wpfTextView;
			this.EditorOperations = editorOperationsFactoryService.GetEditorOperations(wpfTextView);
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00017A68 File Offset: 0x00015C68
		private int CaretOffset
		{
			get
			{
				return this.wpfTextView.Caret.Position.BufferPosition.Position;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00017A98 File Offset: 0x00015C98
		private bool UpdateCaretForEdit()
		{
			if (!this.replEditor.IsAtEditingPosition)
			{
				return false;
			}
			this.wpfTextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextView.TextSnapshot, this.replEditor.FilterOffset(this.CaretOffset)));
			if (!this.wpfTextView.Selection.IsEmpty)
			{
				int start = this.replEditor.FilterOffset(this.wpfTextView.Selection.AnchorPoint.Position);
				int end = this.replEditor.FilterOffset(this.wpfTextView.Selection.ActivePoint.Position);
				this.Select(start, end);
			}
			return true;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00017B54 File Offset: 0x00015D54
		private void Select(int start, int end)
		{
			bool isReversed = start > end;
			SnapshotSpan pos = (!isReversed) ? new SnapshotSpan(new SnapshotPoint(this.wpfTextView.TextSnapshot, start), new SnapshotPoint(this.wpfTextView.TextSnapshot, end)) : new SnapshotSpan(new SnapshotPoint(this.wpfTextView.TextSnapshot, end), new SnapshotPoint(this.wpfTextView.TextSnapshot, start));
			this.wpfTextView.Selection.Select(pos, isReversed);
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00017BCC File Offset: 0x00015DCC
		private IEnumerable<SnapshotSpan> GetNormalizedSpansToReplaceWithText()
		{
			if (this.wpfTextView.Selection.IsEmpty)
			{
				yield return new SnapshotSpan(this.wpfTextView.Caret.Position.BufferPosition, 0);
			}
			else
			{
				NormalizedSnapshotSpanCollection selectedSpans = this.wpfTextView.Selection.SelectedSpans;
				foreach (SnapshotSpan s in selectedSpans)
				{
					yield return s;
				}
				IEnumerator<SnapshotSpan> enumerator = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00017BDC File Offset: 0x00015DDC
		private string GetNewString(string s)
		{
			string lineBreak = this.GetLineBreak();
			StringBuilder sb = new StringBuilder(s.Length);
			int nlLen;
			for (int so = 0; so < s.Length; so += nlLen)
			{
				int nlOffs = s.IndexOfAny(LineConstants.newLineChars, so);
				if (nlOffs < 0)
				{
					sb.Append(s, so, s.Length - so);
					break;
				}
				sb.Append(s, so, nlOffs - so);
				sb.Append(lineBreak);
				sb.Append(this.replEditor.SecondaryPrompt);
				so = nlOffs;
				nlLen = ((s[so] == '\r' && so + 1 < s.Length && s[so + 1] == '\n') ? 2 : 1);
			}
			return sb.ToString();
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x00017C90 File Offset: 0x00015E90
		public void AddUserInput(string text, bool clearSearchText = true)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (!this.UpdateCaretForEdit())
			{
				return;
			}
			string s = this.GetNewString(text);
			SnapshotSpan firstSpan = default(SnapshotSpan);
			using (ITextEdit ed = this.wpfTextView.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span in this.GetNormalizedSpansToReplaceWithText())
				{
					if (firstSpan.Snapshot == null)
					{
						firstSpan = span;
					}
					ed.Replace(span, s);
				}
				ed.Apply();
			}
			this.wpfTextView.Selection.Clear();
			this.wpfTextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextView.TextSnapshot, firstSpan.Start.Position + s.Length));
			this.wpfTextView.Caret.EnsureVisible();
			if (clearSearchText)
			{
				this.replEditor.SearchText = string.Empty;
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00017DB4 File Offset: 0x00015FB4
		public void AddUserInput(Span span, string text, bool clearSearchText = true)
		{
			if (this.replEditor.FilterOffset(span.Start) != span.Start)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			if (span.End > this.wpfTextView.TextSnapshot.Length)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (!this.UpdateCaretForEdit())
			{
				return;
			}
			this.wpfTextView.Selection.Clear();
			string s = this.GetNewString(text);
			this.wpfTextView.TextBuffer.Replace(span, s);
			this.wpfTextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextView.TextSnapshot, span.Start + s.Length));
			this.wpfTextView.Caret.EnsureVisible();
			if (clearSearchText)
			{
				this.replEditor.SearchText = string.Empty;
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x00017EA0 File Offset: 0x000160A0
		public bool Backspace()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			if (!this.wpfTextView.Selection.IsEmpty)
			{
				this.AddUserInput(string.Empty, true);
			}
			else
			{
				int start = this.replEditor.FilterOffset(this.replEditor.OffsetOfPrompt.Value);
				int offs = this.CaretOffset;
				if (offs <= start)
				{
					return false;
				}
				int end = offs;
				start = end - 1;
				ITextSnapshotLine line = this.wpfTextView.TextSnapshot.GetLineFromPosition(end);
				if (line.Start.Position == end || this.replEditor.FilterOffset(start) != start)
				{
					start = this.wpfTextView.TextSnapshot.GetLineFromLineNumber(line.LineNumber - 1).End.Position;
				}
				this.AddUserInput(Span.FromBounds(start, end), string.Empty, true);
			}
			return true;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00017F7B File Offset: 0x0001617B
		public bool Capitalize()
		{
			return false;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00017F7E File Offset: 0x0001617E
		public bool ConvertSpacesToTabs()
		{
			return false;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00017F81 File Offset: 0x00016181
		public bool ConvertTabsToSpaces()
		{
			return false;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00017F84 File Offset: 0x00016184
		public bool CutFullLine()
		{
			return false;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00017F88 File Offset: 0x00016188
		public bool CutSelection()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			string text = this.wpfTextView.Selection.GetText();
			try
			{
				Clipboard.SetText(text);
			}
			catch (ExternalException)
			{
				return false;
			}
			this.AddUserInput(string.Empty, true);
			return true;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00017FDC File Offset: 0x000161DC
		public bool DecreaseLineIndent()
		{
			return false;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00017FE0 File Offset: 0x000161E0
		public bool Delete()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			if (!this.wpfTextView.Selection.IsEmpty)
			{
				this.AddUserInput(string.Empty, true);
			}
			else
			{
				if (this.CaretOffset >= this.wpfTextView.TextSnapshot.Length)
				{
					return false;
				}
				int start = this.replEditor.FilterOffset(this.CaretOffset);
				int end = start + 1;
				ITextSnapshotLine startLine = this.wpfTextView.TextSnapshot.GetLineFromPosition(start);
				ITextSnapshotLine endLine = this.wpfTextView.TextSnapshot.GetLineFromPosition(end);
				if (startLine.Start != endLine.Start || end > endLine.End.Position)
				{
					endLine = this.wpfTextView.TextSnapshot.GetLineFromLineNumber(startLine.LineNumber + 1);
					end = this.replEditor.FilterOffset(endLine.Start.Position);
				}
				this.AddUserInput(Span.FromBounds(start, end), string.Empty, true);
			}
			return true;
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000180DB File Offset: 0x000162DB
		public bool DeleteBlankLines()
		{
			return false;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000180DE File Offset: 0x000162DE
		public bool DeleteFullLine()
		{
			return false;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000180E1 File Offset: 0x000162E1
		public bool DeleteHorizontalWhiteSpace()
		{
			return false;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000180E4 File Offset: 0x000162E4
		public bool DeleteToBeginningOfLine()
		{
			return false;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000180E7 File Offset: 0x000162E7
		public bool DeleteToEndOfLine()
		{
			return false;
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000180EA File Offset: 0x000162EA
		public bool DeleteWordToLeft()
		{
			return false;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000180ED File Offset: 0x000162ED
		public bool DeleteWordToRight()
		{
			return false;
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000180F0 File Offset: 0x000162F0
		public bool IncreaseLineIndent()
		{
			return false;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x000180F3 File Offset: 0x000162F3
		public bool Indent()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			this.AddUserInput("\t", true);
			return true;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001810C File Offset: 0x0001630C
		public bool InsertNewLine()
		{
			return this.HandleEnter(false);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00018118 File Offset: 0x00016318
		public bool InsertText(string text)
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			if (this.wpfTextView.Caret.OverwriteMode && this.wpfTextView.Selection.IsEmpty)
			{
				ITextSnapshotLine line = this.wpfTextView.Caret.Position.BufferPosition.GetContainingLine();
				if (this.wpfTextView.Caret.Position.BufferPosition < line.End)
				{
					this.wpfTextView.Selection.Mode = TextSelectionMode.Stream;
					this.MoveToNextCharacter(true);
				}
			}
			this.AddUserInput(text, true);
			return true;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x000181BA File Offset: 0x000163BA
		public bool MakeLowercase()
		{
			return false;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000181BD File Offset: 0x000163BD
		public bool MakeUppercase()
		{
			return false;
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000181C0 File Offset: 0x000163C0
		public bool MoveSelectedLinesDown()
		{
			return false;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000181C3 File Offset: 0x000163C3
		public bool MoveSelectedLinesUp()
		{
			return false;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000181C6 File Offset: 0x000163C6
		public bool OpenLineAbove()
		{
			return false;
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000181C9 File Offset: 0x000163C9
		public bool OpenLineBelow()
		{
			return false;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000181CC File Offset: 0x000163CC
		public bool Paste()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			string text;
			try
			{
				if (!Clipboard.ContainsText())
				{
					return false;
				}
				text = Clipboard.GetText();
			}
			catch (ExternalException)
			{
				return false;
			}
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			this.AddUserInput(text, true);
			return true;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00018224 File Offset: 0x00016424
		public bool Tabify()
		{
			return false;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00018227 File Offset: 0x00016427
		public bool ToggleCase()
		{
			return false;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001822A File Offset: 0x0001642A
		public bool TransposeCharacter()
		{
			return false;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001822D File Offset: 0x0001642D
		public bool TransposeLine()
		{
			return false;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00018230 File Offset: 0x00016430
		public bool TransposeWord()
		{
			return false;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00018233 File Offset: 0x00016433
		public bool Unindent()
		{
			return false;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00018236 File Offset: 0x00016436
		public bool Untabify()
		{
			return false;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00018239 File Offset: 0x00016439
		public bool Submit()
		{
			this.MoveToEndOfDocument(false);
			this.wpfTextView.Selection.Clear();
			return this.HandleEnter(true);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00018259 File Offset: 0x00016459
		public bool InsertNewLineDontSubmit()
		{
			if (!this.UpdateCaretForEdit())
			{
				return false;
			}
			this.AddUserInput(this.GetLineBreak(), true);
			return true;
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00018274 File Offset: 0x00016474
		private string GetLineBreak()
		{
			return this.GetLineBreak(this.wpfTextView.Caret.Position.BufferPosition);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001829F File Offset: 0x0001649F
		private string GetLineBreak(SnapshotPoint pos)
		{
			return this.Options.GetLineBreak(pos);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000182B0 File Offset: 0x000164B0
		private bool HandleEnter(bool force)
		{
			return this.UpdateCaretForEdit() && ((this.CaretOffset == this.wpfTextView.TextSnapshot.Length && this.wpfTextView.Selection.IsEmpty && this.replEditor.TrySubmit(force)) || this.InsertNewLineDontSubmit());
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00018307 File Offset: 0x00016507
		public bool CanCopyCode
		{
			get
			{
				return this.replEditor.CanCopyCode;
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00018314 File Offset: 0x00016514
		public void CopyCode()
		{
			this.replEditor.CopyCode();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00018321 File Offset: 0x00016521
		public void ClearInput()
		{
			this.replEditor.ClearInput();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001832E File Offset: 0x0001652E
		public void ClearScreen()
		{
			this.replEditor.ClearScreen();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001833B File Offset: 0x0001653B
		public void Reset()
		{
			this.replEditor.Reset();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00018348 File Offset: 0x00016548
		public void SelectPreviousCommand()
		{
			this.replEditor.SelectPreviousCommand();
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00018355 File Offset: 0x00016555
		public void SelectNextCommand()
		{
			this.replEditor.SelectNextCommand();
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00018362 File Offset: 0x00016562
		public bool CanSelectPreviousCommand
		{
			get
			{
				return this.replEditor.CanSelectPreviousCommand;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001836F File Offset: 0x0001656F
		public bool CanSelectNextCommand
		{
			get
			{
				return this.replEditor.CanSelectNextCommand;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001837C File Offset: 0x0001657C
		public bool CanDelete
		{
			get
			{
				return this.replEditor.IsAtEditingPosition && this.EditorOperations.CanDelete;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00018398 File Offset: 0x00016598
		public IEditorOptions Options
		{
			get
			{
				return this.EditorOperations.Options;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x000183A5 File Offset: 0x000165A5
		public ITrackingSpan ProvisionalCompositionSpan
		{
			get
			{
				return this.EditorOperations.ProvisionalCompositionSpan;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x000183B2 File Offset: 0x000165B2
		public string SelectedText
		{
			get
			{
				return this.EditorOperations.SelectedText;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x000183BF File Offset: 0x000165BF
		public ITextView TextView
		{
			get
			{
				return this.EditorOperations.TextView;
			}
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000183CC File Offset: 0x000165CC
		public void SelectSameTextPreviousCommand()
		{
			this.replEditor.SelectSameTextPreviousCommand();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x000183D9 File Offset: 0x000165D9
		public void SelectSameTextNextCommand()
		{
			this.replEditor.SelectSameTextNextCommand();
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000183E8 File Offset: 0x000165E8
		public void SelectAll()
		{
			ReplSubBuffer buf = this.replEditor.FindBuffer(this.CaretOffset).Buffer;
			SnapshotSpan newSel = new SnapshotSpan(new SnapshotPoint(this.wpfTextView.TextSnapshot, (buf.Kind == ReplBufferKind.Code) ? (buf.Span.Start + this.replEditor.PrimaryPrompt.Length) : buf.Span.Start), new SnapshotPoint(this.wpfTextView.TextSnapshot, buf.Span.End));
			if (newSel.IsEmpty || (this.wpfTextView.Selection.Mode == TextSelectionMode.Stream && this.wpfTextView.Selection.StreamSelectionSpan == new VirtualSnapshotSpan(newSel)))
			{
				newSel = new SnapshotSpan(this.wpfTextView.TextSnapshot, 0, this.wpfTextView.TextSnapshot.Length);
			}
			this.wpfTextView.Selection.Select(newSel, false);
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000184F9 File Offset: 0x000166F9
		public bool InsertFile(string filePath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			this.AddUserInput(File.ReadAllText(filePath), true);
			return true;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00018517 File Offset: 0x00016717
		public bool InsertProvisionalText(string text)
		{
			return false;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001851A File Offset: 0x0001671A
		public bool InsertTextAsBox(string text, out VirtualSnapshotPoint boxStart, out VirtualSnapshotPoint boxEnd)
		{
			boxStart = new VirtualSnapshotPoint(this.wpfTextView.TextSnapshot, 0);
			boxEnd = new VirtualSnapshotPoint(this.wpfTextView.TextSnapshot, 0);
			return false;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001854B File Offset: 0x0001674B
		public bool NormalizeLineEndings(string replacement)
		{
			return false;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001854E File Offset: 0x0001674E
		public int ReplaceAllMatches(string searchText, string replaceText, bool matchCase, bool matchWholeWord, bool useRegularExpressions)
		{
			return 0;
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x00018551 File Offset: 0x00016751
		public bool ReplaceSelection(string text)
		{
			return false;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00018554 File Offset: 0x00016754
		public bool ReplaceText(Span replaceSpan, string text)
		{
			return false;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00018557 File Offset: 0x00016757
		public bool InsertFinalNewLine()
		{
			return false;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001855A File Offset: 0x0001675A
		public bool TrimTrailingWhiteSpace()
		{
			return false;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001855D File Offset: 0x0001675D
		public void MoveToHome(bool extendSelection)
		{
			this.EditorOperations.MoveToHome(extendSelection);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001856B File Offset: 0x0001676B
		public void MoveToLastNonWhiteSpaceCharacter(bool extendSelection)
		{
			this.EditorOperations.MoveToLastNonWhiteSpaceCharacter(extendSelection);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00018579 File Offset: 0x00016779
		public void MoveToNextCharacter(bool extendSelection)
		{
			this.EditorOperations.MoveToNextCharacter(extendSelection);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00018587 File Offset: 0x00016787
		public void MoveToNextWord(bool extendSelection)
		{
			this.EditorOperations.MoveToNextWord(extendSelection);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00018595 File Offset: 0x00016795
		public void MoveToPreviousCharacter(bool extendSelection)
		{
			this.EditorOperations.MoveToPreviousCharacter(extendSelection);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000185A3 File Offset: 0x000167A3
		public void MoveToPreviousWord(bool extendSelection)
		{
			this.EditorOperations.MoveToPreviousWord(extendSelection);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000185B1 File Offset: 0x000167B1
		public void MoveToStartOfDocument(bool extendSelection)
		{
			this.EditorOperations.MoveToStartOfDocument(extendSelection);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000185BF File Offset: 0x000167BF
		public void MoveToStartOfLine(bool extendSelection)
		{
			this.EditorOperations.MoveToStartOfLine(extendSelection);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000185CD File Offset: 0x000167CD
		public void MoveToStartOfLineAfterWhiteSpace(bool extendSelection)
		{
			this.EditorOperations.MoveToStartOfLineAfterWhiteSpace(extendSelection);
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000185DB File Offset: 0x000167DB
		public void MoveToStartOfNextLineAfterWhiteSpace(bool extendSelection)
		{
			this.EditorOperations.MoveToStartOfNextLineAfterWhiteSpace(extendSelection);
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000185E9 File Offset: 0x000167E9
		public void MoveToStartOfPreviousLineAfterWhiteSpace(bool extendSelection)
		{
			this.EditorOperations.MoveToStartOfPreviousLineAfterWhiteSpace(extendSelection);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000185F7 File Offset: 0x000167F7
		public void SelectCurrentWord()
		{
			this.EditorOperations.SelectCurrentWord();
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x00018604 File Offset: 0x00016804
		public void SelectLine(ITextViewLine viewLine, bool extendSelection)
		{
			this.EditorOperations.SelectLine(viewLine, extendSelection);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x00018613 File Offset: 0x00016813
		public void AddAfterTextBufferChangePrimitive()
		{
			this.EditorOperations.AddAfterTextBufferChangePrimitive();
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x00018620 File Offset: 0x00016820
		public void AddBeforeTextBufferChangePrimitive()
		{
			this.EditorOperations.AddBeforeTextBufferChangePrimitive();
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001862D File Offset: 0x0001682D
		public bool CopySelection()
		{
			return this.EditorOperations.CopySelection();
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001863A File Offset: 0x0001683A
		public void ExtendSelection(int newEnd)
		{
			this.EditorOperations.ExtendSelection(newEnd);
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00018648 File Offset: 0x00016848
		public string GetWhitespaceForVirtualSpace(VirtualSnapshotPoint point)
		{
			return this.EditorOperations.GetWhitespaceForVirtualSpace(point);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00018656 File Offset: 0x00016856
		public void GotoLine(int lineNumber)
		{
			this.EditorOperations.GotoLine(lineNumber);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00018664 File Offset: 0x00016864
		public void MoveCaret(ITextViewLine textLine, double horizontalOffset, bool extendSelection)
		{
			this.EditorOperations.MoveCaret(textLine, horizontalOffset, extendSelection);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00018674 File Offset: 0x00016874
		public void MoveCurrentLineToBottom()
		{
			this.EditorOperations.MoveCurrentLineToBottom();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00018681 File Offset: 0x00016881
		public void MoveCurrentLineToTop()
		{
			this.EditorOperations.MoveCurrentLineToTop();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001868E File Offset: 0x0001688E
		public void MoveLineDown(bool extendSelection)
		{
			this.EditorOperations.MoveLineDown(extendSelection);
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001869C File Offset: 0x0001689C
		public void MoveLineUp(bool extendSelection)
		{
			this.EditorOperations.MoveLineUp(extendSelection);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000186AA File Offset: 0x000168AA
		public void MoveToBottomOfView(bool extendSelection)
		{
			this.EditorOperations.MoveToBottomOfView(extendSelection);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000186B8 File Offset: 0x000168B8
		public void MoveToEndOfDocument(bool extendSelection)
		{
			this.EditorOperations.MoveToEndOfDocument(extendSelection);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000186C6 File Offset: 0x000168C6
		public void MoveToEndOfLine(bool extendSelection)
		{
			this.EditorOperations.MoveToEndOfLine(extendSelection);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000186D4 File Offset: 0x000168D4
		public void MoveToTopOfView(bool extendSelection)
		{
			this.EditorOperations.MoveToTopOfView(extendSelection);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000186E2 File Offset: 0x000168E2
		public void PageDown(bool extendSelection)
		{
			this.EditorOperations.PageDown(extendSelection);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000186F0 File Offset: 0x000168F0
		public void PageUp(bool extendSelection)
		{
			this.EditorOperations.PageUp(extendSelection);
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000186FE File Offset: 0x000168FE
		public void ResetSelection()
		{
			this.EditorOperations.ResetSelection();
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001870B File Offset: 0x0001690B
		public void ScrollColumnLeft()
		{
			this.EditorOperations.ScrollColumnLeft();
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00018718 File Offset: 0x00016918
		public void ScrollColumnRight()
		{
			this.EditorOperations.ScrollColumnRight();
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00018725 File Offset: 0x00016925
		public void ScrollDownAndMoveCaretIfNecessary()
		{
			this.EditorOperations.ScrollDownAndMoveCaretIfNecessary();
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00018732 File Offset: 0x00016932
		public void ScrollLineBottom()
		{
			this.EditorOperations.ScrollLineBottom();
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0001873F File Offset: 0x0001693F
		public void ScrollLineCenter()
		{
			this.EditorOperations.ScrollLineCenter();
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0001874C File Offset: 0x0001694C
		public void ScrollLineTop()
		{
			this.EditorOperations.ScrollLineTop();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00018759 File Offset: 0x00016959
		public void ScrollPageDown()
		{
			this.EditorOperations.ScrollPageDown();
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00018766 File Offset: 0x00016966
		public void ScrollPageUp()
		{
			this.EditorOperations.ScrollPageUp();
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00018773 File Offset: 0x00016973
		public void ScrollUpAndMoveCaretIfNecessary()
		{
			this.EditorOperations.ScrollUpAndMoveCaretIfNecessary();
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00018780 File Offset: 0x00016980
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint)
		{
			this.EditorOperations.SelectAndMoveCaret(anchorPoint, activePoint);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x0001878F File Offset: 0x0001698F
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint, TextSelectionMode selectionMode)
		{
			this.EditorOperations.SelectAndMoveCaret(anchorPoint, activePoint, selectionMode);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001879F File Offset: 0x0001699F
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint, TextSelectionMode selectionMode, EnsureSpanVisibleOptions? scrollOptions)
		{
			this.EditorOperations.SelectAndMoveCaret(anchorPoint, activePoint, selectionMode, scrollOptions);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000187B1 File Offset: 0x000169B1
		public void SelectEnclosing()
		{
			this.EditorOperations.SelectEnclosing();
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x000187BE File Offset: 0x000169BE
		public void SelectFirstChild()
		{
			this.EditorOperations.SelectFirstChild();
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x000187CB File Offset: 0x000169CB
		public void SelectNextSibling(bool extendSelection)
		{
			this.EditorOperations.SelectNextSibling(extendSelection);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000187D9 File Offset: 0x000169D9
		public void SelectPreviousSibling(bool extendSelection)
		{
			this.EditorOperations.SelectPreviousSibling(extendSelection);
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000187E7 File Offset: 0x000169E7
		public void SwapCaretAndAnchor()
		{
			this.EditorOperations.SwapCaretAndAnchor();
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000187F4 File Offset: 0x000169F4
		public void ZoomIn()
		{
			this.EditorOperations.ZoomIn();
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018801 File Offset: 0x00016A01
		public void ZoomOut()
		{
			this.EditorOperations.ZoomOut();
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x0001880E File Offset: 0x00016A0E
		public void ZoomTo(double zoomLevel)
		{
			this.EditorOperations.ZoomTo(zoomLevel);
		}

		// Token: 0x04000185 RID: 389
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000186 RID: 390
		private readonly IReplEditor2 replEditor;
	}
}
