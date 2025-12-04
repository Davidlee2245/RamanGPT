using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x0200001D RID: 29
	[Export(typeof(IAppCommandLineArgsHandler))]
	internal sealed class AppCommandLineArgsHandler : IAppCommandLineArgsHandler
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00004AF7 File Offset: 0x00002CF7
		[ImportingConstructor]
		private AppCommandLineArgsHandler(IThemeServiceImpl themeService)
		{
			this.themeService = themeService;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00004B06 File Offset: 0x00002D06
		public double Order
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004B14 File Offset: 0x00002D14
		public void OnNewArgs(IAppCommandLineArgs args)
		{
			if (string.IsNullOrEmpty(args.Theme))
			{
				return;
			}
			Guid guid;
			bool isGuid = Guid.TryParse(args.Theme, out guid);
			ITheme theme = this.themeService.AllThemes.FirstOrDefault(delegate(ITheme a)
			{
				if (!isGuid)
				{
					return !string.IsNullOrEmpty(a.Name) && StringComparer.InvariantCulture.Equals(a.Name, args.Theme);
				}
				return a.Guid == guid;
			});
			if (theme != null)
			{
				this.themeService.Theme = theme;
			}
		}

		// Token: 0x0400003C RID: 60
		private readonly IThemeServiceImpl themeService;
	}
}
