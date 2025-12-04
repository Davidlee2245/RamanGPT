using System;
using dnSpy.Hex.Settings;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x02000386 RID: 902
	internal sealed class AdvancedAppSettingsPage : AdvancedAppSettingsPageBase
	{
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x00078871 File Offset: 0x00076A71
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x0007887E File Offset: 0x00076A7E
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x00078886 File Offset: 0x00076A86
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x00078891 File Offset: 0x00076A91
		public AdvancedAppSettingsPage(HexEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x04000B47 RID: 2887
		private readonly Guid guid;

		// Token: 0x04000B48 RID: 2888
		private readonly HexEditorOptions options;
	}
}
