using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000670 RID: 1648
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("GacDialog")]
	internal sealed class OpenFromGACTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x060031DA RID: 12762 RVA: 0x000C8A69 File Offset: 0x000C6C69
		[ImportingConstructor]
		private OpenFromGACTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.gacMatchHighlightClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.GacMatchHighlight);
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x000C8A82 File Offset: 0x000C6C82
		public ITextClassifier Create(IContentType contentType)
		{
			return new OpenFromGACTextClassifier(this.gacMatchHighlightClassificationType);
		}

		// Token: 0x0400132B RID: 4907
		private readonly IClassificationType gacMatchHighlightClassificationType;
	}
}
