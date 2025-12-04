using System;
using System.Windows;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000104 RID: 260
	internal sealed class HorizontalScrollBarContainerMargin : WpfTextViewContainerMargin
	{
		// Token: 0x060008C9 RID: 2249 RVA: 0x00028AD0 File Offset: 0x00026CD0
		public HorizontalScrollBarContainerMargin(IWpfTextViewMarginProviderCollectionProvider wpfTextViewMarginProviderCollectionProvider, IWpfTextViewHost wpfTextViewHost) : base(wpfTextViewMarginProviderCollectionProvider, wpfTextViewHost, "HorizontalScrollBarContainer", true)
		{
			base.VerticalAlignment = VerticalAlignment.Bottom;
		}
	}
}
