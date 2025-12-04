using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.BackgroundImage;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Themes;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000756 RID: 1878
	[Export(typeof(IImageSourceServiceProvider))]
	internal sealed class ImageSourceServiceProvider : IImageSourceServiceProvider
	{
		// Token: 0x060038B0 RID: 14512 RVA: 0x000DC364 File Offset: 0x000DA564
		[ImportingConstructor]
		private ImageSourceServiceProvider(IThemeService themeService, IBackgroundImageOptionDefinitionService backgroundImageOptionDefinitionService, IBackgroundImageSettingsService backgroundImageSettingsService)
		{
			this.themeService = themeService;
			this.backgroundImageOptionDefinitionService = backgroundImageOptionDefinitionService;
			this.backgroundImageSettingsService = backgroundImageSettingsService;
			this.imageSourceServices = new Dictionary<IBackgroundImageOptionDefinition, IImageSourceService>();
		}

		// Token: 0x060038B1 RID: 14513 RVA: 0x000DC38C File Offset: 0x000DA58C
		public IImageSourceService Create(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			return this.Create(this.backgroundImageOptionDefinitionService.GetOptionDefinition(wpfTextView));
		}

		// Token: 0x060038B2 RID: 14514 RVA: 0x000DC3AE File Offset: 0x000DA5AE
		public IImageSourceService Create(WpfHexView wpfHexView)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			return this.Create(this.backgroundImageOptionDefinitionService.GetOptionDefinition(wpfHexView));
		}

		// Token: 0x060038B3 RID: 14515 RVA: 0x000DC3D0 File Offset: 0x000DA5D0
		private IImageSourceService Create(Lazy<IBackgroundImageOptionDefinition, IBackgroundImageOptionDefinitionMetadata> lazy)
		{
			IImageSourceService imageSourceService;
			if (!this.imageSourceServices.TryGetValue(lazy.Value, out imageSourceService))
			{
				this.imageSourceServices.Add(lazy.Value, imageSourceService = new ImageSourceService(this.themeService, this.backgroundImageSettingsService.GetSettings(lazy)));
			}
			return imageSourceService;
		}

		// Token: 0x040015A1 RID: 5537
		private readonly IThemeService themeService;

		// Token: 0x040015A2 RID: 5538
		private readonly IBackgroundImageOptionDefinitionService backgroundImageOptionDefinitionService;

		// Token: 0x040015A3 RID: 5539
		private readonly IBackgroundImageSettingsService backgroundImageSettingsService;

		// Token: 0x040015A4 RID: 5540
		private readonly Dictionary<IBackgroundImageOptionDefinition, IImageSourceService> imageSourceServices;
	}
}
