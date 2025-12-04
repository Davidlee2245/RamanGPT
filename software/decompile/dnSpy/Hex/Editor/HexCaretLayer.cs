using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042B RID: 1067
	internal sealed class HexCaretLayer : UIElement
	{
		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x060023AB RID: 9131 RVA: 0x00094570 File Offset: 0x00092770
		// (set) Token: 0x060023AC RID: 9132 RVA: 0x00094578 File Offset: 0x00092778
		public HexColumnType ActiveColumn
		{
			get
			{
				return this.activeColumn;
			}
			set
			{
				if (value != HexColumnType.Values && value != HexColumnType.Ascii)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.activeColumn != value)
				{
					this.activeColumn = value;
					this.UpdateCaretProperties();
				}
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x060023AD RID: 9133 RVA: 0x000945A3 File Offset: 0x000927A3
		// (set) Token: 0x060023AE RID: 9134 RVA: 0x000945AB File Offset: 0x000927AB
		public bool IsValuesCaretPresent
		{
			get
			{
				return this.isValuesCaretPresent;
			}
			set
			{
				if (this.isValuesCaretPresent != value)
				{
					this.isValuesCaretPresent = value;
					this.UpdateCaretProperties();
				}
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x060023AF RID: 9135 RVA: 0x000945C3 File Offset: 0x000927C3
		// (set) Token: 0x060023B0 RID: 9136 RVA: 0x000945CB File Offset: 0x000927CB
		public bool IsAsciiCaretPresent
		{
			get
			{
				return this.isAsciiCaretPresent;
			}
			set
			{
				if (this.isAsciiCaretPresent != value)
				{
					this.isAsciiCaretPresent = value;
					this.UpdateCaretProperties();
				}
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x060023B1 RID: 9137 RVA: 0x000945E3 File Offset: 0x000927E3
		// (set) Token: 0x060023B2 RID: 9138 RVA: 0x000945EB File Offset: 0x000927EB
		public bool OverwriteMode
		{
			get
			{
				return this.overwriteMode;
			}
			set
			{
				if (this.overwriteMode != value)
				{
					this.overwriteMode = value;
					this.UpdateCaretProperties();
				}
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x060023B3 RID: 9139 RVA: 0x00094604 File Offset: 0x00092804
		public double ValuesTop
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.valuesCaretGeometry.Rect.Top;
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x060023B4 RID: 9140 RVA: 0x00094634 File Offset: 0x00092834
		public double ValuesHeight
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.valuesCaretGeometry.Rect.Height;
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x00094664 File Offset: 0x00092864
		public double ValuesLeft
		{
			get
			{
				return this.valuesCaretGeometry.Rect.Left;
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x060023B6 RID: 9142 RVA: 0x00094684 File Offset: 0x00092884
		public double ValuesRight
		{
			get
			{
				return this.ValuesLeft + this.ValuesWidth;
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x060023B7 RID: 9143 RVA: 0x00094693 File Offset: 0x00092893
		public double ValuesBottom
		{
			get
			{
				return this.ValuesTop + this.ValuesHeight;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x060023B8 RID: 9144 RVA: 0x000946A4 File Offset: 0x000928A4
		public double ValuesWidth
		{
			get
			{
				return this.valuesCaretGeometry.Rect.Width;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x060023B9 RID: 9145 RVA: 0x000946C4 File Offset: 0x000928C4
		public double AsciiTop
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.asciiCaretGeometry.Rect.Top;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x060023BA RID: 9146 RVA: 0x000946F4 File Offset: 0x000928F4
		public double AsciiHeight
		{
			get
			{
				if (!this.drawCaretShape)
				{
					throw new InvalidOperationException();
				}
				return this.asciiCaretGeometry.Rect.Height;
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x060023BB RID: 9147 RVA: 0x00094724 File Offset: 0x00092924
		public double AsciiLeft
		{
			get
			{
				return this.asciiCaretGeometry.Rect.Left;
			}
		}

		// Token: 0x17000AA7 RID: 2727
		// (get) Token: 0x060023BC RID: 9148 RVA: 0x00094744 File Offset: 0x00092944
		public double AsciiRight
		{
			get
			{
				return this.AsciiLeft + this.AsciiWidth;
			}
		}

		// Token: 0x17000AA8 RID: 2728
		// (get) Token: 0x060023BD RID: 9149 RVA: 0x00094753 File Offset: 0x00092953
		public double AsciiBottom
		{
			get
			{
				return this.AsciiTop + this.AsciiHeight;
			}
		}

		// Token: 0x17000AA9 RID: 2729
		// (get) Token: 0x060023BE RID: 9150 RVA: 0x00094764 File Offset: 0x00092964
		public double AsciiWidth
		{
			get
			{
				return this.asciiCaretGeometry.Rect.Width;
			}
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x060023BF RID: 9151 RVA: 0x00094784 File Offset: 0x00092984
		// (set) Token: 0x060023C0 RID: 9152 RVA: 0x0009478C File Offset: 0x0009298C
		public bool IsHidden
		{
			get
			{
				return this.isHidden;
			}
			set
			{
				if (this.isHidden == value)
				{
					return;
				}
				this.isHidden = value;
				if (this.isHidden)
				{
					this.RemoveAdornment();
					return;
				}
				this.AddAdornment();
				this.UpdateCaretProperties();
			}
		}

		// Token: 0x060023C1 RID: 9153 RVA: 0x000947BC File Offset: 0x000929BC
		public HexCaretLayer(HexCaretImpl hexCaret, HexAdornmentLayer layer, IClassificationFormatMap classificationFormatMap, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			if (classificationTypeRegistryService == null)
			{
				throw new ArgumentNullException("classificationTypeRegistryService");
			}
			this.overwriteMode = true;
			if (hexCaret == null)
			{
				throw new ArgumentNullException("hexCaret");
			}
			this.hexCaret = hexCaret;
			if (layer == null)
			{
				throw new ArgumentNullException("layer");
			}
			this.layer = layer;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			this.activeCaretClassificationType = classificationTypeRegistryService.GetClassificationType("Theme-HexCaret");
			this.inactiveCaretClassificationType = classificationTypeRegistryService.GetClassificationType("Theme-HexInactiveCaret");
			this.valuesCaretGeometry = new HexCaretLayer.CaretGeometry();
			this.asciiCaretGeometry = new HexCaretLayer.CaretGeometry();
			layer.HexView.Selection.SelectionChanged += this.Selection_SelectionChanged;
			layer.HexView.VisualElement.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_GotKeyboardFocus), true);
			layer.HexView.VisualElement.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.VisualElement_LostKeyboardFocus), true);
			layer.HexView.VisualElement.IsVisibleChanged += this.VisualElement_IsVisibleChanged;
			classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.AddAdornment();
		}

		// Token: 0x060023C2 RID: 9154 RVA: 0x000948F5 File Offset: 0x00092AF5
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.activeCaretBrush = null;
			this.activeOverwriteCaretBrush = null;
			this.inactiveCaretBrush = null;
			this.inactiveOverwriteCaretBrush = null;
			base.InvalidateVisual();
		}

		// Token: 0x060023C3 RID: 9155 RVA: 0x00094919 File Offset: 0x00092B19
		private void VisualElement_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (!this.layer.HexView.VisualElement.IsVisible)
			{
				this.StopTimer();
				return;
			}
			this.UpdateCaretProperties();
		}

		// Token: 0x060023C4 RID: 9156 RVA: 0x0009493F File Offset: 0x00092B3F
		private void VisualElement_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			if (!this.IsHidden)
			{
				this.UpdateCaretProperties();
			}
		}

		// Token: 0x060023C5 RID: 9157 RVA: 0x0009494F File Offset: 0x00092B4F
		private void VisualElement_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.layer.Opacity = 0.0;
			this.StopTimer();
		}

		// Token: 0x060023C6 RID: 9158 RVA: 0x0009496B File Offset: 0x00092B6B
		private void RemoveAdornment()
		{
			this.layer.RemoveAllAdornments();
		}

		// Token: 0x060023C7 RID: 9159 RVA: 0x00094978 File Offset: 0x00092B78
		private void AddAdornment()
		{
			this.layer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this, null);
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x000949A0 File Offset: 0x00092BA0
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			if (!new HexCaretLayer.SelectionState(this.layer.HexView.Selection).Equals(this.oldSelectionState))
			{
				this.layer.HexView.VisualElement.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new Action(this.UpdateCaretProperties));
			}
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000949FB File Offset: 0x00092BFB
		internal void CaretPositionChanged()
		{
			this.UpdateCaretProperties();
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x00094A03 File Offset: 0x00092C03
		internal void OnLayoutChanged(HexViewLayoutChangedEventArgs e)
		{
			this.UpdateCaretProperties();
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00094A0B File Offset: 0x00092C0B
		public void SetImeStarted(bool started)
		{
			if (this.imeStarted == started)
			{
				return;
			}
			this.imeStarted = started;
			this.UpdateCaretProperties(true);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00094A25 File Offset: 0x00092C25
		private void UpdateCaretProperties()
		{
			this.UpdateCaretProperties(false);
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x00094A30 File Offset: 0x00092C30
		private void UpdateCaretProperties(bool forceInvalidateVisual)
		{
			if (this.inUpdateCaretPropertiesCore)
			{
				base.Dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(delegate()
				{
					this.UpdateCaretProperties(forceInvalidateVisual);
				}));
				return;
			}
			this.inUpdateCaretPropertiesCore = true;
			try
			{
				this.UpdateCaretPropertiesCore(forceInvalidateVisual);
			}
			finally
			{
				this.inUpdateCaretPropertiesCore = false;
			}
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00094AA4 File Offset: 0x00092CA4
		private void UpdateCaretPropertiesCore(bool forceInvalidateVisual)
		{
			if (this.layer.HexView.IsClosed)
			{
				return;
			}
			this.StopTimer();
			HexViewLine line = this.hexCaret.ContainingHexViewLine;
			this.oldSelectionState = new HexCaretLayer.SelectionState(this.layer.HexView.Selection);
			bool oldDrawCaretShape = this.drawCaretShape;
			this.drawCaretShape = (line.VisibilityState > VisibilityState.Unattached);
			bool drawOverwriteMode = this.OverwriteMode;
			Rect valuesCaretRect = this.GetCaretRect(line, drawOverwriteMode, HexColumnType.Values, line.BufferLine.ValueCells.GetCell(this.hexCaret.CurrentPosition.ValuePosition.BufferPosition), this.hexCaret.CurrentPosition.ValuePosition.CellPosition);
			Rect asciiCaretRect = this.GetCaretRect(line, drawOverwriteMode, HexColumnType.Ascii, line.BufferLine.AsciiCells.GetCell(this.hexCaret.CurrentPosition.AsciiPosition.BufferPosition), this.hexCaret.CurrentPosition.AsciiPosition.CellPosition);
			if (this.drawCaretShape)
			{
				if (!this.imeStarted && this.layer.HexView.VisualElement.IsKeyboardFocused && this.layer.HexView.VisualElement.IsVisible)
				{
					this.StartTimer();
				}
			}
			else
			{
				this.layer.Opacity = 0.0;
			}
			if (this.valuesCaretGeometry.SetProperties(valuesCaretRect, this.drawCaretShape, drawOverwriteMode) | this.asciiCaretGeometry.SetProperties(asciiCaretRect, this.drawCaretShape, drawOverwriteMode) | (forceInvalidateVisual || oldDrawCaretShape != this.drawCaretShape))
			{
				base.InvalidateVisual();
			}
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x00094C5C File Offset: 0x00092E5C
		private static Rect ToRect(Collection<TextBounds> collection)
		{
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			double top = double.PositiveInfinity;
			double bottom = double.NegativeInfinity;
			foreach (TextBounds textBounds in collection)
			{
				left = Math.Min(left, textBounds.Left);
				right = Math.Max(right, textBounds.Right);
				top = Math.Min(top, textBounds.TextTop);
				bottom = Math.Max(bottom, textBounds.TextBottom);
			}
			if (left == double.PositiveInfinity || right == double.NegativeInfinity || top == double.PositiveInfinity || bottom == double.NegativeInfinity)
			{
				return Rect.Empty;
			}
			if (left > right)
			{
				right = left;
			}
			if (top > bottom)
			{
				bottom = top;
			}
			return new Rect(left, top, right - left, bottom - top);
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00094D5C File Offset: 0x00092F5C
		private Rect GetCaretRect(HexViewLine line, bool drawOverwriteMode, HexColumnType column, HexCell cell, int cellPosition)
		{
			if (cell == null)
			{
				return default(Rect);
			}
			int linePosition = cell.CellSpan.Start + Math.Max(0, Math.Min(cell.CellSpan.Length - 1, cellPosition));
			if (this.hexCaret.CurrentPosition.ActiveColumn != column)
			{
				Rect r = HexCaretLayer.ToRect(line.GetNormalizedTextBounds(cell.CellSpan));
				return new Rect(r.X, r.Bottom - 2.0, r.Width, 2.0);
			}
			if (drawOverwriteMode)
			{
				TextBounds textBounds = line.GetExtendedCharacterBounds(linePosition);
				double left2 = textBounds.Left;
				double top = line.TextTop;
				double width = textBounds.Width;
				double height = line.TextHeight;
				return new Rect(left2, top, width, height);
			}
			double left;
			if (linePosition != 0 && linePosition <= line.BufferLine.Text.Length)
			{
				left = line.GetExtendedCharacterBounds(linePosition - 1).Trailing;
			}
			else
			{
				left = line.GetExtendedCharacterBounds(linePosition).Leading;
			}
			double top2 = line.TextTop;
			double width2 = SystemParameters.CaretWidth;
			double height2 = line.TextHeight;
			return new Rect(left, top2, width2, height2);
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x00094E98 File Offset: 0x00093098
		private void StopTimer()
		{
			DispatcherTimer dispatcherTimer = this.dispatcherTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.dispatcherTimer = null;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x00094EB4 File Offset: 0x000930B4
		private void StartTimer()
		{
			if (this.dispatcherTimer != null)
			{
				throw new InvalidOperationException();
			}
			this.layer.Opacity = 1.0;
			int blinkTimeMs = SystemTextCaret.BlinkTimeMilliSeconds;
			if (blinkTimeMs > 0)
			{
				this.dispatcherTimer = new DispatcherTimer(TimeSpan.FromMilliseconds((double)blinkTimeMs), DispatcherPriority.Background, new EventHandler(this.OnToggleBlink), this.layer.HexView.VisualElement.Dispatcher);
			}
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x00094F21 File Offset: 0x00093121
		private void OnToggleBlink(object sender, EventArgs e)
		{
			this.layer.Opacity = (double)((this.layer.Opacity == 0.0) ? 1 : 0);
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x00094F4C File Offset: 0x0009314C
		protected override void OnRender(DrawingContext drawingContext)
		{
			base.OnRender(drawingContext);
			if (this.activeCaretBrush == null)
			{
				this.InitializeBrushes(out this.activeCaretBrush, out this.activeOverwriteCaretBrush, this.activeCaretClassificationType);
				this.InitializeBrushes(out this.inactiveCaretBrush, out this.inactiveOverwriteCaretBrush, this.inactiveCaretClassificationType);
			}
			this.DrawCaret(drawingContext, this.valuesCaretGeometry, this.ActiveColumn == HexColumnType.Values);
			this.DrawCaret(drawingContext, this.asciiCaretGeometry, this.ActiveColumn == HexColumnType.Ascii);
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x00094FC4 File Offset: 0x000931C4
		private void DrawCaret(DrawingContext drawingContext, HexCaretLayer.CaretGeometry caretGeometry, bool isActive)
		{
			Geometry geo = caretGeometry.Geometry;
			if (geo == null)
			{
				return;
			}
			Brush caretBrush = isActive ? this.activeCaretBrush : this.inactiveCaretBrush;
			Brush overwriteCaretBrush = isActive ? this.activeOverwriteCaretBrush : this.inactiveOverwriteCaretBrush;
			drawingContext.DrawGeometry(caretGeometry.IsOverwriteMode ? overwriteCaretBrush : caretBrush, null, geo);
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x00095014 File Offset: 0x00093214
		private void InitializeBrushes(out Brush brush, out Brush overwriteBrush, IClassificationType classificationType)
		{
			TextFormattingRunProperties props = this.classificationFormatMap.GetTextProperties(classificationType);
			if (!props.BackgroundBrushEmpty)
			{
				brush = props.BackgroundBrush;
			}
			else
			{
				brush = this.classificationFormatMap.DefaultTextProperties.ForegroundBrush;
				if (this.classificationFormatMap.DefaultTextProperties.ForegroundBrushEmpty)
				{
					brush = Brushes.Black;
				}
			}
			if (brush.CanFreeze)
			{
				brush.Freeze();
			}
			overwriteBrush = brush.Clone();
			overwriteBrush.Opacity = 0.5;
			if (overwriteBrush.CanFreeze)
			{
				overwriteBrush.Freeze();
			}
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000950A4 File Offset: 0x000932A4
		public void Dispose()
		{
			this.StopTimer();
			this.layer.HexView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.layer.HexView.VisualElement.GotKeyboardFocus -= this.VisualElement_GotKeyboardFocus;
			this.layer.HexView.VisualElement.LostKeyboardFocus -= this.VisualElement_LostKeyboardFocus;
			this.layer.HexView.VisualElement.IsVisibleChanged -= this.VisualElement_IsVisibleChanged;
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
		}

		// Token: 0x04000DC5 RID: 3525
		private const double INACTIVE_CARET_HEIGHT = 2.0;

		// Token: 0x04000DC6 RID: 3526
		private HexColumnType activeColumn;

		// Token: 0x04000DC7 RID: 3527
		private bool isValuesCaretPresent;

		// Token: 0x04000DC8 RID: 3528
		private bool isAsciiCaretPresent;

		// Token: 0x04000DC9 RID: 3529
		private readonly HexCaretLayer.CaretGeometry valuesCaretGeometry;

		// Token: 0x04000DCA RID: 3530
		private readonly HexCaretLayer.CaretGeometry asciiCaretGeometry;

		// Token: 0x04000DCB RID: 3531
		private Brush activeCaretBrush;

		// Token: 0x04000DCC RID: 3532
		private Brush activeOverwriteCaretBrush;

		// Token: 0x04000DCD RID: 3533
		private Brush inactiveCaretBrush;

		// Token: 0x04000DCE RID: 3534
		private Brush inactiveOverwriteCaretBrush;

		// Token: 0x04000DCF RID: 3535
		private bool drawCaretShape;

		// Token: 0x04000DD0 RID: 3536
		private bool overwriteMode;

		// Token: 0x04000DD1 RID: 3537
		private DispatcherTimer dispatcherTimer;

		// Token: 0x04000DD2 RID: 3538
		private bool isHidden;

		// Token: 0x04000DD3 RID: 3539
		private readonly HexCaretImpl hexCaret;

		// Token: 0x04000DD4 RID: 3540
		private readonly HexAdornmentLayer layer;

		// Token: 0x04000DD5 RID: 3541
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000DD6 RID: 3542
		private readonly IClassificationType activeCaretClassificationType;

		// Token: 0x04000DD7 RID: 3543
		private readonly IClassificationType inactiveCaretClassificationType;

		// Token: 0x04000DD8 RID: 3544
		private HexCaretLayer.SelectionState oldSelectionState;

		// Token: 0x04000DD9 RID: 3545
		private bool imeStarted;

		// Token: 0x04000DDA RID: 3546
		private bool inUpdateCaretPropertiesCore;

		// Token: 0x02000A8B RID: 2699
		private readonly struct SelectionState
		{
			// Token: 0x060043B7 RID: 17335 RVA: 0x000FC76C File Offset: 0x000FA96C
			public SelectionState(HexSelection selection)
			{
				this.state = (selection.IsEmpty ? 1 : 0);
			}

			// Token: 0x060043B8 RID: 17336 RVA: 0x000FC781 File Offset: 0x000FA981
			public bool Equals(HexCaretLayer.SelectionState other)
			{
				return this.state == other.state;
			}

			// Token: 0x04001DBD RID: 7613
			private readonly byte state;
		}

		// Token: 0x02000A8C RID: 2700
		private sealed class CaretGeometry
		{
			// Token: 0x170011BE RID: 4542
			// (get) Token: 0x060043B9 RID: 17337 RVA: 0x000FC791 File Offset: 0x000FA991
			// (set) Token: 0x060043BA RID: 17338 RVA: 0x000FC799 File Offset: 0x000FA999
			public bool IsOverwriteMode { get; private set; }

			// Token: 0x170011BF RID: 4543
			// (get) Token: 0x060043BB RID: 17339 RVA: 0x000FC7A2 File Offset: 0x000FA9A2
			public Rect Rect
			{
				get
				{
					return this.rect;
				}
			}

			// Token: 0x170011C0 RID: 4544
			// (get) Token: 0x060043BC RID: 17340 RVA: 0x000FC7AC File Offset: 0x000FA9AC
			public Geometry Geometry
			{
				get
				{
					if (!this.visible)
					{
						return null;
					}
					if (this.geometry == null)
					{
						RectangleGeometry geo = new RectangleGeometry(this.rect);
						geo.Freeze();
						this.geometry = geo;
					}
					return this.geometry;
				}
			}

			// Token: 0x060043BD RID: 17341 RVA: 0x000FC7EA File Offset: 0x000FA9EA
			public CaretGeometry()
			{
				this.rect = Rect.Empty;
				this.IsOverwriteMode = false;
			}

			// Token: 0x060043BE RID: 17342 RVA: 0x000FC804 File Offset: 0x000FAA04
			public bool SetProperties(Rect rect, bool visible, bool overwriteMode)
			{
				bool samePos = this.rect == rect && this.visible == visible;
				if (samePos && this.IsOverwriteMode == overwriteMode)
				{
					return false;
				}
				if (!samePos)
				{
					this.geometry = null;
				}
				this.rect = rect;
				this.visible = visible;
				this.IsOverwriteMode = overwriteMode;
				return true;
			}

			// Token: 0x04001DBF RID: 7615
			private Geometry geometry;

			// Token: 0x04001DC0 RID: 7616
			private Rect rect;

			// Token: 0x04001DC1 RID: 7617
			private bool visible;
		}
	}
}
