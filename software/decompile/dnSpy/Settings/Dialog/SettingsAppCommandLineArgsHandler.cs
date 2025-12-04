using System;
using System.ComponentModel.Composition;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings.Dialog;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000204 RID: 516
	[Export(typeof(IAppCommandLineArgsHandler))]
	internal sealed class SettingsAppCommandLineArgsHandler : IAppCommandLineArgsHandler
	{
		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0004BFE1 File Offset: 0x0004A1E1
		public double Order
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0004BFEC File Offset: 0x0004A1EC
		[ImportingConstructor]
		private SettingsAppCommandLineArgsHandler(Lazy<IAppSettingsService> appSettingsService)
		{
			this.appSettingsService = appSettingsService;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x0004BFFC File Offset: 0x0004A1FC
		public void OnNewArgs(IAppCommandLineArgs args)
		{
			if (!args.HasArgument("--settings"))
			{
				return;
			}
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				Guid? guid = SettingsAppCommandLineArgsHandler.TryParse(args.GetArgumentValue("--settings"));
				if (guid != null)
				{
					this.appSettingsService.Value.Show(guid.Value, null);
					return;
				}
				this.appSettingsService.Value.Show(null);
			}));
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0004C048 File Offset: 0x0004A248
		private static Guid? TryParse(string guidString)
		{
			Guid guid;
			if (Guid.TryParse(guidString, out guid))
			{
				return new Guid?(guid);
			}
			return null;
		}

		// Token: 0x04000754 RID: 1876
		private readonly Lazy<IAppSettingsService> appSettingsService;

		// Token: 0x04000755 RID: 1877
		private const string ARG_NAME = "--settings";
	}
}
