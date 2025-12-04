using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.BackgroundImage
{
	// Token: 0x0200075A RID: 1882
	[Export(typeof(IWpfTextViewCreationListener))]
	[TextViewRole("dnSpy-DocumentViewer")]
	[TextViewRole("dnSpy-CanHaveBackgroundImage")]
	[ContentType("any")]
	internal sealed class WpfTextViewCreationListener : IWpfTextViewCreationListener
	{
		// Token: 0x060038F7 RID: 14583 RVA: 0x000DD293 File Offset: 0x000DB493
		[ImportingConstructor]
		private WpfTextViewCreationListener(IImageSourceServiceProvider imageSourceServiceProvider)
		{
			this.imageSourceServiceProvider = imageSourceServiceProvider;
		}

		// Token: 0x060038F8 RID: 14584 RVA: 0x000DD2A2 File Offset: 0x000DB4A2
		public void TextViewCreated(IWpfTextView textView)
		{
			TextViewBackgroundImageService.InstallService(textView, this.imageSourceServiceProvider.Create(textView));
		}

		// Token: 0x040015BC RID: 5564
		private readonly IImageSourceServiceProvider imageSourceServiceProvider;
	}
}
