using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000759 RID: 1881
	[Export(typeof(WpfHexViewCreationListener))]
	[TextViewRole("hex-CanHaveBackgroundImage")]
	internal sealed class WpfHexViewCreationListenerImpl : WpfHexViewCreationListener
	{
		// Token: 0x060038F5 RID: 14581 RVA: 0x000DD270 File Offset: 0x000DB470
		[ImportingConstructor]
		private WpfHexViewCreationListenerImpl(IImageSourceServiceProvider imageSourceServiceProvider)
		{
			this.imageSourceServiceProvider = imageSourceServiceProvider;
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000DD27F File Offset: 0x000DB47F
		public override void HexViewCreated(WpfHexView hexView)
		{
			HexViewBackgroundImageService.InstallService(hexView, this.imageSourceServiceProvider.Create(hexView));
		}

		// Token: 0x040015BB RID: 5563
		private readonly IImageSourceServiceProvider imageSourceServiceProvider;
	}
}
