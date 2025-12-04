using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001BE RID: 446
	[Export(typeof(ITextClassifierAggregatorService))]
	internal sealed class TextClassifierAggregatorService : ITextClassifierAggregatorService
	{
		// Token: 0x06000EC3 RID: 3779 RVA: 0x00042705 File Offset: 0x00040905
		[ImportingConstructor]
		private TextClassifierAggregatorService(IClassificationTypeRegistryService classificationTypeRegistryService, [ImportMany] IEnumerable<Lazy<ITextClassifierProvider, IContentTypeMetadata>> textClassifierProviders)
		{
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.textClassifierProviders = textClassifierProviders.ToArray<Lazy<ITextClassifierProvider, IContentTypeMetadata>>();
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00042720 File Offset: 0x00040920
		public ITextClassifierAggregator Create(IContentType contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			List<ITextClassifier> list = new List<ITextClassifier>();
			foreach (Lazy<ITextClassifierProvider, IContentTypeMetadata> lz in this.textClassifierProviders)
			{
				if (contentType.IsOfAnyType(lz.Metadata.ContentTypes))
				{
					ITextClassifier classifier = lz.Value.Create(contentType);
					if (classifier != null)
					{
						list.Add(classifier);
					}
				}
			}
			return new TextClassifierAggregator(this.classificationTypeRegistryService, list);
		}

		// Token: 0x04000539 RID: 1337
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x0400053A RID: 1338
		private readonly Lazy<ITextClassifierProvider, IContentTypeMetadata>[] textClassifierProviders;
	}
}
