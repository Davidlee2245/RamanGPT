using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.Repl
{
	// Token: 0x02000073 RID: 115
	internal sealed class TabsAppSettingsPage : TabsAppSettingsPageBase
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00012BB8 File Offset: 0x00010DB8
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x00012BC5 File Offset: 0x00010DC5
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x00012BCD File Offset: 0x00010DCD
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00012BD8 File Offset: 0x00010DD8
		public TabsAppSettingsPage(IReplOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x04000170 RID: 368
		private readonly Guid guid;

		// Token: 0x04000171 RID: 369
		private readonly IReplOptions options;
	}
}
