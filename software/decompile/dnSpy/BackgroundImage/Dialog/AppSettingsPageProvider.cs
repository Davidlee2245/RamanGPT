using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.BackgroundImage.Dialog
{
	// Token: 0x0200075B RID: 1883
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x060038F9 RID: 14585 RVA: 0x000DD2B6 File Offset: 0x000DB4B6
		[ImportingConstructor]
		private AppSettingsPageProvider(IBackgroundImageSettingsService backgroundImageSettingsService, IPickFilename pickFilename, IPickDirectory pickDirectory)
		{
			this.backgroundImageSettingsService = backgroundImageSettingsService;
			this.pickFilename = pickFilename;
			this.pickDirectory = pickDirectory;
		}

		// Token: 0x060038FA RID: 14586 RVA: 0x000DD2D3 File Offset: 0x000DB4D3
		public IEnumerable<AppSettingsPage> Create()
		{
			ImageSettingsInfo[] rawSettings = this.backgroundImageSettingsService.GetRawSettings();
			if (rawSettings.Length != 0)
			{
				yield return new AppSettingsPageImpl(this.backgroundImageSettingsService, this.pickFilename, this.pickDirectory, rawSettings);
			}
			yield break;
		}

		// Token: 0x040015BD RID: 5565
		private readonly IBackgroundImageSettingsService backgroundImageSettingsService;

		// Token: 0x040015BE RID: 5566
		private readonly IPickFilename pickFilename;

		// Token: 0x040015BF RID: 5567
		private readonly IPickDirectory pickDirectory;
	}
}
