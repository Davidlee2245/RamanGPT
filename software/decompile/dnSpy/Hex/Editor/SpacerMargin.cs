using System;
using System.Windows;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200046A RID: 1130
	internal sealed class SpacerMargin : WpfHexViewMargin
	{
		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600258A RID: 9610 RVA: 0x0009E0F4 File Offset: 0x0009C2F4
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsSelectionMarginEnabled();
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x0009E10B File Offset: 0x0009C30B
		public override double MarginSize
		{
			get
			{
				return this.frameworkElement.ActualWidth;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x0009E118 File Offset: 0x0009C318
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.frameworkElement;
			}
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x0009E120 File Offset: 0x0009C320
		public SpacerMargin(WpfHexViewHost wpfHexViewHost)
		{
			this.frameworkElement = new FrameworkElement();
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			this.frameworkElement.Width = 10.0;
			this.frameworkElement.ClipToBounds = true;
			this.frameworkElement.IsHitTestVisible = false;
			this.UpdateVisibility();
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x0009E1A2 File Offset: 0x0009C3A2
		private void UpdateVisibility()
		{
			this.frameworkElement.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x0009E1BB File Offset: 0x0009C3BB
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals(marginName, "hex-Spacer"))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x0009E1D2 File Offset: 0x0009C3D2
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/SelectionMargin")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x0009E1EC File Offset: 0x0009C3EC
		protected override void DisposeCore()
		{
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x04000E8B RID: 3723
		private const int SELECTION_MARGIN_WIDTH = 10;

		// Token: 0x04000E8C RID: 3724
		private readonly FrameworkElement frameworkElement;

		// Token: 0x04000E8D RID: 3725
		private readonly WpfHexViewHost wpfHexViewHost;
	}
}
