using System;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000477 RID: 1143
	internal abstract class WpfHexViewMarginProviderCollectionProvider
	{
		// Token: 0x06002670 RID: 9840
		public abstract WpfHexViewMarginProviderCollection Create(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer, string marginContainerName);
	}
}
