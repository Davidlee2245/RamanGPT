using System;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Themes;
using dnSpy.Themes;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002CB RID: 715
	internal sealed class ThemeVM : ViewModelBase
	{
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x0006117B File Offset: 0x0005F37B
		public ITheme Theme { get; }

		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x00061183 File Offset: 0x0005F383
		public string Name
		{
			get
			{
				return this.Theme.GetName();
			}
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x00061190 File Offset: 0x0005F390
		public ThemeVM(ITheme theme)
		{
			if (theme == null)
			{
				throw new ArgumentNullException("theme");
			}
			this.Theme = theme;
		}
	}
}
