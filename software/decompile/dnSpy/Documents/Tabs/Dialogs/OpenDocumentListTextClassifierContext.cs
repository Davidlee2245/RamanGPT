using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066A RID: 1642
	internal sealed class OpenDocumentListTextClassifierContext : TextClassifierContext
	{
		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x060031AA RID: 12714 RVA: 0x000C8142 File Offset: 0x000C6342
		public string SearchText { get; }

		// Token: 0x060031AB RID: 12715 RVA: 0x000C814A File Offset: 0x000C634A
		public OpenDocumentListTextClassifierContext(string searchText, string text, string tag, bool colorize, IReadOnlyCollection<SpanData<object>> colors = null) : base(text, tag, colorize, colors)
		{
			this.SearchText = (searchText ?? string.Empty);
		}
	}
}
