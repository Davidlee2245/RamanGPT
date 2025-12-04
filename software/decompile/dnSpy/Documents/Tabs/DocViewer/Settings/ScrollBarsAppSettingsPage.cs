using System;
using dnSpy.Text.Settings;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x02000654 RID: 1620
	internal sealed class ScrollBarsAppSettingsPage : ScrollBarsAppSettingsPageBase
	{
		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x06003112 RID: 12562 RVA: 0x000C6E36 File Offset: 0x000C5036
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("DEFBC59F-8FB1-4DC1-8067-B006BE07B6DA");
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06003113 RID: 12563 RVA: 0x000C6E42 File Offset: 0x000C5042
		public override Guid Guid
		{
			get
			{
				return new Guid("B9BA3033-D082-472F-A65D-3525554B2759");
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06003114 RID: 12564 RVA: 0x000C6E4E File Offset: 0x000C504E
		public override double Order
		{
			get
			{
				return 2000.0;
			}
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000C6E59 File Offset: 0x000C5059
		public ScrollBarsAppSettingsPage(IDocumentViewerOptions options) : base(options)
		{
		}
	}
}
