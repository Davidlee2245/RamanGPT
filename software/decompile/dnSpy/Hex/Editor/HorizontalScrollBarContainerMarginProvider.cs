using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000457 RID: 1111
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-BottomControl")]
	[Name("hex-HorizontalScrollBarContainer")]
	[TextViewRole("hex-Interactive")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class HorizontalScrollBarContainerMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x0600254A RID: 9546 RVA: 0x0009D625 File Offset: 0x0009B825
		[ImportingConstructor]
		private HorizontalScrollBarContainerMarginProvider(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider)
		{
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
		}

		// Token: 0x0600254B RID: 9547 RVA: 0x0009D634 File Offset: 0x0009B834
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new HorizontalScrollBarContainerMargin(this.wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost);
		}

		// Token: 0x04000E71 RID: 3697
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;
	}
}
