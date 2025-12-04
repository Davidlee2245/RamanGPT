using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.Repl
{
	// Token: 0x02000068 RID: 104
	internal sealed class AdvancedAppSettingsPage : AdvancedAppSettingsPageBase
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x00012910 File Offset: 0x00010B10
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0001291D File Offset: 0x00010B1D
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00012925 File Offset: 0x00010B25
		public override double Order
		{
			get
			{
				return 4000.0;
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00012930 File Offset: 0x00010B30
		public AdvancedAppSettingsPage(IReplOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x0400015E RID: 350
		private readonly Guid guid;

		// Token: 0x0400015F RID: 351
		private readonly IReplOptions options;
	}
}
