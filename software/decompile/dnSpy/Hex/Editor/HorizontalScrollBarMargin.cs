using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200045A RID: 1114
	internal sealed class HorizontalScrollBarMargin : WpfHexViewMargin
	{
		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x0009D66E File Offset: 0x0009B86E
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06002550 RID: 9552 RVA: 0x0009D685 File Offset: 0x0009B885
		public override double MarginSize
		{
			get
			{
				return this.theScrollBar.ActualHeight;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x0009D692 File Offset: 0x0009B892
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.theScrollBar;
			}
		}

		// Token: 0x06002552 RID: 9554 RVA: 0x0009D69C File Offset: 0x0009B89C
		public HorizontalScrollBarMargin(WpfHexViewHost wpfHexViewHost)
		{
			this.theScrollBar = new HorizontalScrollBarMargin.TheScrollBar(this);
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			this.theScrollBar.IsVisibleChanged += this.HorizontalScrollBarMargin_IsVisibleChanged;
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			this.theScrollBar.SetResourceReference(FrameworkElement.StyleProperty, typeof(ScrollBar));
			this.theScrollBar.VerticalAlignment = VerticalAlignment.Top;
			this.theScrollBar.Orientation = Orientation.Horizontal;
			this.theScrollBar.SmallChange = 12.0;
			this.theScrollBar.Minimum = 0.0;
			this.UpdateVisibility();
		}

		// Token: 0x06002553 RID: 9555 RVA: 0x0009D764 File Offset: 0x0009B964
		private void UpdateVisibility()
		{
			this.theScrollBar.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x06002554 RID: 9556 RVA: 0x0009D77D File Offset: 0x0009B97D
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("hex-HorizontalScrollBar", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x06002555 RID: 9557 RVA: 0x0009D794 File Offset: 0x0009B994
		private void OnScroll(double value)
		{
			if (!this.Enabled)
			{
				return;
			}
			this.wpfHexViewHost.HexView.ViewportLeft = value;
		}

		// Token: 0x06002556 RID: 9558 RVA: 0x0009D7B0 File Offset: 0x0009B9B0
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x06002557 RID: 9559 RVA: 0x0009D7CC File Offset: 0x0009B9CC
		private void HorizontalScrollBarMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			if (this.theScrollBar.Visibility == Visibility.Visible)
			{
				this.RegisterEvents();
				this.theScrollBar.IsEnabled = true;
				this.theScrollBar.LargeChange = this.wpfHexViewHost.HexView.ViewportWidth;
				this.theScrollBar.ViewportSize = this.wpfHexViewHost.HexView.ViewportWidth;
				this.UpdateMaximum();
				this.theScrollBar.Value = this.wpfHexViewHost.HexView.ViewportLeft;
				return;
			}
			this.UnregisterEvents();
		}

		// Token: 0x06002558 RID: 9560 RVA: 0x0009D858 File Offset: 0x0009BA58
		private void HexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.theScrollBar.LargeChange = this.wpfHexViewHost.HexView.ViewportWidth;
			this.theScrollBar.ViewportSize = this.wpfHexViewHost.HexView.ViewportWidth;
			this.UpdateMaximum();
			this.theScrollBar.Value = this.wpfHexViewHost.HexView.ViewportLeft;
		}

		// Token: 0x06002559 RID: 9561 RVA: 0x0009D8BC File Offset: 0x0009BABC
		private void UpdateMaximum()
		{
			this.theScrollBar.Maximum = Math.Max(this.wpfHexViewHost.HexView.ViewportLeft, this.wpfHexViewHost.HexView.MaxTextRightCoordinate - this.wpfHexViewHost.HexView.ViewportWidth + 0.0);
		}

		// Token: 0x0600255A RID: 9562 RVA: 0x0009D914 File Offset: 0x0009BB14
		private void RegisterEvents()
		{
			if (this.hasRegisteredEvents)
			{
				return;
			}
			if (this.wpfHexViewHost.IsClosed)
			{
				return;
			}
			this.hasRegisteredEvents = true;
			this.wpfHexViewHost.HexView.LayoutChanged += this.HexView_LayoutChanged;
		}

		// Token: 0x0600255B RID: 9563 RVA: 0x0009D950 File Offset: 0x0009BB50
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfHexViewHost.HexView.LayoutChanged -= this.HexView_LayoutChanged;
		}

		// Token: 0x0600255C RID: 9564 RVA: 0x0009D975 File Offset: 0x0009BB75
		protected override void DisposeCore()
		{
			this.theScrollBar.IsVisibleChanged -= this.HorizontalScrollBarMargin_IsVisibleChanged;
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEvents();
		}

		// Token: 0x04000E72 RID: 3698
		private readonly HorizontalScrollBarMargin.TheScrollBar theScrollBar;

		// Token: 0x04000E73 RID: 3699
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000E74 RID: 3700
		private bool hasRegisteredEvents;

		// Token: 0x02000AAC RID: 2732
		private sealed class TheScrollBar : DsScrollBar
		{
			// Token: 0x06004463 RID: 17507 RVA: 0x000FE6E4 File Offset: 0x000FC8E4
			public TheScrollBar(HorizontalScrollBarMargin owner)
			{
				this.owner = owner;
			}

			// Token: 0x06004464 RID: 17508 RVA: 0x000FE6F3 File Offset: 0x000FC8F3
			protected override void OnScroll(ScrollEventArgs e)
			{
				this.owner.OnScroll(base.Value);
			}

			// Token: 0x04001E55 RID: 7765
			private readonly HorizontalScrollBarMargin owner;
		}
	}
}
