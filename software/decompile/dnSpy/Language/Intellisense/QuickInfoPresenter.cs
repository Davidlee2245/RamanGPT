using System;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F2 RID: 754
	internal sealed class QuickInfoPresenter : QuickInfoPresenterBase, ICustomIntellisensePresenter, IIntellisensePresenter
	{
		// Token: 0x060019E9 RID: 6633 RVA: 0x00065CE0 File Offset: 0x00063EE0
		public QuickInfoPresenter(IQuickInfoSession session) : base(session)
		{
			this.wpfTextView = (session.TextView as IWpfTextView);
			Popup popup = new Popup();
			IWpfTextView wpfTextView = this.wpfTextView;
			popup.PlacementTarget = ((wpfTextView != null) ? wpfTextView.VisualElement : null);
			popup.Placement = PlacementMode.Relative;
			popup.Visibility = Visibility.Collapsed;
			popup.IsOpen = false;
			popup.AllowsTransparency = true;
			popup.UseLayoutRounding = true;
			popup.SnapsToDevicePixels = true;
			this.popup = popup;
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x00065D52 File Offset: 0x00063F52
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

		// Token: 0x060019EB RID: 6635 RVA: 0x00065D78 File Offset: 0x00063F78
		private bool RenderCore()
		{
			if (this.session.IsDismissed || this.session.TextView.IsClosed)
			{
				return false;
			}
			if (this.wpfTextView == null)
			{
				return false;
			}
			SnapshotPoint? point = this.session.GetTriggerPoint(this.session.TextView.TextSnapshot);
			if (point == null)
			{
				return false;
			}
			ITextViewLine line = this.session.TextView.TextViewLines.GetTextViewLineContainingBufferPosition(point.Value);
			if (line == null || line.VisibilityState == VisibilityState.Unattached)
			{
				return false;
			}
			TextBounds bounds = line.GetExtendedCharacterBounds(point.Value);
			this.popup.HorizontalOffset = bounds.Left - this.wpfTextView.ViewportLeft;
			this.popup.VerticalOffset = bounds.TextBottom - this.session.TextView.ViewportTop;
			PopupHelper.SetScaleTransform(this.wpfTextView, this.popup);
			this.popup.Child = this.control;
			this.popup.Visibility = Visibility.Visible;
			this.popup.IsOpen = true;
			this.wpfTextView.VisualElement.MouseLeave += this.VisualElement_MouseLeave;
			this.wpfTextView.VisualElement.MouseMove += this.VisualElement_MouseMove;
			this.popup.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Popup_MouseLeave), true);
			this.wpfTextView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.wpfTextView.LayoutChanged += this.TextView_LayoutChanged;
			return true;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x00065F13 File Offset: 0x00064113
		private void Popup_MouseLeave(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x00065F1C File Offset: 0x0006411C
		private void VisualElement_MouseLeave(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x060019EE RID: 6638 RVA: 0x00065F25 File Offset: 0x00064125
		private void TextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.session.Dismiss();
		}

		// Token: 0x060019EF RID: 6639 RVA: 0x00065F32 File Offset: 0x00064132
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			this.session.Dismiss();
		}

		// Token: 0x060019F0 RID: 6640 RVA: 0x00065F3F File Offset: 0x0006413F
		private void VisualElement_MouseMove(object sender, MouseEventArgs e)
		{
			this.DismissIfNeeded(e);
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x00065F48 File Offset: 0x00064148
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

		// Token: 0x060019F2 RID: 6642 RVA: 0x00065F6C File Offset: 0x0006416C
		private bool ShouldDismiss(MouseEventArgs e)
		{
			Point? mousePos = this.GetMousePoint(e.MouseDevice);
			return mousePos == null || ((!this.IsMouseWithinSpan(mousePos.Value) || !this.wpfTextView.VisualElement.IsMouseOver) && !this.popup.IsMouseOver);
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x00065FC4 File Offset: 0x000641C4
		private Point? GetMousePoint(MouseDevice device)
		{
			if (this.wpfTextView == null)
			{
				return null;
			}
			Point mousePos = device.GetPosition(this.wpfTextView.VisualElement);
			mousePos.X += this.wpfTextView.ViewportLeft;
			mousePos.Y += this.wpfTextView.ViewportTop;
			return new Point?(mousePos);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x00066030 File Offset: 0x00064230
		private bool IsMouseWithinSpan(Point mousePos)
		{
			ITrackingSpan applicableToSpan = this.session.ApplicableToSpan;
			if (applicableToSpan == null)
			{
				return false;
			}
			SnapshotSpan span = applicableToSpan.GetSpan(this.session.TextView.TextSnapshot);
			foreach (ITextViewLine textViewLine in this.session.TextView.TextViewLines.GetTextViewLinesIntersectingSpan(span))
			{
				foreach (TextBounds bounds in textViewLine.GetNormalizedTextBounds(span))
				{
					if (bounds.Left <= mousePos.X && mousePos.X < bounds.Right && bounds.Top <= mousePos.Y && mousePos.Y < bounds.Bottom)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060019F5 RID: 6645 RVA: 0x0006612C File Offset: 0x0006432C
		private void ClosePopup()
		{
			this.popup.IsOpen = false;
			this.popup.Visibility = Visibility.Collapsed;
			this.popup.Child = null;
		}

		// Token: 0x060019F6 RID: 6646 RVA: 0x00066154 File Offset: 0x00064354
		protected override void OnSessionDismissed()
		{
			this.ClosePopup();
			if (this.wpfTextView != null)
			{
				this.wpfTextView.VisualElement.MouseLeave -= this.VisualElement_MouseLeave;
				this.wpfTextView.VisualElement.MouseMove -= this.VisualElement_MouseMove;
				this.popup.RemoveHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.Popup_MouseLeave));
				this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
				this.wpfTextView.LayoutChanged -= this.TextView_LayoutChanged;
			}
		}

		// Token: 0x040009B0 RID: 2480
		private readonly Popup popup;

		// Token: 0x040009B1 RID: 2481
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040009B2 RID: 2482
		private bool renderCalled;
	}
}
