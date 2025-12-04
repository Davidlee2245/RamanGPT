using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042A RID: 1066
	internal sealed class HexCaretImpl : HexCaret
	{
		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x00092C96 File Offset: 0x00090E96
		public override bool IsValuesCaretPresent
		{
			get
			{
				return this.hexCaretLayer.IsValuesCaretPresent;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x00092CA3 File Offset: 0x00090EA3
		public override bool IsAsciiCaretPresent
		{
			get
			{
				return this.hexCaretLayer.IsAsciiCaretPresent;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x00092CB0 File Offset: 0x00090EB0
		public override double ValuesTop
		{
			get
			{
				return this.hexCaretLayer.ValuesTop;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x00092CBD File Offset: 0x00090EBD
		public override double ValuesBottom
		{
			get
			{
				return this.hexCaretLayer.ValuesBottom;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x00092CCA File Offset: 0x00090ECA
		public override double ValuesLeft
		{
			get
			{
				return this.hexCaretLayer.ValuesLeft;
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x0600236E RID: 9070 RVA: 0x00092CD7 File Offset: 0x00090ED7
		public override double ValuesRight
		{
			get
			{
				return this.hexCaretLayer.ValuesRight;
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x00092CE4 File Offset: 0x00090EE4
		public override double ValuesWidth
		{
			get
			{
				return this.hexCaretLayer.ValuesWidth;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x00092CF1 File Offset: 0x00090EF1
		public override double ValuesHeight
		{
			get
			{
				return this.hexCaretLayer.ValuesHeight;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x00092CFE File Offset: 0x00090EFE
		public override double AsciiTop
		{
			get
			{
				return this.hexCaretLayer.AsciiTop;
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06002372 RID: 9074 RVA: 0x00092D0B File Offset: 0x00090F0B
		public override double AsciiBottom
		{
			get
			{
				return this.hexCaretLayer.AsciiBottom;
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x00092D18 File Offset: 0x00090F18
		public override double AsciiLeft
		{
			get
			{
				return this.hexCaretLayer.AsciiLeft;
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06002374 RID: 9076 RVA: 0x00092D25 File Offset: 0x00090F25
		public override double AsciiRight
		{
			get
			{
				return this.hexCaretLayer.AsciiRight;
			}
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x00092D32 File Offset: 0x00090F32
		public override double AsciiWidth
		{
			get
			{
				return this.hexCaretLayer.AsciiWidth;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06002376 RID: 9078 RVA: 0x00092D3F File Offset: 0x00090F3F
		public override double AsciiHeight
		{
			get
			{
				return this.hexCaretLayer.AsciiHeight;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x00092D4C File Offset: 0x00090F4C
		public override bool OverwriteMode
		{
			get
			{
				return this.hexCaretLayer.OverwriteMode;
			}
		}

		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06002378 RID: 9080 RVA: 0x00092D59 File Offset: 0x00090F59
		public override HexViewLine ContainingHexViewLine
		{
			get
			{
				return this.GetLine(this.currentPosition);
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x00092D67 File Offset: 0x00090F67
		internal HexColumnPosition CurrentPosition
		{
			get
			{
				return this.currentPosition;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x00092D6F File Offset: 0x00090F6F
		// (set) Token: 0x0600237B RID: 9083 RVA: 0x00092D7C File Offset: 0x00090F7C
		public override bool IsHidden
		{
			get
			{
				return this.hexCaretLayer.IsHidden;
			}
			set
			{
				this.hexCaretLayer.IsHidden = value;
			}
		}

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x0600237C RID: 9084 RVA: 0x00092D8C File Offset: 0x00090F8C
		// (remove) Token: 0x0600237D RID: 9085 RVA: 0x00092DC4 File Offset: 0x00090FC4
		public override event EventHandler<HexCaretPositionChangedEventArgs> PositionChanged;

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x00092DF9 File Offset: 0x00090FF9
		public override HexCaretPosition Position
		{
			get
			{
				return new HexCaretPosition(this.currentPosition);
			}
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x00092E08 File Offset: 0x00091008
		public HexCaretImpl(WpfHexView hexView, HexAdornmentLayer caretLayer, IClassificationFormatMap classificationFormatMap, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			if (caretLayer == null)
			{
				throw new ArgumentNullException("caretLayer");
			}
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			this.imeState = new HexCaretImpl.ImeState();
			this.preferredXCoordinate = 0.0;
			this.__preferredYCoordinate = 0.0;
			hexView.Options.OptionChanged += this.Options_OptionChanged;
			hexView.VisualElement.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_GotKeyboardFocus), true);
			hexView.VisualElement.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_LostKeyboardFocus), true);
			hexView.LayoutChanged += this.HexView_LayoutChanged;
			hexView.BufferLinesChanged += this.HexView_BufferLinesChanged;
			hexView.ZoomLevelChanged += this.HexView_ZoomLevelChanged;
			this.hexCaretLayer = new HexCaretLayer(this, caretLayer, classificationFormatMap, classificationTypeRegistryService);
			InputMethod.SetIsInputMethodSuspended(hexView.VisualElement, true);
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x00092F28 File Offset: 0x00091128
		internal void Initialize()
		{
			this.SetPositionCore(new HexColumnPosition(HexColumnType.Values, new HexCellPosition(HexColumnType.Values, this.hexView.BufferLines.BufferSpan.Start, 0), new HexCellPosition(HexColumnType.Ascii, this.hexView.BufferLines.BufferSpan.Start, 0)));
			this.OnBufferLinesChanged();
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x00092F85 File Offset: 0x00091185
		private void HexView_BufferLinesChanged(object sender, BufferLinesChangedEventArgs e)
		{
			this.OnBufferLinesChanged();
			this.savePreferredCoordinates = true;
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x00092F94 File Offset: 0x00091194
		private void OnBufferLinesChanged()
		{
			HexBufferLineFormatter bufferLines = this.hexView.BufferLines;
			this.hexCaretLayer.IsValuesCaretPresent = bufferLines.ShowValues;
			this.hexCaretLayer.IsAsciiCaretPresent = bufferLines.ShowAscii;
			this.SetPositionCore(this.GetUpdatedCaretPosition());
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x00092FDC File Offset: 0x000911DC
		private HexColumnPosition GetUpdatedCaretPosition()
		{
			HexBufferLineFormatter bufferLines = this.hexView.BufferLines;
			if ((!this.IsValuesCaretPresent && !this.IsAsciiCaretPresent) || bufferLines.BufferSpan.Length == 0)
			{
				return new HexColumnPosition(HexColumnType.Values, new HexCellPosition(HexColumnType.Values, this.hexView.BufferLines.BufferStart, 0), new HexCellPosition(HexColumnType.Ascii, this.hexView.BufferLines.BufferStart, 0));
			}
			HexColumnType activeColumn = this.currentPosition.ActiveColumn;
			HexCellPosition valuePosition = this.currentPosition.ValuePosition;
			HexCellPosition asciiPosition = this.currentPosition.AsciiPosition;
			HexBufferPoint bufferPosition = asciiPosition.BufferPosition;
			if (bufferPosition.IsDefault)
			{
				bufferPosition = valuePosition.BufferPosition;
			}
			if (bufferPosition.IsDefault)
			{
				bufferPosition = bufferLines.BufferStart;
			}
			if (bufferPosition < bufferLines.BufferStart)
			{
				bufferPosition = bufferLines.BufferStart;
			}
			else if (bufferPosition > bufferLines.BufferEnd)
			{
				bufferPosition = bufferLines.BufferEnd;
			}
			if (bufferPosition >= HexPosition.MaxEndPosition)
			{
				bufferPosition = new HexBufferPoint(bufferLines.Buffer, HexPosition.MaxEndPosition - 1);
			}
			HexBufferLine lineFromPosition = bufferLines.GetLineFromPosition(bufferPosition);
			HexCell valueCell = lineFromPosition.ValueCells.GetCell(bufferPosition);
			HexCell asciiCell = lineFromPosition.AsciiCells.GetCell(bufferPosition);
			switch (activeColumn)
			{
			case HexColumnType.Values:
				if (valueCell == null)
				{
					activeColumn = HexColumnType.Ascii;
					goto IL_174;
				}
				goto IL_174;
			case HexColumnType.Ascii:
				if (asciiCell == null)
				{
					activeColumn = HexColumnType.Values;
					goto IL_174;
				}
				goto IL_174;
			}
			throw new InvalidOperationException();
			IL_174:
			HexCellPosition newValuePosition;
			if (valueCell == null)
			{
				newValuePosition = new HexCellPosition(HexColumnType.Values, this.hexView.BufferLines.BufferStart, 0);
			}
			else
			{
				newValuePosition = new HexCellPosition(HexColumnType.Values, valueCell.BufferStart, 0);
			}
			HexCellPosition newAsciiPosition;
			if (asciiCell == null)
			{
				newAsciiPosition = new HexCellPosition(HexColumnType.Ascii, this.hexView.BufferLines.BufferStart, 0);
			}
			else
			{
				newAsciiPosition = new HexCellPosition(HexColumnType.Ascii, (valueCell != null) ? valueCell.BufferStart : asciiCell.BufferStart, 0);
			}
			if (HexCaretImpl.CanReUse(valuePosition, newValuePosition, valueCell) && HexCaretImpl.CanReUse(asciiPosition, newAsciiPosition, asciiCell))
			{
				return this.currentPosition;
			}
			return new HexColumnPosition(activeColumn, newValuePosition, newAsciiPosition);
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000931F4 File Offset: 0x000913F4
		private static bool CanReUse(HexCellPosition oldPos, HexCellPosition newPos, HexCell cell)
		{
			if (oldPos.IsDefault)
			{
				return false;
			}
			if (oldPos.IsDefault != newPos.IsDefault)
			{
				return false;
			}
			if (cell == null)
			{
				return newPos.IsDefault;
			}
			return cell.BufferSpan.Contains(oldPos.BufferPosition);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x0009323E File Offset: 0x0009143E
		private void HexView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			this.savePreferredCoordinates = true;
		}

		// Token: 0x06002386 RID: 9094 RVA: 0x00093247 File Offset: 0x00091447
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.hexCaretLayer.OnLayoutChanged(e);
			if (this.savePreferredCoordinates)
			{
				this.savePreferredCoordinates = false;
				this.SavePreferredXCoordinate();
				this.SavePreferredYCoordinate();
			}
			if (this.imeState.CompositionStarted)
			{
				this.MoveImeCompositionWindow();
			}
		}

		// Token: 0x06002387 RID: 9095 RVA: 0x00093283 File Offset: 0x00091483
		private void VisualElement_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.InitializeIME();
		}

		// Token: 0x06002388 RID: 9096 RVA: 0x0009328B File Offset: 0x0009148B
		private void VisualElement_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.StopIME(true);
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x00093294 File Offset: 0x00091494
		private void CancelCompositionString()
		{
			if (this.imeState.Context == IntPtr.Zero)
			{
				return;
			}
			HexCaretImpl.ImeState.ImmNotifyIME(this.imeState.Context, 21U, 4U, 0U);
		}

		// Token: 0x0600238A RID: 9098 RVA: 0x000932C4 File Offset: 0x000914C4
		private void InitializeIME()
		{
			if (this.imeState.HwndSource != null)
			{
				return;
			}
			this.imeState.HwndSource = (PresentationSource.FromVisual(this.hexView.VisualElement) as HwndSource);
			if (this.imeState.HwndSource == null)
			{
				return;
			}
			if (this.hexView.Buffer.IsReadOnly || this.hexView.Options.DoesViewProhibitUserInput())
			{
				this.imeState.Context = IntPtr.Zero;
				this.imeState.HWND = IntPtr.Zero;
			}
			else
			{
				this.imeState.HWND = HexCaretImpl.ImeState.ImmGetDefaultIMEWnd(IntPtr.Zero);
				this.imeState.Context = HexCaretImpl.ImeState.ImmGetContext(this.imeState.HWND);
			}
			this.imeState.OldContext = HexCaretImpl.ImeState.ImmAssociateContext(this.imeState.HwndSource.Handle, this.imeState.Context);
			this.imeState.HwndSource.AddHook(new HwndSourceHook(this.WndProc));
			HexCaretImpl.TfThreadMgrHelper.SetFocus();
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x000933D0 File Offset: 0x000915D0
		private void StopIME(bool cancelCompositionString)
		{
			if (this.imeState.HwndSource == null)
			{
				return;
			}
			if (cancelCompositionString)
			{
				this.CancelCompositionString();
			}
			HexCaretImpl.ImeState.ImmAssociateContext(this.imeState.HwndSource.Handle, this.imeState.OldContext);
			HexCaretImpl.ImeState.ImmReleaseContext(this.imeState.HWND, this.imeState.Context);
			this.imeState.HwndSource.RemoveHook(new HwndSourceHook(this.WndProc));
			this.imeState.Clear();
			this.hexCaretLayer.SetImeStarted(false);
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x00093464 File Offset: 0x00091664
		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
		{
			if (this.hexView.IsClosed)
			{
				return IntPtr.Zero;
			}
			if (msg == 271)
			{
				this.MoveImeCompositionWindow();
				return IntPtr.Zero;
			}
			if (msg == 269)
			{
				this.imeState.CompositionStarted = true;
				this.EnsureVisible();
				this.hexCaretLayer.SetImeStarted(true);
				this.MoveImeCompositionWindow();
				return IntPtr.Zero;
			}
			if (msg == 270)
			{
				this.imeState.CompositionStarted = false;
				this.hexCaretLayer.SetImeStarted(false);
				return IntPtr.Zero;
			}
			return IntPtr.Zero;
		}

		// Token: 0x0600238D RID: 9101 RVA: 0x000934F8 File Offset: 0x000916F8
		private static int? GetLinePosition(HexBufferLine line, HexColumnPosition position)
		{
			switch (position.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexCell cell = line.ValueCells.GetCell(position.ActivePosition.BufferPosition);
				int? num = (cell != null) ? new int?(cell.CellSpan.Start) : null;
				int cellPosition = position.ActivePosition.CellPosition;
				if (num == null)
				{
					return null;
				}
				return new int?(num.GetValueOrDefault() + cellPosition);
			}
			case HexColumnType.Ascii:
			{
				HexCell cell2 = line.AsciiCells.GetCell(position.ActivePosition.BufferPosition);
				int? num = (cell2 != null) ? new int?(cell2.CellSpan.Start) : null;
				int cellPosition = position.ActivePosition.CellPosition;
				if (num == null)
				{
					return null;
				}
				return new int?(num.GetValueOrDefault() + cellPosition);
			}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600238E RID: 9102 RVA: 0x00093618 File Offset: 0x00091818
		private void MoveImeCompositionWindow()
		{
			if (!this.IsValuesCaretPresent && !this.IsAsciiCaretPresent)
			{
				return;
			}
			if (this.imeState.Context == IntPtr.Zero)
			{
				return;
			}
			HexViewLine line = this.ContainingHexViewLine;
			if (line.VisibilityState == VisibilityState.Unattached)
			{
				return;
			}
			int? linePos = HexCaretImpl.GetLinePosition(line.BufferLine, this.currentPosition);
			if (linePos == null)
			{
				return;
			}
			TextBounds charBounds = line.GetExtendedCharacterBounds(linePos.Value);
			HexCaretImpl.ImeState.COMPOSITIONFORM compForm = default(HexCaretImpl.ImeState.COMPOSITIONFORM);
			compForm.dwStyle = 0;
			Visual rootVisual = this.imeState.HwndSource.RootVisual;
			GeneralTransform generalTransform = null;
			if (rootVisual != null && rootVisual.IsAncestorOf(this.hexView.VisualElement))
			{
				generalTransform = this.hexView.VisualElement.TransformToAncestor(rootVisual);
			}
			HwndTarget compTarget = this.imeState.HwndSource.CompositionTarget;
			if (generalTransform != null && compTarget != null)
			{
				Matrix transform = compTarget.TransformToDevice;
				compForm.dwStyle = 32;
				Point caretPoint = transform.Transform(generalTransform.Transform(new Point(charBounds.Left - this.hexView.ViewportLeft, charBounds.TextTop - this.hexView.ViewportTop)));
				Point viewPointTop = transform.Transform(generalTransform.Transform(new Point(0.0, 0.0)));
				Point viewPointBottom = transform.Transform(generalTransform.Transform(new Point(this.hexView.ViewportWidth, this.hexView.ViewportHeight)));
				compForm.ptCurrentPos = new HexCaretImpl.ImeState.POINT(Math.Max(0, (int)caretPoint.X), Math.Max(0, (int)caretPoint.Y));
				compForm.rcArea = new HexCaretImpl.ImeState.RECT(Math.Max(0, (int)viewPointTop.X), Math.Max(0, (int)viewPointTop.Y), Math.Max(0, (int)viewPointBottom.X), Math.Max(0, (int)viewPointBottom.Y));
			}
			HexCaretImpl.ImeState.ImmSetCompositionWindow(this.imeState.Context, ref compForm);
		}

		// Token: 0x0600238F RID: 9103 RVA: 0x00093817 File Offset: 0x00091A17
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexView/ProhibitUserInput")
			{
				this.StopIME(false);
				this.InitializeIME();
			}
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x00093838 File Offset: 0x00091A38
		private void SetPositionCore(HexColumnPosition position)
		{
			position = this.Filter(position);
			if (this.currentPosition != position)
			{
				this.currentPosition = position;
				this.hexCaretLayer.ActiveColumn = this.currentPosition.ActiveColumn;
				this.hexCaretLayer.CaretPositionChanged();
				if (this.imeState.CompositionStarted)
				{
					this.MoveImeCompositionWindow();
				}
			}
		}

		// Token: 0x06002391 RID: 9105 RVA: 0x00093897 File Offset: 0x00091A97
		private HexColumnPosition Filter(HexColumnPosition position)
		{
			return new HexColumnPosition(position.ActiveColumn, this.Filter(position.ValuePosition), this.Filter(position.AsciiPosition));
		}

		// Token: 0x06002392 RID: 9106 RVA: 0x000938BF File Offset: 0x00091ABF
		private HexCellPosition Filter(HexCellPosition position)
		{
			return new HexCellPosition(position.Column, this.hexView.BufferLines.FilterAndVerify(position.BufferPosition), position.CellPosition);
		}

		// Token: 0x06002393 RID: 9107 RVA: 0x000938EC File Offset: 0x00091AEC
		private void SetExplicitPosition(HexColumnPosition position)
		{
			HexCaretPosition oldPos = this.Position;
			this.SetPositionCore(position);
			HexCaretPosition newPos = this.Position;
			if (oldPos != newPos)
			{
				EventHandler<HexCaretPositionChangedEventArgs> positionChanged = this.PositionChanged;
				if (positionChanged == null)
				{
					return;
				}
				positionChanged(this, new HexCaretPositionChangedEventArgs(this.hexView, oldPos, newPos));
			}
		}

		// Token: 0x06002394 RID: 9108 RVA: 0x00093938 File Offset: 0x00091B38
		public override HexCaretPosition ToggleActiveColumn()
		{
			if (!this.IsValuesCaretPresent || !this.IsAsciiCaretPresent)
			{
				return this.Position;
			}
			return base.MoveTo(new HexColumnPosition(HexCaretImpl.Toggle(this.currentPosition.ActiveColumn), this.currentPosition.ValuePosition, this.currentPosition.AsciiPosition));
		}

		// Token: 0x06002395 RID: 9109 RVA: 0x0009398D File Offset: 0x00091B8D
		private static HexColumnType Toggle(HexColumnType column)
		{
			switch (column)
			{
			case HexColumnType.Values:
				return HexColumnType.Ascii;
			case HexColumnType.Ascii:
				return HexColumnType.Values;
			}
			throw new ArgumentOutOfRangeException("column");
		}

		// Token: 0x06002396 RID: 9110 RVA: 0x000939B4 File Offset: 0x00091BB4
		public override void EnsureVisible()
		{
			if (!this.IsValuesCaretPresent && !this.IsAsciiCaretPresent)
			{
				return;
			}
			HexViewLine line = this.ContainingHexViewLine;
			if (line.VisibilityState != VisibilityState.FullyVisible)
			{
				HexViewLineCollection hexViewLines = this.hexView.HexViewLines;
				HexViewLine firstVisibleLine = (hexViewLines != null) ? hexViewLines.FirstVisibleLine : null;
				ViewRelativePosition relativeTo;
				if (firstVisibleLine == null || !firstVisibleLine.IsVisible())
				{
					relativeTo = ViewRelativePosition.Top;
				}
				else if (line.BufferStart <= firstVisibleLine.BufferStart)
				{
					relativeTo = ViewRelativePosition.Top;
				}
				else
				{
					relativeTo = ViewRelativePosition.Bottom;
				}
				this.hexView.DisplayHexLineContainingBufferPosition(line.BufferStart, 0.0, relativeTo);
			}
			double width;
			switch (this.currentPosition.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				double left = this.hexCaretLayer.ValuesLeft;
				double right = this.hexCaretLayer.ValuesRight;
				width = this.hexCaretLayer.ValuesWidth;
				goto IL_F8;
			}
			case HexColumnType.Ascii:
			{
				double left = this.hexCaretLayer.AsciiLeft;
				double right = this.hexCaretLayer.AsciiRight;
				width = this.hexCaretLayer.AsciiWidth;
				goto IL_F8;
			}
			}
			throw new InvalidOperationException();
			IL_F8:
			double availWidth = Math.Max(0.0, this.hexView.ViewportWidth - width);
			double extraScroll;
			if (availWidth >= 200.0)
			{
				extraScroll = 200.0;
			}
			else
			{
				extraScroll = availWidth / 2.0;
			}
			if (this.hexView.ViewportWidth != 0.0)
			{
				double left;
				if (left < this.hexView.ViewportLeft)
				{
					this.hexView.ViewportLeft = left - extraScroll;
					return;
				}
				double right;
				if (right > this.hexView.ViewportRight)
				{
					this.hexView.ViewportLeft = right + extraScroll - this.hexView.ViewportWidth;
				}
			}
		}

		// Token: 0x06002397 RID: 9111 RVA: 0x00093B5B File Offset: 0x00091D5B
		public override HexCaretPosition MoveTo(HexViewLine hexLine)
		{
			return this.MoveTo(hexLine, this.preferredXCoordinate, HexMoveToFlags.None, true);
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x00093B6C File Offset: 0x00091D6C
		public override HexCaretPosition MoveTo(HexViewLine hexLine, HexMoveToFlags flags)
		{
			return this.MoveTo(hexLine, this.preferredXCoordinate, flags, true);
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x00093B7D File Offset: 0x00091D7D
		public override HexCaretPosition MoveTo(HexViewLine hexLine, double xCoordinate)
		{
			return this.MoveTo(hexLine, xCoordinate, HexMoveToFlags.CaptureHorizontalPosition, true);
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x00093B89 File Offset: 0x00091D89
		public override HexCaretPosition MoveTo(HexViewLine hexLine, double xCoordinate, HexMoveToFlags flags)
		{
			return this.MoveTo(hexLine, xCoordinate, flags, true);
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x00093B98 File Offset: 0x00091D98
		private HexCaretPosition MoveTo(HexViewLine hexLine, double xCoordinate, HexMoveToFlags flags, bool captureVerticalPosition)
		{
			if (hexLine == null)
			{
				throw new ArgumentNullException("hexLine");
			}
			if (hexLine.BufferLine.LineProvider != this.hexView.BufferLines)
			{
				throw new ArgumentException();
			}
			int linePosition = ((flags & HexMoveToFlags.InsertionPosition) != HexMoveToFlags.None) ? hexLine.GetInsertionLinePositionFromXCoordinate(xCoordinate) : hexLine.GetVirtualLinePositionFromXCoordinate(xCoordinate);
			HexLinePositionInfo posInfo = hexLine.BufferLine.GetLinePositionInfo(linePosition);
			if (posInfo.IsValueCellSeparator)
			{
				HexLinePositionInfo posInfo2 = hexLine.BufferLine.GetLinePositionInfo(hexLine.GetInsertionLinePositionFromXCoordinate(xCoordinate));
				if (posInfo2.IsValueCell)
				{
					posInfo = posInfo2;
				}
			}
			HexCellPosition? closestPos = hexLine.BufferLine.GetClosestCellPosition(posInfo, true);
			if (closestPos == null)
			{
				closestPos = new HexCellPosition?(new HexCellPosition(this.currentPosition.ActiveColumn, hexLine.BufferStart, 0));
			}
			this.SetExplicitPosition(this.CreateColumnPosition(closestPos.Value));
			if ((flags & HexMoveToFlags.CaptureHorizontalPosition) != HexMoveToFlags.None)
			{
				this.SavePreferredXCoordinate();
			}
			if (captureVerticalPosition)
			{
				this.SavePreferredYCoordinate();
			}
			return this.Position;
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x00093C80 File Offset: 0x00091E80
		private HexColumnPosition CreateColumnPosition(HexCellPosition position)
		{
			switch (position.Column)
			{
			case HexColumnType.Values:
			{
				HexCellPosition asciiPosition = new HexCellPosition(HexColumnType.Ascii, position.BufferPosition, 0);
				return new HexColumnPosition(position.Column, position, asciiPosition);
			}
			case HexColumnType.Ascii:
			{
				HexCellPosition valuesPosition = this.CreateValuesCellPosition(position.BufferPosition);
				return new HexColumnPosition(position.Column, valuesPosition, position);
			}
			}
			throw new ArgumentOutOfRangeException("position");
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x00093CF0 File Offset: 0x00091EF0
		private HexCellPosition CreateValuesCellPosition(HexBufferPoint position)
		{
			HexCell cell = this.hexView.BufferLines.GetLineFromPosition(position).ValueCells.GetCell(position);
			if (cell == null)
			{
				return new HexCellPosition(HexColumnType.Values, position, 0);
			}
			return new HexCellPosition(HexColumnType.Values, cell.BufferStart, 0);
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x00093D38 File Offset: 0x00091F38
		public override HexCaretPosition MoveTo(HexColumnType column, HexBufferPoint position, HexMoveToFlags flags)
		{
			if (column != HexColumnType.Values && column != HexColumnType.Ascii)
			{
				throw new ArgumentOutOfRangeException("column");
			}
			if (position.IsDefault)
			{
				throw new ArgumentException();
			}
			if (!this.hexView.BufferLines.IsValidPosition(position))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			HexCellPosition cellPos = (column == HexColumnType.Values) ? this.CreateValuesCellPosition(position) : new HexCellPosition(column, position, 0);
			HexColumnPosition colPos = this.CreateColumnPosition(cellPos);
			return this.MoveTo(colPos, flags);
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x00093DAC File Offset: 0x00091FAC
		public override HexCaretPosition MoveTo(HexCellPosition position, HexMoveToFlags flags)
		{
			if (position.IsDefault)
			{
				throw new ArgumentException();
			}
			if (!this.hexView.BufferLines.IsValidPosition(position.BufferPosition))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			HexColumnPosition colPos = this.CreateColumnPosition(position);
			return this.MoveTo(colPos, flags);
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x00093DFC File Offset: 0x00091FFC
		public override HexCaretPosition MoveTo(HexColumnPosition position, HexMoveToFlags flags)
		{
			if (position.IsDefault)
			{
				throw new ArgumentException();
			}
			if (!this.hexView.BufferLines.IsValidPosition(position.ValuePosition.BufferPosition))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (!this.hexView.BufferLines.IsValidPosition(position.AsciiPosition.BufferPosition))
			{
				throw new ArgumentOutOfRangeException("position");
			}
			this.SetExplicitPosition(position);
			if ((flags & HexMoveToFlags.CaptureHorizontalPosition) != HexMoveToFlags.None)
			{
				this.SavePreferredXCoordinate();
			}
			this.SavePreferredYCoordinate();
			return this.Position;
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x00093E90 File Offset: 0x00092090
		public override HexCaretPosition MoveToNextCaretPosition()
		{
			if (!this.IsValuesCaretPresent && !this.IsAsciiCaretPresent)
			{
				return this.Position;
			}
			HexCellPosition position = this.currentPosition.ActivePosition;
			HexBufferPoint bufferPosition = position.BufferPosition;
			int cellPosition = position.CellPosition;
			HexBufferLine line = this.hexView.BufferLines.GetLineFromPosition(bufferPosition);
			switch (this.currentPosition.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexCell cell = line.ValueCells.GetCell(bufferPosition);
				if (cell == null)
				{
					return this.Position;
				}
				cellPosition++;
				if (cellPosition < cell.CellSpan.Length)
				{
					return base.MoveTo(new HexCellPosition(position.Column, position.BufferPosition, cellPosition));
				}
				HexBufferPoint nextBufferPosition = cell.BufferEnd;
				if (!this.hexView.BufferLines.IsValidPosition(nextBufferPosition) || nextBufferPosition == this.hexView.BufferLines.BufferEnd)
				{
					return this.Position;
				}
				return base.MoveTo(new HexCellPosition(position.Column, nextBufferPosition, 0));
			}
			case HexColumnType.Ascii:
			{
				HexCell cell = line.AsciiCells.GetCell(bufferPosition);
				if (cell == null)
				{
					return this.Position;
				}
				cellPosition++;
				if (cellPosition < cell.CellSpan.Length)
				{
					return base.MoveTo(new HexCellPosition(position.Column, position.BufferPosition, cellPosition));
				}
				HexBufferPoint nextBufferPosition = cell.BufferEnd;
				if (!this.hexView.BufferLines.IsValidPosition(nextBufferPosition) || nextBufferPosition == this.hexView.BufferLines.BufferEnd)
				{
					return this.Position;
				}
				return base.MoveTo(new HexCellPosition(position.Column, nextBufferPosition, 0));
			}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060023A2 RID: 9122 RVA: 0x00094050 File Offset: 0x00092250
		private HexCellPosition CreateValuePositionLastCellCharacter(HexBufferPoint position)
		{
			HexCell cell = this.hexView.BufferLines.GetLineFromPosition(position).ValueCells.GetCell(position);
			if (cell == null)
			{
				return new HexCellPosition(HexColumnType.Values, position, 0);
			}
			return new HexCellPosition(HexColumnType.Values, position, cell.CellSpan.Length - 1);
		}

		// Token: 0x060023A3 RID: 9123 RVA: 0x000940A0 File Offset: 0x000922A0
		public override HexCaretPosition MoveToPreviousCaretPosition()
		{
			if (!this.IsValuesCaretPresent && !this.IsAsciiCaretPresent)
			{
				return this.Position;
			}
			HexCellPosition position = this.currentPosition.ActivePosition;
			HexBufferPoint bufferPosition = position.BufferPosition;
			int cellPosition = position.CellPosition;
			HexBufferLine line = this.hexView.BufferLines.GetLineFromPosition(bufferPosition);
			switch (this.currentPosition.ActiveColumn)
			{
			case HexColumnType.Values:
			{
				HexCell cell = line.ValueCells.GetCell(bufferPosition);
				if (cell == null)
				{
					return this.Position;
				}
				cellPosition--;
				if (cellPosition >= 0)
				{
					return base.MoveTo(new HexCellPosition(position.Column, position.BufferPosition, cellPosition));
				}
				if (cell.BufferStart.Position == 0)
				{
					return this.Position;
				}
				HexBufferPoint previousBufferPosition = cell.BufferStart - 1;
				if (!this.hexView.BufferLines.IsValidPosition(previousBufferPosition))
				{
					return this.Position;
				}
				return base.MoveTo(this.CreateValuePositionLastCellCharacter(previousBufferPosition));
			}
			case HexColumnType.Ascii:
			{
				HexCell cell = line.AsciiCells.GetCell(bufferPosition);
				if (cell == null)
				{
					return this.Position;
				}
				cellPosition--;
				if (cellPosition >= 0)
				{
					return base.MoveTo(new HexCellPosition(position.Column, position.BufferPosition, cellPosition));
				}
				if (cell.BufferStart.Position == 0)
				{
					return this.Position;
				}
				HexBufferPoint previousBufferPosition = cell.BufferStart - 1;
				if (!this.hexView.BufferLines.IsValidPosition(previousBufferPosition))
				{
					return this.Position;
				}
				return base.MoveTo(new HexCellPosition(position.Column, previousBufferPosition, 0));
			}
			}
			throw new InvalidOperationException();
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x00094267 File Offset: 0x00092467
		private double PreferredYCoordinate
		{
			get
			{
				return Math.Min(this.__preferredYCoordinate, this.hexView.ViewportHeight) + this.hexView.ViewportTop;
			}
		}

		// Token: 0x060023A5 RID: 9125 RVA: 0x0009428C File Offset: 0x0009248C
		private HexViewLine GetVisibleCaretLine()
		{
			if (this.hexView.HexViewLines == null)
			{
				return null;
			}
			HexViewLine line = this.ContainingHexViewLine;
			if (line.IsVisible())
			{
				return line;
			}
			HexViewLine firstVisLine = this.hexView.HexViewLines.FirstVisibleLine;
			if (line.BufferStart <= firstVisLine.BufferStart)
			{
				return this.hexView.HexViewLines.FirstOrDefault((HexViewLine a) => a.IsVisible());
			}
			return this.hexView.HexViewLines.LastOrDefault((HexViewLine a) => a.IsVisible());
		}

		// Token: 0x060023A6 RID: 9126 RVA: 0x0009433C File Offset: 0x0009253C
		private void SavePreferredXCoordinate()
		{
			this.preferredXCoordinate = ((this.currentPosition.ActiveColumn == HexColumnType.Values) ? ((this.ValuesLeft + this.ValuesRight) / 2.0) : ((this.AsciiLeft + this.AsciiRight) / 2.0));
			if (double.IsNaN(this.preferredXCoordinate) || this.preferredXCoordinate < 0.0 || this.preferredXCoordinate > 100000000.0)
			{
				this.preferredXCoordinate = 0.0;
			}
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x000943CC File Offset: 0x000925CC
		private void SavePreferredYCoordinate()
		{
			HexViewLine line = this.GetVisibleCaretLine();
			if (line != null)
			{
				this.__preferredYCoordinate = (line.Top + line.Bottom) / 2.0 - this.hexView.ViewportTop;
				return;
			}
			this.__preferredYCoordinate = 0.0;
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x0009441C File Offset: 0x0009261C
		public override HexCaretPosition MoveToPreferredCoordinates()
		{
			HexViewLine textLine = this.hexView.HexViewLines.GetHexViewLineContainingYCoordinate(this.PreferredYCoordinate);
			if (textLine == null || !textLine.IsVisible())
			{
				textLine = ((this.PreferredYCoordinate <= this.hexView.ViewportTop) ? this.hexView.HexViewLines.FirstVisibleLine : this.hexView.HexViewLines.LastVisibleLine);
			}
			return this.MoveTo(textLine, this.preferredXCoordinate, HexMoveToFlags.None, false);
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x00094490 File Offset: 0x00092690
		private HexViewLine GetLine(HexColumnPosition position)
		{
			return this.hexView.GetHexViewLineContainingBufferPosition(position.ActivePosition.BufferPosition);
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000944B8 File Offset: 0x000926B8
		internal void Dispose()
		{
			this.StopIME(true);
			this.hexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.hexView.VisualElement.GotKeyboardFocus -= this.VisualElement_GotKeyboardFocus;
			this.hexView.VisualElement.LostKeyboardFocus -= this.VisualElement_LostKeyboardFocus;
			this.hexView.LayoutChanged -= this.HexView_LayoutChanged;
			this.hexView.BufferLinesChanged -= this.HexView_BufferLinesChanged;
			this.hexView.ZoomLevelChanged -= this.HexView_ZoomLevelChanged;
			this.hexCaretLayer.Dispose();
		}

		// Token: 0x04000DBE RID: 3518
		private HexColumnPosition currentPosition;

		// Token: 0x04000DBF RID: 3519
		private readonly WpfHexView hexView;

		// Token: 0x04000DC0 RID: 3520
		private readonly HexCaretLayer hexCaretLayer;

		// Token: 0x04000DC1 RID: 3521
		private readonly HexCaretImpl.ImeState imeState;

		// Token: 0x04000DC2 RID: 3522
		private double preferredXCoordinate;

		// Token: 0x04000DC3 RID: 3523
		private bool savePreferredCoordinates;

		// Token: 0x04000DC4 RID: 3524
		private double __preferredYCoordinate;

		// Token: 0x02000A88 RID: 2696
		private static class TfThreadMgrHelper
		{
			// Token: 0x060043A9 RID: 17321
			[DllImport("msctf")]
			private static extern int TF_CreateThreadMgr(out HexCaretImpl.TfThreadMgrHelper.ITfThreadMgr pptim);

			// Token: 0x060043AA RID: 17322 RVA: 0x000FC6E0 File Offset: 0x000FA8E0
			public static void SetFocus()
			{
				if (!HexCaretImpl.TfThreadMgrHelper.initd)
				{
					HexCaretImpl.TfThreadMgrHelper.initd = true;
					HexCaretImpl.TfThreadMgrHelper.TF_CreateThreadMgr(out HexCaretImpl.TfThreadMgrHelper.tfThreadMgr);
				}
				HexCaretImpl.TfThreadMgrHelper.ITfThreadMgr tfThreadMgr = HexCaretImpl.TfThreadMgrHelper.tfThreadMgr;
				if (tfThreadMgr == null)
				{
					return;
				}
				tfThreadMgr.SetFocus(IntPtr.Zero);
			}

			// Token: 0x04001DB3 RID: 7603
			private static bool initd;

			// Token: 0x04001DB4 RID: 7604
			private static HexCaretImpl.TfThreadMgrHelper.ITfThreadMgr tfThreadMgr;

			// Token: 0x02000C82 RID: 3202
			[Guid("AA80E801-2021-11D2-93E0-0060B067B86E")]
			[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
			[ComImport]
			private interface ITfThreadMgr
			{
				// Token: 0x06004D1D RID: 19741
				void _VtblGap0_5();

				// Token: 0x06004D1E RID: 19742
				[PreserveSig]
				int SetFocus(IntPtr pdimFocus);
			}
		}

		// Token: 0x02000A89 RID: 2697
		private sealed class ImeState
		{
			// Token: 0x060043AB RID: 17323
			[DllImport("imm32")]
			public static extern IntPtr ImmGetDefaultIMEWnd(IntPtr hWnd);

			// Token: 0x060043AC RID: 17324
			[DllImport("imm32")]
			public static extern IntPtr ImmGetContext(IntPtr hWnd);

			// Token: 0x060043AD RID: 17325
			[DllImport("imm32")]
			public static extern IntPtr ImmAssociateContext(IntPtr hWnd, IntPtr hIMC);

			// Token: 0x060043AE RID: 17326
			[DllImport("imm32")]
			public static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

			// Token: 0x060043AF RID: 17327
			[DllImport("imm32")]
			public static extern bool ImmNotifyIME(IntPtr hIMC, uint dwAction, uint dwIndex, uint dwValue);

			// Token: 0x060043B0 RID: 17328
			[DllImport("imm32")]
			public static extern bool ImmSetCompositionWindow(IntPtr hIMC, ref HexCaretImpl.ImeState.COMPOSITIONFORM lpCompForm);

			// Token: 0x060043B1 RID: 17329 RVA: 0x000FC70F File Offset: 0x000FA90F
			public void Clear()
			{
				this.HwndSource = null;
				this.Context = IntPtr.Zero;
				this.HWND = IntPtr.Zero;
				this.OldContext = IntPtr.Zero;
				this.CompositionStarted = false;
			}

			// Token: 0x04001DB5 RID: 7605
			public HwndSource HwndSource;

			// Token: 0x04001DB6 RID: 7606
			public IntPtr Context;

			// Token: 0x04001DB7 RID: 7607
			public IntPtr HWND;

			// Token: 0x04001DB8 RID: 7608
			public IntPtr OldContext;

			// Token: 0x04001DB9 RID: 7609
			public bool CompositionStarted;

			// Token: 0x02000C83 RID: 3203
			public struct COMPOSITIONFORM
			{
				// Token: 0x0400244A RID: 9290
				public int dwStyle;

				// Token: 0x0400244B RID: 9291
				public HexCaretImpl.ImeState.POINT ptCurrentPos;

				// Token: 0x0400244C RID: 9292
				public HexCaretImpl.ImeState.RECT rcArea;
			}

			// Token: 0x02000C84 RID: 3204
			[StructLayout(LayoutKind.Sequential)]
			public class POINT
			{
				// Token: 0x06004D1F RID: 19743 RVA: 0x001153B5 File Offset: 0x001135B5
				public POINT(int x, int y)
				{
					this.x = x;
					this.y = y;
				}

				// Token: 0x0400244D RID: 9293
				public int x;

				// Token: 0x0400244E RID: 9294
				public int y;
			}

			// Token: 0x02000C85 RID: 3205
			public struct RECT
			{
				// Token: 0x06004D20 RID: 19744 RVA: 0x001153CB File Offset: 0x001135CB
				public RECT(int left, int top, int right, int bottom)
				{
					this.left = left;
					this.top = top;
					this.right = right;
					this.bottom = bottom;
				}

				// Token: 0x0400244F RID: 9295
				public int left;

				// Token: 0x04002450 RID: 9296
				public int top;

				// Token: 0x04002451 RID: 9297
				public int right;

				// Token: 0x04002452 RID: 9298
				public int bottom;
			}
		}
	}
}
