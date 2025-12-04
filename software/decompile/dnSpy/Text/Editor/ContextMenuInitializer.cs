using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using dnSpy.Contracts.Menus;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C9 RID: 201
	internal sealed class ContextMenuInitializer : IContextMenuInitializer
	{
		// Token: 0x06000749 RID: 1865 RVA: 0x000216B5 File Offset: 0x0001F8B5
		public ContextMenuInitializer(IWpfTextView textView) : this(textView, textView.VisualElement)
		{
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000216C4 File Offset: 0x0001F8C4
		public ContextMenuInitializer(IWpfTextView textView, FrameworkElement ctrl)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			this.textView = textView;
			if (ctrl == null)
			{
				throw new ArgumentNullException("ctrl");
			}
			this.ctrl = ctrl;
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x000216F8 File Offset: 0x0001F8F8
		public void Initialize(IMenuItemContext context, ContextMenu menu)
		{
			if (!this.TrySetPlacement(context, menu))
			{
				this.ClearPlacementProperties();
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0002170C File Offset: 0x0001F90C
		private bool TrySetPlacement(IMenuItemContext context, ContextMenu menu)
		{
			if (!context.OpenedFromKeyboard)
			{
				return false;
			}
			ITextViewLine line = this.textView.Caret.ContainingTextViewLine;
			menu.HorizontalOffset = Math.Min(Math.Max(0.0, this.textView.Caret.Right - this.textView.ViewportLeft), this.textView.ViewportWidth);
			menu.VerticalOffset = Math.Min(Math.Max(0.0, line.TextBottom - this.textView.ViewportTop), this.textView.ViewportHeight);
			ContextMenuService.SetPlacement(this.ctrl, PlacementMode.Relative);
			ContextMenuService.SetPlacementTarget(this.ctrl, this.textView.VisualElement);
			menu.Closed += delegate(object s, RoutedEventArgs e2)
			{
				this.ClearPlacementProperties();
			};
			return true;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x000217DF File Offset: 0x0001F9DF
		private void ClearPlacementProperties()
		{
			this.ctrl.ClearValue(ContextMenuService.PlacementProperty);
			this.ctrl.ClearValue(ContextMenuService.PlacementTargetProperty);
		}

		// Token: 0x04000270 RID: 624
		private readonly IWpfTextView textView;

		// Token: 0x04000271 RID: 625
		private readonly FrameworkElement ctrl;
	}
}
