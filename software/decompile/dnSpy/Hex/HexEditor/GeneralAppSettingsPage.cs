using System;
using dnSpy.Hex.Settings;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x02000389 RID: 905
	internal sealed class GeneralAppSettingsPage : GeneralAppSettingsPageBase
	{
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x0007891F File Offset: 0x00076B1F
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06001EEC RID: 7916 RVA: 0x0007892C File Offset: 0x00076B2C
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x00078934 File Offset: 0x00076B34
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x06001EEE RID: 7918 RVA: 0x0007893F File Offset: 0x00076B3F
		public GeneralAppSettingsPage(HexEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x04000B4D RID: 2893
		private readonly Guid guid;

		// Token: 0x04000B4E RID: 2894
		private readonly HexEditorOptions options;
	}
}
