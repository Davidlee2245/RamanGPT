using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using dnSpy.Contracts.Text.Formatting;
using dnSpy.Controls;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007A RID: 122
	internal sealed class EditorOperations : IEditorOperations3, IEditorOperations2, IEditorOperations
	{
		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0001357C File Offset: 0x0001177C
		public bool CanCut
		{
			get
			{
				if (!this.Selection.IsEmpty)
				{
					return true;
				}
				ITextSnapshotLine line = this.Caret.Position.BufferPosition.GetContainingLine();
				return this.Options.GetOptionValue<bool>(DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId) || !string.IsNullOrWhiteSpace(line.GetText());
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x000135D8 File Offset: 0x000117D8
		public bool CanDelete
		{
			get
			{
				return this.Caret.Position.BufferPosition.Position < this.Snapshot.Length;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00013610 File Offset: 0x00011810
		public bool CanPaste
		{
			get
			{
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

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0001363C File Offset: 0x0001183C
		private bool MoveInVirtualSpace
		{
			get
			{
				return this.Options.IsVirtualSpaceEnabled() || this.Selection.Mode == TextSelectionMode.Box;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001365B File Offset: 0x0001185B
		public ITrackingSpan ProvisionalCompositionSpan
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0001365E File Offset: 0x0001185E
		public IEditorOptions Options
		{
			get
			{
				return this.TextView.Options;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001366B File Offset: 0x0001186B
		public string SelectedText
		{
			get
			{
				return this.TextView.Selection.GetText();
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0001367D File Offset: 0x0001187D
		public ITextView TextView { get; }

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00013685 File Offset: 0x00011885
		private ITextSelection Selection
		{
			get
			{
				return this.TextView.Selection;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00013692 File Offset: 0x00011892
		private ITextCaret Caret
		{
			get
			{
				return this.TextView.Caret;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0001369F File Offset: 0x0001189F
		private ITextSnapshot Snapshot
		{
			get
			{
				return this.TextView.TextSnapshot;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x000136AC File Offset: 0x000118AC
		private ITextBuffer TextBuffer
		{
			get
			{
				return this.TextView.TextBuffer;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000136B9 File Offset: 0x000118B9
		private ITextViewRoleSet Roles
		{
			get
			{
				return this.TextView.Roles;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000136C6 File Offset: 0x000118C6
		private IViewScroller ViewScroller
		{
			get
			{
				return this.TextView.ViewScroller;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000136D3 File Offset: 0x000118D3
		private static CultureInfo Culture
		{
			get
			{
				return CultureInfo.CurrentCulture;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000446 RID: 1094 RVA: 0x000136DA File Offset: 0x000118DA
		private ITextStructureNavigator TextStructureNavigator
		{
			get
			{
				if (this.textStructureNavigator == null)
				{
					this.textStructureNavigator = this.textStructureNavigatorSelectorService.GetTextStructureNavigator(this.TextView.TextBuffer);
				}
				return this.textStructureNavigator;
			}
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00013706 File Offset: 0x00011906
		private void OnContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.textStructureNavigator = null;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00013710 File Offset: 0x00011910
		public EditorOperations(ITextView textView, ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService, ISmartIndentationService smartIndentationService, IHtmlBuilderService htmlBuilderService)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.TextView = textView;
			this.TextView.Closed += this.TextView_Closed;
			this.TextView.TextViewModel.DataModel.ContentTypeChanged += this.OnContentTypeChanged;
			if (textStructureNavigatorSelectorService == null)
			{
				throw new ArgumentNullException("textStructureNavigatorSelectorService");
			}
			this.textStructureNavigatorSelectorService = textStructureNavigatorSelectorService;
			this.smartIndentationService = smartIndentationService;
			if (htmlBuilderService == null)
			{
				throw new ArgumentNullException("htmlBuilderService");
			}
			this.htmlBuilderService = htmlBuilderService;
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x000137A5 File Offset: 0x000119A5
		private void TextView_Closed(object sender, EventArgs e)
		{
			this.TextView.Closed -= this.TextView_Closed;
			this.TextView.TextViewModel.DataModel.ContentTypeChanged -= this.OnContentTypeChanged;
			EditorOperationsFactoryService.RemoveFromProperties(this);
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000137E8 File Offset: 0x000119E8
		private SnapshotPoint GetNextNonVirtualCaretPosition()
		{
			SnapshotSpan span = this.TextView.GetTextViewLineContainingBufferPosition(this.Caret.Position.BufferPosition).GetTextElementSpan(this.Caret.Position.BufferPosition);
			return new SnapshotPoint(this.Snapshot, span.End);
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00013843 File Offset: 0x00011A43
		public void AddAfterTextBufferChangePrimitive()
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00013845 File Offset: 0x00011A45
		public void AddBeforeTextBufferChangePrimitive()
		{
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00013847 File Offset: 0x00011A47
		public bool Backspace()
		{
			return this.DeleteOrBackspace(true);
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00013850 File Offset: 0x00011A50
		public bool Delete()
		{
			return this.DeleteOrBackspace(false);
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0001385C File Offset: 0x00011A5C
		private bool DeleteOrBackspace(bool isBackspace)
		{
			if (this.Selection.IsEmpty)
			{
				VirtualSnapshotPoint caretPos = this.Caret.Position.VirtualBufferPosition;
				string whitespaces = this.GetWhitespaceForVirtualSpace(caretPos);
				if (!string.IsNullOrEmpty(whitespaces))
				{
					this.TextBuffer.Insert(this.Caret.Position.BufferPosition.Position, whitespaces);
					this.Caret.MoveTo(new SnapshotPoint(this.Snapshot, caretPos.Position.Position + whitespaces.Length));
				}
				SnapshotSpan span;
				if (isBackspace)
				{
					if (this.Caret.Position.BufferPosition.Position == 0)
					{
						return true;
					}
					span = this.TextView.GetTextElementSpan(this.Caret.Position.BufferPosition - 1);
				}
				else
				{
					if (this.Caret.Position.BufferPosition.Position == this.Snapshot.Length)
					{
						return true;
					}
					span = this.TextView.GetTextElementSpan(this.Caret.Position.BufferPosition);
				}
				this.TextBuffer.Delete(span);
				this.Caret.MoveTo(new SnapshotPoint(this.Snapshot, span.Start.Position));
				this.Caret.EnsureVisible();
				return true;
			}
			NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
			VirtualSnapshotSpan selSpan = this.Selection.IsReversed ? this.Selection.VirtualSelectedSpans[0] : this.Selection.VirtualSelectedSpans[this.Selection.VirtualSelectedSpans.Count - 1];
			this.Selection.Clear();
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span2 in spans)
				{
					ed.Delete(span2);
				}
				ed.Apply();
			}
			VirtualSnapshotPoint translatedPos = selSpan.Start.TranslateTo(this.Snapshot, PointTrackingMode.Negative);
			this.Caret.MoveTo(translatedPos);
			string whitespace = this.GetWhitespaceForVirtualSpace(this.Caret.Position.VirtualBufferPosition);
			if (!string.IsNullOrEmpty(whitespace))
			{
				this.TextBuffer.Insert(this.Caret.Position.BufferPosition.Position, whitespace);
			}
			return true;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00013B1C File Offset: 0x00011D1C
		public bool Capitalize()
		{
			if (!this.Selection.IsEmpty)
			{
				TextExtent lastWord = default(TextExtent);
				using (ITextEdit ed = this.TextBuffer.CreateEdit())
				{
					foreach (SnapshotSpan span in this.Selection.SelectedSpans)
					{
						foreach (TextExtent info in this.GetWords(span))
						{
							lastWord = info;
							if (info.IsSignificant)
							{
								SnapshotSpan? newSpan = span.Overlap(info.Span);
								if (newSpan != null)
								{
									string s = info.Span.GetText();
									int start = newSpan.Value.Start.Position;
									int end = newSpan.Value.End.Position;
									if (start < end)
									{
										int startIndex = start - info.Span.Start.Position;
										int endIndex = end - info.Span.Start.Position;
										s = s.Substring(0, 1).ToUpper(EditorOperations.Culture) + s.Substring(1).ToLower(EditorOperations.Culture);
										s = s.Substring(startIndex, endIndex - startIndex);
										ed.Replace(Span.FromBounds(start, end), s);
									}
								}
							}
						}
					}
					ed.Apply();
				}
				if (lastWord.IsSignificant)
				{
					this.Caret.MoveTo(new SnapshotPoint(this.Snapshot, lastWord.Span.End.Position));
				}
				return true;
			}
			if (this.Caret.Position.BufferPosition.Position == this.Snapshot.Length)
			{
				return true;
			}
			SnapshotPoint caretPos = this.Caret.Position.BufferPosition;
			TextExtent info2 = this.TextStructureNavigator.GetExtentOfWord(caretPos);
			if (info2.Span.Length == 0)
			{
				return true;
			}
			SnapshotPoint nextCaretPos = this.GetNextNonVirtualCaretPosition();
			string s2 = info2.Span.Snapshot.GetText(caretPos, 1);
			if (this.Caret.Position.BufferPosition == info2.Span.Start)
			{
				s2 = s2.ToUpper(EditorOperations.Culture);
			}
			else
			{
				s2 = s2.ToLower(EditorOperations.Culture);
			}
			this.TextBuffer.Replace(new Span(caretPos, s2.Length), s2);
			this.Caret.MoveTo(new SnapshotPoint(this.Snapshot, nextCaretPos.Position));
			return true;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00013E6C File Offset: 0x0001206C
		private IEnumerable<TextExtent> GetWords(SnapshotSpan span)
		{
			if (span.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			SnapshotPoint pos = span.Start;
			while (pos < span.End)
			{
				TextExtent info = this.TextStructureNavigator.GetExtentOfWord(pos);
				yield return info;
				pos = info.Span.End;
				info = default(TextExtent);
			}
			yield break;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x00013E83 File Offset: 0x00012083
		public bool ConvertSpacesToTabs()
		{
			return true;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00013E86 File Offset: 0x00012086
		public bool ConvertTabsToSpaces()
		{
			return true;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00013E8C File Offset: 0x0001208C
		private bool CopyToClipboard(string text, string htmlText, bool isFullLineData, bool isBoxData)
		{
			bool result;
			try
			{
				DataObject dataObj = new DataObject();
				dataObj.SetText(text);
				if (isFullLineData)
				{
					dataObj.SetData("VisualStudioEditorOperationsLineCutCopyClipboardTag", true);
				}
				if (isBoxData)
				{
					dataObj.SetData("MSDEVColumnSelect", true);
				}
				if (htmlText != null)
				{
					dataObj.SetData(DataFormats.Html, htmlText);
				}
				Clipboard.SetDataObject(dataObj);
				result = true;
			}
			catch (ExternalException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00013F00 File Offset: 0x00012100
		private string TryCreateHtmlText(SnapshotSpan span)
		{
			return this.TryCreateHtmlText(new NormalizedSnapshotSpanCollection(span));
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00013F10 File Offset: 0x00012110
		private string TryCreateHtmlText(NormalizedSnapshotSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				return null;
			}
			if (spans.Sum((SnapshotSpan a) => a.Length) > 1048576)
			{
				return null;
			}
			CancellationToken cancellationToken = CancellationToken.None;
			return this.htmlBuilderService.GenerateHtmlFragment(spans, this.TextView, cancellationToken);
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00013F6E File Offset: 0x0001216E
		public bool CopySelection()
		{
			return this.CutOrCopySelection(false);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00013F77 File Offset: 0x00012177
		public bool CutSelection()
		{
			return this.CutOrCopySelection(true);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00013F80 File Offset: 0x00012180
		private bool CutOrCopySelection(bool cut)
		{
			string htmlText;
			if (!this.Selection.IsEmpty)
			{
				string text = this.Selection.GetText();
				bool isBox = this.Selection.Mode == TextSelectionMode.Box;
				NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
				htmlText = this.TryCreateHtmlText(spans);
				if (cut)
				{
					this.Selection.Clear();
					using (ITextEdit ed = this.TextBuffer.CreateEdit())
					{
						foreach (SnapshotSpan span in spans)
						{
							ed.Delete(span);
						}
						ed.Apply();
					}
				}
				return this.CopyToClipboard(text, htmlText, false, isBox);
			}
			ITextViewLine containingTextViewLine = this.Caret.ContainingTextViewLine;
			bool cutEmptyLines = this.Options.GetOptionValue<bool>(DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId);
			SnapshotSpan lineExtentSpan = containingTextViewLine.ExtentIncludingLineBreak;
			string lineText = lineExtentSpan.GetText();
			if (!cutEmptyLines && string.IsNullOrWhiteSpace(lineText))
			{
				return true;
			}
			htmlText = this.TryCreateHtmlText(lineExtentSpan);
			if (cut)
			{
				this.TextBuffer.Delete(lineExtentSpan);
			}
			return this.CopyToClipboard(lineText, htmlText, true, false);
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000140C0 File Offset: 0x000122C0
		private VirtualSnapshotPoint GetAnchorPositionOrCaretIfNoSelection()
		{
			VirtualSnapshotPoint anchorPoint;
			VirtualSnapshotPoint activePoint;
			this.GetSelectionOrCaretIfNoSelection(out anchorPoint, out activePoint);
			return anchorPoint;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x000140D8 File Offset: 0x000122D8
		private void GetSelectionOrCaretIfNoSelection(out VirtualSnapshotPoint anchorPoint, out VirtualSnapshotPoint activePoint)
		{
			if (!this.Selection.IsEmpty)
			{
				anchorPoint = this.Selection.AnchorPoint;
				activePoint = this.Selection.ActivePoint;
				return;
			}
			anchorPoint = this.Caret.Position.VirtualBufferPosition;
			activePoint = anchorPoint;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001413C File Offset: 0x0001233C
		private VirtualSnapshotSpan GetSelectionOrCaretIfNoSelection()
		{
			if (!this.Selection.IsEmpty)
			{
				return this.Selection.StreamSelectionSpan;
			}
			return new VirtualSnapshotSpan(this.Caret.Position.VirtualBufferPosition, this.Caret.Position.VirtualBufferPosition);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001418D File Offset: 0x0001238D
		public bool CutFullLine()
		{
			return this.CutDeleteFullLine(true);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00014196 File Offset: 0x00012396
		public bool DeleteFullLine()
		{
			return this.CutDeleteFullLine(false);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x000141A0 File Offset: 0x000123A0
		private bool CutDeleteFullLine(bool cut)
		{
			CaretPosition caretPos = this.Caret.Position;
			VirtualSnapshotSpan span = this.GetSelectionOrCaretIfNoSelection();
			ITextSnapshotLine startLine = span.Start.Position.GetContainingLine();
			ITextSnapshotLine endLine = span.End.Position.GetContainingLine();
			SnapshotSpan cutSpan = new SnapshotSpan(startLine.Start, endLine.EndIncludingLineBreak);
			string text = this.Snapshot.GetText(cutSpan);
			string htmlText = cut ? this.TryCreateHtmlText(cutSpan) : null;
			this.Selection.Clear();
			this.TextBuffer.Delete(cutSpan);
			SnapshotPoint newPos = caretPos.BufferPosition.TranslateTo(this.Snapshot, PointTrackingMode.Negative);
			this.Caret.MoveTo(newPos);
			this.Caret.EnsureVisible();
			return !cut || this.CopyToClipboard(text, htmlText, true, false);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001428C File Offset: 0x0001248C
		public bool DeleteBlankLines()
		{
			double caretLeft = this.Caret.Left;
			VirtualSnapshotSpan span = this.GetSelectionOrCaretIfNoSelection();
			int startLineNumber = span.Start.Position.GetContainingLine().LineNumber;
			int endLineNumber = span.End.Position.GetContainingLine().LineNumber;
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				for (int lineNumber = startLineNumber; lineNumber <= endLineNumber; lineNumber++)
				{
					ITextSnapshotLine line = this.Snapshot.GetLineFromLineNumber(lineNumber);
					if (line.IsEmptyOrWhitespace())
					{
						ed.Delete(line.ExtentIncludingLineBreak.Span);
					}
				}
				ed.Apply();
			}
			this.Caret.EnsureVisible();
			this.Caret.MoveTo(this.Caret.ContainingTextViewLine, caretLeft, true);
			return true;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00014384 File Offset: 0x00012584
		public bool DeleteHorizontalWhiteSpace()
		{
			EditorOperations.SavedCaretSelection oldSelection = new EditorOperations.SavedCaretSelection(this);
			Span span = this.Selection.IsEmpty ? EditorOperations.GetDefaultHorizontalWhitespaceSpan(this.Caret.Position.BufferPosition) : this.Selection.StreamSelectionSpan.SnapshotSpan.Span;
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (EditorOperations.DeleteHorizontalWhitespaceInfo deleteSpan in this.GetHorizontalWhiteSpaceSpans(this.Snapshot, span))
				{
					ed.Delete(deleteSpan.Span);
					if (deleteSpan.AddSpace)
					{
						ed.Insert(deleteSpan.Span.Start, " ");
					}
				}
				ed.Apply();
			}
			oldSelection.UpdatePositions();
			return true;
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00014490 File Offset: 0x00012690
		private static Span GetDefaultHorizontalWhitespaceSpan(SnapshotPoint point)
		{
			ITextSnapshot snapshot = point.Snapshot;
			ITextSnapshotLine containingLine = point.GetContainingLine();
			int lineStartOffset = containingLine.Start.Position;
			int lineEndOffset = containingLine.End.Position;
			int c = point.Position;
			while (c < lineEndOffset && EditorOperations.IsWhitespace(snapshot[c]))
			{
				c++;
			}
			int end = c;
			c = point.Position;
			while (c > lineStartOffset && EditorOperations.IsWhitespace(snapshot[c - 1]))
			{
				c--;
			}
			return Span.FromBounds(c, end);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00014518 File Offset: 0x00012718
		private IEnumerable<EditorOperations.DeleteHorizontalWhitespaceInfo> GetHorizontalWhiteSpaceSpans(ITextSnapshot snapshot, Span span)
		{
			int spanEnd = span.End;
			if (spanEnd > snapshot.Length)
			{
				throw new ArgumentOutOfRangeException("span");
			}
			int pos = span.Start;
			ITextSnapshotLine line = null;
			while (pos < spanEnd)
			{
				while (pos < spanEnd && !EditorOperations.IsWhitespace(snapshot[pos]))
				{
					int num = pos;
					pos = num + 1;
				}
				int start = pos;
				while (pos < spanEnd && EditorOperations.IsWhitespace(snapshot[pos]))
				{
					int num = pos;
					pos = num + 1;
				}
				int end = pos;
				if (start == end)
				{
					break;
				}
				if (line == null || start >= line.EndIncludingLineBreak.Position)
				{
					line = snapshot.GetLineFromPosition(start);
				}
				bool addSpace = start != line.Start.Position && end != line.End.Position && !EditorOperations.IsWhitespace(snapshot[start - 1]) && !EditorOperations.IsWhitespace(snapshot[end]);
				yield return new EditorOperations.DeleteHorizontalWhitespaceInfo(Span.FromBounds(start, end), addSpace);
			}
			yield break;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001452F File Offset: 0x0001272F
		private static bool IsWhitespace(char c)
		{
			return c == '\t' || c == '​' || char.GetUnicodeCategory(c) == UnicodeCategory.SpaceSeparator;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001454C File Offset: 0x0001274C
		public bool DeleteToBeginningOfLine()
		{
			VirtualSnapshotPoint pos = this.Caret.Position.VirtualBufferPosition;
			if (!this.Selection.IsEmpty)
			{
				this.TextBuffer.Delete(this.Selection.StreamSelectionSpan.SnapshotSpan.Span);
				this.Selection.Clear();
			}
			else
			{
				ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(this.Caret.Position.BufferPosition.Position);
				int column = this.Caret.Position.BufferPosition.Position - line.Start.Position;
				this.TextBuffer.Delete(new Span(line.Start.Position, column));
			}
			this.Caret.MoveTo(pos.TranslateTo(this.Snapshot));
			return true;
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00014644 File Offset: 0x00012844
		public bool DeleteToEndOfLine()
		{
			if (!this.Selection.IsEmpty)
			{
				EditorOperations.SavedCaretSelection oldSelection = new EditorOperations.SavedCaretSelection(this);
				Span deleteSpan;
				if (oldSelection.ActivePoint < oldSelection.AnchorPoint)
				{
					deleteSpan = new Span(oldSelection.ActivePoint.Position, oldSelection.AnchorPoint.Position - oldSelection.ActivePoint.Position);
				}
				else
				{
					ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(oldSelection.ActivePoint.Position);
					deleteSpan = new Span(oldSelection.AnchorPoint.Position, line.End.Position - oldSelection.AnchorPoint.Position);
				}
				this.TextBuffer.Delete(deleteSpan);
				oldSelection.UpdatePositions();
			}
			else
			{
				ITextSnapshotLine line2 = this.Snapshot.GetLineFromPosition(this.Caret.Position.BufferPosition.Position);
				this.TextBuffer.Delete(new Span(this.Caret.Position.BufferPosition.Position, line2.End.Position - this.Caret.Position.BufferPosition.Position));
			}
			return true;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000147C0 File Offset: 0x000129C0
		private void DeleteSelection()
		{
			VirtualSnapshotPoint caret = this.Caret.Position.VirtualBufferPosition;
			NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
			if (this.Selection.Mode != TextSelectionMode.Box)
			{
				this.Selection.Clear();
			}
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span in spans)
				{
					ed.Delete(span);
				}
				ed.Apply();
			}
			this.Caret.MoveTo(caret.TranslateTo(this.Snapshot));
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00014894 File Offset: 0x00012A94
		private TextExtent TryGetPreviousSignificantWord(TextExtent info)
		{
			info = this.TextStructureNavigator.GetExtentOfWord(info.Span.Start - 1);
			if (info.IsSignificant)
			{
				return info;
			}
			ITextSnapshotLine line = info.Span.Start.GetContainingLine();
			if (info.Span.Start == line.Start)
			{
				return info;
			}
			if (info.Span.Start == line.End)
			{
				info = this.TextStructureNavigator.GetExtentOfWord(info.Span.Start - 1);
				line = info.Span.Start.GetContainingLine();
			}
			if (info.IsSignificant)
			{
				return info;
			}
			if (info.Span.Start == line.Start)
			{
				return info;
			}
			return this.TextStructureNavigator.GetExtentOfWord(info.Span.Start - 1);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x000149A4 File Offset: 0x00012BA4
		private SnapshotSpan GetSpanOfLeftWord(VirtualSnapshotPoint point)
		{
			ITextSnapshot snapshot = point.Position.Snapshot;
			int position = point.Position.Position;
			ITextSnapshotLine line = snapshot.GetLineFromPosition(point.Position.Position);
			TextExtent info = this.TextStructureNavigator.GetExtentOfWord(new SnapshotPoint(snapshot, position));
			bool canGetNewInfo = true;
			if (info.Span.Start.Position == 0)
			{
				return info.Span;
			}
			if (!info.IsSignificant)
			{
				if (position != line.Start.Position && info.Span.Start == line.Start)
				{
					return info.Span;
				}
				info = this.TryGetPreviousSignificantWord(info);
				canGetNewInfo = false;
			}
			if (info.Span.Start.Position == 0)
			{
				return info.Span;
			}
			if (info.Span.Start.Position != position)
			{
				return info.Span;
			}
			if (canGetNewInfo)
			{
				info = this.TryGetPreviousSignificantWord(info);
			}
			return info.Span;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public bool DeleteWordToLeft()
		{
			if (this.Selection.ActivePoint > this.Selection.AnchorPoint)
			{
				this.DeleteSelection();
				return true;
			}
			VirtualSnapshotSpan selSpan = this.GetSelectionOrCaretIfNoSelection();
			SnapshotSpan wordSpan = this.GetSpanOfLeftWord(selSpan.Start);
			EditorOperations.SavedCaretSelection oldSelection = new EditorOperations.SavedCaretSelection(this);
			VirtualSnapshotSpan newSelSpan = new VirtualSnapshotSpan(new VirtualSnapshotPoint(wordSpan.Start), selSpan.End);
			if (this.Selection.IsEmpty || this.Selection.Mode != TextSelectionMode.Box)
			{
				this.TextBuffer.Delete(newSelSpan.SnapshotSpan.Span);
			}
			else
			{
				ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(wordSpan.Start.Position);
				int column = wordSpan.Start - line.Start;
				using (ITextEdit ed = this.TextBuffer.CreateEdit())
				{
					foreach (SnapshotSpan span in this.Selection.SelectedSpans)
					{
						line = this.Snapshot.GetLineFromPosition(span.Start.Position);
						SnapshotPoint start = line.Start + Math.Min(line.Length, column);
						if (start < span.End)
						{
							SnapshotSpan newSpan = new SnapshotSpan(start, span.End);
							ed.Delete(newSpan);
						}
					}
					ed.Apply();
				}
			}
			oldSelection.UpdatePositions();
			return true;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00014C84 File Offset: 0x00012E84
		private SnapshotPoint GetPointOfRightWord(VirtualSnapshotPoint point)
		{
			TextExtent info = this.TextStructureNavigator.GetExtentOfWord(point.Position);
			if (info.Span.End.Position == info.Span.Snapshot.Length)
			{
				return info.Span.End;
			}
			ITextSnapshotLine line = info.Span.End.GetContainingLine();
			if (line.End == info.Span.End)
			{
				if (point.Position == line.End)
				{
					info = this.TextStructureNavigator.GetExtentOfWord(line.EndIncludingLineBreak);
					line = info.Span.Start.GetContainingLine();
					if (info.IsSignificant)
					{
						return info.Span.Start;
					}
					if (info.Span.Length == 0)
					{
						return this.TextStructureNavigator.GetExtentOfWord(info.Span.End).Span.Start;
					}
					return info.Span.End;
				}
				else
				{
					if (info.IsSignificant)
					{
						return info.Span.End;
					}
					return this.TextStructureNavigator.GetExtentOfWord(info.Span.End).Span.End;
				}
			}
			else
			{
				if (!info.IsSignificant)
				{
					return this.TextStructureNavigator.GetExtentOfWord(info.Span.End).Span.Start;
				}
				TextExtent info2 = this.TextStructureNavigator.GetExtentOfWord(info.Span.End);
				if (!info2.IsSignificant)
				{
					line = info2.Span.Start.GetContainingLine();
					return info2.Span.End;
				}
				if (info2.Span.Start < info.Span.End)
				{
					return info.Span.End;
				}
				return info2.Span.Start;
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00014ED0 File Offset: 0x000130D0
		public bool DeleteWordToRight()
		{
			if (this.Selection.ActivePoint < this.Selection.AnchorPoint)
			{
				this.DeleteSelection();
				return true;
			}
			VirtualSnapshotSpan selSpan = this.GetSelectionOrCaretIfNoSelection();
			SnapshotPoint wordPoint = this.GetPointOfRightWord(selSpan.End);
			EditorOperations.SavedCaretSelection oldSelection = new EditorOperations.SavedCaretSelection(this);
			VirtualSnapshotSpan newSelSpan = new VirtualSnapshotSpan(selSpan.Start, new VirtualSnapshotPoint(wordPoint));
			if (this.Selection.IsEmpty || this.Selection.Mode != TextSelectionMode.Box)
			{
				this.TextBuffer.Delete(newSelSpan.SnapshotSpan.Span);
			}
			else
			{
				ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(wordPoint.Position);
				int column = wordPoint - line.Start;
				using (ITextEdit ed = this.TextBuffer.CreateEdit())
				{
					foreach (SnapshotSpan span in this.Selection.SelectedSpans)
					{
						line = this.Snapshot.GetLineFromPosition(span.Start.Position);
						SnapshotPoint end = line.Start + Math.Min(line.Length, column);
						if (span.Start < end)
						{
							SnapshotSpan newSpan = new SnapshotSpan(span.Start, end);
							ed.Delete(newSpan);
						}
					}
					ed.Apply();
				}
			}
			oldSelection.UpdatePositions();
			return true;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00015078 File Offset: 0x00013278
		public void ExtendSelection(int newEnd)
		{
			if (newEnd > this.Snapshot.Length)
			{
				throw new ArgumentOutOfRangeException("newEnd");
			}
			this.Selection.Select(this.Selection.AnchorPoint, new VirtualSnapshotPoint(new SnapshotPoint(this.Snapshot, newEnd)));
			this.Caret.MoveTo(this.Selection.ActivePoint);
			EnsureSpanVisibleOptions options = this.Selection.IsReversed ? (EnsureSpanVisibleOptions.ShowStart | EnsureSpanVisibleOptions.MinimumScroll) : EnsureSpanVisibleOptions.ShowStart;
			this.ViewScroller.EnsureSpanVisible(this.Selection.StreamSelectionSpan, options);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00015108 File Offset: 0x00013308
		public string GetWhitespaceForVirtualSpace(VirtualSnapshotPoint point)
		{
			if (point.Position.Snapshot != this.Snapshot)
			{
				throw new ArgumentException();
			}
			if (point.VirtualSpaces == 0)
			{
				return string.Empty;
			}
			if (this.Options.IsConvertTabsToSpacesEnabled())
			{
				return new string(' ', point.VirtualSpaces);
			}
			ITextSnapshotLine line = point.Position.GetContainingLine();
			if (point.Position - line.Start != line.Length)
			{
				return string.Empty;
			}
			int lineLengthNoTabs = this.GetLengthOfLineWithTabsConvertedToSpaces(line.GetText());
			return this.GetWhitespaceForVirtualSpace(lineLengthNoTabs, point.VirtualSpaces);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x000151A8 File Offset: 0x000133A8
		private string GetWhitespaceForVirtualSpace(int lineLengthNoTabs, int virtualSpaces)
		{
			if (this.Options.IsConvertTabsToSpacesEnabled())
			{
				return new string(' ', virtualSpaces);
			}
			int tabSize = this.Options.GetTabSize();
			int newEndColumn = lineLengthNoTabs + virtualSpaces;
			if ((lineLengthNoTabs + tabSize - 1) / tabSize * tabSize > newEndColumn)
			{
				return new string(' ', newEndColumn - lineLengthNoTabs);
			}
			int tabs = (newEndColumn - (lineLengthNoTabs - lineLengthNoTabs % tabSize)) / tabSize;
			int spaces = newEndColumn % tabSize;
			char[] chars = new char[tabs + spaces];
			for (int i = 0; i < tabs; i++)
			{
				chars[i] = '\t';
			}
			for (int j = 0; j < spaces; j++)
			{
				chars[tabs + j] = ' ';
			}
			return new string(chars);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00015241 File Offset: 0x00013441
		private int GetLengthOfLineWithTabsConvertedToSpaces(string line)
		{
			return this.GetLengthOfLineWithTabsConvertedToSpaces(line, line.Length);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00015250 File Offset: 0x00013450
		private int GetLengthOfLineWithTabsConvertedToSpaces(string line, int length)
		{
			int tabSize = this.Options.GetTabSize();
			int count = 0;
			for (int i = 0; i < length; i++)
			{
				if (line[i] != '\t')
				{
					count++;
				}
				else
				{
					count += tabSize - count % tabSize;
				}
			}
			return count;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00015294 File Offset: 0x00013494
		public void GotoLine(int lineNumber)
		{
			if (lineNumber < 0)
			{
				return;
			}
			if (lineNumber >= this.Snapshot.LineCount)
			{
				lineNumber = this.Snapshot.LineCount - 1;
			}
			SnapshotPoint point = this.Snapshot.GetLineFromLineNumber(lineNumber).Start;
			SnapshotSpan span = this.TextView.GetTextElementSpan(point);
			this.Selection.Clear();
			this.Caret.MoveTo(span.Start);
			this.ViewScroller.EnsureSpanVisible(span);
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001530C File Offset: 0x0001350C
		public bool DecreaseLineIndent()
		{
			return true;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001530F File Offset: 0x0001350F
		public bool IncreaseLineIndent()
		{
			return true;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00015312 File Offset: 0x00013512
		public bool Unindent()
		{
			return true;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00015318 File Offset: 0x00013518
		public bool Indent()
		{
			if (this.Selection.IsEmpty)
			{
				return this.Indent(this.Caret.Position.VirtualBufferPosition);
			}
			if (this.Selection.Mode != TextSelectionMode.Stream)
			{
				return this.IndentMultipleLines();
			}
			ITextSnapshotLine startLine = this.Selection.Start.Position.GetContainingLine();
			if (this.Selection.End.Position <= startLine.End)
			{
				return this.Indent(this.Caret.Position.VirtualBufferPosition);
			}
			return this.IndentMultipleLines();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000153C4 File Offset: 0x000135C4
		private bool Indent(VirtualSnapshotPoint vpos)
		{
			bool isOverwrite = this.Caret.OverwriteMode;
			if (!this.Selection.IsEmpty)
			{
				using (ITextEdit ed = this.TextBuffer.CreateEdit())
				{
					foreach (SnapshotSpan span in this.Selection.SelectedSpans)
					{
						if (!ed.Delete(span))
						{
							return false;
						}
					}
					ed.Apply();
					if (ed.Canceled)
					{
						return false;
					}
				}
				vpos = vpos.TranslateTo(this.Snapshot, PointTrackingMode.Positive);
				this.Selection.Clear();
			}
			using (ITextEdit ed2 = this.TextBuffer.CreateEdit())
			{
				if (!this.IndentLine(ed2, vpos, isOverwrite))
				{
					return false;
				}
				ed2.Apply();
				if (ed2.Canceled)
				{
					return false;
				}
			}
			this.Caret.MoveTo(vpos.Position.TranslateTo(this.Snapshot, PointTrackingMode.Positive));
			this.Caret.EnsureVisible();
			return true;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00015518 File Offset: 0x00013718
		private bool IndentLine(ITextEdit ed, VirtualSnapshotPoint vpos, bool isOverwrite)
		{
			ITextSnapshotLine line = vpos.Position.GetContainingLine();
			string lineString = line.Extent.GetText();
			return this.IndentLine(ed, line, lineString, vpos, false, isOverwrite);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00015550 File Offset: 0x00013750
		private bool IndentLine(ITextEdit ed, ITextSnapshotLine line, string lineString, VirtualSnapshotPoint vpos, bool onlyAddIndentSize, bool isOverwrite)
		{
			int virtIndex = vpos.Position - line.Start + vpos.VirtualSpaces;
			int startIndentIndex = this.GetFirstWhitespaceIndexForIndentReplace(lineString, virtIndex);
			int alignedVisualColumn = -1;
			if (isOverwrite && virtIndex < line.Length)
			{
				int visCol = this.ToVisualColumn(lineString, virtIndex);
				alignedVisualColumn = this.GetNextIndentedVisualColumn(visCol);
				while (this.ToVisualColumn(lineString, ++virtIndex) < alignedVisualColumn)
				{
				}
			}
			int endIndentIndex = Math.Min(line.Length, virtIndex);
			int startIndentVisualColumn = this.ToVisualColumn(lineString, startIndentIndex);
			int indentedEndIndentVisualColumn;
			if (alignedVisualColumn >= 0)
			{
				indentedEndIndentVisualColumn = alignedVisualColumn;
			}
			else
			{
				int endIndentVisualColumn = this.ToVisualColumn(lineString, virtIndex);
				indentedEndIndentVisualColumn = (onlyAddIndentSize ? (endIndentVisualColumn + this.Options.GetIndentSize()) : this.GetNextIndentedVisualColumn(endIndentVisualColumn));
			}
			string indentString = this.GetWhitespaceForVirtualSpace(startIndentVisualColumn, indentedEndIndentVisualColumn - startIndentVisualColumn);
			int b = line.Start.Position;
			return ed.Replace(Span.FromBounds(b + startIndentIndex, b + endIndentIndex), indentString);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00015630 File Offset: 0x00013830
		private bool IndentMultipleLines()
		{
			VirtualSnapshotPoint selStart = this.Selection.Start;
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span in this.Selection.SelectedSpans)
				{
					if (!this.IndentMultipleLines(ed, new VirtualSnapshotSpan(span)))
					{
						return false;
					}
				}
				ed.Apply();
				if (ed.Canceled)
				{
					return false;
				}
			}
			selStart = selStart.TranslateTo(this.Snapshot, PointTrackingMode.Negative);
			if (!this.Selection.IsEmpty)
			{
				VirtualSnapshotPoint anchorPoint;
				VirtualSnapshotPoint activePoint;
				if (this.Selection.IsReversed)
				{
					anchorPoint = this.Selection.End;
					activePoint = selStart;
				}
				else
				{
					anchorPoint = selStart;
					activePoint = this.Selection.End;
				}
				this.SelectAndMoveCaret(anchorPoint, activePoint);
			}
			else
			{
				this.Caret.EnsureVisible();
			}
			return true;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001573C File Offset: 0x0001393C
		private bool IndentMultipleLines(ITextEdit ed, VirtualSnapshotSpan vspan)
		{
			SnapshotPoint currPos = vspan.Start.Position;
			while (currPos <= vspan.End.Position && (vspan.Length == 0 || !(currPos == vspan.End.Position)))
			{
				ITextSnapshotLine line = currPos.GetContainingLine();
				string lineString = line.Extent.GetText();
				int index = EditorOperations.TryGetIndexOfFirstNonWhitespace(lineString);
				if (index >= 0)
				{
					VirtualSnapshotPoint vpos = new VirtualSnapshotPoint(line.Start + index);
					if (!this.IndentLine(ed, line, lineString, vpos, true, false))
					{
						return false;
					}
				}
				if (line.LineNumber + 1 == line.Snapshot.LineCount)
				{
					break;
				}
				line = line.Snapshot.GetLineFromLineNumber(line.LineNumber + 1);
				currPos = line.Start;
			}
			return true;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001581C File Offset: 0x00013A1C
		private static int TryGetIndexOfFirstNonWhitespace(string s)
		{
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c != '\t' && c != ' ')
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00015850 File Offset: 0x00013A50
		private int GetNextIndentedVisualColumn(int visualColumn)
		{
			int indentSize = this.Options.GetIndentSize();
			return (visualColumn + indentSize) / indentSize * indentSize;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00015870 File Offset: 0x00013A70
		private int ToVisualColumn(string line, int virtualIndex)
		{
			if (virtualIndex > line.Length)
			{
				return this.GetLengthOfLineWithTabsConvertedToSpaces(line, line.Length) + virtualIndex - line.Length;
			}
			return this.GetLengthOfLineWithTabsConvertedToSpaces(line, virtualIndex);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0001589A File Offset: 0x00013A9A
		private int GetFirstWhitespaceIndexForIndentReplace(string s, int index)
		{
			if (index >= s.Length)
			{
				index = s.Length;
			}
			if (this.Options.IsConvertTabsToSpacesEnabled())
			{
				return index;
			}
			while (index > 0 && s[index - 1] == ' ')
			{
				index--;
			}
			return index;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x000158D4 File Offset: 0x00013AD4
		public bool InsertNewLine()
		{
			ITextViewLine viewLine = this.Caret.ContainingTextViewLine;
			string linebreak = this.GetLineBreak(viewLine.Start);
			NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
			this.Selection.Clear();
			CaretPosition caretPos = this.Caret.Position;
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span in spans)
				{
					ed.Delete(span);
				}
				ed.Apply();
			}
			SnapshotPoint newPos = caretPos.BufferPosition.TranslateTo(this.Snapshot, PointTrackingMode.Negative);
			this.TextBuffer.Insert(newPos.Position, linebreak);
			ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(newPos.Position + linebreak.Length);
			int column = IndentHelper.GetDesiredIndentation(this.TextView, this.smartIndentationService, line).GetValueOrDefault();
			VirtualSnapshotPoint newPoint;
			if (line.Length == 0)
			{
				newPoint = new VirtualSnapshotPoint(line.Start, column);
			}
			else
			{
				string indentation = this.GetWhitespaceForVirtualSpace(0, column);
				this.TextBuffer.Insert(line.Start, indentation);
				newPoint = new VirtualSnapshotPoint(new SnapshotPoint(this.Snapshot, line.Start.Position + indentation.Length));
			}
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			return true;
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00015A80 File Offset: 0x00013C80
		public bool InsertFile(string filePath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			return this.InsertText(File.ReadAllText(filePath), false, false, false);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00015A9F File Offset: 0x00013C9F
		public bool InsertProvisionalText(string text)
		{
			return this.InsertText(text, true);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00015AA9 File Offset: 0x00013CA9
		public bool InsertText(string text)
		{
			return this.InsertText(text, false);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00015AB4 File Offset: 0x00013CB4
		private bool InsertText(string text, bool isProvisional)
		{
			bool overwriteMode = this.Options.IsOverwriteModeEnabled();
			if (!this.Selection.IsEmpty)
			{
				overwriteMode = false;
			}
			if (this.Caret.InVirtualSpace)
			{
				overwriteMode = false;
			}
			return this.InsertText(text, isProvisional, overwriteMode, false);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00015AF5 File Offset: 0x00013CF5
		public bool InsertFinalNewLine()
		{
			return false;
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00015AF8 File Offset: 0x00013CF8
		public bool Paste()
		{
			string text;
			bool isFullLineData;
			try
			{
				IDataObject dataObj = Clipboard.GetDataObject();
				if (dataObj == null)
				{
					return false;
				}
				text = (string)dataObj.GetData(DataFormats.UnicodeText);
				object fullLineDataObj = dataObj.GetData("VisualStudioEditorOperationsLineCutCopyClipboardTag");
				isFullLineData = (fullLineDataObj is bool && (bool)fullLineDataObj);
			}
			catch (ExternalException)
			{
				return false;
			}
			if (text == null)
			{
				return false;
			}
			if (!this.Selection.IsEmpty)
			{
				isFullLineData = false;
			}
			return this.InsertText(text, false, false, isFullLineData);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00015B7C File Offset: 0x00013D7C
		private bool InsertText(string text, bool isProvisional, bool overwriteMode, bool isFullLineData)
		{
			NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
			this.Selection.Clear();
			CaretPosition caretPos = this.Caret.Position;
			using (ITextEdit ed = this.TextBuffer.CreateEdit())
			{
				foreach (SnapshotSpan span in spans)
				{
					ed.Delete(span);
				}
				ed.Apply();
			}
			VirtualSnapshotPoint newPos = caretPos.VirtualBufferPosition.TranslateTo(this.Snapshot, PointTrackingMode.Negative);
			if (!overwriteMode)
			{
				if (isFullLineData)
				{
					ITextSnapshotLine line = newPos.Position.GetContainingLine();
					this.TextBuffer.Insert(line.Start, text);
					newPos = new VirtualSnapshotPoint(newPos.Position.TranslateTo(this.Snapshot, PointTrackingMode.Positive));
				}
				else
				{
					string spaces = this.GetWhitespaceForVirtualSpace(newPos);
					this.TextBuffer.Insert(newPos.Position, spaces + text);
					newPos = new VirtualSnapshotPoint(newPos.Position.TranslateTo(this.Snapshot, PointTrackingMode.Positive));
				}
			}
			else
			{
				ITextSnapshotLine line2 = newPos.Position.GetContainingLine();
				int column = newPos.Position - line2.Start;
				int replaceLength = Math.Min(line2.Length - column, text.Length);
				this.TextBuffer.Replace(new Span(newPos.Position.Position, replaceLength), text);
				if (replaceLength != 0)
				{
					newPos = new VirtualSnapshotPoint(newPos.Position + replaceLength);
				}
				newPos = new VirtualSnapshotPoint(newPos.Position.TranslateTo(this.Snapshot, PointTrackingMode.Positive));
			}
			this.Caret.MoveTo(newPos);
			this.Caret.EnsureVisible();
			return true;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00015D90 File Offset: 0x00013F90
		public bool InsertTextAsBox(string text, out VirtualSnapshotPoint boxStart, out VirtualSnapshotPoint boxEnd)
		{
			boxStart = new VirtualSnapshotPoint(this.Snapshot, 0);
			boxEnd = new VirtualSnapshotPoint(this.Snapshot, 0);
			return true;
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00015DB7 File Offset: 0x00013FB7
		public bool MakeLowercase()
		{
			return this.UpperLower(false);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00015DC0 File Offset: 0x00013FC0
		public bool MakeUppercase()
		{
			return this.UpperLower(true);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00015DCC File Offset: 0x00013FCC
		private bool UpperLower(bool upper)
		{
			if (!this.Selection.IsEmpty)
			{
				ITextSnapshot snapshot = this.Snapshot;
				using (ITextEdit ed = this.TextBuffer.CreateEdit())
				{
					foreach (SnapshotSpan span in this.Selection.SelectedSpans)
					{
						string text = snapshot.GetText(span);
						text = (upper ? text.ToUpper(EditorOperations.Culture) : text.ToLower(EditorOperations.Culture));
						ed.Replace(span, text);
					}
					ed.Apply();
				}
				return true;
			}
			if (this.Caret.Position.BufferPosition.Position >= this.Snapshot.Length)
			{
				return true;
			}
			SnapshotSpan span2 = this.TextView.GetTextViewLineContainingBufferPosition(this.Caret.Position.BufferPosition).GetTextElementSpan(this.Caret.Position.BufferPosition);
			string text2 = this.Snapshot.GetText(span2);
			if (text2.Length == 1)
			{
				text2 = (upper ? text2.ToUpper(EditorOperations.Culture) : text2.ToLower(EditorOperations.Culture));
			}
			this.TextBuffer.Replace(span2, text2);
			this.Caret.MoveTo(new SnapshotPoint(this.Snapshot, span2.End));
			return true;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00015F78 File Offset: 0x00014178
		public void MoveCaret(ITextViewLine textLine, double horizontalOffset, bool extendSelection)
		{
			if (textLine == null)
			{
				throw new ArgumentNullException("textLine");
			}
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(textLine, horizontalOffset);
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			TextSelectionMode oldMode = this.Selection.Mode;
			this.Selection.Clear();
			this.Selection.Mode = oldMode;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00015FF0 File Offset: 0x000141F0
		public void MoveCurrentLineToBottom()
		{
			this.TextView.DisplayTextLineContainingBufferPosition(this.Caret.Position.BufferPosition, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00016028 File Offset: 0x00014228
		public void MoveCurrentLineToTop()
		{
			this.TextView.DisplayTextLineContainingBufferPosition(this.Caret.Position.BufferPosition, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016060 File Offset: 0x00014260
		public void MoveLineDown(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			ITextViewLine line;
			if (extendSelection || this.Selection.IsEmpty)
			{
				line = this.Caret.ContainingTextViewLine;
			}
			else
			{
				line = this.TextView.GetTextViewLineContainingBufferPosition(this.Selection.End.Position);
			}
			if (line.IsLastDocumentLine())
			{
				this.Caret.MoveTo(line);
			}
			else
			{
				ITextViewLine nextLine = this.TextView.GetTextViewLineContainingBufferPosition(line.GetPointAfterLineBreak());
				this.Caret.MoveTo(nextLine);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00016124 File Offset: 0x00014324
		public void MoveLineUp(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			ITextViewLine line;
			if (extendSelection || this.Selection.IsEmpty)
			{
				line = this.Caret.ContainingTextViewLine;
			}
			else
			{
				line = this.TextView.GetTextViewLineContainingBufferPosition(this.Selection.Start.Position);
			}
			if (line.Start.Position == 0)
			{
				this.Caret.MoveTo(line);
			}
			else
			{
				ITextViewLine prevLine = this.TextView.GetTextViewLineContainingBufferPosition(line.Start - 1);
				this.Caret.MoveTo(prevLine);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000161F5 File Offset: 0x000143F5
		public bool MoveSelectedLinesDown()
		{
			return true;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000161F8 File Offset: 0x000143F8
		public bool MoveSelectedLinesUp()
		{
			return true;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000161FC File Offset: 0x000143FC
		private ITextViewLine GetBottomFullyVisibleLine()
		{
			ITextViewLine result;
			if ((result = this.TextView.TextViewLines.LastOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.FullyVisible)) == null)
			{
				result = (this.TextView.TextViewLines.LastOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.PartiallyVisible) ?? this.TextView.TextViewLines.Last<ITextViewLine>());
			}
			return result;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00016280 File Offset: 0x00014480
		private ITextViewLine GetTopFullyVisibleLine()
		{
			ITextViewLine result;
			if ((result = this.TextView.TextViewLines.FirstOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.FullyVisible)) == null)
			{
				result = (this.TextView.TextViewLines.FirstOrDefault((ITextViewLine a) => a.VisibilityState == VisibilityState.PartiallyVisible) ?? this.TextView.TextViewLines.First<ITextViewLine>());
			}
			return result;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00016304 File Offset: 0x00014504
		public void MoveToBottomOfView(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.GetBottomFullyVisibleLine());
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00016364 File Offset: 0x00014564
		public void MoveToTopOfView(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.GetTopFullyVisibleLine());
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000163C4 File Offset: 0x000145C4
		public void MoveToEndOfDocument(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			SnapshotPoint newPoint = new SnapshotPoint(this.Snapshot, this.Snapshot.Length);
			ITextViewLine line = this.TextView.GetTextViewLineContainingBufferPosition(newPoint);
			switch (line.VisibilityState)
			{
			case VisibilityState.Hidden:
			case VisibilityState.PartiallyVisible:
				this.TextView.DisplayTextLineContainingBufferPosition(newPoint, 0.0, (line.Top - 0.01 >= this.TextView.ViewportTop || line.Height + 0.01 >= this.TextView.ViewportHeight) ? ViewRelativePosition.Bottom : ViewRelativePosition.Top);
				goto IL_B6;
			case VisibilityState.FullyVisible:
				goto IL_B6;
			}
			this.TextView.DisplayTextLineContainingBufferPosition(newPoint, 0.0, ViewRelativePosition.Bottom);
			IL_B6:
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x000164D0 File Offset: 0x000146D0
		public void MoveToEndOfLine(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			ITextViewLine textLine = this.Caret.ContainingTextViewLine;
			if (!textLine.IsLastTextViewLineForSnapshotLine)
			{
				this.Caret.MoveTo(textLine.End, PositionAffinity.Predecessor, true);
			}
			else
			{
				ITextSnapshotLine line = this.Caret.Position.VirtualBufferPosition.Position.GetContainingLine();
				VirtualSnapshotPoint newPoint;
				if (this.Selection.Mode == TextSelectionMode.Box || line.Length != 0 || this.Caret.Position.VirtualSpaces > 0 || this.Caret.Position.BufferPosition > line.Start || !textLine.IsFirstTextViewLineForSnapshotLine)
				{
					newPoint = new VirtualSnapshotPoint(textLine.End);
				}
				else
				{
					int column = IndentHelper.GetDesiredIndentation(this.TextView, this.smartIndentationService, line).GetValueOrDefault();
					newPoint = new VirtualSnapshotPoint(textLine.Start, column);
				}
				this.Caret.MoveTo(newPoint);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x00016610 File Offset: 0x00014810
		private static SnapshotPoint SkipWhitespace(ITextViewLine line)
		{
			int pos = line.Start.Position;
			int end = line.End.Position;
			ITextSnapshot snapshot = line.Snapshot;
			while (pos < end && char.IsWhiteSpace(snapshot[pos]))
			{
				pos++;
			}
			return new SnapshotPoint(snapshot, pos);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00016664 File Offset: 0x00014864
		private static SnapshotPoint SkipWhitespaceEOL(ITextViewLine line)
		{
			if (line.Start == line.End)
			{
				return line.End;
			}
			int pos = line.End.Position - 1;
			int start = line.Start.Position;
			ITextSnapshot snapshot = line.Snapshot;
			while (pos >= start && char.IsWhiteSpace(snapshot[pos]))
			{
				pos--;
			}
			return new SnapshotPoint(snapshot, pos + 1);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000166D4 File Offset: 0x000148D4
		public void MoveToHome(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			ITextViewLine line = this.Caret.ContainingTextViewLine;
			SnapshotPoint newPos = EditorOperations.SkipWhitespace(line);
			if (newPos == this.Caret.Position.BufferPosition)
			{
				newPos = line.Start;
			}
			this.Caret.MoveTo(newPos);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00016764 File Offset: 0x00014964
		public void MoveToLastNonWhiteSpaceCharacter(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(EditorOperations.SkipWhitespaceEOL(this.Caret.ContainingTextViewLine));
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000167D0 File Offset: 0x000149D0
		public void MoveToNextCharacter(bool extendSelection)
		{
			if (!extendSelection && !this.Selection.IsEmpty)
			{
				if (this.Caret.Position.VirtualBufferPosition != this.Selection.End)
				{
					this.Caret.MoveTo(this.Selection.End);
				}
				this.Caret.EnsureVisible();
				this.Selection.Clear();
				return;
			}
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			if (!this.MoveInVirtualSpace)
			{
				this.Caret.MoveToNextCaretPosition();
			}
			else
			{
				ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(this.Caret.Position.BufferPosition.Position);
				if (this.Caret.InVirtualSpace || this.Caret.Position.BufferPosition.Position >= line.End.Position)
				{
					this.Caret.MoveTo(new VirtualSnapshotPoint(line.End, this.Caret.Position.VirtualSpaces + 1));
				}
				else
				{
					this.Caret.MoveToNextCaretPosition();
				}
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x00016934 File Offset: 0x00014B34
		public void MoveToNextWord(bool extendSelection)
		{
			SnapshotPoint point = this.GetPointOfRightWord(this.Caret.Position.VirtualBufferPosition);
			if (!extendSelection)
			{
				this.Selection.Clear();
			}
			else
			{
				VirtualSnapshotPoint anchor;
				if (this.Selection.IsEmpty)
				{
					anchor = this.Caret.Position.VirtualBufferPosition;
				}
				else
				{
					anchor = this.Selection.AnchorPoint;
				}
				VirtualSnapshotPoint active = new VirtualSnapshotPoint(point);
				this.Selection.Select(anchor, active);
			}
			this.Caret.MoveTo(point);
			this.Caret.EnsureVisible();
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000169C8 File Offset: 0x00014BC8
		public void MoveToPreviousCharacter(bool extendSelection)
		{
			if (!extendSelection && !this.Selection.IsEmpty)
			{
				if (this.Caret.Position.VirtualBufferPosition != this.Selection.Start)
				{
					this.Caret.MoveTo(this.Selection.Start);
				}
				this.Caret.EnsureVisible();
				this.Selection.Clear();
				return;
			}
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			if (!this.MoveInVirtualSpace)
			{
				this.Caret.MoveToPreviousCaretPosition();
			}
			else if (this.Caret.InVirtualSpace)
			{
				this.Caret.MoveTo(new VirtualSnapshotPoint(this.Caret.Position.BufferPosition, this.Caret.Position.VirtualSpaces - 1));
			}
			else if (this.Snapshot.GetLineFromPosition(this.Caret.Position.BufferPosition.Position).Start != this.Caret.Position.BufferPosition)
			{
				this.Caret.MoveToPreviousCaretPosition();
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00016B2C File Offset: 0x00014D2C
		public void MoveToPreviousWord(bool extendSelection)
		{
			SnapshotSpan span = this.GetSpanOfLeftWord(this.Caret.Position.VirtualBufferPosition);
			if (!extendSelection)
			{
				this.Selection.Clear();
			}
			else
			{
				VirtualSnapshotPoint anchor;
				if (this.Selection.IsEmpty)
				{
					anchor = this.Caret.Position.VirtualBufferPosition;
				}
				else
				{
					anchor = this.Selection.AnchorPoint;
				}
				VirtualSnapshotPoint active = new VirtualSnapshotPoint(span.Start);
				this.Selection.Select(anchor, active);
			}
			this.Caret.MoveTo(span.Start);
			this.Caret.EnsureVisible();
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00016BCC File Offset: 0x00014DCC
		public void MoveToStartOfDocument(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			SnapshotPoint newPoint = new SnapshotPoint(this.Snapshot, 0);
			this.TextView.DisplayTextLineContainingBufferPosition(newPoint, 0.0, ViewRelativePosition.Top);
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00016C4C File Offset: 0x00014E4C
		public void MoveToStartOfLine(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.Caret.ContainingTextViewLine.Start);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x00016CB5 File Offset: 0x00014EB5
		public void MoveToStartOfLineAfterWhiteSpace(bool extendSelection)
		{
			this.MoveToStartOfLineAfterWhiteSpace(this.Caret.ContainingTextViewLine, extendSelection);
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00016CC9 File Offset: 0x00014EC9
		public void MoveToStartOfNextLineAfterWhiteSpace(bool extendSelection)
		{
			this.MoveToStartOfLineAfterWhiteSpace(this.TextView.GetTextViewLineContainingBufferPosition(this.Caret.ContainingTextViewLine.GetPointAfterLineBreak()), extendSelection);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00016CF0 File Offset: 0x00014EF0
		public void MoveToStartOfPreviousLineAfterWhiteSpace(bool extendSelection)
		{
			this.MoveToStartOfLineAfterWhiteSpace(this.TextView.GetTextViewLineContainingBufferPosition((this.Caret.ContainingTextViewLine.Start.Position == 0) ? this.Caret.ContainingTextViewLine.Start : (this.Caret.ContainingTextViewLine.Start - 1)), extendSelection);
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x00016D54 File Offset: 0x00014F54
		private void MoveToStartOfLineAfterWhiteSpace(ITextViewLine line, bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(EditorOperations.SkipWhitespace(line));
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00016DB3 File Offset: 0x00014FB3
		public bool NormalizeLineEndings(string replacement)
		{
			return true;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00016DB8 File Offset: 0x00014FB8
		public bool OpenLineAbove()
		{
			this.Selection.Clear();
			ITextViewLine viewLine = this.TextView.GetTextViewLineContainingBufferPosition(this.Caret.Position.BufferPosition);
			if (viewLine.Start.GetContainingLine().LineNumber == 0)
			{
				return this.OpenLine(new SnapshotPoint(this.Snapshot, 0), new SnapshotPoint(this.Snapshot, 0), false);
			}
			return this.OpenLine(viewLine.Start, viewLine.Start, !viewLine.IsFirstTextViewLineForSnapshotLine);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00016E40 File Offset: 0x00015040
		public bool OpenLineBelow()
		{
			this.Selection.Clear();
			ITextViewLine viewLine = this.Caret.ContainingTextViewLine;
			return this.OpenLine(viewLine.Start, viewLine.End, true);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00016E78 File Offset: 0x00015078
		private bool OpenLine(SnapshotPoint linebreakPos, SnapshotPoint insertPos, bool forward)
		{
			string linebreak = this.GetLineBreak(linebreakPos);
			this.TextBuffer.Insert(insertPos.Position, linebreak);
			ITextSnapshotLine line = this.Snapshot.GetLineFromPosition(insertPos.Position + (forward ? linebreak.Length : 0));
			VirtualSnapshotPoint newPoint;
			if (this.Selection.Mode != TextSelectionMode.Box && line.Length == 0)
			{
				int column = IndentHelper.GetDesiredIndentation(this.TextView, this.smartIndentationService, line).GetValueOrDefault();
				newPoint = new VirtualSnapshotPoint(line.Start, column);
			}
			else
			{
				newPoint = new VirtualSnapshotPoint(line.Start);
			}
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			return true;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00016F29 File Offset: 0x00015129
		private string GetLineBreak(SnapshotPoint pos)
		{
			return this.Options.GetLineBreak(pos);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00016F38 File Offset: 0x00015138
		public void PageDown(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			ITextViewLine line = this.TextView.TextViewLines.LastVisibleLine;
			if (line.VisibilityState != VisibilityState.FullyVisible || !line.IsLastDocumentLine())
			{
				this.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
				this.Caret.MoveToPreferredCoordinates();
			}
			else
			{
				this.Caret.MoveTo(this.TextView.GetLastFullyVisibleLine());
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00016FDC File Offset: 0x000151DC
		public void PageUp(bool extendSelection)
		{
			VirtualSnapshotPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			bool caretLineIsVisible = this.Caret.ContainingTextViewLine.IsVisible();
			ITextViewLine line = this.TextView.TextViewLines.FirstVisibleLine;
			if (line.VisibilityState != VisibilityState.FullyVisible || !line.IsFirstDocumentLine())
			{
				this.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
				ITextViewLine newFirstLine = this.TextView.GetFirstFullyVisibleLine();
				if (newFirstLine.IsFirstDocumentLine() && this.Caret.ContainingTextViewLine.IsVisible() == caretLineIsVisible)
				{
					this.Caret.MoveTo(newFirstLine);
				}
				else
				{
					this.Caret.MoveToPreferredCoordinates();
				}
			}
			else
			{
				this.Caret.MoveTo(this.TextView.GetFirstFullyVisibleLine());
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.Selection.Select(anchorPoint, this.Caret.Position.VirtualBufferPosition);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x000170C8 File Offset: 0x000152C8
		public int ReplaceAllMatches(string searchText, string replaceText, bool matchCase, bool matchWholeWord, bool useRegularExpressions)
		{
			return 0;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x000170CB File Offset: 0x000152CB
		public bool ReplaceSelection(string text)
		{
			return true;
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000170CE File Offset: 0x000152CE
		public bool ReplaceText(Span replaceSpan, string text)
		{
			return true;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000170D1 File Offset: 0x000152D1
		public void ResetSelection()
		{
			this.Selection.Clear();
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x000170E0 File Offset: 0x000152E0
		public void ScrollColumnLeft()
		{
			IWpfTextView wpfTextView = this.TextView as IWpfTextView;
			if (wpfTextView != null)
			{
				wpfTextView.ViewScroller.ScrollViewportHorizontallyByPixels(-wpfTextView.FormattedLineSource.ColumnWidth);
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017114 File Offset: 0x00015314
		public void ScrollColumnRight()
		{
			IWpfTextView wpfTextView = this.TextView as IWpfTextView;
			if (wpfTextView != null)
			{
				wpfTextView.ViewScroller.ScrollViewportHorizontallyByPixels(wpfTextView.FormattedLineSource.ColumnWidth);
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017146 File Offset: 0x00015346
		public void ScrollDownAndMoveCaretIfNecessary()
		{
			this.ScrollAndMoveCaretIfNecessary(ScrollDirection.Down);
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0001714F File Offset: 0x0001534F
		public void ScrollUpAndMoveCaretIfNecessary()
		{
			this.ScrollAndMoveCaretIfNecessary(ScrollDirection.Up);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00017158 File Offset: 0x00015358
		private void ScrollAndMoveCaretIfNecessary(ScrollDirection scrollDirection)
		{
			int origCaretContainingTextViewLinePosition = this.Caret.ContainingTextViewLine.Start.Position;
			bool firstDocLineWasVisible = this.TextView.TextViewLines.FirstVisibleLine.IsFirstDocumentLine();
			this.ViewScroller.ScrollViewportVerticallyByLine(scrollDirection);
			VirtualSnapshotPoint pos = this.Caret.Position.VirtualBufferPosition;
			ITextViewLine line = this.Caret.ContainingTextViewLine;
			ITextViewLine firstVisLine = this.TextView.TextViewLines.FirstVisibleLine;
			ITextViewLine lastVisLine = this.TextView.TextViewLines.LastVisibleLine;
			if (scrollDirection == ScrollDirection.Up && firstDocLineWasVisible)
			{
				lastVisLine = this.TextView.GetLastFullyVisibleLine();
			}
			if (line.VisibilityState == VisibilityState.Unattached)
			{
				this.Caret.MoveTo((line.Start <= firstVisLine.Start) ? firstVisLine : lastVisLine);
			}
			else if (line.VisibilityState != VisibilityState.FullyVisible)
			{
				if (scrollDirection == ScrollDirection.Up)
				{
					ITextViewLine newLine = lastVisLine;
					if (newLine.Start.Position == origCaretContainingTextViewLinePosition && newLine.Start.Position != 0)
					{
						newLine = (this.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(newLine.Start - 1) ?? newLine);
					}
					this.Caret.MoveTo(newLine);
				}
				else
				{
					ITextViewLine newLine2 = firstVisLine;
					if (newLine2.Start.Position == origCaretContainingTextViewLinePosition)
					{
						newLine2 = (this.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(newLine2.GetPointAfterLineBreak()) ?? newLine2);
					}
					this.Caret.MoveTo(newLine2);
				}
			}
			this.Caret.EnsureVisible();
			if (this.Caret.Position.VirtualBufferPosition != pos)
			{
				this.Selection.Clear();
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00017316 File Offset: 0x00015516
		public void ScrollLineBottom()
		{
			this.TextView.DisplayTextLineContainingBufferPosition(this.Caret.ContainingTextViewLine.Start, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017340 File Offset: 0x00015540
		public void ScrollLineCenter()
		{
			this.Caret.EnsureVisible();
			ITextViewLine line = this.Caret.ContainingTextViewLine;
			this.TextView.DisplayTextLineContainingBufferPosition(line.Start, Math.Max(0.0, (this.TextView.ViewportHeight - line.Height) / 2.0), ViewRelativePosition.Top);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000173A0 File Offset: 0x000155A0
		public void ScrollLineTop()
		{
			this.TextView.DisplayTextLineContainingBufferPosition(this.Caret.ContainingTextViewLine.Start, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x000173C7 File Offset: 0x000155C7
		public void ScrollPageDown()
		{
			this.TextView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x000173DB File Offset: 0x000155DB
		public void ScrollPageUp()
		{
			this.TextView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000173EF File Offset: 0x000155EF
		public void SelectAll()
		{
			this.Selection.Mode = TextSelectionMode.Stream;
			this.SelectAndMove(new SnapshotSpan(new SnapshotPoint(this.Snapshot, 0), this.Snapshot.Length));
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001741F File Offset: 0x0001561F
		private void SelectAndMove(SnapshotSpan span)
		{
			this.Selection.Select(span, false);
			this.Caret.MoveTo(span.End);
			this.Caret.EnsureVisible();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001744C File Offset: 0x0001564C
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint)
		{
			this.SelectAndMoveCaret(anchorPoint, activePoint, TextSelectionMode.Stream, new EnsureSpanVisibleOptions?(EnsureSpanVisibleOptions.MinimumScroll));
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001745D File Offset: 0x0001565D
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint, TextSelectionMode selectionMode)
		{
			this.SelectAndMoveCaret(anchorPoint, activePoint, selectionMode, new EnsureSpanVisibleOptions?(EnsureSpanVisibleOptions.MinimumScroll));
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00017470 File Offset: 0x00015670
		public void SelectAndMoveCaret(VirtualSnapshotPoint anchorPoint, VirtualSnapshotPoint activePoint, TextSelectionMode selectionMode, EnsureSpanVisibleOptions? scrollOptions)
		{
			anchorPoint = anchorPoint.TranslateTo(this.Snapshot);
			activePoint = activePoint.TranslateTo(this.Snapshot);
			if (anchorPoint == activePoint)
			{
				this.Selection.Clear();
			}
			else
			{
				this.Selection.Select(anchorPoint, activePoint);
			}
			this.Selection.Mode = selectionMode;
			activePoint = activePoint.TranslateTo(this.Snapshot);
			this.Caret.MoveTo(activePoint);
			if (scrollOptions == null)
			{
				return;
			}
			anchorPoint = anchorPoint.TranslateTo(this.Snapshot);
			activePoint = activePoint.TranslateTo(this.Snapshot);
			if (activePoint > anchorPoint)
			{
				this.ViewScroller.EnsureSpanVisible(new SnapshotSpan(anchorPoint.Position, activePoint.Position), scrollOptions.Value & ~EnsureSpanVisibleOptions.ShowStart);
				return;
			}
			this.ViewScroller.EnsureSpanVisible(new SnapshotSpan(activePoint.Position, anchorPoint.Position), scrollOptions.Value | EnsureSpanVisibleOptions.ShowStart);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017568 File Offset: 0x00015768
		private bool IsSelected(SnapshotSpan span)
		{
			NormalizedSnapshotSpanCollection spans = this.Selection.SelectedSpans;
			return spans.Count == 1 && spans[0] == span;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001759C File Offset: 0x0001579C
		public void SelectCurrentWord()
		{
			TextExtent info = this.TextStructureNavigator.GetExtentOfWord(this.Caret.Position.BufferPosition);
			TextExtent prevInfo = info;
			ITextSnapshotLine line = this.Caret.Position.BufferPosition.GetContainingLine();
			if (this.Caret.Position.BufferPosition - line.Start != 0)
			{
				SnapshotPoint prevPos = this.Caret.Position.BufferPosition - 1;
				prevInfo = this.TextStructureNavigator.GetExtentOfWord(prevPos);
			}
			if (this.IsSelected(prevInfo.Span))
			{
				info = prevInfo;
			}
			else if (!info.IsSignificant && prevInfo.IsSignificant)
			{
				info = prevInfo;
			}
			this.SelectAndMove(info.Span);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00017664 File Offset: 0x00015864
		public void SelectEnclosing()
		{
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00017666 File Offset: 0x00015866
		public void SelectFirstChild()
		{
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00017668 File Offset: 0x00015868
		public void SelectLine(ITextViewLine viewLine, bool extendSelection)
		{
			if (viewLine == null)
			{
				throw new ArgumentNullException("viewLine");
			}
			VirtualSnapshotPoint lineStart = new VirtualSnapshotPoint(viewLine.Start);
			VirtualSnapshotPoint lineEnd = new VirtualSnapshotPoint(viewLine.EndIncludingLineBreak);
			VirtualSnapshotPoint anchorPoint;
			VirtualSnapshotPoint activePoint;
			if (this.Selection.IsEmpty || !extendSelection)
			{
				anchorPoint = lineStart;
				activePoint = lineEnd;
			}
			else
			{
				SnapshotSpan anchorSpan = SelectionUtilities.GetLineAnchorSpan(this.Selection);
				if (anchorSpan.Start <= viewLine.Start)
				{
					anchorPoint = new VirtualSnapshotPoint(anchorSpan.Start);
					activePoint = lineEnd;
				}
				else
				{
					anchorPoint = new VirtualSnapshotPoint(anchorSpan.End);
					activePoint = lineStart;
				}
			}
			this.Selection.Select(anchorPoint, activePoint);
			this.Selection.Mode = TextSelectionMode.Stream;
			this.Caret.MoveTo(activePoint);
			this.Caret.EnsureVisible();
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001772C File Offset: 0x0001592C
		public void SelectNextSibling(bool extendSelection)
		{
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x0001772E File Offset: 0x0001592E
		public void SelectPreviousSibling(bool extendSelection)
		{
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00017730 File Offset: 0x00015930
		public void SwapCaretAndAnchor()
		{
			this.Selection.Select(this.Selection.ActivePoint, this.Selection.AnchorPoint);
			this.Caret.MoveTo(this.Selection.ActivePoint);
			this.Caret.EnsureVisible();
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00017780 File Offset: 0x00015980
		public bool Tabify()
		{
			return true;
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00017783 File Offset: 0x00015983
		public bool ToggleCase()
		{
			return true;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00017786 File Offset: 0x00015986
		public bool TransposeCharacter()
		{
			return true;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00017789 File Offset: 0x00015989
		public bool TransposeLine()
		{
			return true;
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001778C File Offset: 0x0001598C
		public bool TransposeWord()
		{
			return true;
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x0001778F File Offset: 0x0001598F
		public bool TrimTrailingWhiteSpace()
		{
			return false;
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00017792 File Offset: 0x00015992
		public bool Untabify()
		{
			return true;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00017795 File Offset: 0x00015995
		private IWpfTextView GetZoomableView()
		{
			if (!this.Roles.Contains("ZOOMABLE"))
			{
				return null;
			}
			return this.TextView as IWpfTextView;
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x000177B6 File Offset: 0x000159B6
		private static bool UseGlobalZoomLevelOption(ITextView textView)
		{
			return !textView.Options.IsOptionDefined<double>(DefaultWpfViewOptions.ZoomLevelId, true);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000177CC File Offset: 0x000159CC
		private void SetZoom(IWpfTextView wpfTextView, double newZoom)
		{
			if (newZoom < 20.0 || newZoom > 400.0)
			{
				return;
			}
			(EditorOperations.UseGlobalZoomLevelOption(wpfTextView) ? wpfTextView.Options.GlobalOptions : wpfTextView.Options).SetOptionValue<double>(DefaultWpfViewOptions.ZoomLevelId, newZoom);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00017818 File Offset: 0x00015A18
		public void ZoomIn()
		{
			IWpfTextView wpfTextView = this.GetZoomableView();
			if (wpfTextView == null)
			{
				return;
			}
			this.SetZoom(wpfTextView, ZoomSelector.ZoomIn(wpfTextView.ZoomLevel));
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00017844 File Offset: 0x00015A44
		public void ZoomOut()
		{
			IWpfTextView wpfTextView = this.GetZoomableView();
			if (wpfTextView == null)
			{
				return;
			}
			this.SetZoom(wpfTextView, ZoomSelector.ZoomOut(wpfTextView.ZoomLevel));
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00017870 File Offset: 0x00015A70
		public void ZoomTo(double zoomLevel)
		{
			IWpfTextView wpfTextView = this.GetZoomableView();
			if (wpfTextView == null)
			{
				return;
			}
			this.SetZoom(wpfTextView, zoomLevel);
		}

		// Token: 0x0400017C RID: 380
		private readonly ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService;

		// Token: 0x0400017D RID: 381
		private readonly ISmartIndentationService smartIndentationService;

		// Token: 0x0400017E RID: 382
		private readonly IHtmlBuilderService htmlBuilderService;

		// Token: 0x0400017F RID: 383
		private ITextStructureNavigator textStructureNavigator;

		// Token: 0x04000180 RID: 384
		private const string VS_COPY_FULL_LINE_DATA_FORMAT = "VisualStudioEditorOperationsLineCutCopyClipboardTag";

		// Token: 0x04000181 RID: 385
		private const string VS_COPY_BOX_DATA_FORMAT = "MSDEVColumnSelect";

		// Token: 0x0200079B RID: 1947
		private readonly struct SavedCaretSelection
		{
			// Token: 0x17000FE9 RID: 4073
			// (get) Token: 0x06003A61 RID: 14945 RVA: 0x000E1CC1 File Offset: 0x000DFEC1
			public VirtualSnapshotPoint AnchorPoint { get; }

			// Token: 0x17000FEA RID: 4074
			// (get) Token: 0x06003A62 RID: 14946 RVA: 0x000E1CC9 File Offset: 0x000DFEC9
			public VirtualSnapshotPoint ActivePoint { get; }

			// Token: 0x06003A63 RID: 14947 RVA: 0x000E1CD4 File Offset: 0x000DFED4
			public SavedCaretSelection(EditorOperations editorOperations)
			{
				this.editorOperations = editorOperations;
				this.AnchorPoint = editorOperations.Selection.AnchorPoint;
				this.ActivePoint = editorOperations.Selection.ActivePoint;
				this.caretPosition = editorOperations.Caret.Position.VirtualBufferPosition;
			}

			// Token: 0x06003A64 RID: 14948 RVA: 0x000E1D24 File Offset: 0x000DFF24
			public void UpdatePositions()
			{
				VirtualSnapshotPoint newAnchor = this.AnchorPoint.TranslateTo(this.editorOperations.Snapshot);
				VirtualSnapshotPoint newActive = this.ActivePoint.TranslateTo(this.editorOperations.Snapshot);
				if (newAnchor != newActive)
				{
					this.editorOperations.Selection.Select(newAnchor, newActive);
				}
				else
				{
					this.editorOperations.Selection.Clear();
				}
				this.editorOperations.Caret.MoveTo(this.caretPosition.TranslateTo(this.editorOperations.Snapshot));
			}

			// Token: 0x040016E0 RID: 5856
			private readonly EditorOperations editorOperations;

			// Token: 0x040016E3 RID: 5859
			private readonly VirtualSnapshotPoint caretPosition;
		}

		// Token: 0x0200079C RID: 1948
		private readonly struct DeleteHorizontalWhitespaceInfo
		{
			// Token: 0x17000FEB RID: 4075
			// (get) Token: 0x06003A65 RID: 14949 RVA: 0x000E1DBC File Offset: 0x000DFFBC
			public Span Span { get; }

			// Token: 0x17000FEC RID: 4076
			// (get) Token: 0x06003A66 RID: 14950 RVA: 0x000E1DC4 File Offset: 0x000DFFC4
			public bool AddSpace { get; }

			// Token: 0x06003A67 RID: 14951 RVA: 0x000E1DCC File Offset: 0x000DFFCC
			public DeleteHorizontalWhitespaceInfo(Span span, bool addSpace)
			{
				this.Span = span;
				this.AddSpace = addSpace;
			}
		}
	}
}
