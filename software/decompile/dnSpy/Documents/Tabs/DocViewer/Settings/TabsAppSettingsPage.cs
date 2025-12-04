using System;
using dnSpy.Text.Settings;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x02000655 RID: 1621
	internal sealed class TabsAppSettingsPage : TabsAppSettingsPageBase
	{
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06003116 RID: 12566 RVA: 0x000C6E62 File Offset: 0x000C5062
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("DEFBC59F-8FB1-4DC1-8067-B006BE07B6DA");
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x000C6E6E File Offset: 0x000C506E
		public override Guid Guid
		{
			get
			{
				return new Guid("D8B1C942-4094-4132-878F-5FFAE59FF9FD");
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x000C6E7A File Offset: 0x000C507A
		public override double Order
		{
			get
			{
				return 3000.0;
			}
		}

		// Token: 0x06003119 RID: 12569 RVA: 0x000C6E85 File Offset: 0x000C5085
		public TabsAppSettingsPage(IDocumentViewerOptions options) : base(options)
		{
		}
	}
}
