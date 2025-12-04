using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E7 RID: 231
	internal sealed class DefaultTextViewMouseProcessor : DefaultMouseProcessor
	{
		// Token: 0x060007D8 RID: 2008 RVA: 0x0002322B File Offset: 0x0002142B
		public DefaultTextViewMouseProcessor(IWpfTextView wpfTextView, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.editorOperations = editorOperationsFactoryService.GetEditorOperations(wpfTextView);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00023256 File Offset: 0x00021456
		private MouseLocation GetLocation(MouseEventArgs e)
		{
			return MouseLocation.Create(this.wpfTextView, e, true);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00023268 File Offset: 0x00021468
		private bool IsInSelection(VirtualSnapshotPoint point)
		{
			if (this.wpfTextView.Selection.IsEmpty)
			{
				return false;
			}
			foreach (VirtualSnapshotSpan span in this.wpfTextView.Selection.VirtualSelectedSpans)
			{
				if (span.Contains(point))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000232E0 File Offset: 0x000214E0
		public override void OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			MouseLocation mouseLoc = this.GetLocation(e);
			this.wpfTextView.Caret.MoveTo(mouseLoc.TextViewLine, mouseLoc.Point.X, true);
			if (!this.IsInSelection(mouseLoc.Position))
			{
				this.wpfTextView.Selection.Clear();
			}
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00023350 File Offset: 0x00021550
		private void UpdateSelectionMode()
		{
			bool isAlt = (Keyboard.Modifiers & ModifierKeys.Alt) > ModifierKeys.None;
			bool isShift = (Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None;
			if (isAlt && this.wpfTextView.Selection.IsEmpty)
			{
				this.wpfTextView.Selection.Mode = TextSelectionMode.Box;
				return;
			}
			if (isAlt && isShift)
			{
				this.wpfTextView.Selection.Mode = TextSelectionMode.Box;
			}
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x000233B0 File Offset: 0x000215B0
		private void SelectToMousePosition(MouseEventArgs e, bool extendSelection)
		{
			this.SelectToMousePosition(this.GetLocation(e), extendSelection, false);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000233C4 File Offset: 0x000215C4
		private void SelectToMousePosition(MouseLocation mouseLoc, bool extendSelection, bool allowVirtualSpace)
		{
			this.UpdateSelectionMode();
			ITextSnapshotLine snapshotLine = mouseLoc.TextViewLine.Start.GetContainingLine();
			this.editorOperations.MoveCaret(mouseLoc.TextViewLine, mouseLoc.Point.X, extendSelection);
			if (this.wpfTextView.Selection.Mode == TextSelectionMode.Box)
			{
				allowVirtualSpace = true;
			}
			if (!allowVirtualSpace && snapshotLine.Length == 0 && mouseLoc.Point.X < this.wpfTextView.Caret.Left)
			{
				this.editorOperations.MoveCaret(mouseLoc.TextViewLine, 0.0, extendSelection);
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00023468 File Offset: 0x00021668
		public override void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
			MouseLocation mouseLoc = this.GetLocation(e);
			int clickCount = e.ClickCount;
			if ((Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Shift)) == ModifierKeys.Control)
			{
				clickCount = 2;
			}
			switch (clickCount)
			{
			default:
			{
				bool isShift = (Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None;
				bool isAlt = (Keyboard.Modifiers & ModifierKeys.Alt) > ModifierKeys.None;
				if (!isShift && !isAlt)
				{
					this.wpfTextView.Selection.Mode = TextSelectionMode.Stream;
				}
				this.SelectToMousePosition(mouseLoc, isShift, isAlt);
				break;
			}
			case 2:
				this.editorOperations.MoveCaret(mouseLoc.TextViewLine, mouseLoc.Point.X, false);
				this.editorOperations.SelectCurrentWord();
				break;
			case 3:
			{
				this.editorOperations.SelectLine(mouseLoc.TextViewLine, false);
				double end = mouseLoc.TextViewLine.TextRight;
				if (mouseLoc.TextViewLine.IsLastTextViewLineForSnapshotLine)
				{
					end += this.wpfTextView.FormattedLineSource.ColumnWidth;
				}
				if (mouseLoc.Point.X < end)
				{
					this.wpfTextView.Caret.MoveTo(mouseLoc.TextViewLine.Start);
				}
				break;
			}
			}
			this.wpfTextView.Caret.EnsureVisible();
			this.mouseLeftDownInfo = new DefaultTextViewMouseProcessor.MouseLeftDownInfo?(new DefaultTextViewMouseProcessor.MouseLeftDownInfo(this.GetSelectionOrCaretIfNoSelection(), mouseLoc.Point, clickCount, this.wpfTextView.TextSnapshot.Version));
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x000235C1 File Offset: 0x000217C1
		public override void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			bool flag = this.mouseCaptured;
			this.CancelMouseLeftButtonSelection();
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x000235D0 File Offset: 0x000217D0
		private void CancelMouseLeftButtonSelection()
		{
			this.mouseLeftDownInfo = null;
			if (this.mouseCaptured)
			{
				this.StopScrolling();
				this.wpfTextView.VisualElement.ReleaseMouseCapture();
				this.mouseCaptured = false;
				return;
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00023604 File Offset: 0x00021804
		private VirtualSnapshotSpan GetSelectionOrCaretIfNoSelection()
		{
			VirtualSnapshotPoint start;
			VirtualSnapshotPoint end;
			this.GetSelectionOrCaretIfNoSelection(out start, out end);
			return new VirtualSnapshotSpan(start, end);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00023624 File Offset: 0x00021824
		private void GetSelectionOrCaretIfNoSelection(out VirtualSnapshotPoint start, out VirtualSnapshotPoint end)
		{
			if (!this.wpfTextView.Selection.IsEmpty)
			{
				start = this.wpfTextView.Selection.Start;
				end = this.wpfTextView.Selection.End;
				return;
			}
			start = this.wpfTextView.Caret.Position.VirtualBufferPosition;
			end = this.wpfTextView.Caret.Position.VirtualBufferPosition;
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x000236AC File Offset: 0x000218AC
		public override void OnMouseMove(object sender, MouseEventArgs e)
		{
			if (e.LeftButton == MouseButtonState.Pressed)
			{
				DefaultTextViewMouseProcessor.MouseLeftDownInfo? mouseLeftDownInfo = this.mouseLeftDownInfo;
				if (mouseLeftDownInfo != null && !this.mouseLeftDownInfo.Value.TryAdvanceVersion(this.wpfTextView.TextSnapshot.Version))
				{
					this.CancelMouseLeftButtonSelection();
					return;
				}
				if (!this.mouseCaptured)
				{
					mouseLeftDownInfo = this.mouseLeftDownInfo;
					if (mouseLeftDownInfo != null)
					{
						MouseLocation mouseLoc = this.GetLocation(e);
						Vector dist = this.mouseLeftDownInfo.Value.Point - mouseLoc.Point;
						if ((Math.Abs(dist.X) >= SystemParameters.MinimumHorizontalDragDistance || Math.Abs(dist.Y) >= SystemParameters.MinimumVerticalDragDistance) && this.wpfTextView.VisualElement.CaptureMouse())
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
					MouseLocation mouseLoc2 = this.GetLocation(e);
					if (!mouseLoc2.TextViewLine.IsVisible())
					{
						return;
					}
					this.wpfTextView.Caret.MoveTo(mouseLoc2.Position);
					this.wpfTextView.Selection.Mode = TextSelectionMode.Stream;
					if (this.mouseLeftDownInfo.Value.Clicks == 2)
					{
						this.editorOperations.SelectCurrentWord();
					}
					else
					{
						this.editorOperations.SelectLine(this.wpfTextView.Caret.ContainingTextViewLine, false);
					}
					VirtualSnapshotPoint selStart;
					VirtualSnapshotPoint selEnd;
					this.GetSelectionOrCaretIfNoSelection(out selStart, out selEnd);
					VirtualSnapshotSpan translatedSpan = this.mouseLeftDownInfo.Value.Span.TranslateTo(selStart.Position.Snapshot, SpanTrackingMode.EdgeExclusive);
					VirtualSnapshotPoint activePoint;
					VirtualSnapshotPoint anchorPoint;
					if (selStart < translatedSpan.Start)
					{
						activePoint = selStart;
						anchorPoint = translatedSpan.End;
					}
					else
					{
						activePoint = selEnd;
						anchorPoint = translatedSpan.Start;
					}
					this.wpfTextView.Selection.Select(anchorPoint, activePoint);
					this.wpfTextView.Caret.MoveTo(activePoint);
					this.wpfTextView.Caret.EnsureVisible();
					return;
				}
			}
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00023923 File Offset: 0x00021B23
		private void StopScrolling()
		{
			DispatcherTimer dispatcherTimer = this.dispatcherTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.dispatcherTimer = null;
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00023940 File Offset: 0x00021B40
		private void UpdateScrolling(MouseEventArgs e)
		{
			MouseLocation mouseLoc = this.GetLocation(e);
			this.dispatcherTimerXCoord = mouseLoc.Point.X;
			TimeSpan interval;
			DefaultTextViewMouseProcessor.ScrollDirection? scrollDir = this.GetScrollDirection(mouseLoc, out interval);
			if (scrollDir == null)
			{
				this.StopScrolling();
				this.wpfTextView.Caret.EnsureVisible();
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
				}, this.wpfTextView.VisualElement.Dispatcher);
				this.OnScroll(scrollDir.Value, this.dispatcherTimerXCoord);
			}
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00023A14 File Offset: 0x00021C14
		private DefaultTextViewMouseProcessor.ScrollDirection? GetScrollDirection(MouseLocation mouseLoc, out TimeSpan interval)
		{
			if (mouseLoc.Point.Y < this.wpfTextView.ViewportTop)
			{
				interval = this.GetVerticalInterval(mouseLoc.Point.Y - this.wpfTextView.ViewportTop);
				return new DefaultTextViewMouseProcessor.ScrollDirection?(DefaultTextViewMouseProcessor.ScrollDirection.Up);
			}
			if (mouseLoc.Point.Y >= this.wpfTextView.ViewportBottom)
			{
				interval = this.GetVerticalInterval(mouseLoc.Point.Y - this.wpfTextView.ViewportBottom);
				return new DefaultTextViewMouseProcessor.ScrollDirection?(DefaultTextViewMouseProcessor.ScrollDirection.Down);
			}
			if (mouseLoc.Point.X < this.wpfTextView.ViewportLeft)
			{
				interval = this.GetHorizontalInterval(mouseLoc.Point.X - this.wpfTextView.ViewportLeft);
				return new DefaultTextViewMouseProcessor.ScrollDirection?(DefaultTextViewMouseProcessor.ScrollDirection.Left);
			}
			if (mouseLoc.Point.X >= this.wpfTextView.ViewportRight)
			{
				interval = this.GetHorizontalInterval(mouseLoc.Point.X - this.wpfTextView.ViewportRight);
				return new DefaultTextViewMouseProcessor.ScrollDirection?(DefaultTextViewMouseProcessor.ScrollDirection.Right);
			}
			interval = TimeSpan.Zero;
			return null;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00023B55 File Offset: 0x00021D55
		private TimeSpan GetVerticalInterval(double dist)
		{
			return this.GetInterval(dist, this.wpfTextView.LineHeight);
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00023B69 File Offset: 0x00021D69
		private TimeSpan GetHorizontalInterval(double dist)
		{
			return this.GetInterval(dist, this.DefaultCharacterWidth);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00023B78 File Offset: 0x00021D78
		private TimeSpan GetInterval(double dist, double length)
		{
			if (Math.Abs(dist) < 2.0 * length)
			{
				return TimeSpan.FromMilliseconds(250.0);
			}
			return TimeSpan.FromMilliseconds(15.625);
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00023BAA File Offset: 0x00021DAA
		private double DefaultCharacterWidth
		{
			get
			{
				return this.wpfTextView.FormattedLineSource.ColumnWidth;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00023BBC File Offset: 0x00021DBC
		private void OnScroll(DefaultTextViewMouseProcessor.ScrollDirection value, double xCoordinate)
		{
			switch (value)
			{
			case DefaultTextViewMouseProcessor.ScrollDirection.Left:
			{
				ITextViewLine line = this.wpfTextView.Caret.ContainingTextViewLine;
				if (line.TextLeft >= this.wpfTextView.ViewportLeft)
				{
					this.StopScrolling();
				}
				else if (this.wpfTextView.Caret.InVirtualSpace || this.wpfTextView.Caret.Position.BufferPosition != line.Start)
				{
					this.editorOperations.MoveToPreviousCharacter(true);
				}
				else
				{
					this.wpfTextView.ViewportLeft = line.TextLeft;
					this.StopScrolling();
				}
				break;
			}
			case DefaultTextViewMouseProcessor.ScrollDirection.Right:
			{
				ITextViewLine line = this.wpfTextView.Caret.ContainingTextViewLine;
				if (line.TextRight <= this.wpfTextView.ViewportRight)
				{
					this.StopScrolling();
				}
				else if (this.wpfTextView.Caret.InVirtualSpace || this.wpfTextView.Caret.Position.BufferPosition < line.End)
				{
					this.editorOperations.MoveToNextCharacter(true);
				}
				else
				{
					this.wpfTextView.ViewportLeft = Math.Max(0.0, line.TextRight - this.wpfTextView.ViewportWidth);
					this.StopScrolling();
				}
				break;
			}
			case DefaultTextViewMouseProcessor.ScrollDirection.Up:
			{
				ITextViewLine line = this.wpfTextView.TextViewLines.FirstVisibleLine;
				if (line.VisibilityState == VisibilityState.FullyVisible && !line.IsFirstDocumentLine())
				{
					line = this.wpfTextView.GetTextViewLineContainingBufferPosition(line.Start - 1);
				}
				SnapshotPoint lineStart = line.Start;
				if (line.VisibilityState != VisibilityState.FullyVisible)
				{
					this.wpfTextView.DisplayTextLineContainingBufferPosition(line.Start, 0.0, ViewRelativePosition.Top);
				}
				if (!line.IsValid)
				{
					line = this.wpfTextView.GetTextViewLineContainingBufferPosition(lineStart);
				}
				if (line.IsFirstDocumentLine())
				{
					this.StopScrolling();
				}
				this.editorOperations.MoveCaret(line, xCoordinate, true);
				break;
			}
			case DefaultTextViewMouseProcessor.ScrollDirection.Down:
			{
				ITextViewLine line = this.wpfTextView.TextViewLines.LastVisibleLine;
				if (line.VisibilityState == VisibilityState.FullyVisible && !line.IsLastDocumentLine())
				{
					line = this.wpfTextView.GetTextViewLineContainingBufferPosition(line.GetPointAfterLineBreak());
				}
				SnapshotPoint lineStart = line.Start;
				if (line.VisibilityState != VisibilityState.FullyVisible)
				{
					this.wpfTextView.DisplayTextLineContainingBufferPosition(line.Start, 0.0, ViewRelativePosition.Bottom);
				}
				if (!line.IsValid)
				{
					line = this.wpfTextView.GetTextViewLineContainingBufferPosition(lineStart);
				}
				if (line.IsLastDocumentLine())
				{
					this.StopScrolling();
				}
				this.editorOperations.MoveCaret(line, xCoordinate, true);
				break;
			}
			default:
				throw new ArgumentOutOfRangeException("value");
			}
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x04000289 RID: 649
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400028A RID: 650
		private readonly IEditorOperations editorOperations;

		// Token: 0x0400028B RID: 651
		private DefaultTextViewMouseProcessor.MouseLeftDownInfo? mouseLeftDownInfo;

		// Token: 0x0400028C RID: 652
		private bool mouseCaptured;

		// Token: 0x0400028D RID: 653
		private DispatcherTimer dispatcherTimer;

		// Token: 0x0400028E RID: 654
		private double dispatcherTimerXCoord;

		// Token: 0x020007C9 RID: 1993
		private struct MouseLeftDownInfo
		{
			// Token: 0x17001027 RID: 4135
			// (get) Token: 0x06003B5F RID: 15199 RVA: 0x000E6607 File Offset: 0x000E4807
			public readonly VirtualSnapshotSpan Span { get; }

			// Token: 0x17001028 RID: 4136
			// (get) Token: 0x06003B60 RID: 15200 RVA: 0x000E660F File Offset: 0x000E480F
			public readonly Point Point { get; }

			// Token: 0x17001029 RID: 4137
			// (get) Token: 0x06003B61 RID: 15201 RVA: 0x000E6617 File Offset: 0x000E4817
			public readonly int Clicks { get; }

			// Token: 0x1700102A RID: 4138
			// (get) Token: 0x06003B62 RID: 15202 RVA: 0x000E661F File Offset: 0x000E481F
			// (set) Token: 0x06003B63 RID: 15203 RVA: 0x000E6627 File Offset: 0x000E4827
			private ITextVersion Version { readonly get; set; }

			// Token: 0x06003B64 RID: 15204 RVA: 0x000E6630 File Offset: 0x000E4830
			public MouseLeftDownInfo(VirtualSnapshotSpan span, Point point, int clicks, ITextVersion version)
			{
				this.Span = span;
				this.Point = point;
				this.Clicks = clicks;
				this.Version = version;
			}

			// Token: 0x06003B65 RID: 15205 RVA: 0x000E6650 File Offset: 0x000E4850
			public bool TryAdvanceVersion(ITextVersion newVersion)
			{
				for (ITextVersion v = this.Version; v != newVersion; v = v.Next)
				{
					INormalizedTextChangeCollection changes = v.Changes;
					if (changes == null)
					{
						break;
					}
					if (changes.Count == 1 && changes[0].OldPosition == 0 && changes[0].OldLength == v.Length)
					{
						return false;
					}
				}
				this.Version = newVersion;
				return true;
			}
		}

		// Token: 0x020007CA RID: 1994
		private enum ScrollDirection
		{
			// Token: 0x0400180C RID: 6156
			Left,
			// Token: 0x0400180D RID: 6157
			Right,
			// Token: 0x0400180E RID: 6158
			Up,
			// Token: 0x0400180F RID: 6159
			Down
		}
	}
}
