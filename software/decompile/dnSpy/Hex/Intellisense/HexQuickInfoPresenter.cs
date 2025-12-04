using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Hex.Intellisense;
using dnSpy.Hex.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x0200036C RID: 876
	internal sealed class HexQuickInfoPresenter : HexQuickInfoPresenterBase, IHexCustomIntellisensePresenter
	{
		// Token: 0x06001E30 RID: 7728 RVA: 0x000762C8 File Offset: 0x000744C8
		public HexQuickInfoPresenter(HexQuickInfoSession session) : base(session)
		{
			this.wpfHexView = (session.HexView as WpfHexView);
			Popup popup = new Popup();
			WpfHexView wpfHexView = this.wpfHexView;
			popup.PlacementTarget = ((wpfHexView != null) ? wpfHexView.VisualElement : null);
			popup.Placement = PlacementMode.Relative;
			popup.Visibility = Visibility.Collapsed;
			popup.IsOpen = false;
			popup.AllowsTransparency = true;
			popup.UseLayoutRounding = true;
			popup.SnapsToDevicePixels = true;
			this.popup = popup;
			Point? mousePos = this.GetMousePoint(Mouse.PrimaryDevice);
			if (mousePos == null || !this.IsMouseWithinSpan(mousePos.Value))
			{
				session.Dismiss();
			}
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x00076364 File Offset: 0x00074564
		public void Render()
		{
			if (this.renderCalled)
			{
				return;
			}
			this.renderCalled = true;
			if (!this.RenderCore())
			{
				this.session.Dismiss();
			}
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x0007638C File Offset: 0x0007458C
		private bool RenderCore()
		{
			if (this.session.IsDismissed || this.session.HexView.IsClosed)
			{
				return false;
			}
			if (this.wpfHexView == null)
			{
				return false;
			}
			HexCellPosition point = this.session.TriggerPoint;
			if (point.IsDefault)
			{
				return false;
			}
			HexViewLine line = this.session.HexView.HexViewLines.GetHexViewLineContainingBufferPosition(point.BufferPosition);
			if (line == null || line.VisibilityState == VisibilityState.Unattached)
			{
				return false;
			}
			int linePosition = line.BufferLine.GetLinePosition(point).GetValueOrDefault();
			TextBounds bounds = line.GetExtendedCharacterBounds(linePosition);
			this.popup.HorizontalOffset = bounds.Left - this.wpfHexView.ViewportLeft;
			this.popup.VerticalOffset = bounds.TextBottom - this.session.HexView.ViewportTop;
			HexPopupHelper.SetScaleTransform(this.wpfHexView, this.popup);
			this.popup.Child = this.control;
			this.popup.Visibility = Visibility.Visible;
			this.popup.IsOpen = true;
			this.wpfHexView.VisualElement.MouseLeave += this.VisualElement_MouseLeave;
			this.wpfHexView.VisualElement.MouseMove += this.VisualElement_MouseMove;
			this.popup.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Popup_MouseLeave), true);
			this.wpfHexView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.wpfHexView.LayoutChanged += this.HexView_LayoutChanged;
			return true;
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x00076527 File Offset: 0x00074727
		private void Popup_MouseLeave(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00076530 File Offset: 0x00074730
		private void VisualElement_MouseLeave(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x00076539 File Offset: 0x00074739
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.session.Dismiss();
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x00076546 File Offset: 0x00074746
		private void Caret_PositionChanged(object sender, HexCaretPositionChangedEventArgs e)
		{
			this.session.Dismiss();
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x00076553 File Offset: 0x00074753
		private void VisualElement_MouseMove(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x0007655C File Offset: 0x0007475C
		private void DismissIfNeeded(MouseEventArgs e)
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			if (this.ShouldDismiss(e))
			{
				this.session.Dismiss();
			}
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x00076580 File Offset: 0x00074780
		private bool ShouldDismiss(MouseEventArgs e)
		{
			Point? mousePos = this.GetMousePoint(e.MouseDevice);
			return mousePos == null || ((!this.IsMouseWithinSpan(mousePos.Value) || !this.wpfHexView.VisualElement.IsMouseOver) && !this.popup.IsMouseOver);
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x000765D8 File Offset: 0x000747D8
		private Point? GetMousePoint(MouseDevice device)
		{
			if (this.wpfHexView == null)
			{
				return null;
			}
			Point mousePos = device.GetPosition(this.wpfHexView.VisualElement);
			mousePos.X += this.wpfHexView.ViewportLeft;
			mousePos.Y += this.wpfHexView.ViewportTop;
			return new Point?(mousePos);
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x00076644 File Offset: 0x00074844
		private bool IsMouseWithinSpan(Point mousePos)
		{
			HexBufferSpanSelection applicableToSpan = this.session.ApplicableToSpan;
			if (applicableToSpan.IsDefault)
			{
				return false;
			}
			foreach (HexViewLine hexViewLine in this.session.HexView.HexViewLines.GetHexViewLinesIntersectingSpan(applicableToSpan.BufferSpan))
			{
				foreach (TextBounds bounds in hexViewLine.GetNormalizedTextBounds(applicableToSpan))
				{
					if (bounds.Left <= mousePos.X && mousePos.X < bounds.Right && bounds.Top <= mousePos.Y && mousePos.Y < bounds.Bottom)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x00076734 File Offset: 0x00074934
		private void ClosePopup()
		{
			this.popup.IsOpen = false;
			this.popup.Visibility = Visibility.Collapsed;
			this.popup.Child = null;
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0007675C File Offset: 0x0007495C
		protected override void OnSessionDismissed()
		{
			this.ClosePopup();
			if (this.wpfHexView != null)
			{
				this.wpfHexView.VisualElement.MouseLeave -= this.VisualElement_MouseLeave;
				this.wpfHexView.VisualElement.MouseMove -= this.VisualElement_MouseMove;
				this.popup.RemoveHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Popup_MouseLeave));
				this.wpfHexView.Caret.PositionChanged -= this.Caret_PositionChanged;
				this.wpfHexView.LayoutChanged -= this.HexView_LayoutChanged;
			}
		}

		// Token: 0x04000AF9 RID: 2809
		private readonly Popup popup;

		// Token: 0x04000AFA RID: 2810
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000AFB RID: 2811
		private bool renderCalled;
	}
}
