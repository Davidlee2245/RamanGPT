using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000183 RID: 387
	internal interface IWpfTextViewMarginProviderCollectionProvider
	{
		// Token: 0x06000D23 RID: 3363
		IWpfTextViewMarginProviderCollection Create(IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer, string marginContainerName);
	}
}
