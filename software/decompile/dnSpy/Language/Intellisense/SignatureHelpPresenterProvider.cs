using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002FD RID: 765
	[Export(typeof(IIntellisensePresenterProvider))]
	[Name("Default Signature Help Presenter")]
	[ContentType("any")]
	internal sealed class SignatureHelpPresenterProvider : IIntellisensePresenterProvider
	{
		// Token: 0x06001A74 RID: 6772 RVA: 0x00067CA1 File Offset: 0x00065EA1
		[ImportingConstructor]
		private SignatureHelpPresenterProvider(ITextBufferFactoryService textBufferFactoryService, IContentTypeRegistryService contentTypeRegistryService, IClassifierAggregatorService classifierAggregatorService, IClassificationFormatMapService classificationFormatMapService)
		{
			this.textBufferFactoryService = textBufferFactoryService;
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.classifierAggregatorService = classifierAggregatorService;
			this.classificationFormatMapService = classificationFormatMapService;
		}

		// Token: 0x06001A75 RID: 6773 RVA: 0x00067CC8 File Offset: 0x00065EC8
		public IIntellisensePresenter TryCreateIntellisensePresenter(IIntellisenseSession session)
		{
			ISignatureHelpSession signatureHelpSession = session as ISignatureHelpSession;
			if (signatureHelpSession == null)
			{
				return null;
			}
			return new SignatureHelpPresenter(signatureHelpSession, this.textBufferFactoryService, this.contentTypeRegistryService, this.classifierAggregatorService, this.classificationFormatMapService.GetClassificationFormatMap("UIMisc"));
		}

		// Token: 0x040009E9 RID: 2537
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x040009EA RID: 2538
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040009EB RID: 2539
		private readonly IClassifierAggregatorService classifierAggregatorService;

		// Token: 0x040009EC RID: 2540
		private readonly IClassificationFormatMapService classificationFormatMapService;
	}
}
