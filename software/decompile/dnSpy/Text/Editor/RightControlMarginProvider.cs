using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014A RID: 330
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("Right")]
	[Name("RightControl")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	internal sealed class RightControlMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000AB6 RID: 2742 RVA: 0x00031E8D File Offset: 0x0003008D
		[ImportingConstructor]
		private RightControlMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider)
		{
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x00031E9C File Offset: 0x0003009C
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new WpfTextViewContainerMargin(this.wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, "RightControl", false);
		}

		// Token: 0x040003A6 RID: 934
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;
	}
}
