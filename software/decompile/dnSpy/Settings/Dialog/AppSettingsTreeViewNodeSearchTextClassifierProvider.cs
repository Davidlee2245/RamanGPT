using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FC RID: 508
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("TreeViewNodeAppSettings")]
	internal sealed class AppSettingsTreeViewNodeSearchTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x06001129 RID: 4393 RVA: 0x0004BA24 File Offset: 0x00049C24
		[ImportingConstructor]
		private AppSettingsTreeViewNodeSearchTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.appSettingsTreeViewNodeMatchHighlightClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.AppSettingsTreeViewNodeMatchHighlight);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0004BA3D File Offset: 0x00049C3D
		public ITextClassifier Create(IContentType contentType)
		{
			return new AppSettingsTreeViewNodeSearchTextClassifier(this.appSettingsTreeViewNodeMatchHighlightClassificationType);
		}

		// Token: 0x04000742 RID: 1858
		private readonly IClassificationType appSettingsTreeViewNodeMatchHighlightClassificationType;
	}
}
