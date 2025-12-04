using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006A RID: 106
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x060003ED RID: 1005 RVA: 0x0001294F File Offset: 0x00010B4F
		[ImportingConstructor]
		private AppSettingsPageProvider(IReplOptionsService replOptionsService)
		{
			this.replOptionsService = replOptionsService;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0001295E File Offset: 0x00010B5E
		public IEnumerable<AppSettingsPage> Create()
		{
			IReplOptions[] options = this.replOptionsService.Options.OrderBy((IReplOptions a) => a.LanguageName, StringComparer.CurrentCultureIgnoreCase).ToArray<IReplOptions>();
			if (options.Length == 0)
			{
				yield break;
			}
			double order = 10000.0;
			double orderIncrement = 1.0 / (double)options.Length;
			foreach (IReplOptions option in options)
			{
				yield return new LanguageAppSettingsPage(option.Guid, order, option.LanguageName);
				order += orderIncrement;
				yield return new GeneralAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 1));
				yield return new ScrollBarsAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 2));
				yield return new TabsAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 3));
				yield return new AdvancedAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 4));
				option = null;
			}
			IReplOptions[] array = null;
			yield break;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x00012970 File Offset: 0x00010B70
		private static Guid IncrementGuid(Guid guid, int increment)
		{
			string text = guid.ToString();
			uint val = uint.Parse(text.Substring(28), NumberStyles.HexNumber);
			val += (uint)increment;
			return new Guid(text.Substring(0, 28) + val.ToString("X8"));
		}

		// Token: 0x04000160 RID: 352
		private readonly IReplOptionsService replOptionsService;

		// Token: 0x04000161 RID: 353
		private const int GENERAL_GUID_INC = 1;

		// Token: 0x04000162 RID: 354
		private const int SCROLLBARS_GUID_INC = 2;

		// Token: 0x04000163 RID: 355
		private const int TABS_GUID_INC = 3;

		// Token: 0x04000164 RID: 356
		private const int ADVANCED_GUID_INC = 4;
	}
}
