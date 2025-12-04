using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000410 RID: 1040
	[Export(typeof(WpfHexViewMarginProvider))]
	[MarginContainer("hex-Bottom")]
	[Name("hex-BottomControl")]
	[TextViewRole("hex-Interactive")]
	internal sealed class BottomControlMarginProvider : WpfHexViewMarginProvider
	{
		// Token: 0x060022AB RID: 8875 RVA: 0x0008EF93 File Offset: 0x0008D193
		[ImportingConstructor]
		private BottomControlMarginProvider(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider)
		{
			this.wpfHexViewMarginProviderCollectionProvider = wpfHexViewMarginProviderCollectionProvider;
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x0008EFA2 File Offset: 0x0008D1A2
		public override WpfHexViewMargin CreateMargin(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer)
		{
			return new WpfHexViewContainerMargin(this.wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, "hex-BottomControl", false);
		}

		// Token: 0x04000D76 RID: 3446
		private readonly WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider;
	}
}
