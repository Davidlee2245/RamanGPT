using System;
using System.Linq;
using dnSpy.Contracts.MVVM;
using dnSpy.Text.Settings;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x0200064B RID: 1611
	internal sealed class AdvancedAppSettingsPage : AdvancedAppSettingsPageBase
	{
		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06003100 RID: 12544 RVA: 0x000C6D26 File Offset: 0x000C4F26
		public override Guid ParentGuid
		{
			get
			{
				return new Guid("DEFBC59F-8FB1-4DC1-8067-B006BE07B6DA");
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06003101 RID: 12545 RVA: 0x000C6D32 File Offset: 0x000C4F32
		public override Guid Guid
		{
			get
			{
				return new Guid("6F00676C-2AB2-434E-9A44-D1D329D5CA4B");
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06003102 RID: 12546 RVA: 0x000C6D3E File Offset: 0x000C4F3E
		public override double Order
		{
			get
			{
				return 4000.0;
			}
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000C6D49 File Offset: 0x000C4F49
		public AdvancedAppSettingsPage(IDocumentViewerOptions options) : base(options)
		{
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x000C6D52 File Offset: 0x000C4F52
		public override string[] GetSearchStrings()
		{
			return (from a in base.BlockStructureLineKindVM.Items
			select a.Name).ToArray<string>();
		}
	}
}
