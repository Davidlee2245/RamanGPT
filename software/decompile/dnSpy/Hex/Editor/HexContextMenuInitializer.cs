using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Menus;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200042C RID: 1068
	internal sealed class HexContextMenuInitializer : IContextMenuInitializer
	{
		// Token: 0x060023D8 RID: 9176 RVA: 0x00095152 File Offset: 0x00093352
		public HexContextMenuInitializer(WpfHexView hexView) : this(hexView, hexView.VisualElement)
		{
		}

		// Token: 0x060023D9 RID: 9177 RVA: 0x00095161 File Offset: 0x00093361
		public HexContextMenuInitializer(WpfHexView hexView, FrameworkElement ctrl)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			this.hexView = hexView;
			if (ctrl == null)
			{
				throw new ArgumentNullException("ctrl");
			}
			this.ctrl = ctrl;
		}

		// Token: 0x060023DA RID: 9178 RVA: 0x00095195 File Offset: 0x00093395
		public void Initialize(IMenuItemContext context, ContextMenu menu)
		{
			if (!this.TrySetPlacement(context, menu))
			{
				this.ClearPlacementProperties();
			}
		}

		// Token: 0x060023DB RID: 9179 RVA: 0x000951A8 File Offset: 0x000933A8
		private bool TrySetPlacement(IMenuItemContext context, ContextMenu menu)
		{
			if (!context.OpenedFromKeyboard)
			{
				return false;
			}
			double caretRight;
			if (this.hexView.Caret.IsValuesCaretPresent && this.hexView.Caret.Position.Position.ActiveColumn == HexColumnType.Values)
			{
				caretRight = this.hexView.Caret.ValuesRight;
			}
			else
			{
				if (!this.hexView.Caret.IsAsciiCaretPresent || this.hexView.Caret.Position.Position.ActiveColumn != HexColumnType.Ascii)
				{
					return false;
				}
				caretRight = this.hexView.Caret.AsciiRight;
			}
			HexViewLine line = this.hexView.Caret.ContainingHexViewLine;
			menu.HorizontalOffset = Math.Min(Math.Max(0.0, caretRight - this.hexView.ViewportLeft), this.hexView.ViewportWidth);
			menu.VerticalOffset = Math.Min(Math.Max(0.0, line.TextBottom - this.hexView.ViewportTop), this.hexView.ViewportHeight);
			ContextMenuService.SetPlacement(this.ctrl, PlacementMode.Relative);
			ContextMenuService.SetPlacementTarget(this.ctrl, this.hexView.VisualElement);
			menu.Closed += delegate(object s, RoutedEventArgs e2)
			{
				this.ClearPlacementProperties();
			};
			return true;
		}

		// Token: 0x060023DC RID: 9180 RVA: 0x000952FE File Offset: 0x000934FE
		private void ClearPlacementProperties()
		{
			this.ctrl.ClearValue(ContextMenuService.PlacementProperty);
			this.ctrl.ClearValue(ContextMenuService.PlacementTargetProperty);
		}

		// Token: 0x04000DDB RID: 3547
		private readonly WpfHexView hexView;

		// Token: 0x04000DDC RID: 3548
		private readonly FrameworkElement ctrl;
	}
}
