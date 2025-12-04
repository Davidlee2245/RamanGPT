using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001B5 RID: 437
	[Export(typeof(ITextClassifierProvider))]
	[ContentType("any")]
	internal sealed class DefaultTextClassifierProvider : ITextClassifierProvider
	{
		// Token: 0x06000EA6 RID: 3750 RVA: 0x00041F50 File Offset: 0x00040150
		[ImportingConstructor]
		private DefaultTextClassifierProvider(IThemeClassificationTypeService themeClassificationTypeService, IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
		}

		// Token: 0x06000EA7 RID: 3751 RVA: 0x00041F66 File Offset: 0x00040166
		public ITextClassifier Create(IContentType contentType)
		{
			return new DefaultTextClassifier(this.themeClassificationTypeService, this.classificationTypeRegistryService);
		}

		// Token: 0x04000529 RID: 1321
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x0400052A RID: 1322
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;
	}
}
