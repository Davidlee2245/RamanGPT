using System;
using dnSpy.Text.Settings;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x02000652 RID: 1618
	internal sealed class GeneralAppSettingsPage : GeneralAppSettingsPageBase
	{
		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x0600310E RID: 12558 RVA: 0x000C6E0A File Offset: 0x000C500A
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("DEFBC59F-8FB1-4DC1-8067-B006BE07B6DA");
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x0600310F RID: 12559 RVA: 0x000C6E16 File Offset: 0x000C5016
		public override Guid Guid
		{
			get
			{
				return new Guid("F00E1FAC-5E93-4AD4-B25E-54E2B94868B8");
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x06003110 RID: 12560 RVA: 0x000C6E22 File Offset: 0x000C5022
		public override double Order
		{
			get
			{
				return 1000.0;
			}
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x000C6E2D File Offset: 0x000C502D
		public GeneralAppSettingsPage(IDocumentViewerOptions options) : base(options)
		{
		}
	}
}
