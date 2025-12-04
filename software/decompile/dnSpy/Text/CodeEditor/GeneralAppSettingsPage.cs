using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A2 RID: 418
	internal sealed class GeneralAppSettingsPage : GeneralAppSettingsPageBase
	{
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0004023D File Offset: 0x0003E43D
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x0004024A File Offset: 0x0003E44A
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00040252 File Offset: 0x0003E452
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x0004025D File Offset: 0x0003E45D
		public GeneralAppSettingsPage(ICodeEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x040004F2 RID: 1266
		private readonly Guid guid;

		// Token: 0x040004F3 RID: 1267
		private readonly ICodeEditorOptions options;
	}
}
