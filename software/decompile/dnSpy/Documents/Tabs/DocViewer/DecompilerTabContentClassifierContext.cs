using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000606 RID: 1542
	internal sealed class DecompilerTabContentClassifierContext : TextClassifierContext
	{
		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06002F5F RID: 12127 RVA: 0x000BF586 File Offset: 0x000BD786
		public bool IsToolTip { get; }

		// Token: 0x06002F60 RID: 12128 RVA: 0x000BF58E File Offset: 0x000BD78E
		public DecompilerTabContentClassifierContext(string text, bool isToolTip, bool colorize, IReadOnlyCollection<SpanData<object>> colors = null) : base(text, string.Empty, colorize, colors)
		{
			this.IsToolTip = isToolTip;
		}
	}
}
