using System;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000181 RID: 385
	internal readonly struct WpfTextViewMarginInfo
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x0003C5AD File Offset: 0x0003A7AD
		public IWpfTextViewMarginProvider Provider { get; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0003C5B5 File Offset: 0x0003A7B5
		public IWpfTextViewMarginMetadata Metadata { get; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x0003C5BD File Offset: 0x0003A7BD
		public IWpfTextViewMargin Margin { get; }

		// Token: 0x06000D18 RID: 3352 RVA: 0x0003C5C5 File Offset: 0x0003A7C5
		public WpfTextViewMarginInfo(IWpfTextViewMarginProvider provider, IWpfTextViewMarginMetadata metadata, IWpfTextViewMargin margin)
		{
			this.Provider = provider;
			this.Metadata = metadata;
			this.Margin = margin;
		}
	}
}
