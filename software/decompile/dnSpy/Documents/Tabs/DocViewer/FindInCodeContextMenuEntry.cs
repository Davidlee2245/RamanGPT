using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FF RID: 1535
	[ExportMenuItem(Header = "res:FindCommand2", Icon = "img:dnSpy.Images,Search", InputGestureText = "res:FindKey", Group = "15000,FD52ABD1-6DB2-48C3-A5DB-809ECE5EBBB2", Order = 10.0)]
	internal sealed class FindInCodeContextMenuEntry : DocumentViewerCommandTargetMenuItemBase
	{
		// Token: 0x06002F2B RID: 12075 RVA: 0x000BED00 File Offset: 0x000BCF00
		private FindInCodeContextMenuEntry() : base(StandardIds.Find)
		{
		}
	}
}
