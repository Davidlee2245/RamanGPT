using System;
using System.Collections.Generic;
using dnSpy.Contracts.Language.Intellisense.Classification;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E2 RID: 738
	internal sealed class FilterMatchCompletionClassifier : ITextClassifier
	{
		// Token: 0x0600196D RID: 6509 RVA: 0x00064701 File Offset: 0x00062901
		public FilterMatchCompletionClassifier(IThemeClassificationTypeService themeClassificationTypeService)
		{
			if (themeClassificationTypeService == null)
			{
				throw new ArgumentNullException("themeClassificationTypeService");
			}
			this.completionMatchHighlightClassificationType = themeClassificationTypeService.GetClassificationType(TextColor.CompletionMatchHighlight);
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x00064728 File Offset: 0x00062928
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			CompletionDisplayTextClassifierContext completionContext = context as CompletionDisplayTextClassifierContext;
			if (completionContext == null)
			{
				yield break;
			}
			IReadOnlyList<Span> spans = completionContext.CompletionSet.GetHighlightedSpansInDisplayText(context.Text);
			if (spans == null)
			{
				yield break;
			}
			foreach (Span span in spans)
			{
				yield return new TextClassificationTag(span, this.completionMatchHighlightClassificationType);
			}
			IEnumerator<Span> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04000999 RID: 2457
		private readonly IClassificationType completionMatchHighlightClassificationType;
	}
}
