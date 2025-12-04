using System;
using System.Collections.Generic;
using dnSpy.Contracts.Language.Intellisense.Classification;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D8 RID: 728
	internal sealed class CompletionSuffixTextClassifier : ITextClassifier
	{
		// Token: 0x0600193F RID: 6463 RVA: 0x00063E17 File Offset: 0x00062017
		public CompletionSuffixTextClassifier(IThemeClassificationTypeService themeClassificationTypeService)
		{
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.completionSuffixClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.CompletionSuffix);
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x00063E3E File Offset: 0x0006203E
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			if (!context.Colorize)
			{
				yield break;
			}
			if (!(context is CompletionSuffixClassifierContext))
			{
				yield break;
			}
			yield return new TextClassificationTag(new Span(0, context.Text.Length), this.completionSuffixClassificationType);
			yield break;
		}

		// Token: 0x04000986 RID: 2438
		private readonly IClassificationType completionSuffixClassificationType;
	}
}
