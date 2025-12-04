using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000672 RID: 1650
	internal sealed class OpenFromGACTextClassifierContext : TextClassifierContext
	{
		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060031DF RID: 12767 RVA: 0x000C8AD6 File Offset: 0x000C6CD6
		public string SearchText { get; }

		// Token: 0x060031E0 RID: 12768 RVA: 0x000C8ADE File Offset: 0x000C6CDE
		public OpenFromGACTextClassifierContext(string searchText, string text, string tag, bool colorize, IReadOnlyCollection<SpanData<object>> colors = null) : base(text, tag, colorize, colors)
		{
			this.SearchText = (searchText ?? string.Empty);
		}
	}
}
