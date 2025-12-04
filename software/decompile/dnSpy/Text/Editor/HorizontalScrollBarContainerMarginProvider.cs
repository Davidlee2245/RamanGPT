using System;
using System.ComponentModel.Composition;
using System.Windows;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000103 RID: 259
	[Export(typeof(IWpfTextViewMarginProvider))]
	[MarginContainer("BottomControl")]
	[Name("HorizontalScrollBarContainer")]
	[ContentType("text")]
	[TextViewRole("INTERACTIVE")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class HorizontalScrollBarContainerMarginProvider : IWpfTextViewMarginProvider
	{
		// Token: 0x060008C7 RID: 2247 RVA: 0x00028AB3 File Offset: 0x00026CB3
		[ImportingConstructor]
		private HorizontalScrollBarContainerMarginProvider(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider)
		{
			this.wpfTextViewMarginProviderCollectionProvider = wpfTextViewMarginProviderCollectionProvider;
		}

		// Token: 0x060008C8 RID: 2248 RVA: 0x00028AC2 File Offset: 0x00026CC2
		public IWpfTextViewMargin CreateMargin(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer)
		{
			return new HorizontalScrollBarContainerMargin(this.wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost);
		}

		// Token: 0x040002EB RID: 747
		private readonly IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider;
	}
}
