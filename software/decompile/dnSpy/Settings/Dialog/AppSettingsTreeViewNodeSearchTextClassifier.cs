using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001FD RID: 509
	internal sealed class AppSettingsTreeViewNodeSearchTextClassifier : ITextClassifier
	{
		// Token: 0x0600112B RID: 4395 RVA: 0x0004BA4A File Offset: 0x00049C4A
		public AppSettingsTreeViewNodeSearchTextClassifier(IClassificationType appSettingsTreeViewNodeMatchHighlightClassificationType)
		{
			if (appSettingsTreeViewNodeMatchHighlightClassificationType == null)
			{
				throw new ArgumentNullException("appSettingsTreeViewNodeMatchHighlightClassificationType");
			}
			this.appSettingsTreeViewNodeMatchHighlightClassificationType = appSettingsTreeViewNodeMatchHighlightClassificationType;
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0004BA68 File Offset: 0x00049C68
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			AppSettingsTreeViewNodeClassifierContext tvContext = context as AppSettingsTreeViewNodeClassifierContext;
			if (tvContext == null)
			{
				yield break;
			}
			foreach (Span span in tvContext.SearchMatcher.GetMatchSpans(tvContext.Text))
			{
				yield return new TextClassificationTag(span, this.appSettingsTreeViewNodeMatchHighlightClassificationType);
			}
			List<Span>.Enumerator enumerator = default(List<Span>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x04000743 RID: 1859
		private readonly IClassificationType appSettingsTreeViewNodeMatchHighlightClassificationType;
	}
}
