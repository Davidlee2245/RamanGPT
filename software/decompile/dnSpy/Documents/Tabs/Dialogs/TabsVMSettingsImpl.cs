using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200067C RID: 1660
	[Export(typeof(ITabsVMSettings))]
	internal sealed class TabsVMSettingsImpl : TabsVMSettings
	{
		// Token: 0x0600322B RID: 12843 RVA: 0x000C95AC File Offset: 0x000C77AC
		[ImportingConstructor]
		private TabsVMSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.SyntaxHighlight = (settingsService.GetOrCreateSection(TabsVMSettingsImpl.SETTINGS_GUID).Attribute<bool?>("SyntaxHighlight") ?? base.SyntaxHighlight);
			base.PropertyChanged += this.TabsVMSettingsImpl_PropertyChanged;
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x000C960E File Offset: 0x000C780E
		private void TabsVMSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(TabsVMSettingsImpl.SETTINGS_GUID).Attribute<bool>("SyntaxHighlight", base.SyntaxHighlight);
		}

		// Token: 0x0400134C RID: 4940
		private static readonly Guid SETTINGS_GUID = new Guid("EB2D9511-93B9-4985-BB99-1758BF2A5ADE");

		// Token: 0x0400134D RID: 4941
		private readonly ISettingsService settingsService;
	}
}
