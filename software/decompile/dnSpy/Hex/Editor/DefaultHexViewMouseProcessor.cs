using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Operations;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000424 RID: 1060
	internal sealed class DefaultHexViewMouseProcessor : DefaultHexMouseProcessor
	{
		// Token: 0x06002332 RID: 9010 RVA: 0x000915A0 File Offset: 0x0008F7A0
		public DefaultHexViewMouseProcessor(WpfHexView wpfHexView, HexEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(wpfHexView);
		}

		// Token: 0x06002333 RID: 9011 RVA: 0x000915CB File Offset: 0x0008F7CB
		private HexMouseLocation GetLocation(MouseEventArgs e)
		{
			return HexMouseLocation.Create(this.wpfHexView, e, false);
		}

		// Token: 0x06002334 RID: 9012 RVA: 0x000915DC File Offset: 0x0008F7DC
		private bool IsInSelection(HexMouseLocation mouseLoc)
		{
			if (this.wpfHexView.Selection.IsEmpty)
			{
				return false;
			}
			HexCellPosition? position = mouseLoc.HexViewLine.BufferLine.GetClosestCellPosition(mouseLoc.Position, true);
			if (position == null)
			{
				return false;
			}
			HexBufferPoint point = position.Value.BufferPosition;
			foreach (HexBufferSpan span in this.wpfHexView.Selection.SelectedSpans)
			{
				if (span.Contains(point))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002335 RID: 9013 RVA: 0x00091688 File Offset: 0x0008F888
		public override void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			HexMouseLocation mouseLoc = this.GetLocation(e);
			this.wpfHexView.Caret.MoveTo(mouseLoc.HexViewLine, mouseLoc.Point.X, HexMoveToFlags.CaptureHorizontalPosition);
			if (!this.IsInSelection(mouseLoc))
			{
				this.wpfHexView.Selection.Clear();
			}
			this.wpfHexView.Caret.EnsureVisible();
		}

		// Token: 0x06002336 RID: 9014 RVA: 0x000916F3 File Offset: 0x0008F8F3
		private void SelectToMousePosition(MouseEventArgs e, bool extendSelection)
		{
			this.SelectToMousePosition(this.GetLocation(e), extendSelection);
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x00091704 File Offset: 0x0008F904
		private void SelectToMousePosition(HexMouseLocation mouseLoc, bool extendSelection)
		{
			this.editorOperations.MoveCaret(mouseLoc.HexViewLine, mouseLoc.Point.X, extendSelection, HexMoveToFlags.CaptureHorizontalPosition);
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x00091734 File Offset: 0x0008F934
		public override void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			HexMouseLocation mouseLoc = this.GetLocation(e);
			bool isOffset = mouseLoc.HexViewLine.BufferLine.GetLinePositionInfo(mouseLoc.Position).IsOffset;
			int clickCount = e.ClickCount;
			if (isOffset)
			{
				clickCount = 3;
			}
			else if ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == ModifierKeys.Control)
			{
				clickCount = 2;
			}
			switch (clickCount)
			{
			default:
			{
				bool isShift = (Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None;
				this.SelectToMousePosition(mouseLoc, isShift);
				break;
			}
			case 2:
				this.editorOperations.MoveCaret(mouseLoc.HexViewLine, mouseLoc.Point.X, false, HexMoveToFlags.CaptureHorizontalPosition);
				this.editorOperations.SelectCurrentWord();
				break;
			case 3:
			{
				this.editorOperations.SelectLine(mouseLoc.HexViewLine, false);
				double end = mouseLoc.HexViewLine.TextRight;
				end += this.wpfHexView.FormattedLineSource.ColumnWidth;
				if (mouseLoc.Point.X < end)
				{
					this.wpfHexView.Caret.MoveTo(mouseLoc.HexViewLine.BufferStart);
				}
				break;
			}
			}
			this.wpfHexView.Caret.EnsureVisible();
			this.mouseLeftDownInfo = new DefaultHexViewMouseProcessor.MouseLeftDownInfo?(new DefaultHexViewMouseProcessor.MouseLeftDownInfo(this.GetSelectionOrCaretIfNoSelection(), mouseLoc.Point, clickCount, this.wpfHexView.BufferLines));
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x0009187D File Offset: 0x0008FA7D
		public override void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			bool flag = this.mouseCaptured;
			this.CancelMouseLeftButtonSelection();
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x0009188C File Offset: 0x0008FA8C
		private void CancelMouseLeftButtonSelection()
		{
			this.mouseLeftDownInfo = null;
			if (this.mouseCaptured)
			{
				this.StopScrolling();
				this.wpfHexView.VisualElement.ReleaseMouseCapture();
				this.mouseCaptured = false;
				return;
			}
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x000918C0 File Offset: 0x0008FAC0
		private HexBufferSpan GetSelectionOrCaretIfNoSelection()
		{
			HexBufferPoint start;
			HexBufferPoint end;
			this.GetSelectionOrCaretIfNoSelection(out start, out end);
			return new HexBufferSpan(start, end);
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x000918E0 File Offset: 0x0008FAE0
		private void GetSelectionOrCaretIfNoSelection(out HexBufferPoint start, out HexBufferPoint end)
		{
			if (!this.wpfHexView.Selection.IsEmpty)
			{
				start = this.wpfHexView.Selection.Start;
				end = this.wpfHexView.Selection.End;
				return;
			}
			start = this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition;
			end = start;
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x00091968 File Offset: 0x0008FB68
		public override void OnMouseMove(object sender, MouseEventArgs e)
		{
			if (e.LeftButton == MouseButtonState.Pressed)
			{
				DefaultHexViewMouseProcessor.MouseLeftDownInfo? mouseLeftDownInfo = this.mouseLeftDownInfo;
				if (mouseLeftDownInfo != null && !this.mouseLeftDownInfo.Value.TryUpdateBufferLines(this.wpfHexView.BufferLines))
				{
					this.CancelMouseLeftButtonSelection();
					return;
				}
				if (!this.mouseCaptured)
				{
					mouseLeftDownInfo = this.mouseLeftDownInfo;
					if (mouseLeftDownInfo != null)
					{
						HexMouseLocation mouseLoc = this.GetLocation(e);
						Vector dist = this.mouseLeftDownInfo.Value.Point - mouseLoc.Point;
						if ((Math.Abs(dist.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(dist.Y) >= SystemParameters.MinimumVerticalDragDistance) && this.wpfHexView.VisualElement.CaptureMouse())
						{
							this.mouseCaptured = true;
							e.Handled = true;
							return;
						}
						return;
					}
				}
				if (this.mouseCaptured)
				{
					e.Handled = true;
					mouseLeftDownInfo = this.mouseLeftDownInfo;
					if (mouseLeftDownInfo == null)
					{
						this.StopScrolling();
						return;
					}
					if (this.mouseLeftDownInfo.Value.Clicks != 2 && this.mouseLeftDownInfo.Value.Clicks != 3)
					{
						this.SelectToMousePosition(e, true);
						this.UpdateScrolling(e);
						return;
					}
					this.StopScrolling();
					HexMouseLocation mouseLoc2 = this.GetLocation(e);
					if (!mouseLoc2.HexViewLine.IsVisible())
					{
						return;
					}
					this.wpfHexView.Caret.MoveTo(mouseLoc2.HexViewLine, mouseLoc2.Point.X, HexMoveToFlags.CaptureHorizontalPosition);
					if (this.mouseLeftDownInfo.Value.Clicks == 2)
					{
						this.editorOperations.SelectCurrentWord();
					}
					else
					{
						this.editorOperations.SelectLine(this.wpfHexView.Caret.ContainingHexViewLine, false);
					}
					HexBufferPoint selStart;
					HexBufferPoint selEnd;
					this.GetSelectionOrCaretIfNoSelection(out selStart, out selEnd);
					HexBufferPoint activePoint;
					HexBufferPoint anchorPoint;
					HexBufferPoint newCaretPoint;
					if (selStart < this.mouseLeftDownInfo.Value.Span.Start)
					{
						activePoint = selStart;
						anchorPoint = this.mouseLeftDownInfo.Value.Span.End;
						newCaretPoint = activePoint;
					}
					else
					{
						activePoint = selEnd;
						anchorPoint = this.mouseLeftDownInfo.Value.Span.Start;
						if (this.mouseLeftDownInfo.Value.Clicks == 2 && selStart + 1 == activePoint)
						{
							newCaretPoint = selStart;
						}
						else
						{
							newCaretPoint = activePoint;
						}
					}
					this.wpfHexView.Selection.Select(anchorPoint, activePoint, true);
					this.wpfHexView.Caret.MoveTo(newCaretPoint);
					this.wpfHexView.Caret.EnsureVisible();
					return;
				}
			}
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x00091C25 File Offset: 0x0008FE25
		private void StopScrolling()
		{
			DispatcherTimer dispatcherTimer = this.dispatcherTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.dispatcherTimer = null;
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x00091C40 File Offset: 0x0008FE40
		private void UpdateScrolling(MouseEventArgs e)
		{
			HexMouseLocation mouseLoc = this.GetLocation(e);
			this.dispatcherTimerXCoord = mouseLoc.Point.X;
			TimeSpan interval;
			DefaultHexViewMouseProcessor.ScrollDirection? scrollDir = this.GetScrollDirection(mouseLoc, out interval);
			if (scrollDir == null)
			{
				this.StopScrolling();
				this.wpfHexView.Caret.EnsureVisible();
				return;
			}
			if (this.dispatcherTimer != null)
			{
				if (this.dispatcherTimer.Interval != interval)
				{
					this.dispatcherTimer.Interval = interval;
					return;
				}
			}
			else
			{
				this.dispatcherTimer = new DispatcherTimer(interval, DispatcherPriority.Normal, delegate(object s, EventArgs e2)
				{
					this.OnScroll(scrollDir.Value, this.dispatcherTimerXCoord);
				}, this.wpfHexView.VisualElement.Dispatcher);
				this.OnScroll(scrollDir.Value, this.dispatcherTimerXCoord);
			}
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x00091D14 File Offset: 0x0008FF14
		private DefaultHexViewMouseProcessor.ScrollDirection? GetScrollDirection(HexMouseLocation mouseLoc, out TimeSpan interval)
		{
			if (mouseLoc.Point.Y < this.wpfHexView.ViewportTop)
			{
				interval = this.GetVerticalInterval(mouseLoc.Point.Y - this.wpfHexView.ViewportTop);
				return new DefaultHexViewMouseProcessor.ScrollDirection?(DefaultHexViewMouseProcessor.ScrollDirection.Up);
			}
			if (mouseLoc.Point.Y >= this.wpfHexView.ViewportBottom)
			{
				interval = this.GetVerticalInterval(mouseLoc.Point.Y - this.wpfHexView.ViewportBottom);
				return new DefaultHexViewMouseProcessor.ScrollDirection?(DefaultHexViewMouseProcessor.ScrollDirection.Down);
			}
			if (mouseLoc.Point.X < this.wpfHexView.ViewportLeft)
			{
				interval = this.GetHorizontalInterval(mouseLoc.Point.X - this.wpfHexView.ViewportLeft);
				return new DefaultHexViewMouseProcessor.ScrollDirection?(DefaultHexViewMouseProcessor.ScrollDirection.Left);
			}
			if (mouseLoc.Point.X >= this.wpfHexView.ViewportRight)
			{
				interval = this.GetHorizontalInterval(mouseLoc.Point.X - this.wpfHexView.ViewportRight);
				return new DefaultHexViewMouseProcessor.ScrollDirection?(DefaultHexViewMouseProcessor.ScrollDirection.Right);
			}
			interval = TimeSpan.Zero;
			return null;
		}

		// Token: 0x06002341 RID: 9025 RVA: 0x00091E55 File Offset: 0x00090055
		private TimeSpan GetVerticalInterval(double dist)
		{
			return this.GetInterval(dist, this.wpfHexView.LineHeight);
		}

		// Token: 0x06002342 RID: 9026 RVA: 0x00091E69 File Offset: 0x00090069
		private TimeSpan GetHorizontalInterval(double dist)
		{
			return this.GetInterval(dist, this.DefaultCharacterWidth);
		}

		// Token: 0x06002343 RID: 9027 RVA: 0x00091E78 File Offset: 0x00090078
		private TimeSpan GetInterval(double dist, double length)
		{
			if (Math.Abs(dist) < 2.0 * length)
			{
				return TimeSpan.FromMilliseconds(250.0);
			}
			return TimeSpan.FromMilliseconds(15.625);
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002344 RID: 9028 RVA: 0x00091EAA File Offset: 0x000900AA
		private double DefaultCharacterWidth
		{
			get
			{
				return this.wpfHexView.FormattedLineSource.ColumnWidth;
			}
		}

		// Token: 0x06002345 RID: 9029 RVA: 0x00091EBC File Offset: 0x000900BC
		private void OnScroll(DefaultHexViewMouseProcessor.ScrollDirection value, double xCoordinate)
		{
			switch (value)
			{
			case DefaultHexViewMouseProcessor.ScrollDirection.Left:
			{
				HexViewLine line = this.wpfHexView.Caret.ContainingHexViewLine;
				if (line.TextLeft >= this.wpfHexView.ViewportLeft)
				{
					this.StopScrolling();
				}
				else if (this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition != line.BufferStart)
				{
					this.editorOperations.MoveToPreviousCharacter(true);
				}
				else
				{
					this.wpfHexView.ViewportLeft = line.TextLeft;
					this.StopScrolling();
				}
				break;
			}
			case DefaultHexViewMouseProcessor.ScrollDirection.Right:
			{
				HexViewLine line = this.wpfHexView.Caret.ContainingHexViewLine;
				if (line.TextRight <= this.wpfHexView.ViewportRight)
				{
					this.StopScrolling();
				}
				else if (this.wpfHexView.Caret.Position.Position.ActivePosition.BufferPosition < line.BufferEnd)
				{
					this.editorOperations.MoveToNextCharacter(true);
				}
				else
				{
					this.wpfHexView.ViewportLeft = Math.Max(0.0, line.TextRight - this.wpfHexView.ViewportWidth);
					this.StopScrolling();
				}
				break;
			}
			case DefaultHexViewMouseProcessor.ScrollDirection.Up:
			{
				HexViewLine line = this.wpfHexView.HexViewLines.FirstVisibleLine;
				if (line.VisibilityState == VisibilityState.FullyVisible && !line.IsFirstDocumentLine())
				{
					line = this.wpfHexView.GetHexViewLineContainingBufferPosition(line.BufferStart - 1);
				}
				HexBufferPoint lineStart = line.BufferStart;
				if (line.VisibilityState != VisibilityState.FullyVisible)
				{
					this.wpfHexView.DisplayHexLineContainingBufferPosition(line.BufferStart, 0.0, ViewRelativePosition.Top);
				}
				if (!line.IsValid)
				{
					line = this.wpfHexView.GetHexViewLineContainingBufferPosition(lineStart);
				}
				if (line.IsFirstDocumentLine())
				{
					this.StopScrolling();
				}
				this.editorOperations.MoveCaret(line, xCoordinate, true, HexMoveToFlags.CaptureHorizontalPosition);
				break;
			}
			case DefaultHexViewMouseProcessor.ScrollDirection.Down:
			{
				HexViewLine line = this.wpfHexView.HexViewLines.LastVisibleLine;
				if (line.VisibilityState == VisibilityState.FullyVisible && !line.IsLastDocumentLine())
				{
					line = this.wpfHexView.GetHexViewLineContainingBufferPosition(line.BufferEnd);
				}
				HexBufferPoint lineStart = line.BufferStart;
				if (line.VisibilityState != VisibilityState.FullyVisible)
				{
					this.wpfHexView.DisplayHexLineContainingBufferPosition(line.BufferStart, 0.0, ViewRelativePosition.Bottom);
				}
				if (!line.IsValid)
				{
					line = this.wpfHexView.GetHexViewLineContainingBufferPosition(lineStart);
				}
				if (line.IsLastDocumentLine())
				{
					this.StopScrolling();
				}
				this.editorOperations.MoveCaret(line, xCoordinate, true, HexMoveToFlags.CaptureHorizontalPosition);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException("value");
			}
			this.wpfHexView.Caret.EnsureVisible();
		}

		// Token: 0x04000DA7 RID: 3495
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000DA8 RID: 3496
		private readonly HexEditorOperations editorOperations;

		// Token: 0x04000DA9 RID: 3497
		private const bool insertionPosition = false;

		// Token: 0x04000DAA RID: 3498
		private const HexMoveToFlags hexMoveToFlags = HexMoveToFlags.CaptureHorizontalPosition;

		// Token: 0x04000DAB RID: 3499
		private DefaultHexViewMouseProcessor.MouseLeftDownInfo? mouseLeftDownInfo;

		// Token: 0x04000DAC RID: 3500
		private bool mouseCaptured;

		// Token: 0x04000DAD RID: 3501
		private DispatcherTimer dispatcherTimer;

		// Token: 0x04000DAE RID: 3502
		private double dispatcherTimerXCoord;

		// Token: 0x02000A84 RID: 2692
		private struct MouseLeftDownInfo
		{
			// Token: 0x170011BA RID: 4538
			// (get) Token: 0x0600439E RID: 17310 RVA: 0x000FC62F File Offset: 0x000FA82F
			public readonly HexBufferSpan Span { get; }

			// Token: 0x170011BB RID: 4539
			// (get) Token: 0x0600439F RID: 17311 RVA: 0x000FC637 File Offset: 0x000FA837
			public readonly Point Point { get; }

			// Token: 0x170011BC RID: 4540
			// (get) Token: 0x060043A0 RID: 17312 RVA: 0x000FC63F File Offset: 0x000FA83F
			public readonly int Clicks { get; }

			// Token: 0x170011BD RID: 4541
			// (get) Token: 0x060043A1 RID: 17313 RVA: 0x000FC647 File Offset: 0x000FA847
			// (set) Token: 0x060043A2 RID: 17314 RVA: 0x000FC64F File Offset: 0x000FA84F
			private HexBufferLineFormatter BufferLines { readonly get; set; }

			// Token: 0x060043A3 RID: 17315 RVA: 0x000FC658 File Offset: 0x000FA858
			public MouseLeftDownInfo(HexBufferSpan span, Point point, int clicks, HexBufferLineFormatter bufferLines)
			{
				this.Span = span;
				this.Point = point;
				this.Clicks = clicks;
				this.BufferLines = bufferLines;
			}

			// Token: 0x060043A4 RID: 17316 RVA: 0x000FC677 File Offset: 0x000FA877
			public bool TryUpdateBufferLines(HexBufferLineFormatter bufferLines)
			{
				return this.BufferLines == bufferLines;
			}
		}

		// Token: 0x02000A85 RID: 2693
		private enum ScrollDirection
		{
			// Token: 0x04001DAC RID: 7596
			Left,
			// Token: 0x04001DAD RID: 7597
			Right,
			// Token: 0x04001DAE RID: 7598
			Up,
			// Token: 0x04001DAF RID: 7599
			Down
		}
	}
}
