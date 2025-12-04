using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B9 RID: 185
	[Export(typeof(ITextParagraphPropertiesFactoryServiceSelector))]
	internal sealed class TextParagraphPropertiesFactoryServiceSelector : ITextParagraphPropertiesFactoryServiceSelector
	{
		// Token: 0x06000698 RID: 1688 RVA: 0x0001E038 File Offset: 0x0001C238
		[ImportingConstructor]
		private TextParagraphPropertiesFactoryServiceSelector(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ITextParagraphPropertiesFactoryService, IContentTypeMetadata>> textParagraphPropertiesFactoryServices)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textParagraphPropertiesFactoryServices = textParagraphPropertiesFactoryServices.ToArray<Lazy<ITextParagraphPropertiesFactoryService, IContentTypeMetadata>>();
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001E053 File Offset: 0x0001C253
		public ITextParagraphPropertiesFactoryService Select(IContentType contentType)
		{
			if (this.providerSelector == null)
			{
				this.providerSelector = new ProviderSelector<ITextParagraphPropertiesFactoryService, IContentTypeMetadata>(this.contentTypeRegistryService, this.textParagraphPropertiesFactoryServices);
			}
			Lazy<ITextParagraphPropertiesFactoryService, IContentTypeMetadata> lazy = this.providerSelector.GetProviders(contentType).FirstOrDefault<Lazy<ITextParagraphPropertiesFactoryService, IContentTypeMetadata>>();
			if (lazy == null)
			{
				return null;
			}
			return lazy.Value;
		}

		// Token: 0x0400021A RID: 538
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400021B RID: 539
		private readonly Lazy<ITextParagraphPropertiesFactoryService, IContentTypeMetadata>[] textParagraphPropertiesFactoryServices;

		// Token: 0x0400021C RID: 540
		private ProviderSelector<ITextParagraphPropertiesFactoryService, IContentTypeMetadata> providerSelector;
	}
}
