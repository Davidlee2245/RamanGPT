using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A5 RID: 421
	internal sealed class ScrollBarsAppSettingsPage : ScrollBarsAppSettingsPageBase
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x000402BA File Offset: 0x0003E4BA
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000E42 RID: 3650 RVA: 0x000402C7 File Offset: 0x0003E4C7
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x000402CF File Offset: 0x0003E4CF
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x000402DA File Offset: 0x0003E4DA
		public ScrollBarsAppSettingsPage(ICodeEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x040004F7 RID: 1271
		private readonly Guid guid;

		// Token: 0x040004F8 RID: 1272
		private readonly ICodeEditorOptions options;
	}
}
