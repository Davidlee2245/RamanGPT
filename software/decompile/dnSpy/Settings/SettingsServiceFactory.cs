using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Settings
{
	// Token: 0x020001E5 RID: 485
	[Export(typeof(ISettingsServiceFactory))]
	internal sealed class SettingsServiceFactory : ISettingsServiceFactory
	{
		// Token: 0x060010B3 RID: 4275 RVA: 0x0004A292 File Offset: 0x00048492
		public ISettingsService2 Create()
		{
			return new SettingsService2();
		}
	}
}
