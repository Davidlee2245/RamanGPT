using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x02000388 RID: 904
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06001EE8 RID: 7912 RVA: 0x000788B0 File Offset: 0x00076AB0
		[ImportingConstructor]
		private AppSettingsPageProvider(HexEditorOptionsService hexEditorSettingsService)
		{
			this.hexEditorSettingsService = hexEditorSettingsService;
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x000788BF File Offset: 0x00076ABF
		public IEnumerable<AppSettingsPage> Create()
		{
			HexEditorOptions[] options = this.hexEditorSettingsService.Options.OrderBy((HexEditorOptions a) => a.Name, StringComparer.CurrentCultureIgnoreCase).ToArray<HexEditorOptions>();
			if (options.Length == 0)
			{
				yield break;
			}
			double order = 10000.0;
			double orderIncrement = 1.0 / (double)options.Length;
			foreach (HexEditorOptions option in options)
			{
				yield return new MainAppSettingsPage(option.Guid, order, option.Name);
				order += orderIncrement;
				yield return new GeneralAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 1));
				yield return new ScrollBarsAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 2));
				yield return new AdvancedAppSettingsPage(option, AppSettingsPageProvider.IncrementGuid(option.Guid, 3));
				option = null;
			}
			HexEditorOptions[] array = null;
			yield break;
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x000788D0 File Offset: 0x00076AD0
		private static Guid IncrementGuid(Guid guid, int increment)
		{
			string text = guid.ToString();
			uint val = uint.Parse(text.Substring(28), NumberStyles.HexNumber);
			val += (uint)increment;
			return new Guid(text.Substring(0, 28) + val.ToString("X8"));
		}

		// Token: 0x04000B49 RID: 2889
		private readonly HexEditorOptionsService hexEditorSettingsService;

		// Token: 0x04000B4A RID: 2890
		private const int GENERAL_GUID_INC = 1;

		// Token: 0x04000B4B RID: 2891
		private const int SCROLLBARS_GUID_INC = 2;

		// Token: 0x04000B4C RID: 2892
		private const int ADVANCED_GUID_INC = 3;
	}
}
