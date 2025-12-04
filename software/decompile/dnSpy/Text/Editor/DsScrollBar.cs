using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000E9 RID: 233
	internal abstract class DsScrollBar : ScrollBar
	{
		// Token: 0x060007F0 RID: 2032 RVA: 0x00023E7E File Offset: 0x0002207E
		protected DsScrollBar()
		{
			base.Scroll += this.DsScrollBar_Scroll;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00023E98 File Offset: 0x00022098
		private void DsScrollBar_Scroll(object sender, ScrollEventArgs e)
		{
			this.OnScroll(e);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00023EA4 File Offset: 0x000220A4
		protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			bool old = this.isShiftClick;
			this.isShiftClick = ((Keyboard.Modifiers & ModifierKeys.Shift) > ModifierKeys.None);
			try
			{
				base.OnPreviewMouseLeftButtonDown(e);
			}
			finally
			{
				this.isShiftClick = old;
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00023EEC File Offset: 0x000220EC
		protected override void OnValueChanged(double oldValue, double newValue)
		{
			base.OnValueChanged(oldValue, newValue);
			if (this.isShiftClick)
			{
				this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbPosition, newValue));
			}
		}

		// Token: 0x060007F4 RID: 2036
		protected abstract void OnScroll(ScrollEventArgs e);

		// Token: 0x060007F5 RID: 2037 RVA: 0x00023F0C File Offset: 0x0002210C
		protected override void OnContextMenuOpening(ContextMenuEventArgs e)
		{
			base.ClearValue(FrameworkElement.ContextMenuProperty);
			base.OnContextMenuOpening(e);
			ContextMenu ctxMenu = base.ContextMenu;
			if (ctxMenu != null)
			{
				if (base.IsEnabled)
				{
					ctxMenu.PlacementTarget = this;
					ctxMenu.IsOpen = true;
				}
				e.Handled = true;
			}
		}

		// Token: 0x0400028F RID: 655
		private bool isShiftClick;
	}
}
