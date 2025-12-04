using System;
using dnSpy.Text.Settings;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000260 RID: 608
	internal sealed class TabsAppSettingsPage : TabsAppSettingsPageBase
	{
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x00058EE4 File Offset: 0x000570E4
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("26FAD694-0964-476C-AA73-7EE94FBAFFA3");
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600164E RID: 5710 RVA: 0x00058EF0 File Offset: 0x000570F0
		public override Guid Guid
		{
			get
			{
				return new Guid("2F191061-E9E0-48DB-8673-E9500E6A811A");
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x00058EFC File Offset: 0x000570FC
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00058F07 File Offset: 0x00057107
		public TabsAppSettingsPage(IOutputWindowOptions options) : base(options)
		{
		}
	}
}
