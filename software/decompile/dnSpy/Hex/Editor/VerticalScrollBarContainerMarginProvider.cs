using System;
using System.ComponentModel.Composition;
using System.Windows;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200046C RID: 1132
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-RightControl")]
	[Name("hex-VerticalScrollBarContainer")]
	[TextViewRole("hex-Interactive")]
	[GridCellLength(1.0)]
	[GridUnitType(GridUnitType.Star)]
	internal sealed class VerticalScrollBarContainerMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002597 RID: 9623 RVA: 0x0009E3D6 File Offset: 0x0009C5D6
		[ImportingConstructor]
		private VerticalScrollBarContainerMarginProvider(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider)
		{
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x0009E3E5 File Offset: 0x0009C5E5
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new WpfHexViewContainerMargin(this.wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, "hex-VerticalScrollBarContainer", false);
		}

		// Token: 0x04000E8F RID: 3727
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;
	}
}
