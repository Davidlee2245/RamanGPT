using System;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000412 RID: 1042
	internal sealed class BottomRightCornerMargin : WpfHexViewMargin
	{
		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x0008EFC6 File Offset: 0x0008D1C6
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x0008EFDD File Offset: 0x0008D1DD
		public override double MarginSize
		{
			get
			{
				return this.canvas.ActualHeight;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x0008EFEA File Offset: 0x0008D1EA
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.canvas;
			}
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x0008EFF4 File Offset: 0x0008D1F4
		public BottomRightCornerMargin(WpfHexViewHost wpfHexViewHost)
		{
			this.canvas = new Canvas();
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			this.canvas.SetResourceReference(Control.BackgroundProperty, "EnvironmentScrollBarBackground");
			this.UpdateVisibility();
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x0008F05F File Offset: 0x0008D25F
		private void UpdateVisibility()
		{
			this.canvas.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x0008F078 File Offset: 0x0008D278
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("BottomRightCornerMargin", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x0008F08F File Offset: 0x0008D28F
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x0008F0A9 File Offset: 0x0008D2A9
		protected override void DisposeCore()
		{
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
		}

		// Token: 0x04000D77 RID: 3447
		public const string NAME = "BottomRightCornerMargin";

		// Token: 0x04000D78 RID: 3448
		private readonly Canvas canvas;

		// Token: 0x04000D79 RID: 3449
		private readonly WpfHexViewHost wpfHexViewHost;
	}
}
