using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using dnSpy.Controls;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000139 RID: 313
	internal sealed class PopupSpaceReservationAgent : ISpaceReservationAgent
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x0002E166 File Offset: 0x0002C366
		private bool IsVisible
		{
			get
			{
				return this.popup.Child != null;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x0002E176 File Offset: 0x0002C376
		public bool HasFocus
		{
			get
			{
				return this.IsVisible && this.popup.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x0002E18D File Offset: 0x0002C38D
		public bool IsMouseOver
		{
			get
			{
				return this.IsVisible && this.popup.IsMouseOver;
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000A03 RID: 2563 RVA: 0x0002E1A4 File Offset: 0x0002C3A4
		// (remove) Token: 0x06000A04 RID: 2564 RVA: 0x0002E1DC File Offset: 0x0002C3DC
		public event EventHandler GotFocus;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000A05 RID: 2565 RVA: 0x0002E214 File Offset: 0x0002C414
		// (remove) Token: 0x06000A06 RID: 2566 RVA: 0x0002E24C File Offset: 0x0002C44C
		public event EventHandler LostFocus;

		// Token: 0x06000A07 RID: 2567 RVA: 0x0002E284 File Offset: 0x0002C484
		public PopupSpaceReservationAgent(ISpaceReservationManager spaceReservationManager, IWpfTextView wpfTextView, ITrackingSpan visualSpan, PopupStyles style, UIElement content)
		{
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			if (spaceReservationManager == null)
			{
				throw new ArgumentNullException("spaceReservationManager");
			}
			this.spaceReservationManager = spaceReservationManager;
			this.wpfTextView = wpfTextView;
			if (visualSpan == null)
			{
				throw new ArgumentNullException("visualSpan");
			}
			this.visualSpan = visualSpan;
			this.style = style;
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.content = content;
			this.popup = new Popup
			{
				PlacementTarget = wpfTextView.VisualElement,
				Placement = PlacementMode.Relative,
				Visibility = Visibility.Collapsed,
				IsOpen = false,
				AllowsTransparency = true,
				UseLayoutRounding = true,
				SnapsToDevicePixels = true
			};
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0002E34D File Offset: 0x0002C54D
		private void Content_GotFocus(object sender, RoutedEventArgs e)
		{
			EventHandler gotFocus = this.GotFocus;
			if (gotFocus == null)
			{
				return;
			}
			gotFocus(this, EventArgs.Empty);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0002E365 File Offset: 0x0002C565
		private void Content_LostFocus(object sender, RoutedEventArgs e)
		{
			EventHandler lostFocus = this.LostFocus;
			if (lostFocus == null)
			{
				return;
			}
			lostFocus(this, EventArgs.Empty);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0002E37D File Offset: 0x0002C57D
		internal void Update(ITrackingSpan visualSpan, PopupStyles style)
		{
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			if (visualSpan == null)
			{
				throw new ArgumentNullException("visualSpan");
			}
			this.visualSpan = visualSpan;
			this.style = style;
			this.wpfTextView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0002E3BC File Offset: 0x0002C5BC
		private Rect? GetVisualSpanBounds()
		{
			SnapshotSpan span = this.visualSpan.GetSpan(this.visualSpan.TextBuffer.CurrentSnapshot);
			Collection<ITextViewLine> lines = this.wpfTextView.TextViewLines.GetTextViewLinesIntersectingSpan(span);
			if (lines.Count == 0)
			{
				return null;
			}
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			double top = double.PositiveInfinity;
			double bottom = double.NegativeInfinity;
			foreach (ITextViewLine line in lines)
			{
				if (line.IsVisible())
				{
					foreach (TextBounds textBounds in this.GetTextBounds(line, span))
					{
						left = Math.Min(left, textBounds.Left);
						right = Math.Max(right, textBounds.Right);
						top = Math.Min(top, textBounds.TextTop);
						bottom = Math.Max(bottom, textBounds.TextBottom);
					}
				}
			}
			if (left == double.PositiveInfinity || right == double.NegativeInfinity || top == double.PositiveInfinity || bottom == double.NegativeInfinity)
			{
				return null;
			}
			if (left > right)
			{
				right = left;
			}
			if (top > bottom)
			{
				bottom = top;
			}
			return new Rect?(new Rect(left, top, right - left, bottom - top));
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0002E564 File Offset: 0x0002C764
		private IList<TextBounds> GetTextBounds(ITextViewLine line, SnapshotSpan fullSpan)
		{
			if (fullSpan.Length != 0)
			{
				return line.GetNormalizedTextBounds(fullSpan);
			}
			if (line.ExtentIncludingLineBreak.Contains(fullSpan))
			{
				TextBounds bounds = line.GetCharacterBounds(fullSpan.Start);
				bounds = new TextBounds(bounds.Leading, bounds.Top, 0.0, bounds.Height, bounds.TextTop, bounds.TextHeight);
				return new TextBounds[]
				{
					bounds
				};
			}
			return Array.Empty<TextBounds>();
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0002E5E8 File Offset: 0x0002C7E8
		private Size PopupSize
		{
			get
			{
				Size maxSize = PopupHelper.GetMaxSize(this.wpfTextView);
				this.content.Measure(maxSize);
				return new Size(Math.Min(this.content.DesiredSize.Width, maxSize.Width), Math.Min(this.content.DesiredSize.Height, maxSize.Height));
			}
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0002E650 File Offset: 0x0002C850
		private Size ToScreenSize(Size size)
		{
			return PopupHelper.TransformToDevice(this.wpfTextView, size);
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0002E65E File Offset: 0x0002C85E
		private Rect WpfTextViewRectToScreenRect(Rect wpfTextViewRect)
		{
			wpfTextViewRect.X -= this.wpfTextView.ViewportLeft;
			wpfTextViewRect.Y -= this.wpfTextView.ViewportTop;
			return this.ToScreenRect(wpfTextViewRect);
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0002E699 File Offset: 0x0002C899
		private Rect ToScreenRect(Rect wpfRect)
		{
			return new Rect(this.ToScreenPoint(wpfRect.TopLeft), this.ToScreenPoint(wpfRect.BottomRight));
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x0002E6BA File Offset: 0x0002C8BA
		private Point ToScreenPoint(Point point)
		{
			return this.wpfTextView.VisualElement.PointToScreen(point);
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0002E6D0 File Offset: 0x0002C8D0
		public Geometry PositionAndDisplay(Geometry reservedSpace)
		{
			Rect? spanBoundsTmp = this.GetVisualSpanBounds();
			if (spanBoundsTmp == null || spanBoundsTmp.Value.IsEmpty)
			{
				return null;
			}
			Rect spanBounds = this.WpfTextViewRectToScreenRect(spanBoundsTmp.Value);
			Size desiredSize = this.ToScreenSize(this.PopupSize);
			Screen screen = new Screen(this.wpfTextView.VisualElement);
			Rect screenRect = screen.IsValid ? screen.DisplayRect : SystemParameters.WorkArea;
			Rect? popupRect = null;
			if ((this.style & PopupStyles.PositionClosest) != PopupStyles.None)
			{
				using (IEnumerator<Rect> enumerator = this.GetValidPositions(screenRect, reservedSpace, desiredSize, spanBounds, this.style).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Rect pos = enumerator.Current;
						popupRect = new Rect?(this.GetClosest(spanBounds, popupRect, pos, this.style));
					}
					goto IL_117;
				}
			}
			using (IEnumerator<Rect> enumerator = this.GetValidPositions(screenRect, reservedSpace, desiredSize, spanBounds, this.style).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					Rect pos2 = enumerator.Current;
					popupRect = new Rect?(pos2);
				}
			}
			IL_117:
			if (popupRect == null)
			{
				return null;
			}
			Rect viewRelativeRect = PopupHelper.TransformFromDevice(this.wpfTextView, popupRect.Value);
			bool isOpen = this.popup.IsOpen;
			if (!isOpen)
			{
				this.AddEvents();
			}
			if (this.popupZoomLevel != this.wpfTextView.ZoomLevel)
			{
				this.popup.IsOpen = false;
				PopupHelper.SetScaleTransform(this.wpfTextView, this.popup);
				this.popupZoomLevel = this.wpfTextView.ZoomLevel;
			}
			if (!isOpen)
			{
				this.popup.Child = this.content;
				this.popup.Visibility = Visibility.Visible;
			}
			this.popup.VerticalOffset = viewRelativeRect.Top;
			this.popup.HorizontalOffset = viewRelativeRect.Left;
			this.popup.IsOpen = true;
			return new RectangleGeometry(popupRect.Value);
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0002E8E0 File Offset: 0x0002CAE0
		private Rect GetClosest(Rect spanBounds, Rect? rect, Rect candidate, PopupStyles style)
		{
			if (rect == null)
			{
				return candidate;
			}
			double rectDist;
			double candidateDist;
			if ((style & PopupStyles.PositionLeftOrRight) != PopupStyles.None)
			{
				rectDist = this.GetHorizontalDistance(spanBounds, rect.Value);
				candidateDist = this.GetHorizontalDistance(spanBounds, candidate);
			}
			else
			{
				rectDist = this.GetVerticalDistance(spanBounds, rect.Value);
				candidateDist = this.GetVerticalDistance(spanBounds, candidate);
			}
			if (rectDist > candidateDist)
			{
				return candidate;
			}
			return rect.Value;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0002E940 File Offset: 0x0002CB40
		private double GetHorizontalDistance(Rect spanBounds, Rect rect)
		{
			double val = Math.Min(Math.Abs(rect.Left - spanBounds.Left), Math.Abs(rect.Right - spanBounds.Left));
			double b = Math.Min(Math.Abs(rect.Left - spanBounds.Right), Math.Abs(rect.Right - spanBounds.Right));
			return Math.Min(val, b);
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0002E9B0 File Offset: 0x0002CBB0
		private double GetVerticalDistance(Rect spanBounds, Rect rect)
		{
			double val = Math.Min(Math.Abs(rect.Top - spanBounds.Top), Math.Abs(rect.Bottom - spanBounds.Top));
			double b = Math.Min(Math.Abs(rect.Top - spanBounds.Bottom), Math.Abs(rect.Bottom - spanBounds.Bottom));
			return Math.Min(val, b);
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0002EA20 File Offset: 0x0002CC20
		private bool OverlapsReservedSpace(Geometry reservedSpace, Rect rect)
		{
			Rect rs = reservedSpace.Bounds;
			return rs.Left < rect.Right && rs.Right > rect.Left && rs.Top < rect.Bottom && rs.Bottom > rect.Top;
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0002EA76 File Offset: 0x0002CC76
		private IEnumerable<Rect> GetValidPositions(Rect screenRect, Geometry reservedSpace, Size desiredSize, Rect spanBounds, PopupStyles style)
		{
			List<Rect> possiblePositions = new List<Rect>();
			possiblePositions.AddRange(this.GetPositions(screenRect, reservedSpace, desiredSize, spanBounds, style));
			possiblePositions.AddRange(this.GetPositions(screenRect, reservedSpace, desiredSize, spanBounds, style ^ PopupStyles.PreferLeftOrTopPosition));
			bool isLeftRight = (style & PopupStyles.PositionLeftOrRight) > PopupStyles.None;
			foreach (Rect pos in possiblePositions)
			{
				if (isLeftRight)
				{
					if (pos.Left >= screenRect.Left && pos.Right <= screenRect.Right)
					{
						yield return pos;
					}
				}
				else if (pos.Top >= screenRect.Top && pos.Bottom <= screenRect.Bottom)
				{
					yield return pos;
				}
			}
			List<Rect>.Enumerator enumerator = default(List<Rect>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0002EAAB File Offset: 0x0002CCAB
		private IEnumerable<Rect> GetPositions(Rect screenRect, Geometry reservedSpace, Size desiredSize, Rect spanBounds, PopupStyles style)
		{
			Rect rect = this.GetPosition(screenRect, desiredSize, spanBounds, spanBounds, style);
			if (!this.OverlapsReservedSpace(reservedSpace, rect))
			{
				yield return rect;
			}
			Rect unionBounds = Rect.Union(reservedSpace.Bounds, spanBounds);
			if ((style & PopupStyles.PositionLeftOrRight) != PopupStyles.None)
			{
				Rect rect2 = ((style & PopupStyles.PreferLeftOrTopPosition) > PopupStyles.None) ? new Rect(unionBounds.Left - desiredSize.Width, spanBounds.Y, desiredSize.Width, desiredSize.Height) : new Rect(unionBounds.Right, spanBounds.Y, desiredSize.Width, desiredSize.Height);
				if (!this.OverlapsReservedSpace(reservedSpace, rect2))
				{
					yield return rect2;
				}
			}
			else
			{
				Rect rect3 = ((style & PopupStyles.PreferLeftOrTopPosition) > PopupStyles.None) ? new Rect(spanBounds.X, unionBounds.Top - desiredSize.Height, desiredSize.Width, desiredSize.Height) : new Rect(spanBounds.X, unionBounds.Bottom, desiredSize.Width, desiredSize.Height);
				if (!this.OverlapsReservedSpace(reservedSpace, rect3))
				{
					yield return rect3;
				}
			}
			Rect rect4 = this.GetPosition(screenRect, desiredSize, spanBounds, unionBounds, style);
			if (!this.OverlapsReservedSpace(reservedSpace, rect4))
			{
				yield return rect4;
			}
			yield break;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0002EAE0 File Offset: 0x0002CCE0
		private Rect GetPosition(Rect screenRect, Size desiredSize, Rect spanBounds, Rect reservedBounds, PopupStyles style)
		{
			double top;
			double left;
			if ((style & PopupStyles.PositionLeftOrRight) != PopupStyles.None)
			{
				bool flag = (style & PopupStyles.PreferLeftOrTopPosition) > PopupStyles.None;
				top = (((style & PopupStyles.RightOrBottomJustify) > PopupStyles.None) ? (spanBounds.Bottom - desiredSize.Height) : reservedBounds.Top);
				left = (flag ? (reservedBounds.Left - desiredSize.Width) : reservedBounds.Right);
				if (top < screenRect.Top)
				{
					top = screenRect.Top;
				}
				else if (top + desiredSize.Height > screenRect.Bottom)
				{
					top = screenRect.Bottom - desiredSize.Height;
				}
			}
			else
			{
				bool flag2 = (style & PopupStyles.PreferLeftOrTopPosition) > PopupStyles.None;
				bool rightJustify = (style & PopupStyles.RightOrBottomJustify) > PopupStyles.None;
				top = (flag2 ? (reservedBounds.Top - desiredSize.Height) : reservedBounds.Bottom);
				left = (rightJustify ? (spanBounds.Right - desiredSize.Width) : reservedBounds.Left);
				if (left < screenRect.Left)
				{
					left = screenRect.Left;
				}
				else if (left + desiredSize.Width > screenRect.Right)
				{
					left = screenRect.Right - desiredSize.Width;
				}
			}
			return new Rect(left, top, desiredSize.Width, desiredSize.Height);
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0002EC10 File Offset: 0x0002CE10
		private bool IsMouseOverSpan(MouseEventArgs e)
		{
			Rect? rect = this.GetVisualSpanBounds();
			if (rect == null)
			{
				return false;
			}
			Point point = e.MouseDevice.GetPosition(this.wpfTextView.VisualElement);
			point.X += this.wpfTextView.ViewportLeft;
			point.Y += this.wpfTextView.ViewportTop;
			return rect.Value.Contains(point);
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x0002EC88 File Offset: 0x0002CE88
		private bool IsMouseOverValidLocation(MouseEventArgs e)
		{
			return this.IsMouseOverSpan(e) || ((this.style & PopupStyles.DismissOnMouseLeaveTextOrContent) != PopupStyles.None && this.content.IsMouseOver);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x0002ECAC File Offset: 0x0002CEAC
		private void Content_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.popup.IsOpen)
			{
				return;
			}
			if (!this.IsMouseOverValidLocation(e))
			{
				this.spaceReservationManager.RemoveAgent(this);
			}
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x0002ECD2 File Offset: 0x0002CED2
		private void VisualElement_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			if (!this.popup.IsOpen)
			{
				return;
			}
			if (!this.IsMouseOverValidLocation(e))
			{
				this.spaceReservationManager.RemoveAgent(this);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0002ECF8 File Offset: 0x0002CEF8
		private void WpfTextView_LostAggregateFocus(object sender, EventArgs e)
		{
			this.spaceReservationManager.RemoveAgent(this);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0002ED07 File Offset: 0x0002CF07
		private void Window_LocationChanged(object sender, EventArgs e)
		{
			this.spaceReservationManager.RemoveAgent(this);
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0002ED16 File Offset: 0x0002CF16
		private void Content_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.wpfTextView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0002ED24 File Offset: 0x0002CF24
		private void AddEvents()
		{
			this.wpfTextView.LostAggregateFocus += this.WpfTextView_LostAggregateFocus;
			FrameworkElement fwElem = this.content as FrameworkElement;
			if (fwElem != null)
			{
				fwElem.SizeChanged += this.Content_SizeChanged;
			}
			Window window = Window.GetWindow(this.wpfTextView.VisualElement);
			if (window != null)
			{
				window.LocationChanged += this.Window_LocationChanged;
			}
			this.content.GotFocus += this.Content_GotFocus;
			this.content.LostFocus += this.Content_LostFocus;
			if ((this.style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) != PopupStyles.None)
			{
				this.wpfTextView.VisualElement.AddHandler(UIElement.PreviewMouseMoveEvent, new MouseEventHandler(this.VisualElement_PreviewMouseMove), true);
				if ((this.style & PopupStyles.DismissOnMouseLeaveTextOrContent) != PopupStyles.None)
				{
					this.content.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Content_MouseLeave), true);
				}
			}
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0002EE14 File Offset: 0x0002D014
		private void RemoveEvents()
		{
			this.wpfTextView.LostAggregateFocus -= this.WpfTextView_LostAggregateFocus;
			FrameworkElement fwElem = this.content as FrameworkElement;
			if (fwElem != null)
			{
				fwElem.SizeChanged -= this.Content_SizeChanged;
			}
			Window window = Window.GetWindow(this.wpfTextView.VisualElement);
			if (window != null)
			{
				window.LocationChanged -= this.Window_LocationChanged;
			}
			this.content.GotFocus -= this.Content_GotFocus;
			this.content.LostFocus -= this.Content_LostFocus;
			this.wpfTextView.VisualElement.PreviewMouseMove -= this.VisualElement_PreviewMouseMove;
			this.content.MouseLeave -= this.Content_MouseLeave;
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0002EEE0 File Offset: 0x0002D0E0
		public void Hide()
		{
			this.popup.Child = null;
			this.popup.Visibility = Visibility.Collapsed;
			this.popup.IsOpen = false;
			this.RemoveEvents();
		}

		// Token: 0x0400035D RID: 861
		private readonly ISpaceReservationManager spaceReservationManager;

		// Token: 0x0400035E RID: 862
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400035F RID: 863
		private readonly UIElement content;

		// Token: 0x04000360 RID: 864
		private readonly Popup popup;

		// Token: 0x04000361 RID: 865
		private PopupStyles style;

		// Token: 0x04000362 RID: 866
		private ITrackingSpan visualSpan;

		// Token: 0x04000363 RID: 867
		private double popupZoomLevel = double.NaN;
	}
}
