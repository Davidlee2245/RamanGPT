using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Operations;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200047A RID: 1146
	internal sealed class ZoomControlMargin : WpfHexViewMargin
	{
		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002676 RID: 9846 RVA: 0x000A2493 File Offset: 0x000A0693
		public override bool Enabled
		{
			get
			{
				return this.wpfHexViewHost.HexView.Options.IsZoomControlEnabled() && this.wpfHexViewHost.HexView.Options.IsHorizontalScrollBarEnabled();
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002677 RID: 9847 RVA: 0x000A24C3 File Offset: 0x000A06C3
		public override double MarginSize
		{
			get
			{
				return this.zoomControl.ActualHeight;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002678 RID: 9848 RVA: 0x000A24D0 File Offset: 0x000A06D0
		public override FrameworkElement VisualElement
		{
			get
			{
				return this.zoomControl;
			}
		}

		// Token: 0x06002679 RID: 9849 RVA: 0x000A24D8 File Offset: 0x000A06D8
		public ZoomControlMargin(WpfHexViewHost wpfHexViewHost, HexEditorOperations editorOperations)
		{
			this.zoomControl = new ZoomControlMargin.TheZoomControl(this);
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			this.wpfHexViewHost = wpfHexViewHost;
			if (editorOperations == null)
			{
				throw new ArgumentNullException("editorOperations");
			}
			this.editorOperations = editorOperations;
			wpfHexViewHost.HexView.Options.OptionChanged += this.Options_OptionChanged;
			this.zoomControl.SetResourceReference(FrameworkElement.StyleProperty, typeof(ComboBox));
			this.zoomControl.SetResourceReference(ItemsControl.ItemContainerStyleProperty, typeof(ComboBoxItem));
			this.zoomControl.MinHeight = 0.0;
			this.zoomControl.Margin = new Thickness(0.0);
			this.zoomControl.Width = 60.0;
			this.UpdateVisibility();
		}

		// Token: 0x0600267A RID: 9850 RVA: 0x000A25BA File Offset: 0x000A07BA
		private void UpdateVisibility()
		{
			this.zoomControl.Visibility = (this.Enabled ? Visibility.Visible : Visibility.Collapsed);
		}

		// Token: 0x0600267B RID: 9851 RVA: 0x000A25D3 File Offset: 0x000A07D3
		public override HexViewMargin GetHexViewMargin(string marginName)
		{
			if (!StringComparer.OrdinalIgnoreCase.Equals("hex-ZoomControl", marginName))
			{
				return null;
			}
			return this;
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x000A25EC File Offset: 0x000A07EC
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "HexViewHost/ZoomControl" || e.OptionId == "HexViewHost/HorizontalScrollBar")
			{
				this.UpdateVisibility();
				return;
			}
			if (this.Enabled && e.OptionId == "WpfHexView/ZoomLevel")
			{
				this.zoomControl.UpdateTextWithZoomLevel();
			}
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x000A2649 File Offset: 0x000A0849
		private void HexView_ZoomLevelChanged(object sender, ZoomLevelChangedEventArgs e)
		{
			this.zoomControl.UpdateTextWithZoomLevel();
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x000A2656 File Offset: 0x000A0856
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
			this.wpfHexViewHost.HexView.ZoomLevelChanged += this.HexView_ZoomLevelChanged;
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x000A2692 File Offset: 0x000A0892
		private void UnregisterEvents()
		{
			this.hasRegisteredEvents = false;
			this.wpfHexViewHost.HexView.ZoomLevelChanged -= this.HexView_ZoomLevelChanged;
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x000A26B7 File Offset: 0x000A08B7
		protected override void DisposeCore()
		{
			this.zoomControl.Dispose();
			this.wpfHexViewHost.HexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEvents();
		}

		// Token: 0x04000EF5 RID: 3829
		private readonly ZoomControlMargin.TheZoomControl zoomControl;

		// Token: 0x04000EF6 RID: 3830
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000EF7 RID: 3831
		private readonly HexEditorOperations editorOperations;

		// Token: 0x04000EF8 RID: 3832
		private bool hasRegisteredEvents;

		// Token: 0x02000ABA RID: 2746
		private sealed class TheZoomControl : ZoomControl
		{
			// Token: 0x060044AB RID: 17579 RVA: 0x000FFC70 File Offset: 0x000FDE70
			public TheZoomControl(ZoomControlMargin owner)
			{
				this.owner = owner;
				base.IsVisibleChanged += this.ZoomControlMargin_IsVisibleChanged;
			}

			// Token: 0x170011ED RID: 4589
			// (get) Token: 0x060044AC RID: 17580 RVA: 0x000FFC91 File Offset: 0x000FDE91
			// (set) Token: 0x060044AD RID: 17581 RVA: 0x000FFCA8 File Offset: 0x000FDEA8
			private double HexViewZoomLevel
			{
				get
				{
					return this.owner.wpfHexViewHost.HexView.ZoomLevel;
				}
				set
				{
					if (this.owner.wpfHexViewHost.HexView.Options.IsOptionDefined<double>(DefaultWpfHexViewOptions.ZoomLevelId, true))
					{
						this.owner.wpfHexViewHost.HexView.Options.SetOptionValue<double>(DefaultWpfHexViewOptions.ZoomLevelId, value);
						return;
					}
					this.owner.editorOperations.ZoomTo(value);
				}
			}

			// Token: 0x060044AE RID: 17582 RVA: 0x000FFD09 File Offset: 0x000FDF09
			protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
			{
				base.OnGotKeyboardFocus(e);
				this.originalZoomLevel = new double?(this.HexViewZoomLevel);
			}

			// Token: 0x060044AF RID: 17583 RVA: 0x000FFD23 File Offset: 0x000FDF23
			protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
			{
				base.OnLostKeyboardFocus(e);
				this.originalZoomLevel = null;
				this.UpdateTextWithZoomLevel();
			}

			// Token: 0x060044B0 RID: 17584 RVA: 0x000FFD40 File Offset: 0x000FDF40
			protected override void OnKeyDown(KeyEventArgs e)
			{
				if (this.owner.Enabled)
				{
					if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Return)
					{
						this.TryUpdateZoomLevel();
						this.owner.wpfHexViewHost.HexView.VisualElement.Focus();
						e.Handled = true;
						return;
					}
					if (Keyboard.Modifiers == ModifierKeys.None && e.Key == Key.Escape)
					{
						double? num = this.originalZoomLevel;
						if (num != null)
						{
							this.HexViewZoomLevel = this.originalZoomLevel.Value;
						}
						this.UpdateTextWithZoomLevel();
						this.owner.wpfHexViewHost.HexView.VisualElement.Focus();
						e.Handled = true;
						return;
					}
				}
				base.OnKeyDown(e);
			}

			// Token: 0x060044B1 RID: 17585 RVA: 0x000FFDF9 File Offset: 0x000FDFF9
			protected override void OnSelectionChanged(SelectionChangedEventArgs e)
			{
				base.OnSelectionChanged(e);
				this.TryUpdateZoomLevel();
			}

			// Token: 0x060044B2 RID: 17586 RVA: 0x000FFE0C File Offset: 0x000FE00C
			private void ZoomControlMargin_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				if (base.Visibility == Visibility.Visible)
				{
					this.originalZoomLevel = null;
					this.owner.RegisterEvents();
					this.UpdateTextWithZoomLevel();
					if (this.horizontalScrollBarMargin == null)
					{
						this.horizontalScrollBarMargin = this.owner.wpfHexViewHost.GetHexViewMargin("hex-HorizontalScrollBar");
						if (this.horizontalScrollBarMargin != null)
						{
							this.horizontalScrollBarMargin.VisualElement.SizeChanged += this.VisualElement_SizeChanged;
						}
					}
					if (this.horizontalScrollBarMargin != null)
					{
						base.Height = this.horizontalScrollBarMargin.VisualElement.Height;
						return;
					}
				}
				else
				{
					this.owner.UnregisterEvents();
				}
			}

			// Token: 0x060044B3 RID: 17587 RVA: 0x000FFEB4 File Offset: 0x000FE0B4
			private void VisualElement_SizeChanged(object sender, SizeChangedEventArgs e)
			{
				base.Height = e.NewSize.Height;
			}

			// Token: 0x060044B4 RID: 17588 RVA: 0x000FFED8 File Offset: 0x000FE0D8
			public void UpdateTextWithZoomLevel()
			{
				string s = ZoomControlMargin.TheZoomControl.zoomLevelConverter.Convert(this.HexViewZoomLevel, typeof(string), null, CultureInfo.CurrentUICulture) as string;
				base.Text = (s ?? this.HexViewZoomLevel.ToString("F0"));
			}

			// Token: 0x060044B5 RID: 17589 RVA: 0x000FFF30 File Offset: 0x000FE130
			private bool TryUpdateZoomLevel()
			{
				double? newValue = ZoomControlMargin.TheZoomControl.zoomLevelConverter.ConvertBack(base.Text, typeof(double), null, CultureInfo.CurrentUICulture) as double?;
				if (newValue == null || newValue.Value < 20.0 || newValue.Value > 400.0)
				{
					return false;
				}
				this.HexViewZoomLevel = newValue.Value;
				return true;
			}

			// Token: 0x060044B6 RID: 17590 RVA: 0x000FFFA5 File Offset: 0x000FE1A5
			public void Dispose()
			{
				base.IsVisibleChanged -= this.ZoomControlMargin_IsVisibleChanged;
				if (this.horizontalScrollBarMargin != null)
				{
					this.horizontalScrollBarMargin.VisualElement.SizeChanged -= this.VisualElement_SizeChanged;
				}
			}

			// Token: 0x04001E7D RID: 7805
			private readonly ZoomControlMargin owner;

			// Token: 0x04001E7E RID: 7806
			private double? originalZoomLevel;

			// Token: 0x04001E7F RID: 7807
			private static readonly ZoomLevelConverter zoomLevelConverter = new ZoomLevelConverter();

			// Token: 0x04001E80 RID: 7808
			private WpfHexViewMargin horizontalScrollBarMargin;
		}
	}
}
