using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.PE;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Controls;
using dnSpy.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Operations
{
	// Token: 0x0200034F RID: 847
	internal sealed class HexEditorOperationsImpl : HexEditorOperations
	{
		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06001D4F RID: 7503 RVA: 0x00071E7F File Offset: 0x0007007F
		public override HexView HexView { get; }

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x00071E87 File Offset: 0x00070087
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x00071E8F File Offset: 0x0007008F
		public override HexBufferSpan? ProvisionalCompositionSpan { get; set; }

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x00071E98 File Offset: 0x00070098
		private HexSelection Selection
		{
			get
			{
				return this.HexView.Selection;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06001D53 RID: 7507 RVA: 0x00071EA5 File Offset: 0x000700A5
		private HexCaret Caret
		{
			get
			{
				return this.HexView.Caret;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00071EB2 File Offset: 0x000700B2
		private HexBuffer Buffer
		{
			get
			{
				return this.HexView.Buffer;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06001D55 RID: 7509 RVA: 0x00071EBF File Offset: 0x000700BF
		private HexBufferLineFormatter BufferLines
		{
			get
			{
				return this.HexView.BufferLines;
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x00071ECC File Offset: 0x000700CC
		private ITextViewRoleSet Roles
		{
			get
			{
				return this.HexView.Roles;
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06001D57 RID: 7511 RVA: 0x00071ED9 File Offset: 0x000700D9
		private HexViewScroller ViewScroller
		{
			get
			{
				return this.HexView.ViewScroller;
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x00071EE8 File Offset: 0x000700E8
		private HexBufferPoint ActiveCaretBufferPosition
		{
			get
			{
				return this.Caret.Position.Position.ActivePosition.BufferPosition;
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x00071F18 File Offset: 0x00070118
		private HexStructureInfoAggregator HexStructureInfoAggregator
		{
			get
			{
				HexStructureInfoAggregator result;
				if ((result = this.__hexStructureInfoAggregator) == null)
				{
					result = (this.__hexStructureInfoAggregator = this.hexStructureInfoAggregatorFactory.Value.Create(this.HexView));
				}
				return result;
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x00071F50 File Offset: 0x00070150
		private HexFileStructureInfoService HexFileStructureInfoService
		{
			get
			{
				HexFileStructureInfoService result;
				if ((result = this.__hexFileStructureInfoService) == null)
				{
					result = (this.__hexFileStructureInfoService = this.hexFileStructureInfoServiceFactory.Value.Create(this.HexView));
				}
				return result;
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x00071F88 File Offset: 0x00070188
		public HexEditorOperationsImpl(HexView hexView, HexHtmlBuilderService htmlBuilderService, HexBufferFileServiceFactory hexBufferFileServiceFactory, Lazy<HexStructureInfoAggregatorFactory> hexStructureInfoAggregatorFactory, Lazy<HexReferenceHandlerService> hexReferenceHandlerService, Lazy<HexFileStructureInfoServiceFactory> hexFileStructureInfoServiceFactory)
		{
			if (hexBufferFileServiceFactory == null)
			{
				throw new ArgumentNullException("hexBufferFileServiceFactory");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.HexView = hexView;
			this.hexBufferFileService = hexBufferFileServiceFactory.Create(hexView.Buffer);
			if (htmlBuilderService == null)
			{
				throw new ArgumentNullException("htmlBuilderService");
			}
			this.htmlBuilderService = htmlBuilderService;
			if (hexStructureInfoAggregatorFactory == null)
			{
				throw new ArgumentNullException("hexStructureInfoAggregatorFactory");
			}
			this.hexStructureInfoAggregatorFactory = hexStructureInfoAggregatorFactory;
			if (hexReferenceHandlerService == null)
			{
				throw new ArgumentNullException("hexReferenceHandlerService");
			}
			this.hexReferenceHandlerService = hexReferenceHandlerService;
			if (hexFileStructureInfoServiceFactory == null)
			{
				throw new ArgumentNullException("hexFileStructureInfoServiceFactory");
			}
			this.hexFileStructureInfoServiceFactory = hexFileStructureInfoServiceFactory;
			this.HexView.Closed += this.HexView_Closed;
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x00072043 File Offset: 0x00070243
		private void HexView_Closed(object sender, EventArgs e)
		{
			this.HexView.Closed -= this.HexView_Closed;
			HexEditorOperationsFactoryServiceImpl.RemoveFromProperties(this);
		}

		// Token: 0x06001D5D RID: 7517 RVA: 0x00072064 File Offset: 0x00070264
		private HexBufferPoint GetAnchorPositionOrCaretIfNoSelection()
		{
			HexBufferPoint anchorPoint;
			HexBufferPoint activePoint;
			this.GetSelectionOrCaretIfNoSelection(out anchorPoint, out activePoint);
			return anchorPoint;
		}

		// Token: 0x06001D5E RID: 7518 RVA: 0x0007207C File Offset: 0x0007027C
		private void GetSelectionOrCaretIfNoSelection(out HexBufferPoint anchorPoint, out HexBufferPoint activePoint)
		{
			if (!this.Selection.IsEmpty)
			{
				anchorPoint = this.Selection.AnchorPoint;
				activePoint = this.Selection.ActivePoint;
				if (anchorPoint > activePoint)
				{
					anchorPoint -= 1;
					return;
				}
			}
			else
			{
				anchorPoint = this.ActiveCaretBufferPosition;
				activePoint = anchorPoint;
			}
		}

		// Token: 0x06001D5F RID: 7519 RVA: 0x000720FB File Offset: 0x000702FB
		private HexEditorOperationsImpl.SelectionInfo GetSelectionInfoToCaret(HexBufferPoint anchorPoint, HexBufferPoint caretPosition)
		{
			if (caretPosition < anchorPoint)
			{
				return new HexEditorOperationsImpl.SelectionInfo(this.TryInc(anchorPoint), caretPosition, caretPosition);
			}
			return new HexEditorOperationsImpl.SelectionInfo(anchorPoint, this.TryInc(caretPosition), caretPosition);
		}

		// Token: 0x06001D60 RID: 7520 RVA: 0x00072123 File Offset: 0x00070323
		private HexBufferPoint TryInc(HexBufferPoint anchorPoint)
		{
			if (anchorPoint == this.BufferLines.BufferEnd)
			{
				return anchorPoint;
			}
			return anchorPoint + 1;
		}

		// Token: 0x06001D61 RID: 7521 RVA: 0x00072148 File Offset: 0x00070348
		private void SelectToCaret(HexBufferPoint anchorPoint)
		{
			HexEditorOperationsImpl.SelectionInfo info = this.GetSelectionInfoToCaret(anchorPoint, this.ActiveCaretBufferPosition);
			this.Selection.Select(info.AnchorPoint, info.ActivePoint, true);
		}

		// Token: 0x06001D62 RID: 7522 RVA: 0x0007217D File Offset: 0x0007037D
		private void MoveCaretToSelection(HexBufferPoint anchorPoint, HexBufferPoint activePoint)
		{
			if (activePoint <= anchorPoint)
			{
				this.Caret.MoveTo(activePoint);
				return;
			}
			this.Caret.MoveTo(activePoint - 1);
		}

		// Token: 0x06001D63 RID: 7523 RVA: 0x000721B0 File Offset: 0x000703B0
		public override void SelectAndMoveCaret(HexColumnType column, HexBufferPoint anchorPoint, HexBufferPoint activePoint, bool alignPoints, EnsureSpanVisibleOptions? scrollOptions)
		{
			if (anchorPoint.IsDefault)
			{
				throw new ArgumentException();
			}
			if (activePoint.IsDefault)
			{
				throw new ArgumentException();
			}
			if (anchorPoint == activePoint)
			{
				this.Selection.Clear();
			}
			else
			{
				this.Selection.Select(anchorPoint, activePoint, alignPoints);
			}
			this.MoveCaretToSelection(anchorPoint, activePoint);
			if (scrollOptions == null)
			{
				return;
			}
			bool isReversed = this.Selection.IsReversed;
			HexSpanSelectionFlags flags = (this.Caret.Position.Position.ActiveColumn == HexColumnType.Values) ? HexSpanSelectionFlags.Values : HexSpanSelectionFlags.Ascii;
			flags |= HexSpanSelectionFlags.Cell;
			if (activePoint > anchorPoint)
			{
				this.ViewScroller.EnsureSpanVisible(new HexBufferSpan(anchorPoint, activePoint), flags, scrollOptions.Value & ~EnsureSpanVisibleOptions.ShowStart);
				return;
			}
			this.ViewScroller.EnsureSpanVisible(new HexBufferSpan(activePoint, anchorPoint), flags, scrollOptions.Value | EnsureSpanVisibleOptions.ShowStart);
		}

		// Token: 0x06001D64 RID: 7524 RVA: 0x0007228C File Offset: 0x0007048C
		public override void MoveToNextCharacter(bool extendSelection)
		{
			if (!extendSelection && !this.Selection.IsEmpty)
			{
				HexBufferPoint newEndPos = this.Selection.End - 1;
				if (this.ActiveCaretBufferPosition != newEndPos)
				{
					this.Caret.MoveTo(newEndPos);
				}
				this.Caret.EnsureVisible();
				this.Selection.Clear();
				return;
			}
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveToNextCaretPosition();
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D65 RID: 7525 RVA: 0x00072328 File Offset: 0x00070528
		public override void MoveToPreviousCharacter(bool extendSelection)
		{
			if (!extendSelection && !this.Selection.IsEmpty)
			{
				if (this.ActiveCaretBufferPosition != this.Selection.Start)
				{
					this.Caret.MoveTo(this.Selection.Start);
				}
				this.Caret.EnsureVisible();
				this.Selection.Clear();
				return;
			}
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveToPreviousCaretPosition();
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D66 RID: 7526 RVA: 0x000723C0 File Offset: 0x000705C0
		public override void MoveToNextWord(bool extendSelection)
		{
			switch (this.Caret.Position.Position.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexBufferLine bufferLine = this.Caret.ContainingHexViewLine.BufferLine;
				HexBufferPoint position = this.BufferLines.FilterAndVerify(this.ActiveCaretBufferPosition);
				HexCell cell = bufferLine.ValueCells.GetCell(position);
				if (cell == null)
				{
					return;
				}
				HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
				if (cell.BufferEnd >= this.BufferLines.BufferEnd)
				{
					return;
				}
				this.Caret.MoveTo(cell.BufferEnd);
				this.Caret.EnsureVisible();
				if (extendSelection)
				{
					this.SelectToCaret(anchorPoint);
					return;
				}
				this.Selection.Clear();
				return;
			}
			case HexColumnType.Ascii:
				this.MoveToNextCharacter(extendSelection);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001D67 RID: 7527 RVA: 0x0007249C File Offset: 0x0007069C
		public override void MoveToPreviousWord(bool extendSelection)
		{
			switch (this.Caret.Position.Position.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexBufferLine line = this.Caret.ContainingHexViewLine.BufferLine;
				HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
				if (this.Caret.Position.Position.ActivePosition.CellPosition != 0)
				{
					this.Caret.MoveTo(this.ActiveCaretBufferPosition);
				}
				else
				{
					HexBufferPoint position = this.BufferLines.FilterAndVerify(this.ActiveCaretBufferPosition);
					HexCell cell = line.ValueCells.GetCell(position);
					if (cell == null)
					{
						return;
					}
					if (cell.BufferStart <= this.BufferLines.BufferStart)
					{
						return;
					}
					this.Caret.MoveTo(cell.BufferStart - 1);
				}
				this.Caret.EnsureVisible();
				if (extendSelection)
				{
					this.SelectToCaret(anchorPoint);
					return;
				}
				this.Selection.Clear();
				return;
			}
			case HexColumnType.Ascii:
				this.MoveToPreviousCharacter(extendSelection);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001D68 RID: 7528 RVA: 0x000725C4 File Offset: 0x000707C4
		public override void MoveLineUp(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexViewLine line;
			if (extendSelection || this.Selection.IsEmpty)
			{
				line = this.Caret.ContainingHexViewLine;
			}
			else
			{
				line = this.HexView.GetHexViewLineContainingBufferPosition(this.Selection.Start);
			}
			if (line.BufferStart <= this.BufferLines.BufferStart)
			{
				this.Caret.MoveTo(line);
			}
			else
			{
				HexViewLine prevLine = this.HexView.GetHexViewLineContainingBufferPosition(line.BufferStart - 1);
				this.Caret.MoveTo(prevLine);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D69 RID: 7529 RVA: 0x00072680 File Offset: 0x00070880
		public override void MoveLineDown(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexViewLine line;
			if (extendSelection || this.Selection.IsEmpty)
			{
				line = this.Caret.ContainingHexViewLine;
			}
			else
			{
				line = this.HexView.GetHexViewLineContainingBufferPosition(this.Selection.End);
			}
			if (line.IsLastDocumentLine())
			{
				this.Caret.MoveTo(line);
			}
			else
			{
				HexViewLine nextLine = this.HexView.GetHexViewLineContainingBufferPosition(line.BufferEnd);
				this.Caret.MoveTo(nextLine);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6A RID: 7530 RVA: 0x00072720 File Offset: 0x00070920
		public override void PageUp(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			bool caretLineIsVisible = this.Caret.ContainingHexViewLine.IsVisible();
			HexViewLine line = this.HexView.HexViewLines.FirstVisibleLine;
			if (line.VisibilityState != VisibilityState.FullyVisible || !line.IsFirstDocumentLine())
			{
				this.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
				HexViewLine newFirstLine = this.HexView.GetFirstFullyVisibleLine();
				if (newFirstLine.IsFirstDocumentLine() && this.Caret.ContainingHexViewLine.IsVisible() == caretLineIsVisible)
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
				this.Caret.MoveTo(this.HexView.GetFirstFullyVisibleLine());
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6B RID: 7531 RVA: 0x000727F4 File Offset: 0x000709F4
		public override void PageDown(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexViewLine line = this.HexView.HexViewLines.LastVisibleLine;
			if (line.VisibilityState != VisibilityState.FullyVisible || !line.IsLastDocumentLine())
			{
				this.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
				this.Caret.MoveToPreferredCoordinates();
			}
			else
			{
				this.Caret.MoveTo(this.HexView.GetLastFullyVisibleLine());
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6C RID: 7532 RVA: 0x00072880 File Offset: 0x00070A80
		public override void MoveToEndOfLine(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexBufferSpan lineSpan = this.Caret.ContainingHexViewLine.BufferSpan;
			if (lineSpan.Length != 0)
			{
				this.Caret.MoveTo(lineSpan.End - 1);
			}
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6D RID: 7533 RVA: 0x000728F8 File Offset: 0x00070AF8
		public override void MoveToStartOfLine(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.Caret.ContainingHexViewLine.BufferStart);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6E RID: 7534 RVA: 0x0007294C File Offset: 0x00070B4C
		public override void MoveToStartOfDocument(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexBufferPoint newPoint = this.BufferLines.BufferStart;
			this.HexView.DisplayHexLineContainingBufferPosition(newPoint, 0.0, ViewRelativePosition.Top);
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000729B0 File Offset: 0x00070BB0
		public override void MoveToEndOfDocument(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			HexBufferPoint newPoint = this.BufferLines.BufferEnd;
			HexViewLine line = this.HexView.GetHexViewLineContainingBufferPosition(newPoint);
			switch (line.VisibilityState)
			{
			case VisibilityState.Hidden:
			case VisibilityState.PartiallyVisible:
				this.HexView.DisplayHexLineContainingBufferPosition(newPoint, 0.0, (line.Top - 0.01 >= this.HexView.ViewportTop || line.Height + 0.01 >= this.HexView.ViewportHeight) ? ViewRelativePosition.Bottom : ViewRelativePosition.Top);
				goto IL_AA;
			case VisibilityState.FullyVisible:
				goto IL_AA;
			}
			this.HexView.DisplayHexLineContainingBufferPosition(newPoint, 0.0, ViewRelativePosition.Bottom);
			IL_AA:
			this.Caret.MoveTo(newPoint);
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D70 RID: 7536 RVA: 0x00072A95 File Offset: 0x00070C95
		public override void MoveCurrentLineToTop()
		{
			this.HexView.DisplayHexLineContainingBufferPosition(this.ActiveCaretBufferPosition, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x00072AB2 File Offset: 0x00070CB2
		public override void MoveCurrentLineToBottom()
		{
			this.HexView.DisplayHexLineContainingBufferPosition(this.ActiveCaretBufferPosition, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x00072AD0 File Offset: 0x00070CD0
		private HexViewLine GetBottomFullyVisibleLine()
		{
			HexViewLine result;
			if ((result = this.HexView.HexViewLines.LastOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.FullyVisible)) == null)
			{
				result = (this.HexView.HexViewLines.LastOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.PartiallyVisible) ?? this.HexView.HexViewLines.Last<HexViewLine>());
			}
			return result;
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x00072B54 File Offset: 0x00070D54
		private HexViewLine GetTopFullyVisibleLine()
		{
			HexViewLine result;
			if ((result = this.HexView.HexViewLines.FirstOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.FullyVisible)) == null)
			{
				result = (this.HexView.HexViewLines.FirstOrDefault((HexViewLine a) => a.VisibilityState == VisibilityState.PartiallyVisible) ?? this.HexView.HexViewLines.First<HexViewLine>());
			}
			return result;
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x00072BD8 File Offset: 0x00070DD8
		public override void MoveToTopOfView(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.GetTopFullyVisibleLine());
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00072C20 File Offset: 0x00070E20
		public override void MoveToBottomOfView(bool extendSelection)
		{
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(this.GetBottomFullyVisibleLine());
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00072C68 File Offset: 0x00070E68
		public override void SwapCaretAndAnchor()
		{
			this.Selection.Select(this.Selection.ActivePoint, this.Selection.AnchorPoint, false);
			this.MoveCaretToSelection(this.Selection.AnchorPoint, this.Selection.ActivePoint);
			this.Caret.EnsureVisible();
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x00072CC0 File Offset: 0x00070EC0
		public override bool InsertText(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			switch (this.Caret.Position.Position.ActiveColumn)
			{
			case HexColumnType.Values:
				return this.InsertTextValues(this.Caret.Position.Position.ValuePosition, text);
			case HexColumnType.Ascii:
				return this.InsertTextAscii(this.Caret.Position.Position.AsciiPosition, text);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x00072D58 File Offset: 0x00070F58
		private bool InsertTextValues(HexCellPosition cellPosition, string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length == 0)
			{
				return true;
			}
			if (text.Length != 1)
			{
				return false;
			}
			HexBufferLineFormatter bufferLines = this.BufferLines;
			if (!bufferLines.CanEditValueCell)
			{
				return false;
			}
			HexCell cell = bufferLines.GetLineFromPosition(cellPosition.BufferPosition).ValueCells.GetCell(cellPosition.BufferPosition);
			if (cell == null)
			{
				return false;
			}
			if (cellPosition.CellPosition >= cell.CellSpan.Length)
			{
				return false;
			}
			PositionAndData? newValue = bufferLines.EditValueCell(cell, cellPosition.CellPosition, text[0]);
			if (newValue == null)
			{
				return false;
			}
			using (HexEdit ed = this.HexView.Buffer.CreateEdit())
			{
				if (!ed.Replace(newValue.Value.Position, newValue.Value.Data))
				{
					return false;
				}
				ed.Apply();
			}
			this.Selection.Clear();
			this.MoveToNextCharacter(false);
			return true;
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x00072E7C File Offset: 0x0007107C
		private bool InsertTextAscii(HexCellPosition cellPosition, string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length == 0)
			{
				return true;
			}
			Encoding encoding = base.Options.TryGetEncoding();
			if (encoding == null)
			{
				return false;
			}
			byte[] bytes = encoding.GetBytes(text);
			using (HexEdit ed = this.HexView.Buffer.CreateEdit())
			{
				if (!ed.Replace(cellPosition.BufferPosition, bytes))
				{
					return false;
				}
				ed.Apply();
			}
			HexPosition newPos = cellPosition.BufferPosition.Position + (long)bytes.Length;
			if (newPos > this.BufferLines.BufferEnd.Position)
			{
				newPos = this.BufferLines.BufferEnd.Position;
			}
			this.Caret.MoveTo(new HexBufferPoint(cellPosition.BufferPosition.Buffer, newPos));
			this.Caret.EnsureVisible();
			this.Selection.Clear();
			return true;
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x00072F98 File Offset: 0x00071198
		public override void SelectLine(HexViewLine viewLine, bool extendSelection)
		{
			if (viewLine == null)
			{
				throw new ArgumentNullException("viewLine");
			}
			HexBufferPoint lineStart = viewLine.BufferStart;
			HexBufferPoint lineEnd = viewLine.BufferEnd;
			HexBufferPoint anchorPoint;
			HexBufferPoint activePoint;
			if (this.Selection.IsEmpty || !extendSelection)
			{
				anchorPoint = lineStart;
				activePoint = lineEnd;
			}
			else
			{
				HexBufferSpan anchorSpan = SelectionUtilities.GetLineAnchorSpan(this.Selection);
				if (anchorSpan.Start <= viewLine.BufferStart)
				{
					anchorPoint = anchorSpan.Start;
					activePoint = lineEnd;
				}
				else
				{
					anchorPoint = anchorSpan.End;
					activePoint = lineStart;
				}
			}
			this.Selection.Select(anchorPoint, activePoint, true);
			this.Caret.MoveTo(activePoint);
			this.Caret.EnsureVisible();
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x00073034 File Offset: 0x00071234
		public override void SelectCurrentWord()
		{
			if (this.BufferLines.BufferSpan.Length == 0)
			{
				return;
			}
			HexBufferPoint position = this.BufferLines.FilterAndVerify(this.ActiveCaretBufferPosition);
			switch (this.Caret.Position.Position.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexCell cell = this.Caret.ContainingHexViewLine.BufferLine.ValueCells.GetCell(position);
				if (cell == null)
				{
					return;
				}
				this.SelectAndMove(cell.BufferSpan, false);
				return;
			}
			case HexColumnType.Ascii:
				this.SelectAndMove(new HexBufferSpan(position, 1UL), false);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x000730ED File Offset: 0x000712ED
		public override void SelectAll()
		{
			this.SelectAndMove(this.BufferLines.BufferSpan, false);
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x00073101 File Offset: 0x00071301
		private void SelectAndMove(HexBufferSpan span, bool alignPoints)
		{
			this.Selection.Select(span, false, alignPoints);
			this.MoveCaretToSelection(span.Start, span.End);
			this.Caret.EnsureVisible();
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00073130 File Offset: 0x00071330
		public override void ExtendSelection(HexBufferPoint newEnd)
		{
			if (newEnd.IsDefault)
			{
				throw new ArgumentException();
			}
			if (!this.BufferLines.IsValidPosition(newEnd))
			{
				throw new ArgumentOutOfRangeException("newEnd");
			}
			this.Selection.Select(this.Selection.AnchorPoint, newEnd, true);
			this.MoveCaretToSelection(this.Selection.AnchorPoint, this.Selection.ActivePoint);
			EnsureSpanVisibleOptions options = this.Selection.IsReversed ? (EnsureSpanVisibleOptions.ShowStart | EnsureSpanVisibleOptions.MinimumScroll) : EnsureSpanVisibleOptions.ShowStart;
			HexSpanSelectionFlags flags = (this.Caret.Position.Position.ActiveColumn == HexColumnType.Values) ? HexSpanSelectionFlags.Values : HexSpanSelectionFlags.Ascii;
			flags |= HexSpanSelectionFlags.Cell;
			this.ViewScroller.EnsureSpanVisible(this.Selection.StreamSelectionSpan, flags, options);
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000731EC File Offset: 0x000713EC
		public override void MoveCaret(HexViewLine hexLine, double horizontalOffset, bool extendSelection, HexMoveToFlags flags)
		{
			if (hexLine == null)
			{
				throw new ArgumentNullException("hexLine");
			}
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(hexLine, horizontalOffset, flags);
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00073234 File Offset: 0x00071434
		public override void ResetSelection()
		{
			this.Selection.Clear();
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x00073244 File Offset: 0x00071444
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

		// Token: 0x06001D82 RID: 7554 RVA: 0x000732B8 File Offset: 0x000714B8
		private string TryCreateHtmlText(HexBufferSpan span)
		{
			return this.TryCreateHtmlText(new NormalizedHexBufferSpanCollection(span));
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x000732C8 File Offset: 0x000714C8
		private string TryCreateHtmlText(NormalizedHexBufferSpanCollection spans)
		{
			if (spans.Count == 0)
			{
				return null;
			}
			if (HexEditorOperationsImpl.GetTotalBytes(spans) > 1048576UL)
			{
				return null;
			}
			CancellationToken cancellationToken = CancellationToken.None;
			return this.htmlBuilderService.GenerateHtmlFragment(spans, this.HexView, cancellationToken);
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x00073314 File Offset: 0x00071514
		private static HexPosition GetTotalBytes(NormalizedHexBufferSpanCollection spans)
		{
			HexPosition totalBytes = HexPosition.Zero;
			foreach (HexBufferSpan span in spans)
			{
				totalBytes += span.Length;
			}
			return totalBytes;
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x0007336C File Offset: 0x0007156C
		private bool CopyTooMuchDataError()
		{
			return this.CopyToClipboard("Too much data selected", null, false, false);
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x0007337C File Offset: 0x0007157C
		public override bool CanCopy
		{
			get
			{
				return !this.Selection.IsEmpty;
			}
		}

		// Token: 0x06001D87 RID: 7559 RVA: 0x0007338C File Offset: 0x0007158C
		public override bool CopySelectionBytes()
		{
			bool upper = !this.BufferLines.ValuesLowerCaseHex;
			HexBufferSpan span = this.Selection.StreamSelectionSpan;
			string text = (span.Length > 10485760UL) ? null : ClipboardUtils.ToHexString(span, upper);
			if (text == null)
			{
				return this.CopyTooMuchDataError();
			}
			return this.CopyToClipboard(text, null, false, false);
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000733EC File Offset: 0x000715EC
		public override bool CopySelectionText()
		{
			string htmlText;
			if (this.Selection.IsEmpty)
			{
				HexViewLine containingHexViewLine = this.Caret.ContainingHexViewLine;
				HexBufferSpan lineExtentSpan = containingHexViewLine.BufferSpan;
				string lineText = containingHexViewLine.Text;
				htmlText = this.TryCreateHtmlText(lineExtentSpan);
				return this.CopyToClipboard(lineText, htmlText, true, false);
			}
			NormalizedHexBufferSpanCollection spans = this.Selection.SelectedSpans;
			if (HexEditorOperationsImpl.GetTotalBytes(spans) > 10485760UL)
			{
				return this.CopyTooMuchDataError();
			}
			string text = this.Selection.GetText();
			htmlText = this.TryCreateHtmlText(spans);
			return this.CopyToClipboard(text, htmlText, false, false);
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x0007347C File Offset: 0x0007167C
		public override bool CopySpecial(HexCopySpecialKind copyKind)
		{
			switch (copyKind)
			{
			case HexCopySpecialKind.Utf8String:
				return this.CopyUtf8String();
			case HexCopySpecialKind.UnicodeString:
				return this.CopyUnicodeString();
			case HexCopySpecialKind.CSharpArray:
				return this.CopyCSharpArray();
			case HexCopySpecialKind.VisualBasicArray:
				return this.CopyVisualBasicArray();
			case HexCopySpecialKind.Offset:
				return this.CopyOffset();
			case HexCopySpecialKind.Value:
				return this.CopyValue();
			case HexCopySpecialKind.UInt16:
				return this.CopyUInt16();
			case HexCopySpecialKind.UInt16BigEndian:
				return this.CopyUInt16BigEndian();
			case HexCopySpecialKind.UInt32:
				return this.CopyUInt32();
			case HexCopySpecialKind.UInt32BigEndian:
				return this.CopyUInt32BigEndian();
			case HexCopySpecialKind.UInt64:
				return this.CopyUInt64();
			case HexCopySpecialKind.UInt64BigEndian:
				return this.CopyUInt64BigEndian();
			case HexCopySpecialKind.FileOffset:
				return this.CopyFileOffset();
			case HexCopySpecialKind.AbsoluteFileOffset:
				return this.CopyAbsoluteFileOffset();
			case HexCopySpecialKind.RVA:
				return this.CopyRVA();
			default:
				throw new ArgumentOutOfRangeException("copyKind");
			}
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x00073540 File Offset: 0x00071740
		private bool CopyUtf8String()
		{
			return this.CopyString(Encoding.UTF8);
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x0007354D File Offset: 0x0007174D
		private bool CopyUnicodeString()
		{
			return this.CopyString(Encoding.Unicode);
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x0007355C File Offset: 0x0007175C
		private bool CopyString(Encoding encoding)
		{
			HexBufferSpan span = this.Selection.StreamSelectionSpan;
			if (span.Length > 10485760UL)
			{
				return this.CopyTooMuchDataError();
			}
			byte[] data = span.GetData();
			return this.CopyToClipboard(encoding.GetString(data), null, false, false);
		}

		// Token: 0x06001D8D RID: 7565 RVA: 0x000735AD File Offset: 0x000717AD
		private bool CopyCSharpArray()
		{
			return this.CopyArray(this.Selection.StreamSelectionSpan, "0x", string.Empty, "new byte[] {", "};", string.Empty);
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x000735D9 File Offset: 0x000717D9
		private bool CopyVisualBasicArray()
		{
			return this.CopyArray(this.Selection.StreamSelectionSpan, "&H", string.Empty, "New Byte() {", "}", " _");
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x00073608 File Offset: 0x00071808
		private bool CopyArray(HexBufferSpan span, string numberPrefix, string numberSuffix, string allocStringStart, string allocStringEnd, string eol)
		{
			if (span.Length > 10485760UL)
			{
				return this.CopyTooMuchDataError();
			}
			bool upper = !this.BufferLines.ValuesLowerCaseHex;
			StringBuilder sb = new StringBuilder();
			sb.Append(allocStringStart);
			sb.Append(eol);
			sb.AppendLine();
			HexBufferPoint pos = span.Start;
			int i = 0;
			while (pos < span.End)
			{
				if (i >= 16)
				{
					i = 0;
					sb.Append(eol);
					sb.AppendLine();
				}
				if (i == 0)
				{
					sb.Append('\t');
				}
				else
				{
					sb.Append(' ');
				}
				sb.Append(numberPrefix);
				int b = pos.TryGetByte();
				if (b < 0)
				{
					sb.Append("??");
				}
				else
				{
					sb.Append(ClipboardUtils.NibbleToHex(b >> 4, upper));
					sb.Append(ClipboardUtils.NibbleToHex(b & 15, upper));
				}
				sb.Append(numberSuffix);
				pos += 1;
				if (pos >= span.End)
				{
					break;
				}
				sb.Append(',');
				i++;
			}
			sb.Append(eol);
			sb.AppendLine();
			sb.Append(allocStringEnd);
			sb.AppendLine();
			return this.CopyToClipboard(sb.ToString(), null, false, false);
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x0007375C File Offset: 0x0007195C
		private bool CopyOffset()
		{
			HexPosition pos = this.BufferLines.ToLogicalPosition(this.ActiveCaretBufferPosition);
			string s = this.BufferLines.GetFormattedOffset(pos);
			return this.CopyToClipboard(s, null, false, false);
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x00073798 File Offset: 0x00071998
		private bool CopyValue()
		{
			if (!this.BufferLines.ShowValues)
			{
				return false;
			}
			HexBufferPoint pos = this.ActiveCaretBufferPosition;
			HexBufferLine line = this.BufferLines.GetLineFromPosition(pos);
			HexCell cell = line.ValueCells.GetCell(pos);
			if (cell == null)
			{
				return false;
			}
			string cellText = line.Text.Substring(cell.TextSpan.Start, cell.TextSpan.Length);
			return this.CopyToClipboard(cellText, null, false, false);
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x00073812 File Offset: 0x00071A12
		private bool CopyUInt16()
		{
			return this.CopyHexValue((ulong)this.Buffer.ReadUInt16(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x00073831 File Offset: 0x00071A31
		private bool CopyUInt16BigEndian()
		{
			return this.CopyHexValue((ulong)this.Buffer.ReadUInt16BigEndian(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x00073850 File Offset: 0x00071A50
		private bool CopyUInt32()
		{
			return this.CopyHexValue((ulong)this.Buffer.ReadUInt32(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x0007386F File Offset: 0x00071A6F
		private bool CopyUInt32BigEndian()
		{
			return this.CopyHexValue((ulong)this.Buffer.ReadUInt32BigEndian(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D96 RID: 7574 RVA: 0x0007388E File Offset: 0x00071A8E
		private bool CopyUInt64()
		{
			return this.CopyHexValue(this.Buffer.ReadUInt64(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D97 RID: 7575 RVA: 0x000738AC File Offset: 0x00071AAC
		private bool CopyUInt64BigEndian()
		{
			return this.CopyHexValue(this.Buffer.ReadUInt64BigEndian(this.ActiveCaretBufferPosition));
		}

		// Token: 0x06001D98 RID: 7576 RVA: 0x000738CC File Offset: 0x00071ACC
		private bool CopyFileOffset()
		{
			HexPosition pos = this.ActiveCaretBufferPosition.Position;
			PeHeaders peHeaders = this.TryGetPeHeaders(pos);
			if (peHeaders != null)
			{
				return this.CopyHexValue(peHeaders.BufferPositionToFilePosition(pos));
			}
			HexBufferFile file = this.TryGetFile(pos);
			if (file != null)
			{
				return this.CopyHexValue((pos - file.Span.Start).ToUInt64());
			}
			return this.CopyHexValue(pos.ToUInt64());
		}

		// Token: 0x06001D99 RID: 7577 RVA: 0x00073940 File Offset: 0x00071B40
		private bool CopyAbsoluteFileOffset()
		{
			return this.CopyHexValue(this.ActiveCaretBufferPosition.Position.ToUInt64());
		}

		// Token: 0x06001D9A RID: 7578 RVA: 0x0007396C File Offset: 0x00071B6C
		private bool CopyRVA()
		{
			HexPosition pos = this.ActiveCaretBufferPosition.Position;
			PeHeaders peHeaders = this.TryGetPeHeaders(pos);
			return peHeaders != null && this.CopyHexValue((ulong)peHeaders.BufferPositionToRva(pos));
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000739A3 File Offset: 0x00071BA3
		private bool CopyHexValue(ulong value)
		{
			return this.CopyToClipboard("0x" + value.ToString("X"), null, false, false);
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x000739C4 File Offset: 0x00071BC4
		private PeHeaders TryGetPeHeaders()
		{
			return this.TryGetPeHeaders(this.ActiveCaretBufferPosition);
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x000739D7 File Offset: 0x00071BD7
		private PeHeaders TryGetPeHeaders(HexPosition position)
		{
			HexBufferFile hexBufferFile = this.TryGetFile(position);
			if (hexBufferFile == null)
			{
				return null;
			}
			return hexBufferFile.GetHeaders<PeHeaders>();
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x000739EB File Offset: 0x00071BEB
		private HexBufferFile TryGetFile()
		{
			return this.TryGetFile(this.ActiveCaretBufferPosition);
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x000739FE File Offset: 0x00071BFE
		private HexBufferFile TryGetFile(HexPosition position)
		{
			return this.hexBufferFileService.GetFile(position, false);
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001DA0 RID: 7584 RVA: 0x00073A10 File Offset: 0x00071C10
		public override bool CanPaste
		{
			get
			{
				switch (this.Caret.Position.Position.ActiveColumn)
				{
				case HexColumnType.Values:
					return ClipboardUtils.GetData(false) != null;
				case HexColumnType.Ascii:
					return ClipboardUtils.GetText(false) != null;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001DA1 RID: 7585 RVA: 0x00073A68 File Offset: 0x00071C68
		public override bool Paste()
		{
			switch (this.Caret.Position.Position.ActiveColumn)
			{
			case HexColumnType.Values:
				return this.PasteValues(this.Caret.Position.Position.ValuePosition);
			case HexColumnType.Ascii:
				return this.PasteAscii(this.Caret.Position.Position.AsciiPosition);
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x00073AF0 File Offset: 0x00071CF0
		private bool PasteValues(HexCellPosition cellPosition)
		{
			byte[] data = ClipboardUtils.GetData(false);
			return data != null && this.PasteData(cellPosition, data);
		}

		// Token: 0x06001DA3 RID: 7587 RVA: 0x00073B14 File Offset: 0x00071D14
		private bool PasteData(HexCellPosition cellPosition, byte[] data)
		{
			HexBufferLine line = this.BufferLines.GetLineFromPosition(cellPosition.BufferPosition);
			HexCell cell = ((cellPosition.Column == HexColumnType.Values) ? line.ValueCells : line.AsciiCells).GetCell(cellPosition.BufferPosition);
			if (cell == null)
			{
				return false;
			}
			HexBufferPoint pos = cell.BufferStart;
			using (HexEdit ed = this.HexView.Buffer.CreateEdit())
			{
				if (!ed.Replace(pos, data))
				{
					return false;
				}
				ed.Apply();
			}
			HexPosition newPos = pos.Position + (long)data.Length;
			if (newPos > this.BufferLines.BufferEnd.Position)
			{
				newPos = this.BufferLines.BufferEnd.Position;
			}
			this.Caret.MoveTo(new HexBufferPoint(pos.Buffer, newPos));
			this.Caret.EnsureVisible();
			this.Selection.Clear();
			return true;
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x00073C34 File Offset: 0x00071E34
		private bool PasteAscii(HexCellPosition cellPosition)
		{
			string text = ClipboardUtils.GetText(false);
			return text != null && this.InsertTextAscii(cellPosition, text);
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x00073C58 File Offset: 0x00071E58
		public override bool PasteSpecial(HexPasteSpecialKind pasteKind)
		{
			switch (pasteKind)
			{
			case HexPasteSpecialKind.Utf8String:
				return this.PasteString(Encoding.UTF8);
			case HexPasteSpecialKind.Utf8String7BitEncodedLengthPrefix:
				return this.PasteStringAnd7BitEncodedLengthPrefix(Encoding.UTF8);
			case HexPasteSpecialKind.UnicodeString:
				return this.PasteString(Encoding.Unicode);
			case HexPasteSpecialKind.UnicodeString7BitEncodedLengthPrefix:
				return this.PasteStringAnd7BitEncodedLengthPrefix(Encoding.Unicode);
			case HexPasteSpecialKind.Blob:
				return this.PasteBlob();
			default:
				throw new ArgumentOutOfRangeException("pasteKind");
			}
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x00073CC4 File Offset: 0x00071EC4
		private bool PasteString(Encoding encoding)
		{
			string text = ClipboardUtils.GetText(false);
			return text != null && this.PasteData(encoding.GetBytes(text));
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x00073CEC File Offset: 0x00071EEC
		private bool PasteStringAnd7BitEncodedLengthPrefix(Encoding encoding)
		{
			string text = ClipboardUtils.GetText(true);
			if (text == null)
			{
				return false;
			}
			byte[] data = encoding.GetBytes(text);
			return this.PasteData(HexEditorOperationsImpl.Get7BitEncodedLengthData(data));
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x00073D1C File Offset: 0x00071F1C
		private static byte[] Get7BitEncodedLengthData(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			uint len = (uint)data.Length;
			int extraLen = MDUtils.Get7BitEncodedIntLength(len);
			if (extraLen < 0)
			{
				return null;
			}
			byte[] d = new byte[data.Length + extraLen];
			MDUtils.Write7BitEncodedIntLength(d, 0, len);
			Array.Copy(data, 0, d, extraLen, data.Length);
			return d;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x00073D60 File Offset: 0x00071F60
		private bool PasteBlob()
		{
			byte[] data = ClipboardUtils.GetData(true);
			return data != null && this.PasteData(HexEditorOperationsImpl.GetBlobData(data));
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x00073D88 File Offset: 0x00071F88
		private static byte[] GetBlobData(byte[] data)
		{
			if (data == null)
			{
				return null;
			}
			uint len = (uint)data.Length;
			int extraLen = MDUtils.GetCompressedUInt32Length(len);
			if (extraLen < 0)
			{
				return null;
			}
			byte[] d = new byte[data.Length + extraLen];
			MDUtils.WriteCompressedUInt32(d, 0, len);
			Array.Copy(data, 0, d, extraLen, data.Length);
			return d;
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x00073DCC File Offset: 0x00071FCC
		private bool PasteData(byte[] data)
		{
			return data != null && (data.Length == 0 || this.PasteData(this.Caret.Position.Position.ActivePosition, data));
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x00073E06 File Offset: 0x00072006
		public override void ScrollUpAndMoveCaretIfNecessary()
		{
			this.ScrollAndMoveCaretIfNecessary(ScrollDirection.Up);
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x00073E0F File Offset: 0x0007200F
		public override void ScrollDownAndMoveCaretIfNecessary()
		{
			this.ScrollAndMoveCaretIfNecessary(ScrollDirection.Down);
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x00073E18 File Offset: 0x00072018
		private void ScrollAndMoveCaretIfNecessary(ScrollDirection scrollDirection)
		{
			HexBufferPoint origCaretContainingHexViewLinePosition = this.Caret.ContainingHexViewLine.BufferStart;
			bool firstDocLineWasVisible = this.HexView.HexViewLines.FirstVisibleLine.IsFirstDocumentLine();
			this.ViewScroller.ScrollViewportVerticallyByLine(scrollDirection);
			HexBufferPoint pos = this.ActiveCaretBufferPosition;
			HexViewLine line = this.Caret.ContainingHexViewLine;
			HexViewLine firstVisLine = this.HexView.HexViewLines.FirstVisibleLine;
			HexViewLine lastVisLine = this.HexView.HexViewLines.LastVisibleLine;
			if (scrollDirection == ScrollDirection.Up && firstDocLineWasVisible)
			{
				lastVisLine = this.HexView.GetLastFullyVisibleLine();
			}
			if (line.VisibilityState == VisibilityState.Unattached)
			{
				this.Caret.MoveTo((line.BufferStart <= firstVisLine.BufferStart) ? firstVisLine : lastVisLine);
			}
			else if (line.VisibilityState != VisibilityState.FullyVisible)
			{
				if (scrollDirection == ScrollDirection.Up)
				{
					HexViewLine newLine = lastVisLine;
					if (newLine.BufferStart == origCaretContainingHexViewLinePosition && newLine.BufferStart > this.BufferLines.BufferStart)
					{
						newLine = (this.HexView.HexViewLines.GetHexViewLineContainingBufferPosition(newLine.BufferStart - 1) ?? newLine);
					}
					this.Caret.MoveTo(newLine);
				}
				else
				{
					HexViewLine newLine2 = firstVisLine;
					if (newLine2.BufferStart == origCaretContainingHexViewLinePosition && !newLine2.IsLastDocumentLine())
					{
						newLine2 = (this.HexView.HexViewLines.GetHexViewLineContainingBufferPosition(newLine2.BufferEnd) ?? newLine2);
					}
					this.Caret.MoveTo(newLine2);
				}
			}
			this.Caret.EnsureVisible();
			if (this.ActiveCaretBufferPosition != pos)
			{
				this.Selection.Clear();
			}
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x00073FB9 File Offset: 0x000721B9
		public override void ScrollPageUp()
		{
			this.HexView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Up);
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x00073FCD File Offset: 0x000721CD
		public override void ScrollPageDown()
		{
			this.HexView.ViewScroller.ScrollViewportVerticallyByPage(ScrollDirection.Down);
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x00073FE4 File Offset: 0x000721E4
		public override void ScrollColumnLeft()
		{
			WpfHexView wpfHexView = this.HexView as WpfHexView;
			if (wpfHexView != null)
			{
				wpfHexView.ViewScroller.ScrollViewportHorizontallyByPixels(-wpfHexView.FormattedLineSource.ColumnWidth);
			}
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x00074018 File Offset: 0x00072218
		public override void ScrollColumnRight()
		{
			WpfHexView wpfHexView = this.HexView as WpfHexView;
			if (wpfHexView != null)
			{
				wpfHexView.ViewScroller.ScrollViewportHorizontallyByPixels(wpfHexView.FormattedLineSource.ColumnWidth);
			}
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0007404A File Offset: 0x0007224A
		public override void ScrollLineBottom()
		{
			this.HexView.DisplayHexLineContainingBufferPosition(this.Caret.ContainingHexViewLine.BufferStart, 0.0, ViewRelativePosition.Bottom);
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x00074071 File Offset: 0x00072271
		public override void ScrollLineTop()
		{
			this.HexView.DisplayHexLineContainingBufferPosition(this.Caret.ContainingHexViewLine.BufferStart, 0.0, ViewRelativePosition.Top);
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x00074098 File Offset: 0x00072298
		public override void ScrollLineCenter()
		{
			this.Caret.EnsureVisible();
			HexViewLine line = this.Caret.ContainingHexViewLine;
			this.HexView.DisplayHexLineContainingBufferPosition(line.BufferStart, Math.Max(0.0, (this.HexView.ViewportHeight - line.Height) / 2.0), ViewRelativePosition.Top);
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x000740F8 File Offset: 0x000722F8
		private WpfHexView GetZoomableView()
		{
			if (!this.Roles.Contains("hex-Zoomable"))
			{
				return null;
			}
			return this.HexView as WpfHexView;
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x00074119 File Offset: 0x00072319
		private static bool UseGlobalZoomLevelOption(HexView hexView)
		{
			return !hexView.Options.IsOptionDefined<double>(DefaultWpfHexViewOptions.ZoomLevelId, true);
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x00074130 File Offset: 0x00072330
		private void SetZoom(WpfHexView wpfHexView, double newZoom)
		{
			if (newZoom < 20.0 || newZoom > 400.0)
			{
				return;
			}
			(HexEditorOperationsImpl.UseGlobalZoomLevelOption(wpfHexView) ? wpfHexView.Options.GlobalOptions : wpfHexView.Options).SetOptionValue<double>(DefaultWpfHexViewOptions.ZoomLevelId, newZoom);
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0007417C File Offset: 0x0007237C
		public override void ZoomIn()
		{
			WpfHexView wpfHexView = this.GetZoomableView();
			if (wpfHexView == null)
			{
				return;
			}
			this.SetZoom(wpfHexView, ZoomSelector.ZoomIn(wpfHexView.ZoomLevel));
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x000741A8 File Offset: 0x000723A8
		public override void ZoomOut()
		{
			WpfHexView wpfHexView = this.GetZoomableView();
			if (wpfHexView == null)
			{
				return;
			}
			this.SetZoom(wpfHexView, ZoomSelector.ZoomOut(wpfHexView.ZoomLevel));
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x000741D4 File Offset: 0x000723D4
		public override void ZoomTo(double zoomLevel)
		{
			WpfHexView wpfHexView = this.GetZoomableView();
			if (wpfHexView == null)
			{
				return;
			}
			this.SetZoom(wpfHexView, zoomLevel);
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x000741F4 File Offset: 0x000723F4
		public override void ToggleColumn()
		{
			this.Caret.ToggleActiveColumn();
			this.Caret.EnsureVisible();
		}

		// Token: 0x06001DBD RID: 7613 RVA: 0x00074210 File Offset: 0x00072410
		private HexBufferSpan? GetSelectedSpanOrCell()
		{
			if (!this.Selection.IsEmpty)
			{
				return new HexBufferSpan?(this.Selection.StreamSelectionSpan);
			}
			HexBufferLine line = this.BufferLines.GetLineFromPosition(this.ActiveCaretBufferPosition);
			HexCell cell = ((this.Caret.Position.Position.ActivePosition.Column == HexColumnType.Values) ? line.ValueCells : line.AsciiCells).GetCell(this.ActiveCaretBufferPosition);
			if (cell == null)
			{
				return null;
			}
			return new HexBufferSpan?(cell.BufferSpan);
		}

		// Token: 0x06001DBE RID: 7614 RVA: 0x000742AC File Offset: 0x000724AC
		public override bool ClearData()
		{
			HexBufferSpan? span = this.GetSelectedSpanOrCell();
			if (span == null)
			{
				return false;
			}
			if (span.Value.Length > 10485760UL)
			{
				return false;
			}
			byte[] newData = new byte[span.Value.Length.ToUInt64()];
			HexBufferPoint pos = span.Value.Start;
			using (HexEdit ed = this.HexView.Buffer.CreateEdit())
			{
				if (!ed.Replace(pos, newData))
				{
					return false;
				}
				ed.Apply();
			}
			if (this.Selection.IsEmpty)
			{
				HexPosition newPos = pos.Position + (long)newData.Length;
				if (newPos > this.BufferLines.BufferEnd.Position)
				{
					newPos = this.BufferLines.BufferEnd.Position;
				}
				this.Caret.MoveTo(new HexBufferPoint(pos.Buffer, newPos));
			}
			this.Caret.EnsureVisible();
			this.Selection.Clear();
			return true;
		}

		// Token: 0x06001DBF RID: 7615 RVA: 0x000743F8 File Offset: 0x000725F8
		private void MoveToValidSpan(HexSpan? span)
		{
			if (span == null)
			{
				return;
			}
			HexPosition start = span.Value.Start;
			if (start < this.BufferLines.StartPosition)
			{
				start = this.BufferLines.StartPosition;
			}
			if (start > this.BufferLines.EndPosition)
			{
				start = this.BufferLines.EndPosition;
			}
			this.Caret.MoveTo(new HexBufferPoint(this.Buffer, start));
			this.HexView.DisplayHexLineContainingBufferPosition(this.ActiveCaretBufferPosition, 0.0, ViewRelativePosition.Top);
			this.Selection.Clear();
		}

		// Token: 0x06001DC0 RID: 7616 RVA: 0x0007449B File Offset: 0x0007269B
		public override void ShowAllBytes()
		{
			this.SetNewVisibleSpan(new HexBufferSpan(this.Buffer, this.Buffer.Span));
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x000744B9 File Offset: 0x000726B9
		public override void ShowOnlySelectedBytes()
		{
			if (this.Selection.IsEmpty)
			{
				return;
			}
			this.SetNewVisibleSpan(this.Selection.StreamSelectionSpan);
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x000744DC File Offset: 0x000726DC
		private void SetNewVisibleSpan(HexBufferSpan span)
		{
			if (this.BufferLines.BufferSpan == span)
			{
				return;
			}
			base.Options.SetOptionValue<HexPosition>(DefaultHexViewOptions.StartPositionId, span.Start);
			base.Options.SetOptionValue<HexPosition>(DefaultHexViewOptions.EndPositionId, span.End);
			this.RedisplayHexLines();
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x0007453C File Offset: 0x0007273C
		private void RedisplayHexLines()
		{
			HexViewLine firstVisibleLine = this.HexView.HexViewLines.FirstVisibleLine;
			double verticalDistance = firstVisibleLine.Top - this.HexView.ViewportTop;
			HexBufferPoint bufferPosition = firstVisibleLine.BufferStart;
			this.HexView.DisplayHexLineContainingBufferPosition(bufferPosition, verticalDistance, ViewRelativePosition.Top, null, null, DisplayHexLineOptions.CanRecreateBufferLines);
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x00074593 File Offset: 0x00072793
		public override void Refresh()
		{
			this.HexView.Refresh();
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x000745A0 File Offset: 0x000727A0
		public override void SelectAllBytesBlock()
		{
			HexBufferPoint currPos = this.BufferLines.FilterAndVerify(this.ActiveCaretBufferPosition);
			HexSpan? span = this.Buffer.GetNextValidSpan(currPos, true);
			if (span == null)
			{
				return;
			}
			HexSpan? overlap = this.BufferLines.BufferSpan.Span.Overlap(span.Value);
			if (overlap == null)
			{
				return;
			}
			if (!overlap.Value.Contains(currPos))
			{
				return;
			}
			this.SelectAndMove(new HexBufferSpan(this.Buffer, overlap.Value), false);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x0007463C File Offset: 0x0007283C
		public override void MoveToNextValidStartEnd(bool extendSelection)
		{
			HexBufferPoint startPos = this.ActiveCaretBufferPosition;
			HexSpan? span = this.Buffer.GetNextValidSpan(startPos, this.BufferLines.EndPosition, false);
			if (span == null || span.Value.IsEmpty)
			{
				return;
			}
			HexPosition newPos;
			if (startPos < span.Value.Start)
			{
				newPos = span.Value.Start;
			}
			else if (startPos < span.Value.End - 1)
			{
				newPos = span.Value.End - 1;
			}
			else
			{
				if (startPos >= this.BufferLines.EndPosition)
				{
					return;
				}
				span = this.Buffer.GetNextValidSpan(startPos + 1, this.BufferLines.EndPosition, false);
				if (span == null)
				{
					return;
				}
				newPos = span.Value.Start;
			}
			this.MoveToValidStartEnd(newPos, extendSelection);
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x00074764 File Offset: 0x00072964
		public override void MoveToPreviousValidStartEnd(bool extendSelection)
		{
			HexBufferPoint startPos = this.ActiveCaretBufferPosition;
			HexSpan? span = this.Buffer.GetPreviousValidSpan(startPos, this.BufferLines.StartPosition, false);
			if (span == null || span.Value.IsEmpty)
			{
				return;
			}
			HexPosition newPos;
			if (startPos >= span.Value.End)
			{
				newPos = span.Value.End - 1;
			}
			else if (startPos > span.Value.Start)
			{
				newPos = span.Value.Start;
			}
			else
			{
				if (startPos <= this.BufferLines.StartPosition)
				{
					return;
				}
				span = this.Buffer.GetPreviousValidSpan(startPos - 1, this.BufferLines.StartPosition, false);
				if (span == null || span.Value.IsEmpty)
				{
					return;
				}
				newPos = span.Value.End - 1;
			}
			this.MoveToValidStartEnd(newPos, extendSelection);
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x0007489C File Offset: 0x00072A9C
		private void MoveToValidStartEnd(HexPosition position, bool extendSelection)
		{
			if (position > this.BufferLines.EndPosition)
			{
				position = this.BufferLines.EndPosition;
			}
			if (position < this.BufferLines.StartPosition)
			{
				position = this.BufferLines.StartPosition;
			}
			HexBufferPoint anchorPoint = this.GetAnchorPositionOrCaretIfNoSelection();
			this.Caret.MoveTo(new HexBufferPoint(this.Buffer, position));
			this.Caret.EnsureVisible();
			if (extendSelection)
			{
				this.SelectToCaret(anchorPoint);
				return;
			}
			this.Selection.Clear();
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x0007492C File Offset: 0x00072B2C
		public override void GoToCodeOrStructure()
		{
			HexBufferPoint pos = this.ActiveCaretBufferPosition;
			foreach (HexStructureInfoProviderAndData<object> info in this.HexStructureInfoAggregator.GetReferences(pos))
			{
				if (info.Value != null && this.hexReferenceHandlerService.Value.Handle(this.HexView, info.Value, null))
				{
					break;
				}
			}
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x000749B0 File Offset: 0x00072BB0
		public override void FollowFieldValueReference()
		{
			HexSpan? span = this.HexFileStructureInfoService.GetFieldReferenceSpan(this.ActiveCaretBufferPosition);
			if (span != null)
			{
				HexBufferPoint point = new HexBufferPoint(this.Buffer, span.Value.Start);
				if (this.BufferLines.IsValidPosition(point))
				{
					this.ViewScroller.EnsureSpanVisible(new HexBufferSpan(this.Buffer, new HexSpan(span.Value.Start, 0UL)), HexSpanSelectionFlags.Selection, EnsureSpanVisibleOptions.ShowStart);
					this.Caret.MoveTo(point);
					this.Caret.EnsureVisible();
					this.Selection.Clear();
				}
			}
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00074A59 File Offset: 0x00072C59
		public override void SelectNestedFile()
		{
			this.SelectFileCore(this.hexBufferFileService.GetFile(this.ActiveCaretBufferPosition, true));
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00074A78 File Offset: 0x00072C78
		public override void SelectFile()
		{
			this.SelectFileCore(this.hexBufferFileService.GetFile(this.ActiveCaretBufferPosition, false));
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00074A97 File Offset: 0x00072C97
		private void SelectFileCore(HexBufferFile file)
		{
			if (file == null)
			{
				return;
			}
			this.SelectCore(file.Span);
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x00074AAC File Offset: 0x00072CAC
		public override void SelectStructure()
		{
			FileAndStructure? fileAndStructure;
			ComplexData structure = (this.hexBufferFileService.GetFileAndStructure(this.ActiveCaretBufferPosition) != null) ? fileAndStructure.GetValueOrDefault().Structure : null;
			if (structure == null)
			{
				return;
			}
			this.SelectCore(structure.Span.Span);
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00074B04 File Offset: 0x00072D04
		private void SelectCore(HexSpan selectionSpan)
		{
			selectionSpan = this.Filter(selectionSpan);
			HexBufferSpan span = new HexBufferSpan(this.Buffer, selectionSpan);
			this.Selection.Select(span, false, false);
			this.Caret.MoveTo((span.Length == 0) ? span.Start : (span.End - 1));
			this.Caret.EnsureVisible();
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x00074B7C File Offset: 0x00072D7C
		private HexSpan Filter(HexSpan span)
		{
			HexPosition start = span.Start;
			HexPosition end = span.End;
			if (start < this.BufferLines.StartPosition)
			{
				start = this.BufferLines.StartPosition;
			}
			if (end > this.BufferLines.EndPosition)
			{
				end = this.BufferLines.EndPosition;
			}
			return HexSpan.FromBounds(start, end);
		}

		// Token: 0x04000AD7 RID: 2775
		private const ulong htmlMaxTotalBytesToCopy = 1048576UL;

		// Token: 0x04000AD8 RID: 2776
		private const ulong textMaxTotalBytesToCopy = 10485760UL;

		// Token: 0x04000AD9 RID: 2777
		private const ulong bytesMaxTotalBytesToCopy = 10485760UL;

		// Token: 0x04000ADC RID: 2780
		private HexStructureInfoAggregator __hexStructureInfoAggregator;

		// Token: 0x04000ADD RID: 2781
		private HexFileStructureInfoService __hexFileStructureInfoService;

		// Token: 0x04000ADE RID: 2782
		private readonly HexHtmlBuilderService htmlBuilderService;

		// Token: 0x04000ADF RID: 2783
		private readonly HexBufferFileService hexBufferFileService;

		// Token: 0x04000AE0 RID: 2784
		private readonly Lazy<HexStructureInfoAggregatorFactory> hexStructureInfoAggregatorFactory;

		// Token: 0x04000AE1 RID: 2785
		private readonly Lazy<HexReferenceHandlerService> hexReferenceHandlerService;

		// Token: 0x04000AE2 RID: 2786
		private readonly Lazy<HexFileStructureInfoServiceFactory> hexFileStructureInfoServiceFactory;

		// Token: 0x04000AE3 RID: 2787
		private const string VS_COPY_FULL_LINE_DATA_FORMAT = "VisualStudioEditorOperationsLineCutCopyClipboardTag";

		// Token: 0x04000AE4 RID: 2788
		private const string VS_COPY_BOX_DATA_FORMAT = "MSDEVColumnSelect";

		// Token: 0x02000A28 RID: 2600
		private readonly struct SelectionInfo
		{
			// Token: 0x17001140 RID: 4416
			// (get) Token: 0x060041F3 RID: 16883 RVA: 0x000F693B File Offset: 0x000F4B3B
			public HexBufferPoint AnchorPoint { get; }

			// Token: 0x17001141 RID: 4417
			// (get) Token: 0x060041F4 RID: 16884 RVA: 0x000F6943 File Offset: 0x000F4B43
			public HexBufferPoint ActivePoint { get; }

			// Token: 0x17001142 RID: 4418
			// (get) Token: 0x060041F5 RID: 16885 RVA: 0x000F694B File Offset: 0x000F4B4B
			public HexBufferPoint CaretPosition { get; }

			// Token: 0x060041F6 RID: 16886 RVA: 0x000F6953 File Offset: 0x000F4B53
			public SelectionInfo(HexBufferPoint anchorPoint, HexBufferPoint activePoint, HexBufferPoint caretPosition)
			{
				this.AnchorPoint = anchorPoint;
				this.ActivePoint = activePoint;
				this.CaretPosition = caretPosition;
			}
		}
	}
}
