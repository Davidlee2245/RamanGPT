using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001F8 RID: 504
	internal sealed class AppSettingsSearchTextClassifier : ITextClassifier
	{
		// Token: 0x0600111F RID: 4383 RVA: 0x0004B7DC File Offset: 0x000499DC
		public AppSettingsSearchTextClassifier(IClassificationType appSettingsTextMatchHighlightClassificationType)
		{
			if (appSettingsTextMatchHighlightClassificationType == null)
			{
				throw new ArgumentNullException("appSettingsTextMatchHighlightClassificationType");
			}
			this.appSettingsTextMatchHighlightClassificationType = appSettingsTextMatchHighlightClassificationType;
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0004B7FA File Offset: 0x000499FA
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			AppSettingsTextClassifierContext optionsContext = context as AppSettingsTextClassifierContext;
			if (optionsContext == null)
			{
				yield break;
			}
			foreach (Span span in optionsContext.SearchMatcher.GetMatchSpans(optionsContext.Text))
			{
				yield return new TextClassificationTag(span, this.appSettingsTextMatchHighlightClassificationType);
			}
			List<Span>.Enumerator enumerator = default(List<Span>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x04000734 RID: 1844
		private readonly IClassificationType appSettingsTextMatchHighlightClassificationType;
	}
}
