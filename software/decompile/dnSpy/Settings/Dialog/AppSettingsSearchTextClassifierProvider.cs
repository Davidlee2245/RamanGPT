using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001F7 RID: 503
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("OptionsDialogText")]
	internal sealed class AppSettingsSearchTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x0600111D RID: 4381 RVA: 0x0004B7B6 File Offset: 0x000499B6
		[ImportingConstructor]
		private AppSettingsSearchTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.appSettingsTextMatchHighlightClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.AppSettingsTextMatchHighlight);
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0004B7CF File Offset: 0x000499CF
		public ITextClassifier Create(IContentType contentType)
		{
			return new AppSettingsSearchTextClassifier(this.appSettingsTextMatchHighlightClassificationType);
		}

		// Token: 0x04000733 RID: 1843
		private readonly IClassificationType appSettingsTextMatchHighlightClassificationType;
	}
}
