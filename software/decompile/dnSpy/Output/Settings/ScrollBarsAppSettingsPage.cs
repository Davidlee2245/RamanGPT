using System;
using dnSpy.Text.Settings;

namespace dnSpy.Output.Settings
{
	// Token: 0x0200025F RID: 607
	internal sealed class ScrollBarsAppSettingsPage : ScrollBarsAppSettingsPageBase
	{
		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06001649 RID: 5705 RVA: 0x00058EB8 File Offset: 0x000570B8
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("26FAD694-0964-476C-AA73-7EE94FBAFFA3");
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600164A RID: 5706 RVA: 0x00058EC4 File Offset: 0x000570C4
		public override Guid Guid
		{
			get
			{
				return new Guid("3B1B04B9-E284-4A3B-8946-F8CADA302C08");
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x0600164B RID: 5707 RVA: 0x00058ED0 File Offset: 0x000570D0
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00058EDB File Offset: 0x000570DB
		public ScrollBarsAppSettingsPage(IOutputWindowOptions options) : base(options)
		{
		}
	}
}
