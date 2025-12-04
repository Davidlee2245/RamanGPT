using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002DB RID: 731
	[Export(typeof(ICompletionTextElementProviderService))]
	internal sealed class CompletionTextElementProviderService : ICompletionTextElementProviderService
	{
		// Token: 0x06001949 RID: 6473 RVA: 0x000640F2 File Offset: 0x000622F2
		[ImportingConstructor]
		private CompletionTextElementProviderService(Lazy<ITextClassifierAggregatorService> textClassifierAggregatorService, IClassificationFormatMapService classificationFormatMapService, IContentTypeRegistryService contentTypeRegistryService)
		{
			this.textClassifierAggregatorService = textClassifierAggregatorService;
			this.classificationFormatMapService = classificationFormatMapService;
			this.contentTypeRegistryService = contentTypeRegistryService;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x0006410F File Offset: 0x0006230F
		public ICompletionTextElementProvider Create()
		{
			return new CompletionTextElementProvider(this.textClassifierAggregatorService.Value, this.classificationFormatMapService.GetClassificationFormatMap("UIMisc"), this.contentTypeRegistryService);
		}

		// Token: 0x0400098B RID: 2443
		private readonly Lazy<ITextClassifierAggregatorService> textClassifierAggregatorService;

		// Token: 0x0400098C RID: 2444
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x0400098D RID: 2445
		private readonly IContentTypeRegistryService contentTypeRegistryService;
	}
}
