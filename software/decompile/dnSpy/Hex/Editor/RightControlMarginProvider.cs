using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000467 RID: 1127
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-Right")]
	[Name("hex-RightControl")]
	[TextViewRole("hex-Interactive")]
	internal sealed class RightControlMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x06002585 RID: 9605 RVA: 0x0009DFF2 File Offset: 0x0009C1F2
		[ImportingConstructor]
		private RightControlMarginProvider(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider)
		{
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
		}

		// Token: 0x06002586 RID: 9606 RVA: 0x0009E001 File Offset: 0x0009C201
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new WpfHexViewContainerMargin(this.wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, "hex-RightControl", false);
		}

		// Token: 0x04000E87 RID: 3719
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;
	}
}
