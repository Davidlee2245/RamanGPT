using System;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Hex.Settings
{
	// Token: 0x0200034B RID: 843
	internal abstract class ScrollBarsAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x00071690 File Offset: 0x0006F890
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.ScrollBarsSettings;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x00071697 File Offset: 0x0006F897
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06001D37 RID: 7479 RVA: 0x0007169A File Offset: 0x0006F89A
		// (set) Token: 0x06001D38 RID: 7480 RVA: 0x000716A2 File Offset: 0x0006F8A2
		public bool HorizontalScrollBar
		{
			get
			{
				return this.horizontalScrollBar;
			}
			set
			{
				if (this.horizontalScrollBar != value)
				{
					this.horizontalScrollBar = value;
					base.OnPropertyChanged("HorizontalScrollBar");
				}
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06001D39 RID: 7481 RVA: 0x000716BF File Offset: 0x0006F8BF
		// (set) Token: 0x06001D3A RID: 7482 RVA: 0x000716C7 File Offset: 0x0006F8C7
		public bool VerticalScrollBar
		{
			get
			{
				return this.verticalScrollBar;
			}
			set
			{
				if (this.verticalScrollBar != value)
				{
					this.verticalScrollBar = value;
					base.OnPropertyChanged("VerticalScrollBar");
				}
			}
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x000716E4 File Offset: 0x0006F8E4
		protected ScrollBarsAppSettingsPageBase(CommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.HorizontalScrollBar = options.HorizontalScrollBar;
			this.VerticalScrollBar = options.VerticalScrollBar;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x0007171A File Offset: 0x0006F91A
		public override void OnApply()
		{
			this.options.HorizontalScrollBar = this.HorizontalScrollBar;
			this.options.VerticalScrollBar = this.VerticalScrollBar;
		}

		// Token: 0x04000ACD RID: 2765
		private bool horizontalScrollBar;

		// Token: 0x04000ACE RID: 2766
		private bool verticalScrollBar;

		// Token: 0x04000ACF RID: 2767
		private readonly CommonEditorOptions options;
	}
}
