using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x0200019D RID: 413
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06000E27 RID: 3623 RVA: 0x0004008D File Offset: 0x0003E28D
		[ImportingConstructor]
		private AppSettingsPageProvider(ICodeEditorOptionsService codeEditorSettingsService)
		{
			this.codeEditorSettingsService = codeEditorSettingsService;
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x0004009C File Offset: 0x0003E29C
		public IEnumerable<AppSettingsPage> Create()
		{
			ICodeEditorOptions[] options = this.codeEditorSettingsService.Options.OrderBy((ICodeEditorOptions a) => a.LanguageName, StringComparer.CurrentCultureIgnoreCase).ToArray<ICodeEditorOptions>();
			if (options.Length == 0)
			{
				yield break;
			}
			double order = 10000.0;
			double orderIncrement = 1.0 / (double)options.Length;
			foreach (ICodeEditorOptions option in options)
			{
				yield return new LanguageAppSettingsPage(option.Guid, order, option.LanguageName);
				order += orderIncrement;
				yield return new GeneralAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 1));
				yield return new ScrollBarsAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 2));
				yield return new TabsAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 3));
				yield return new AdvancedAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 4));
				option = null;
			}
			ICodeEditorOptions[] array = null;
			yield break;
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x000400AC File Offset: 0x0003E2AC
		private static Guid IncrementGuid(Guid guid, int increment)
		{
			string text = guid.ToString();
			uint val = uint.Parse(text.Substring(28), NumberStyles.HexNumber);
			val += (uint)increment;
			return new Guid(text.Substring(0, 28) + val.ToString("X8"));
		}

		// Token: 0x040004E9 RID: 1257
		private readonly ICodeEditorOptionsService codeEditorSettingsService;

		// Token: 0x040004EA RID: 1258
		private const int GENERAL_GUID_INC = 1;

		// Token: 0x040004EB RID: 1259
		private const int SCROLLBARS_GUID_INC = 2;

		// Token: 0x040004EC RID: 1260
		private const int TABS_GUID_INC = 3;

		// Token: 0x040004ED RID: 1261
		private const int ADVANCED_GUID_INC = 4;
	}
}
