using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs.DocViewer.ToolTips
{
	// Token: 0x0200063F RID: 1599
	[Export(typeof(ICodeToolTipSettings))]
	internal sealed class CodeToolTipSettingsImpl : CodeToolTipSettings
	{
		// Token: 0x060030B2 RID: 12466 RVA: 0x000C53B4 File Offset: 0x000C35B4
		[ImportingConstructor]
		private CodeToolTipSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			base.SyntaxHighlight = (settingsService.GetOrCreateSection(CodeToolTipSettingsImpl.SETTINGS_GUID).Attribute<bool?>("SyntaxHighlight") ?? base.SyntaxHighlight);
			base.PropertyChanged += this.CodeToolTipSettingsImpl_PropertyChanged;
		}

		// Token: 0x060030B3 RID: 12467 RVA: 0x000C5416 File Offset: 0x000C3616
		private void CodeToolTipSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.settingsService.RecreateSection(CodeToolTipSettingsImpl.SETTINGS_GUID).Attribute<bool>("SyntaxHighlight", base.SyntaxHighlight);
		}

		// Token: 0x040012A8 RID: 4776
		private static readonly Guid SETTINGS_GUID = new Guid("6AA691D6-C3B8-4823-87EC-DC2E9134CB3E");

		// Token: 0x040012A9 RID: 4777
		private readonly ISettingsService settingsService;
	}
}
