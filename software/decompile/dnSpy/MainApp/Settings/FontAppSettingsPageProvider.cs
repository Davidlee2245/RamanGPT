using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Settings.FontsAndColors;

namespace dnSpy.MainApp.Settings
{
	// Token: 0x020002C2 RID: 706
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class FontAppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x0600183A RID: 6202 RVA: 0x00060740 File Offset: 0x0005E940
		[ImportingConstructor]
		private FontAppSettingsPageProvider([ImportMany] IEnumerable<Lazy<FontAndColorOptionsProvider>> fontAndColorOptionsProviders)
		{
			this.fontAndColorOptionsProviders = fontAndColorOptionsProviders.ToArray<Lazy<FontAndColorOptionsProvider>>();
			this.fontAppSettingsPageOptions = new FontAppSettingsPageOptions();
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0006075F File Offset: 0x0005E95F
		public IEnumerable<AppSettingsPage> Create()
		{
			FontAndColorOptions[] options = this.fontAndColorOptionsProviders.SelectMany((Lazy<FontAndColorOptionsProvider> a) => a.Value.GetFontAndColors()).ToArray<FontAndColorOptions>();
			if (options.Length != 0)
			{
				yield return new FontAppSettingsPage(options, this.fontAppSettingsPageOptions);
			}
			yield break;
		}

		// Token: 0x04000926 RID: 2342
		private readonly Lazy<FontAndColorOptionsProvider>[] fontAndColorOptionsProviders;

		// Token: 0x04000927 RID: 2343
		private readonly FontAppSettingsPageOptions fontAppSettingsPageOptions;
	}
}
