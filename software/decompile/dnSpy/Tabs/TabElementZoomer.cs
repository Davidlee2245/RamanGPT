using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Controls;

namespace dnSpy.Tabs
{
	// Token: 0x020001D8 RID: 472
	internal sealed class TabElementZoomer : IDisposable
	{
		// Token: 0x06000FDA RID: 4058 RVA: 0x00047659 File Offset: 0x00045859
		public TabElementZoomer()
		{
			this.commandBindings = new List<CommandBinding>();
			this.keyBindings = new List<KeyBinding>();
			this.ResetBindings();
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0004768C File Offset: 0x0004588C
		private void ResetBindings()
		{
			this.commandBindings.Clear();
			this.keyBindings.Clear();
			ICommand cmd;
			this.commandBindings.Add(new CommandBinding(cmd = new RoutedCommand("ZoomIncrease", typeof(TabElementZoomer)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ZoomIncrease();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}));
			this.keyBindings.Add(new KeyBinding(cmd, Key.OemPlus, ModifierKeys.Control));
			this.keyBindings.Add(new KeyBinding(cmd, Key.Add, ModifierKeys.Control));
			this.commandBindings.Add(new CommandBinding(cmd = new RoutedCommand("ZoomDecrease", typeof(TabElementZoomer)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ZoomDecrease();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}));
			this.keyBindings.Add(new KeyBinding(cmd, Key.OemMinus, ModifierKeys.Control));
			this.keyBindings.Add(new KeyBinding(cmd, Key.Subtract, ModifierKeys.Control));
			this.commandBindings.Add(new CommandBinding(cmd = new RoutedCommand("ZoomReset", typeof(TabElementZoomer)), delegate(object s, ExecutedRoutedEventArgs e)
			{
				this.ZoomReset();
			}, delegate(object s, CanExecuteRoutedEventArgs e)
			{
				e.CanExecute = true;
			}));
			this.keyBindings.Add(new KeyBinding(cmd, Key.D0, ModifierKeys.Control));
			this.keyBindings.Add(new KeyBinding(cmd, Key.NumPad0, ModifierKeys.Control));
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x00047820 File Offset: 0x00045A20
		public void InstallZoom(IUIObjectProvider provider, FrameworkElement elem)
		{
			IZoomableProvider zoomableProvider = provider as IZoomableProvider;
			IZoomable zoomable = ((zoomableProvider != null) ? zoomableProvider.Zoomable : null) ?? (provider as IZoomable);
			if (zoomable != null)
			{
				this.InstallScaleCore(provider, zoomable);
				return;
			}
			this.InstallScaleCore(provider, elem);
		}

		// Token: 0x06000FDD RID: 4061 RVA: 0x0004785E File Offset: 0x00045A5E
		private void InstallScaleCore(IUIObjectProvider provider, IZoomable zoomable)
		{
			this.UninstallScale();
			if (zoomable == null)
			{
				return;
			}
			this.zoomable = zoomable;
			this.SetZoomValue(zoomable.ZoomValue, true);
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x00047880 File Offset: 0x00045A80
		private void InstallScaleCore(IUIObjectProvider provider, FrameworkElement elem)
		{
			this.UninstallScale();
			this.zoomElement = elem;
			this.uiObjectProvider = provider;
			if (this.zoomElement == null)
			{
				return;
			}
			this.zoomElement.PreviewMouseWheel += this.ZoomElement_PreviewMouseWheel;
			this.zoomElement.CommandBindings.AddRange(this.commandBindings);
			this.zoomElement.InputBindings.AddRange(this.keyBindings);
			this.SetZoomValue(this.ZoomValue, true);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x000478FC File Offset: 0x00045AFC
		private void UninstallScale()
		{
			this.zoomable = null;
			this.uiObjectProvider = null;
			if (this.zoomElement == null)
			{
				return;
			}
			if (this.metroWindow != null)
			{
				this.metroWindow.WindowDpiChanged -= this.MetroWindow_WindowDpiChanged;
			}
			this.zoomElement.Loaded -= this.ZoomElement_Loaded;
			this.zoomElement.PreviewMouseWheel -= this.ZoomElement_PreviewMouseWheel;
			foreach (CommandBinding b in this.commandBindings)
			{
				this.zoomElement.CommandBindings.Remove(b);
			}
			foreach (KeyBinding b2 in this.keyBindings)
			{
				this.zoomElement.InputBindings.Remove(b2);
			}
			this.zoomElement = null;
			this.ResetBindings();
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x00047A18 File Offset: 0x00045C18
		private void ZoomElement_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
		{
			if (Keyboard.Modifiers != ModifierKeys.Control)
			{
				return;
			}
			this.ZoomMouseWheel(e.Delta);
			e.Handled = true;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x00047A36 File Offset: 0x00045C36
		private void ZoomMouseWheel(int delta)
		{
			if (delta > 0)
			{
				this.ZoomIncrease();
				return;
			}
			if (delta < 0)
			{
				this.ZoomDecrease();
			}
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x00047A4D File Offset: 0x00045C4D
		private void ZoomIncrease()
		{
			this.ZoomValue = ZoomSelector.ZoomIn(this.ZoomValue * 100.0) / 100.0;
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x00047A74 File Offset: 0x00045C74
		private void ZoomDecrease()
		{
			this.ZoomValue = ZoomSelector.ZoomOut(this.ZoomValue * 100.0) / 100.0;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x00047A9B File Offset: 0x00045C9B
		private void ZoomReset()
		{
			this.ZoomValue = 1.0;
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x00047AAC File Offset: 0x00045CAC
		// (set) Token: 0x06000FE6 RID: 4070 RVA: 0x00047AC4 File Offset: 0x00045CC4
		public double ZoomValue
		{
			get
			{
				IZoomable zoomable = this.zoomable;
				if (zoomable == null)
				{
					return this.currentZoomValue;
				}
				return zoomable.ZoomValue;
			}
			set
			{
				this.SetZoomValue(value, false);
			}
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00047AD0 File Offset: 0x00045CD0
		private void SetZoomValue(double value, bool force)
		{
			double newZoomValue = value;
			if (double.IsNaN(newZoomValue) || Math.Abs(newZoomValue - 1.0) < 0.05)
			{
				newZoomValue = 1.0;
			}
			if (newZoomValue < 0.2)
			{
				newZoomValue = 0.2;
			}
			else if (newZoomValue > 4.0)
			{
				newZoomValue = 4.0;
			}
			if (!force && this.currentZoomValue == newZoomValue)
			{
				return;
			}
			this.currentZoomValue = newZoomValue;
			if (this.zoomElement != null)
			{
				this.AddScaleTransform();
			}
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00047B5C File Offset: 0x00045D5C
		private void AddScaleTransform()
		{
			MetroWindow mwin = this.GetWindow();
			if (mwin != null)
			{
				mwin.SetScaleTransform(this.zoomElement, this.currentZoomValue);
				DsImage.SetZoom(this.zoomElement, this.currentZoomValue);
			}
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00047B98 File Offset: 0x00045D98
		private MetroWindow GetWindow()
		{
			if (this.metroWindow != null)
			{
				return this.metroWindow;
			}
			if (this.zoomElement == null)
			{
				return null;
			}
			Window win = Window.GetWindow(this.zoomElement);
			this.metroWindow = (win as MetroWindow);
			if (this.metroWindow != null)
			{
				this.metroWindow.WindowDpiChanged += this.MetroWindow_WindowDpiChanged;
				return this.metroWindow;
			}
			this.zoomElement.Loaded -= this.ZoomElement_Loaded;
			this.zoomElement.Loaded += this.ZoomElement_Loaded;
			return null;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00047C2B File Offset: 0x00045E2B
		private void MetroWindow_WindowDpiChanged(object sender, EventArgs e)
		{
			((MetroWindow)sender).SetScaleTransform(this.zoomElement, this.currentZoomValue);
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x00047C44 File Offset: 0x00045E44
		private void ZoomElement_Loaded(object sender, RoutedEventArgs e)
		{
			((FrameworkElement)sender).Loaded -= this.ZoomElement_Loaded;
			if (this.zoomElement != null)
			{
				this.AddScaleTransform();
			}
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x00047C6B File Offset: 0x00045E6B
		public void Dispose()
		{
			this.UninstallScale();
		}

		// Token: 0x040006C4 RID: 1732
		private readonly List<CommandBinding> commandBindings;

		// Token: 0x040006C5 RID: 1733
		private readonly List<KeyBinding> keyBindings;

		// Token: 0x040006C6 RID: 1734
		private FrameworkElement zoomElement;

		// Token: 0x040006C7 RID: 1735
		private IUIObjectProvider uiObjectProvider;

		// Token: 0x040006C8 RID: 1736
		private IZoomable zoomable;

		// Token: 0x040006C9 RID: 1737
		private double currentZoomValue = 1.0;

		// Token: 0x040006CA RID: 1738
		private MetroWindow metroWindow;
	}
}
