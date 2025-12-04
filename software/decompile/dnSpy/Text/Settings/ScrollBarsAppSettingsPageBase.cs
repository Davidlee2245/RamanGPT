using System;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Properties;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000066 RID: 102
	internal abstract class ScrollBarsAppSettingsPageBase : AppSettingsPage
	{
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x000126EE File Offset: 0x000108EE
		public sealed override string Title
		{
			get
			{
				return dnSpy_Resources.ScrollBarsSettings;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x000126F5 File Offset: 0x000108F5
		public sealed override object UIObject
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003DA RID: 986 RVA: 0x000126F8 File Offset: 0x000108F8
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00012700 File Offset: 0x00010900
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

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003DC RID: 988 RVA: 0x0001271D File Offset: 0x0001091D
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00012725 File Offset: 0x00010925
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

		// Token: 0x060003DE RID: 990 RVA: 0x00012742 File Offset: 0x00010942
		protected ScrollBarsAppSettingsPageBase(ICommonEditorOptions options)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this.options = options;
			this.HorizontalScrollBar = options.HorizontalScrollBar;
			this.VerticalScrollBar = options.VerticalScrollBar;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00012778 File Offset: 0x00010978
		public override void OnApply()
		{
			this.options.HorizontalScrollBar = this.HorizontalScrollBar;
			this.options.VerticalScrollBar = this.VerticalScrollBar;
		}

		// Token: 0x04000157 RID: 343
		private bool horizontalScrollBar;

		// Token: 0x04000158 RID: 344
		private bool verticalScrollBar;

		// Token: 0x04000159 RID: 345
		private readonly ICommonEditorOptions options;
	}
}
