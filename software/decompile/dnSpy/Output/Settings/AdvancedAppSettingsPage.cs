using System;
using dnSpy.Text.Settings;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000255 RID: 597
	internal sealed class AdvancedAppSettingsPage : AdvancedAppSettingsPageBase
	{
		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001623 RID: 5667 RVA: 0x00058BE8 File Offset: 0x00056DE8
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("26FAD694-0964-476C-AA73-7EE94FBAFFA3");
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001624 RID: 5668 RVA: 0x00058BF4 File Offset: 0x00056DF4
		public override Guid Guid
		{
			get
			{
				return new Guid("E1F8E0A8-5F5A-42E4-B845-4E3885E09D69");
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06001625 RID: 5669 RVA: 0x00058C00 File Offset: 0x00056E00
		public override double Order
		{
			get
			{
				return 4000.0;
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x00058C0B File Offset: 0x00056E0B
		public AdvancedAppSettingsPage(IOutputWindowOptions options) : base(options)
		{
		}
	}
}
