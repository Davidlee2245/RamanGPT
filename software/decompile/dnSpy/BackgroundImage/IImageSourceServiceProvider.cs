using System;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000755 RID: 1877
	internal interface IImageSourceServiceProvider
	{
		// Token: 0x060038AE RID: 14510
		IImageSourceService Create(IWpfTextView wpfTextView);

		// Token: 0x060038AF RID: 14511
		IImageSourceService Create(WpfHexView wpfHexView);
	}
}
