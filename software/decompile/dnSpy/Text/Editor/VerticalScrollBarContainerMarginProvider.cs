using System;
using System.ComponentModel.Composition;
using System.Windows;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000173 RID: 371
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("RightControl")]
	[Name("VerticalScrollBarContainer")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class VerticalScrollBarContainerMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x06000C1E RID: 3102 RVA: 0x00037E52 File Offset: 0x00036052
		[ImportingConstructor]
		private VerticalScrollBarContainerMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider)
		{
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00037E61 File Offset: 0x00036061
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new WpfTextViewContainerMargin(this.wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, "VerticalScrollBarContainer", false);
		}

		// Token: 0x0400043A RID: 1082
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;
	}
}
