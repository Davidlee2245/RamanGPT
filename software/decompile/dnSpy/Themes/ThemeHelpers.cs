using System;
using dnSpy.Contracts.Themes;
using dnSpy.Properties;

namespace dnSpy.Themes
{
	// Token: 0x02000027 RID: 39
	internal static class ThemeHelpers
	{
		// Token: 0x0600014F RID: 335 RVA: 0x0000C78C File Offset: 0x0000A98C
		public static string GetMenuName(this ITheme theme)
		{
			if (theme.Guid == ThemeConstants.THEME_HIGHCONTRAST_GUID)
			{
				return dnSpy_Resources.Theme_HighContrast;
			}
			if (theme.Guid == ThemeConstants.THEME_BLUE_GUID)
			{
				return dnSpy_Resources.Theme_Blue;
			}
			if (theme.Guid == ThemeConstants.THEME_DARK_GUID)
			{
				return dnSpy_Resources.Theme_Dark;
			}
			if (theme.Guid == ThemeConstants.THEME_LIGHT_GUID)
			{
				return dnSpy_Resources.Theme_Light;
			}
			string name = theme.MenuName;
			if (!string.IsNullOrWhiteSpace(name))
			{
				return name;
			}
			name = theme.Name;
			if (!string.IsNullOrWhiteSpace(name))
			{
				return name;
			}
			return theme.Guid.ToString();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000C82F File Offset: 0x0000AA2F
		public static string GetName(this ITheme theme)
		{
			return theme.GetMenuName().Replace("__", "<<<<<<>>>>>>").Replace("_", "").Replace("<<<<<<>>>>>>", "_");
		}
	}
}
