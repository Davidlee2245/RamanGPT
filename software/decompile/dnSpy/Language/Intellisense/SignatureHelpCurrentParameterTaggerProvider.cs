using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Language.Intellisense;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002F8 RID: 760
	[Export(typeof(ITaggerProvider))]
	[TagType(typeof(IClassificationTag))]
	[ContentType("sighelp")]
	internal sealed class SignatureHelpCurrentParameterTaggerProvider : ITaggerProvider
	{
		// Token: 0x06001A2C RID: 6700 RVA: 0x00066B5C File Offset: 0x00064D5C
		[ImportingConstructor]
		private SignatureHelpCurrentParameterTaggerProvider(IClassificationTypeRegistryService classificationTypeRegistryService)
		{
			this.signatureHelpDocumentationClassificationTag = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("sighelp-documentation"));
			this.signatureHelpCurrentParameterClassificationTag = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("currentParam"));
			this.signatureHelpParameterClassificationTag = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-SignatureHelpParameter"));
			this.signatureHelpParameterDocumentationClassificationTag = new ClassificationTag(classificationTypeRegistryService.GetClassificationType("Theme-SignatureHelpParameterDocumentation"));
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x00066BC8 File Offset: 0x00064DC8
		public ITagger<T> CreateTagger<T>(ITextBuffer buffer) where T : ITag
		{
			ISignatureHelpSession session = buffer.TryGetSignatureHelpSession();
			if (session == null)
			{
				return null;
			}
			if (buffer.ContentType.TypeName.EndsWith(" Signature Help Ex"))
			{
				return new SignatureHelpCurrentParameterTaggerEx(buffer, this.signatureHelpDocumentationClassificationTag, this.signatureHelpParameterClassificationTag, this.signatureHelpParameterDocumentationClassificationTag) as ITagger<T>;
			}
			return new SignatureHelpCurrentParameterTagger(session, buffer, this.signatureHelpCurrentParameterClassificationTag) as ITagger<T>;
		}

		// Token: 0x040009CB RID: 2507
		private readonly ClassificationTag signatureHelpDocumentationClassificationTag;

		// Token: 0x040009CC RID: 2508
		private readonly ClassificationTag signatureHelpCurrentParameterClassificationTag;

		// Token: 0x040009CD RID: 2509
		private readonly ClassificationTag signatureHelpParameterClassificationTag;

		// Token: 0x040009CE RID: 2510
		private readonly ClassificationTag signatureHelpParameterDocumentationClassificationTag;
	}
}
