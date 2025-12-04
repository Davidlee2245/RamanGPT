using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000669 RID: 1641
	internal sealed class OpenDocumentListTextClassifier : ITextClassifier
	{
		// Token: 0x060031A7 RID: 12711 RVA: 0x000C80FB File Offset: 0x000C62FB
		public OpenDocumentListTextClassifier(IClassificationType documentListMatchHighlightClassificationType)
		{
			if (documentListMatchHighlightClassificationType == null)
			{
				throw new ArgumentNullException("documentListMatchHighlightClassificationType");
			}
			this.documentListMatchHighlightClassificationType = documentListMatchHighlightClassificationType;
		}

		// Token: 0x060031A8 RID: 12712 RVA: 0x000C8119 File Offset: 0x000C6319
		public IEnumerable<TextClassificationTag> GetTags(TextClassifierContext context)
		{
			OpenDocumentListTextClassifierContext listContext = context as OpenDocumentListTextClassifierContext;
			if (listContext == null)
			{
				yield break;
			}
			if (listContext.Tag != PredefinedTextClassifierTags.DocListDialogName)
			{
				yield break;
			}
			foreach (string part in listContext.SearchText.Split(OpenDocumentListTextClassifier.seps, StringSplitOptions.RemoveEmptyEntries))
			{
				int index = listContext.Text.IndexOf(part, StringComparison.CurrentCultureIgnoreCase);
				if (index >= 0)
				{
					yield return new TextClassificationTag(new Span(index, part.Length), this.documentListMatchHighlightClassificationType);
				}
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x0400130D RID: 4877
		private readonly IClassificationType documentListMatchHighlightClassificationType;

		// Token: 0x0400130E RID: 4878
		private static readonly char[] seps = new char[]
		{
			' '
		};
	}
}
