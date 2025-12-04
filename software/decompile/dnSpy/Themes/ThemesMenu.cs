using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x0200002D RID: 45
	[ExportMenuItem(OwnerGuid = "D34C16A1-1940-4EAD-A4CD-3E00148E5FB3", Group = "0,AAE0CE90-DB6E-4E8D-9E1B-9BF7ABBDBB32", Order = 0.0)]
	internal sealed class ThemesMenu : MenuItemBase, IMenuItemProvider
	{
		// Token: 0x06000179 RID: 377 RVA: 0x0000CE49 File Offset: 0x0000B049
		[ImportingConstructor]
		private ThemesMenu(IThemeServiceImpl themeService)
		{
			this.themeService = themeService;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000CE58 File Offset: 0x0000B058
		public override void Execute(IMenuItemContext context)
		{
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000CE5A File Offset: 0x0000B05A
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			foreach (ITheme theme in this.themeService.VisibleThemes)
			{
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = theme.GetMenuName()
				};
				ITheme tmp = theme;
				ThemesMenu.MyMenuItem item = new ThemesMenu.MyMenuItem(delegate(IMenuItemContext ctx)
				{
					this.themeService.Theme = tmp;
				}, theme == this.themeService.Theme);
				yield return new CreatedMenuItem(attr, item);
			}
			IEnumerator<ITheme> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04000076 RID: 118
		private readonly IThemeServiceImpl themeService;

		// Token: 0x02000778 RID: 1912
		private sealed class MyMenuItem : MenuItemBase
		{
			// Token: 0x060039A9 RID: 14761 RVA: 0x000DED1B File Offset: 0x000DCF1B
			public MyMenuItem(Action<IMenuItemContext> action, bool isChecked)
			{
				this.action = action;
				this.isChecked = isChecked;
			}

			// Token: 0x060039AA RID: 14762 RVA: 0x000DED31 File Offset: 0x000DCF31
			public override void Execute(IMenuItemContext context)
			{
				this.action(context);
			}

			// Token: 0x060039AB RID: 14763 RVA: 0x000DED3F File Offset: 0x000DCF3F
			public override bool IsChecked(IMenuItemContext context)
			{
				return this.isChecked;
			}

			// Token: 0x0400162A RID: 5674
			private readonly Action<IMenuItemContext> action;

			// Token: 0x0400162B RID: 5675
			private readonly bool isChecked;
		}
	}
}
