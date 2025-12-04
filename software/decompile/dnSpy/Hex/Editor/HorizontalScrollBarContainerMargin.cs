using System;
using System.Windows;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000458 RID: 1112
	internal sealed class HorizontalScrollBarContainerMargin : WpfHexViewContainerMargin
	{
		// Token: 0x0600254C RID: 9548 RVA: 0x0009D642 File Offset: 0x0009B842
		public HorizontalScrollBarContainerMargin(WpfHexViewMarginProviderCollectionProvider wpfHexViewMarginProviderCollectionProvider, WpfHexViewHost wpfHexViewHost) : base(wpfHexViewMarginProviderCollectionProvider, wpfHexViewHost, "hex-HorizontalScrollBarContainer", true)
		{
			this.VisualElement.VerticalAlignment = VerticalAlignment.Bottom;
		}
	}
}
