using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Culture
{
	// Token: 0x020006B1 RID: 1713
	[ExportMenuItem(OwnerGuid = "0BA3C4A0-F861-4FAE-89FF-FE2C6808C1CB", Group = "0,053B9218-1CA8-4F97-8D53-30334DE4250E", Order = 0.0)]
	internal sealed class ShowSupportedLanguagesCommand : MenuItemBase, IMenuItemProvider
	{
		// Token: 0x060033FC RID: 13308 RVA: 0x000D0552 File Offset: 0x000CE752
		[ImportingConstructor]
		private ShowSupportedLanguagesCommand(ICultureService cultureService)
		{
			this.cultureService = cultureService;
		}

		// Token: 0x060033FD RID: 13309 RVA: 0x000D0561 File Offset: 0x000CE761
		public IEnumerable<CreatedMenuItem> Create(IMenuItemContext context)
		{
			IOrderedEnumerable<LanguageInfo> langs = this.cultureService.AllLanguages.OrderBy((LanguageInfo a) => a, LanguageInfoComparer.Instance);
			foreach (LanguageInfo lang in langs)
			{
				ExportMenuItemAttribute attr = new ExportMenuItemAttribute
				{
					Header = UIUtilities.EscapeMenuItemHeader(lang.UIName)
				};
				yield return new CreatedMenuItem(attr, new SwitchLanguageCommand(this.cultureService, lang));
			}
			IEnumerator<LanguageInfo> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060033FE RID: 13310 RVA: 0x000D0571 File Offset: 0x000CE771
		public override void Execute(IMenuItemContext context)
		{
		}

		// Token: 0x04001435 RID: 5173
		private readonly ICultureService cultureService;
	}
}
