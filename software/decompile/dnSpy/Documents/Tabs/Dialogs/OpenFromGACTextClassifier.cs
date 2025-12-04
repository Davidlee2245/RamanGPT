using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000671 RID: 1649
	internal sealed class OpenFromGACTextClassifier : ITextClassifier
	{
		// Token: 0x060031DC RID: 12764 RVA: 0x000C8A8F File Offset: 0x000C6C8F
		public OpenFromGACTextClassifier(IClassificationType gacMatchHighlightClassificationType)
		{
			if (gacMatchHighlightClassificationType == null)
			{
				throw new ArgumentNullException("gacMatchHighlightClassificationType");
			}
			this.gacMatchHighlightClassificationType = gacMatchHighlightClassificationType;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x000C8AAD File Offset: 0x000C6CAD
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			OpenFromGACTextClassifierContext gacContext = context as OpenFromGACTextClassifierContext;
			if (gacContext == null)
			{
				yield break;
			}
			if (gacContext.Tag != PredefinedTextClassifierTags.GacDialogName && gacContext.Tag != PredefinedTextClassifierTags.GacDialogVersion)
			{
				yield break;
			}
			foreach (string part in gacContext.SearchText.Split(OpenFromGACTextClassifier.seps, StringSplitOptions.RemoveEmptyEntries))
			{
				int index = gacContext.Text.IndexOf(part, StringComparison.CurrentCultureIgnoreCase);
				if (index >= 0)
				{
					yield return new TextClassificationTag(new Span(index, part.Length), this.gacMatchHighlightClassificationType);
				}
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x0400132C RID: 4908
		private readonly IClassificationType gacMatchHighlightClassificationType;

		// Token: 0x0400132D RID: 4909
		private static readonly char[] seps = new char[]
		{
			' '
		};
	}
}
