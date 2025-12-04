using System;
using System.Windows.Threading;
using dnSpy.UI;

namespace dnSpy.Bookmarks.ToolWindows
{
	// Token: 0x020006DD RID: 1757
	internal class LazyToolWindowVMHelper
	{
		// Token: 0x17000E58 RID: 3672
		// (get) Token: 0x060034E6 RID: 13542 RVA: 0x000D3AA4 File Offset: 0x000D1CA4
		// (set) Token: 0x060034E7 RID: 13543 RVA: 0x000D3AAC File Offset: 0x000D1CAC
		public bool IsOpen
		{
			get
			{
				return this.isEnabled;
			}
			set
			{
				if (this.isEnabled == value)
				{
					return;
				}
				this.isEnabled = value;
				this.OnIsEnabledChanged();
				if (!this.isEnabled)
				{
					this.TryHideWindow();
				}
			}
		}

		// Token: 0x17000E59 RID: 3673
		// (get) Token: 0x060034E8 RID: 13544 RVA: 0x000D3AD3 File Offset: 0x000D1CD3
		// (set) Token: 0x060034E9 RID: 13545 RVA: 0x000D3ADB File Offset: 0x000D1CDB
		public bool IsVisible
		{
			get
			{
				return this.isVisible;
			}
			set
			{
				if (this.isVisible == value)
				{
					return;
				}
				this.isVisible = value;
				if (this.isVisible)
				{
					if (!this.IsWindowShown)
					{
						this.Show();
					}
					this.StopTimer();
				}
				else
				{
					this.StartTimer();
				}
				this.OnIsVisibleChanged();
			}
		}

		// Token: 0x17000E5A RID: 3674
		// (get) Token: 0x060034EA RID: 13546 RVA: 0x000D3B18 File Offset: 0x000D1D18
		// (set) Token: 0x060034EB RID: 13547 RVA: 0x000D3B20 File Offset: 0x000D1D20
		private bool IsWindowShown { get; set; }

		// Token: 0x060034EC RID: 13548 RVA: 0x000D3B29 File Offset: 0x000D1D29
		public LazyToolWindowVMHelper(ILazyToolWindowVM vm, UIDispatcher uiDispatcher)
		{
			if (vm == null)
			{
				throw new ArgumentNullException("vm");
			}
			this.vm = vm;
			if (uiDispatcher == null)
			{
				throw new ArgumentNullException("uiDispatcher");
			}
			this.uiDispatcher = uiDispatcher;
		}

		// Token: 0x060034ED RID: 13549 RVA: 0x000D3B5D File Offset: 0x000D1D5D
		protected void UI(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x060034EE RID: 13550 RVA: 0x000D3B6C File Offset: 0x000D1D6C
		private void StartTimer()
		{
			this.StopTimer();
			if (this.IsVisible)
			{
				return;
			}
			this.timer = new DispatcherTimer(DispatcherPriority.Send, this.uiDispatcher.Dispatcher);
			this.timer.Interval = LazyToolWindowVMHelper.hideWindowTimeout;
			this.timer.Tick += this.Timer_Tick_UI;
			this.timer.Start();
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x000D3BD2 File Offset: 0x000D1DD2
		private void StopTimer()
		{
			if (this.timer != null)
			{
				this.timer.Tick -= this.Timer_Tick_UI;
				this.timer.Stop();
				this.timer = null;
			}
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x000D3C05 File Offset: 0x000D1E05
		private void Timer_Tick_UI(object sender, EventArgs e)
		{
			if (this.timer != sender)
			{
				return;
			}
			this.StopTimer();
			if (!this.IsVisible)
			{
				this.TryHideWindow();
			}
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x000D3C25 File Offset: 0x000D1E25
		protected virtual void OnIsEnabledChanged()
		{
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x000D3C27 File Offset: 0x000D1E27
		protected virtual void OnIsVisibleChanged()
		{
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x000D3C29 File Offset: 0x000D1E29
		public void TryHideWindow()
		{
			if (this.IsVisible)
			{
				return;
			}
			this.Hide();
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x000D3C3A File Offset: 0x000D1E3A
		protected virtual void OnShow()
		{
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x000D3C3C File Offset: 0x000D1E3C
		private void Show()
		{
			if (this.IsWindowShown)
			{
				return;
			}
			this.IsWindowShown = true;
			this.StopTimer();
			this.OnShow();
			this.vm.Show();
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x000D3C65 File Offset: 0x000D1E65
		protected virtual void OnHide()
		{
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000D3C67 File Offset: 0x000D1E67
		private void Hide()
		{
			if (!this.IsWindowShown)
			{
				return;
			}
			this.IsWindowShown = false;
			this.StopTimer();
			this.OnHide();
			this.vm.Hide();
		}

		// Token: 0x04001498 RID: 5272
		private static readonly TimeSpan hideWindowTimeout = TimeSpan.FromMinutes(5.0);

		// Token: 0x04001499 RID: 5273
		private bool isEnabled;

		// Token: 0x0400149A RID: 5274
		private bool isVisible;

		// Token: 0x0400149C RID: 5276
		private readonly ILazyToolWindowVM vm;

		// Token: 0x0400149D RID: 5277
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x0400149E RID: 5278
		private DispatcherTimer timer;
	}
}
