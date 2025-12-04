using System;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Menus;
using dnSpy.Properties;

namespace dnSpy.Culture
{
	// Token: 0x020006B2 RID: 1714
	internal sealed class SwitchLanguageCommand : MenuItemBase
	{
		// Token: 0x060033FF RID: 13311 RVA: 0x000D0573 File Offset: 0x000CE773
		public SwitchLanguageCommand(ICultureService cultureService, LanguageInfo langInfo)
		{
			this.cultureService = cultureService;
			this.langInfo = langInfo;
		}

		// Token: 0x06003400 RID: 13312 RVA: 0x000D0589 File Offset: 0x000CE789
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.cultureService.Language.Equals(this.langInfo);
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x000D05A4 File Offset: 0x000CE7A4
		public override void Execute(IMenuItemContext context)
		{
			if (!this.cultureService.Language.Equals(this.langInfo))
			{
				this.cultureService.Language = this.langInfo;
				MsgBox.Instance.ShowIgnorableMessage(new Guid("778A97E0-E7F8-4965-B2A0-BB6E0281B9F9"), dnSpy_Resources.LanguageSwitchMessage, MsgBoxButton.OK, null);
			}
		}

		// Token: 0x04001436 RID: 5174
		private readonly ICultureService cultureService;

		// Token: 0x04001437 RID: 5175
		private readonly LanguageInfo langInfo;
	}
}
