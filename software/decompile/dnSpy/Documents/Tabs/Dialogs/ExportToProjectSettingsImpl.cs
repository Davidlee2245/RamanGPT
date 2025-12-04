using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;
using dnSpy.Decompiler.MSBuild;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200065E RID: 1630
	[Export(typeof(IExportToProjectSettings))]
	internal sealed class ExportToProjectSettingsImpl : ExportToProjectSettings
	{
		// Token: 0x06003135 RID: 12597 RVA: 0x000C71A8 File Offset: 0x000C53A8
		[ImportingConstructor]
		private ExportToProjectSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.ProjectVersion = (settingsService.GetOrCreateSection(ExportToProjectSettingsImpl.SETTINGS_GUID).Attribute<ProjectVersion?>("ProjectVersion") ?? base.ProjectVersion);
			base.PropertyChanged += this.ExportToProjectSettingsImpl_PropertyChanged;
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x000C720A File Offset: 0x000C540A
		private void ExportToProjectSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(ExportToProjectSettingsImpl.SETTINGS_GUID).Attribute<ProjectVersion>("ProjectVersion", base.ProjectVersion);
		}

		// Token: 0x040012E2 RID: 4834
		private static readonly Guid SETTINGS_GUID = new Guid("EF5C4F77-AC84-413B-93AB-4773F0013514");

		// Token: 0x040012E3 RID: 4835
		private readonly ISettingsService settingsService;
	}
}
