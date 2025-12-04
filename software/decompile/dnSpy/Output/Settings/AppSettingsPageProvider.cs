using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000257 RID: 599
	[Export(typeof(IAppSettingsPageProvider))]
	internal sealed class AppSettingsPageProvider : IAppSettingsPageProvider
	{
		// Token: 0x06001628 RID: 5672 RVA: 0x00058C1C File Offset: 0x00056E1C
		[ImportingConstructor]
		private AppSettingsPageProvider(IOutputWindowOptionsService outputWindowOptionsService)
		{
			this.outputWindowOptionsService = outputWindowOptionsService;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x00058C2B File Offset: 0x00056E2B
		public IEnumerable<AppSettingsPage> Create()
		{
			yield return new GeneralAppSettingsPage(this.outputWindowOptionsService.Default);
			yield return new ScrollBarsAppSettingsPage(this.outputWindowOptionsService.Default);
			yield return new TabsAppSettingsPage(this.outputWindowOptionsService.Default);
			yield return new AdvancedAppSettingsPage(this.outputWindowOptionsService.Default);
			yield break;
		}

		// Token: 0x04000834 RID: 2100
		private readonly IOutputWindowOptionsService outputWindowOptionsService;
	}
}
