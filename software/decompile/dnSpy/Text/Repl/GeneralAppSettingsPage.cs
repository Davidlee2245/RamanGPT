using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006C RID: 108
	internal sealed class GeneralAppSettingsPage : GeneralAppSettingsPageBase
	{
		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x000129F3 File Offset: 0x00010BF3
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x00012A00 File Offset: 0x00010C00
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00012A08 File Offset: 0x00010C08
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00012A13 File Offset: 0x00010C13
		public GeneralAppSettingsPage(IReplOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x04000166 RID: 358
		private readonly Guid guid;

		// Token: 0x04000167 RID: 359
		private readonly IReplOptions options;
	}
}
