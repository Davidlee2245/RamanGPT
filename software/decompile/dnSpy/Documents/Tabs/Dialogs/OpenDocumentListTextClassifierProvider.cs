using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000668 RID: 1640
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("DocListDialog")]
	internal sealed class OpenDocumentListTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x060031A5 RID: 12709 RVA: 0x000C80D5 File Offset: 0x000C62D5
		[ImportingConstructor]
		private OpenDocumentListTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService)
		{
			this.documentListMatchHighlightClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.DocumentListMatchHighlight);
		}

		// Token: 0x060031A6 RID: 12710 RVA: 0x000C80EE File Offset: 0x000C62EE
		public ITextClassifier Create(IContentType contentType)
		{
			return new OpenDocumentListTextClassifier(this.documentListMatchHighlightClassificationType);
		}

		// Token: 0x0400130C RID: 4876
		private readonly IClassificationType documentListMatchHighlightClassificationType;
	}
}
