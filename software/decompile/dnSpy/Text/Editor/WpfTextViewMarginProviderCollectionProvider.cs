using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000184 RID: 388
	[Export(typeof(IWpfTextViewMarginProviderCollectionProvider))]
	internal sealed class WpfTextViewMarginProviderCollectionProvider : IWpfTextViewMarginProviderCollectionProvider
	{
		// Token: 0x06000D24 RID: 3364 RVA: 0x0003C9A5 File Offset: 0x0003ABA5
		[ImportingConstructor]
		private WpfTextViewMarginProviderCollectionProvider([ImportMany] IEnumerable<Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>> wpfTextViewMarginProviders)
		{
			this.wpfTextViewMarginProviders = Orderer.Order<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>(wpfTextViewMarginProviders).ToArray<Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>>();
		}

		// Token: 0x06000D25 RID: 3365 RVA: 0x0003C9BE File Offset: 0x0003ABBE
		public IWpfTextViewMarginProviderCollection Create(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer, string marginContainerName)
		{
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			if (marginContainer == null)
			{
				throw new ArgumentNullException("marginContainer");
			}
			if (marginContainerName == null)
			{
				throw new ArgumentNullException("marginContainerName");
			}
			return new WpfTextViewMarginProviderCollection(this.wpfTextViewMarginProviders, wpfTextViewHost, marginContainer, marginContainerName);
		}

		// Token: 0x0400049B RID: 1179
		private readonly Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>[] wpfTextViewMarginProviders;
	}
}
