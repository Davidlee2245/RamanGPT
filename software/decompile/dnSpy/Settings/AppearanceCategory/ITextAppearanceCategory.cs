using System;
using System.Windows;
using dnSpy.Contracts.Themes;

namespace dnSpy.Settings.AppearanceCategory
{
	// Token: 0x0200020C RID: 524
	internal interface ITextAppearanceCategory
	{
		// Token: 0x14000056 RID: 86
		// (add) Token: 0x06001180 RID: 4480
		// (remove) Token: 0x06001181 RID: 4481
		event EventHandler SettingsChanged;

		// Token: 0x06001182 RID: 4482
		ResourceDictionary CreateResourceDictionary(ITheme theme);
	}
}
