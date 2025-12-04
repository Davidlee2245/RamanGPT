using System;
using dnSpy.Hex.Settings;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x02000390 RID: 912
	internal sealed class ScrollBarsAppSettingsPage : ScrollBarsAppSettingsPageBase
	{
		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06001F00 RID: 7936 RVA: 0x00078AD9 File Offset: 0x00076CD9
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001F01 RID: 7937 RVA: 0x00078AE6 File Offset: 0x00076CE6
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001F02 RID: 7938 RVA: 0x00078AEE File Offset: 0x00076CEE
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00078AF9 File Offset: 0x00076CF9
		public ScrollBarsAppSettingsPage(HexEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x04000B56 RID: 2902
		private readonly Guid guid;

		// Token: 0x04000B57 RID: 2903
		private readonly HexEditorOptions options;
	}
}
