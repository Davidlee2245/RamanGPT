using System;
using System.ComponentModel;
using System.Windows;
using dnSpy.Contracts.Controls;

namespace dnSpy.Controls
{
	// Token: 0x020006CD RID: 1741
	internal sealed class WinSysButton : TabButton
	{
		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x000D2971 File Offset: 0x000D0B71
		// (set) Token: 0x06003494 RID: 13460 RVA: 0x000D2983 File Offset: 0x000D0B83
		public WinSysType WinSysType
		{
			get
			{
				return (WinSysType)base.GetValue(WinSysButton.WinSysTypeProperty);
			}
			set
			{
				base.SetValue(WinSysButton.WinSysTypeProperty, value);
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06003495 RID: 13461 RVA: 0x000D2996 File Offset: 0x000D0B96
		// (set) Token: 0x06003496 RID: 13462 RVA: 0x000D29A8 File Offset: 0x000D0BA8
		public CurrentWinSysType CurrentWinSysType
		{
			get
			{
				return (CurrentWinSysType)base.GetValue(WinSysButton.CurrentWinSysTypeProperty);
			}
			set
			{
				base.SetValue(WinSysButton.CurrentWinSysTypeProperty, value);
			}
		}

		// Token: 0x06003497 RID: 13463 RVA: 0x000D29BC File Offset: 0x000D0BBC
		static WinSysButton()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WinSysButton), new FrameworkPropertyMetadata(typeof(WinSysButton)));
		}

		// Token: 0x06003498 RID: 13464 RVA: 0x000D2A54 File Offset: 0x000D0C54
		public WinSysButton()
		{
			base.Loaded += this.WinSysButton_Loaded;
		}

		// Token: 0x06003499 RID: 13465 RVA: 0x000D2A6E File Offset: 0x000D0C6E
		private void WinSysButton_Loaded(object sender, RoutedEventArgs e)
		{
			base.Loaded -= this.WinSysButton_Loaded;
			this.window = Window.GetWindow(this);
			if (this.window != null)
			{
				this.window.StateChanged += this.window_StateChanged;
			}
		}

		// Token: 0x0600349A RID: 13466 RVA: 0x000D2AAD File Offset: 0x000D0CAD
		private void window_StateChanged(object sender, EventArgs e)
		{
			this.OnWinSysTypeChanged(this.WinSysType);
		}

		// Token: 0x0600349B RID: 13467 RVA: 0x000D2ABB File Offset: 0x000D0CBB
		private static void OnWinSysTypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((WinSysButton)d).OnWinSysTypeChanged((WinSysType)e.NewValue);
		}

		// Token: 0x0600349C RID: 13468 RVA: 0x000D2AD4 File Offset: 0x000D0CD4
		private void OnWinSysTypeChanged(WinSysType newValue)
		{
			if (this.window == null)
			{
				this.window = Window.GetWindow(this);
			}
			if (this.window == null || DesignerProperties.GetIsInDesignMode(this))
			{
				return;
			}
			switch (newValue)
			{
			case WinSysType.Minimize:
				this.CurrentWinSysType = CurrentWinSysType.Minimize;
				return;
			case WinSysType.Maximize:
				this.CurrentWinSysType = ((this.window.WindowState == WindowState.Maximized) ? CurrentWinSysType.Restore : CurrentWinSysType.Maximize);
				return;
			case WinSysType.Close:
				this.CurrentWinSysType = CurrentWinSysType.Close;
				return;
			default:
				throw new ArgumentException("Invalid WinSysType");
			}
		}

		// Token: 0x0600349D RID: 13469 RVA: 0x000D2B50 File Offset: 0x000D0D50
		protected override void OnClick()
		{
			if (this.window == null)
			{
				return;
			}
			switch (this.CurrentWinSysType)
			{
			case CurrentWinSysType.Minimize:
				WindowUtils.Minimize(this.window);
				return;
			case CurrentWinSysType.Maximize:
				WindowUtils.Maximize(this.window);
				return;
			case CurrentWinSysType.Restore:
				WindowUtils.Restore(this.window);
				return;
			case CurrentWinSysType.Close:
				this.window.Close();
				return;
			default:
				throw new ArgumentException("Invalid CurrentWinSysType");
			}
		}

		// Token: 0x04001474 RID: 5236
		public static readonly DependencyProperty WinSysTypeProperty = DependencyProperty.Register("WinSysType", typeof(WinSysType), typeof(WinSysButton), new FrameworkPropertyMetadata(WinSysType.Minimize, new PropertyChangedCallback(WinSysButton.OnWinSysTypeChanged)));

		// Token: 0x04001475 RID: 5237
		public static readonly DependencyProperty CurrentWinSysTypeProperty = DependencyProperty.Register("CurrentWinSysType", typeof(CurrentWinSysType), typeof(WinSysButton), new FrameworkPropertyMetadata(CurrentWinSysType.Minimize));

		// Token: 0x04001476 RID: 5238
		private Window window;
	}
}
