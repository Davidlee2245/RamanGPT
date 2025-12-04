using System;
using dnSpy.Text.Settings;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x0200019B RID: 411
	internal sealed class AdvancedAppSettingsPage : AdvancedAppSettingsPageBase
	{
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0004004E File Offset: 0x0003E24E
		public override Guid ParentGuid
		{
			get
			{
				return this.options.Guid;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x0004005B File Offset: 0x0003E25B
		public override Guid Guid
		{
			get
			{
				return this.guid;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00040063 File Offset: 0x0003E263
		public override double Order
		{
			get
			{
				return 4000.0;
			}
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0004006E File Offset: 0x0003E26E
		public AdvancedAppSettingsPage(ICodeEditorOptions options, Guid guid) : base(options)
		{
			this.options = options;
			this.guid = guid;
		}

		// Token: 0x040004E7 RID: 1255
		private readonly Guid guid;

		// Token: 0x040004E8 RID: 1256
		private readonly ICodeEditorOptions options;
	}
}
