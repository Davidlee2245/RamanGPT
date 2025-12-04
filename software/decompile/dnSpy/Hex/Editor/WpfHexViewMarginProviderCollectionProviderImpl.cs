using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000478 RID: 1144
	[Export(typeof(WpfHexViewMarginProviderCollectionProvider))]
	internal sealed class WpfHexViewMarginProviderCollectionProviderImpl : WpfHexViewMarginProviderCollectionProvider
	{
		// Token: 0x06002672 RID: 9842 RVA: 0x000A2418 File Offset: 0x000A0618
		[ImportingConstructor]
		private WpfHexViewMarginProviderCollectionProviderImpl([ImportMany] IEnumerable<Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>> wpfHexViewMarginProviders)
		{
			this.wpfHexViewMarginProviders = Orderer.Order<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>(wpfHexViewMarginProviders).ToArray<Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>>();
		}

		// Token: 0x06002673 RID: 9843 RVA: 0x000A2431 File Offset: 0x000A0631
		public override WpfHexViewMarginProviderCollection Create(WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer, string marginContainerName)
		{
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			if (marginContainer == null)
			{
				throw new ArgumentNullException("marginContainer");
			}
			if (marginContainerName == null)
			{
				throw new ArgumentNullException("marginContainerName");
			}
			return new WpfHexViewMarginProviderCollectionImpl(this.wpfHexViewMarginProviders, wpfHexViewHost, marginContainer, marginContainerName);
		}

		// Token: 0x04000EF3 RID: 3827
		private readonly Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>[] wpfHexViewMarginProviders;
	}
}
