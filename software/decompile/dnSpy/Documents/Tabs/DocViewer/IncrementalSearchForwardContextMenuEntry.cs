using System;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Menus;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000600 RID: 1536
	[ExportMenuItem(Header = "res:IncrementalSearchCommand", Icon = "img:dnSpy.Images,Search", InputGestureText = "res:ShortCutKeyCtrlI", Group = "15000,FD52ABD1-6DB2-48C3-A5DB-809ECE5EBBB2", Order = 20.0)]
	internal sealed class IncrementalSearchForwardContextMenuEntry : DocumentViewerCommandTargetMenuItemBase
	{
		// Token: 0x06002F2C RID: 12076 RVA: 0x000BED09 File Offset: 0x000BCF09
		private IncrementalSearchForwardContextMenuEntry() : base(StandardIds.IncrementalSearchForward)
		{
		}
	}
}
