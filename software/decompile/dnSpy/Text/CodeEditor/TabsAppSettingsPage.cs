using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A6 RID: 422
	internal sealed class TabsAppSettingsPage : TabsAppSettingsPageBase
	{
		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000402F1 File Offset: 0x0003E4F1
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x000402FE File Offset: 0x0003E4FE
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00040306 File Offset: 0x0003E506
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00040311 File Offset: 0x0003E511
		public TabsAppSettingsPage(ICodeEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x040004F9 RID: 1273
		private readonly Guid guid;

		// Token: 0x040004FA RID: 1274
		private readonly ICodeEditorOptions options;
	}
}
