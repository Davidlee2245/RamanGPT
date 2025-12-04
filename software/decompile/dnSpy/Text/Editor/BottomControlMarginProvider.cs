using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C2 RID: 194
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("Bottom")]
	[Name("BottomControl")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class BottomControlMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x0600072C RID: 1836 RVA: 0x0002128D File Offset: 0x0001F48D
		[ImportingConstructor]
		private BottomControlMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider)
		{
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0002129C File Offset: 0x0001F49C
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new WpfTextViewContainerMargin(this.wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, "BottomControl", false);
		}

		// Token: 0x04000261 RID: 609
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;
	}
}
