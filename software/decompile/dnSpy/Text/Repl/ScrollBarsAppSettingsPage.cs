using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.Repl
{
	// Token: 0x02000072 RID: 114
	internal sealed class ScrollBarsAppSettingsPage : ScrollBarsAppSettingsPageBase
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00012B81 File Offset: 0x00010D81
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x00012B8E File Offset: 0x00010D8E
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00012B96 File Offset: 0x00010D96
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00012BA1 File Offset: 0x00010DA1
		public ScrollBarsAppSettingsPage(IReplOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x0400016E RID: 366
		private readonly Guid guid;

		// Token: 0x0400016F RID: 367
		private readonly IReplOptions options;
	}
}
