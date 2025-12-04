using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Controls;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000443 RID: 1091
	internal sealed class HexPopupSpaceReservationAgent : HexSpaceReservationAgent
	{
		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002496 RID: 9366 RVA: 0x00099FFE File Offset: 0x000981FE
		private bool IsVisible
		{
			get
			{
				return this.popup.Child != null;
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x0009A00E File Offset: 0x0009820E
		public override bool HasFocus
		{
			get
			{
				return this.IsVisible && this.popup.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06002498 RID: 9368 RVA: 0x0009A025 File Offset: 0x00098225
		public override bool IsMouseOver
		{
			get
			{
				return this.IsVisible && this.popup.IsMouseOver;
			}
		}

		// Token: 0x140000A3 RID: 163
		// (add) Token: 0x06002499 RID: 9369 RVA: 0x0009A03C File Offset: 0x0009823C
		// (remove) Token: 0x0600249A RID: 9370 RVA: 0x0009A074 File Offset: 0x00098274
		public override event EventHandler GotFocus;

		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x0600249B RID: 9371 RVA: 0x0009A0AC File Offset: 0x000982AC
		// (remove) Token: 0x0600249C RID: 9372 RVA: 0x0009A0E4 File Offset: 0x000982E4
		public override event EventHandler LostFocus;

		// Token: 0x0600249D RID: 9373 RVA: 0x0009A11C File Offset: 0x0009831C
		public HexPopupSpaceReservationAgent(HexSpaceReservationManager spaceReservationManager, WpfHexView wpfHexView, HexLineSpan lineSpan, PopupStyles style, UIElement content)
		{
			if (lineSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			if (spaceReservationManager == null)
			{
				throw new ArgumentNullException("spaceReservationManager");
			}
			this.spaceReservationManager = spaceReservationManager;
			this.wpfHexView = wpfHexView;
			this.lineSpan = lineSpan;
			this.style = style;
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.content = content;
			this.popup = new Popup
			{
				PlacementTarget = wpfHexView.VisualElement,
				Placement = PlacementMode.Relative,
				Visibility = Visibility.Collapsed,
				IsOpen = false,
				AllowsTransparency = true,
				UseLayoutRounding = true,
				SnapsToDevicePixels = true
			};
		}

		// Token: 0x0600249E RID: 9374 RVA: 0x0009A1E5 File Offset: 0x000983E5
		private void Content_GotFocus(object sender, RoutedEventArgs e)
		{
			EventHandler gotFocus = this.GotFocus;
			if (gotFocus == null)
			{
				return;
			}
			gotFocus(this, EventArgs.Empty);
		}

		// Token: 0x0600249F RID: 9375 RVA: 0x0009A1FD File Offset: 0x000983FD
		private void Content_LostFocus(object sender, RoutedEventArgs e)
		{
			EventHandler lostFocus = this.LostFocus;
			if (lostFocus == null)
			{
				return;
			}
			lostFocus(this, EventArgs.Empty);
		}

		// Token: 0x060024A0 RID: 9376 RVA: 0x0009A215 File Offset: 0x00098415
		internal void Update(HexLineSpan lineSpan, PopupStyles style)
		{
			if (lineSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			if ((style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) == (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent))
			{
				throw new ArgumentOutOfRangeException("style");
			}
			this.lineSpan = lineSpan;
			this.style = style;
			this.wpfHexView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x0009A254 File Offset: 0x00098454
		private Rect? GetVisualSpanBounds()
		{
			Collection<HexViewLine> lines = this.wpfHexView.HexViewLines.GetHexViewLinesIntersectingSpan(this.lineSpan.BufferSpan);
			if (lines.Count == 0)
			{
				return null;
			}
			double left = double.PositiveInfinity;
			double right = double.NegativeInfinity;
			double top = double.PositiveInfinity;
			double bottom = double.NegativeInfinity;
			foreach (HexViewLine line in lines)
			{
				if (line.IsVisible())
				{
					foreach (TextBounds textBounds in this.GetTextBounds(line))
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

		// Token: 0x060024A2 RID: 9378 RVA: 0x0009A3DC File Offset: 0x000985DC
		private IList<TextBounds> GetTextBounds(HexViewLine line)
		{
			if (this.lineSpan.IsTextSpan)
			{
				if (this.lineSpan.TextSpan.Value.Length != 0)
				{
					return line.GetNormalizedTextBounds(this.lineSpan);
				}
				if (line.BufferSpan.Contains(this.lineSpan.BufferSpan))
				{
					TextBounds bounds = line.GetCharacterBounds(this.lineSpan.TextSpan.Value.Start);
					bounds = new TextBounds(bounds.Leading, bounds.Top, 0.0, bounds.Height, bounds.TextTop, bounds.TextHeight);
					return new TextBounds[]
					{
						bounds
					};
				}
				return Array.Empty<TextBounds>();
			}
			else
			{
				HexBufferSpan fullSpan = this.lineSpan.BufferSpan;
				if (!(fullSpan.Length == 0))
				{
					return line.GetNormalizedTextBounds(this.lineSpan);
				}
				if (line.BufferSpan.Contains(fullSpan))
				{
					return line.GetNormalizedTextBounds(fullSpan, this.lineSpan.SelectionFlags.Value);
				}
				return Array.Empty<TextBounds>();
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x0009A510 File Offset: 0x00098710
		private Size PopupSize
		{
			get
			{
				Size maxSize = HexPopupHelper.GetMaxSize(this.wpfHexView);
				this.content.Measure(maxSize);
				return new Size(Math.Min(this.content.DesiredSize.Width, maxSize.Width), Math.Min(this.content.DesiredSize.Height, maxSize.Height));
			}
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x0009A578 File Offset: 0x00098778
		private Size ToScreenSize(Size size)
		{
			return HexPopupHelper.TransformToDevice(this.wpfHexView, size);
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x0009A586 File Offset: 0x00098786
		private Rect WpfHexViewRectToScreenRect(Rect wpfHexViewRect)
		{
			wpfHexViewRect.X -= this.wpfHexView.ViewportLeft;
			wpfHexViewRect.Y -= this.wpfHexView.ViewportTop;
			return this.ToScreenRect(wpfHexViewRect);
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x0009A5C1 File Offset: 0x000987C1
		private Rect ToScreenRect(Rect wpfRect)
		{
			return new Rect(this.ToScreenPoint(wpfRect.TopLeft), this.ToScreenPoint(wpfRect.BottomRight));
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x0009A5E2 File Offset: 0x000987E2
		private Point ToScreenPoint(Point point)
		{
			return this.wpfHexView.VisualElement.PointToScreen(point);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x0009A5F8 File Offset: 0x000987F8
		public override Geometry PositionAndDisplay(Geometry reservedSpace)
		{
			Rect? spanBoundsTmp = this.GetVisualSpanBounds();
			if (spanBoundsTmp == null || spanBoundsTmp.Value.IsEmpty)
			{
				return null;
			}
			Rect spanBounds = this.WpfHexViewRectToScreenRect(spanBoundsTmp.Value);
			Size desiredSize = this.ToScreenSize(this.PopupSize);
			Screen screen = new Screen(this.wpfHexView.VisualElement);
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
			Rect viewRelativeRect = HexPopupHelper.TransformFromDevice(this.wpfHexView, popupRect.Value);
			bool isOpen = this.popup.IsOpen;
			if (!isOpen)
			{
				this.AddEvents();
			}
			if (this.popupZoomLevel != this.wpfHexView.ZoomLevel)
			{
				this.popup.IsOpen = false;
				HexPopupHelper.SetScaleTransform(this.wpfHexView, this.popup);
				this.popupZoomLevel = this.wpfHexView.ZoomLevel;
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

		// Token: 0x060024A9 RID: 9385 RVA: 0x0009A808 File Offset: 0x00098A08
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

		// Token: 0x060024AA RID: 9386 RVA: 0x0009A868 File Offset: 0x00098A68
		private double GetHorizontalDistance(Rect spanBounds, Rect rect)
		{
			double val = Math.Min(Math.Abs(rect.Left - spanBounds.Left), Math.Abs(rect.Right - spanBounds.Left));
			double b = Math.Min(Math.Abs(rect.Left - spanBounds.Right), Math.Abs(rect.Right - spanBounds.Right));
			return Math.Min(val, b);
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x0009A8D8 File Offset: 0x00098AD8
		private double GetVerticalDistance(Rect spanBounds, Rect rect)
		{
			double val = Math.Min(Math.Abs(rect.Top - spanBounds.Top), Math.Abs(rect.Bottom - spanBounds.Top));
			double b = Math.Min(Math.Abs(rect.Top - spanBounds.Bottom), Math.Abs(rect.Bottom - spanBounds.Bottom));
			return Math.Min(val, b);
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x0009A948 File Offset: 0x00098B48
		private bool OverlapsReservedSpace(Geometry reservedSpace, Rect rect)
		{
			Rect rs = reservedSpace.Bounds;
			return rs.Left < rect.Right && rs.Right > rect.Left && rs.Top < rect.Bottom && rs.Bottom > rect.Top;
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x0009A99E File Offset: 0x00098B9E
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

		// Token: 0x060024AE RID: 9390 RVA: 0x0009A9D3 File Offset: 0x00098BD3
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

		// Token: 0x060024AF RID: 9391 RVA: 0x0009AA08 File Offset: 0x00098C08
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

		// Token: 0x060024B0 RID: 9392 RVA: 0x0009AB38 File Offset: 0x00098D38
		private bool IsMouseOverSpan(MouseEventArgs e)
		{
			Rect? rect = this.GetVisualSpanBounds();
			if (rect == null)
			{
				return false;
			}
			Point point = e.MouseDevice.GetPosition(this.wpfHexView.VisualElement);
			point.X += this.wpfHexView.ViewportLeft;
			point.Y += this.wpfHexView.ViewportTop;
			return rect.Value.Contains(point);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x0009ABB0 File Offset: 0x00098DB0
		private bool IsMouseOverValidLocation(MouseEventArgs e)
		{
			return this.IsMouseOverSpan(e) || ((this.style & PopupStyles.DismissOnMouseLeaveTextOrContent) != PopupStyles.None && this.content.IsMouseOver);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x0009ABD4 File Offset: 0x00098DD4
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

		// Token: 0x060024B3 RID: 9395 RVA: 0x0009ABFA File Offset: 0x00098DFA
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

		// Token: 0x060024B4 RID: 9396 RVA: 0x0009AC20 File Offset: 0x00098E20
		private void WpfHexView_LostAggregateFocus(object sender, EventArgs e)
		{
			this.spaceReservationManager.RemoveAgent(this);
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x0009AC2F File Offset: 0x00098E2F
		private void Window_LocationChanged(object sender, EventArgs e)
		{
			this.spaceReservationManager.RemoveAgent(this);
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x0009AC3E File Offset: 0x00098E3E
		private void Content_SizeChanged(object sender, SizeChangedEventArgs e)
		{
			this.wpfHexView.QueueSpaceReservationStackRefresh();
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x0009AC4C File Offset: 0x00098E4C
		private void AddEvents()
		{
			this.wpfHexView.LostAggregateFocus += this.WpfHexView_LostAggregateFocus;
			FrameworkElement fwElem = this.content as FrameworkElement;
			if (fwElem != null)
			{
				fwElem.SizeChanged += this.Content_SizeChanged;
			}
			Window window = Window.GetWindow(this.wpfHexView.VisualElement);
			if (window != null)
			{
				window.LocationChanged += this.Window_LocationChanged;
			}
			this.content.GotFocus += this.Content_GotFocus;
			this.content.LostFocus += this.Content_LostFocus;
			if ((this.style & (PopupStyles.DismissOnMouseLeaveText | PopupStyles.DismissOnMouseLeaveTextOrContent)) != PopupStyles.None)
			{
				this.wpfHexView.VisualElement.AddHandler(UIElement.PreviewMouseMoveEvent, new MouseEventHandler(this.VisualElement_PreviewMouseMove), true);
				if ((this.style & PopupStyles.DismissOnMouseLeaveTextOrContent) != PopupStyles.None)
				{
					this.content.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Content_MouseLeave), true);
				}
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x0009AD3C File Offset: 0x00098F3C
		private void RemoveEvents()
		{
			this.wpfHexView.LostAggregateFocus -= this.WpfHexView_LostAggregateFocus;
			FrameworkElement fwElem = this.content as FrameworkElement;
			if (fwElem != null)
			{
				fwElem.SizeChanged -= this.Content_SizeChanged;
			}
			Window window = Window.GetWindow(this.wpfHexView.VisualElement);
			if (window != null)
			{
				window.LocationChanged -= this.Window_LocationChanged;
			}
			this.content.GotFocus -= this.Content_GotFocus;
			this.content.LostFocus -= this.Content_LostFocus;
			this.wpfHexView.VisualElement.PreviewMouseMove -= this.VisualElement_PreviewMouseMove;
			this.content.MouseLeave -= this.Content_MouseLeave;
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x0009AE08 File Offset: 0x00099008
		public override void Hide()
		{
			this.popup.Child = null;
			this.popup.Visibility = Visibility.Collapsed;
			this.popup.IsOpen = false;
			this.RemoveEvents();
		}

		// Token: 0x04000E3D RID: 3645
		private readonly HexSpaceReservationManager spaceReservationManager;

		// Token: 0x04000E3E RID: 3646
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E3F RID: 3647
		private readonly UIElement content;

		// Token: 0x04000E40 RID: 3648
		private readonly Popup popup;

		// Token: 0x04000E41 RID: 3649
		private PopupStyles style;

		// Token: 0x04000E42 RID: 3650
		private HexLineSpan lineSpan;

		// Token: 0x04000E43 RID: 3651
		private double popupZoomLevel = double.NaN;
	}
}
