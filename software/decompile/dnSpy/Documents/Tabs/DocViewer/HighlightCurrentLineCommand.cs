using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Documents.Tabs.DocViewer.Settings;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FB RID: 1531
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:HighlightLine", Group = "0,FCBA133F-F62B-4DB2-BEC9-5AE11C95873B", Order = 10.0)]
	internal sealed class HighlightCurrentLineCommand : MenuItemBase
	{
		// Token: 0x06002F20 RID: 12064 RVA: 0x000BEBAA File Offset: 0x000BCDAA
		[ImportingConstructor]
		private HighlightCurrentLineCommand(Lazy<IDocumentViewerOptionsService> documentViewerOptionsService)
		{
			this.documentViewerOptionsService = documentViewerOptionsService;
		}

		// Token: 0x06002F21 RID: 12065 RVA: 0x000BEBB9 File Offset: 0x000BCDB9
		public override void Execute(IMenuItemContext context)
		{
			this.documentViewerOptionsService.Value.Default.EnableHighlightCurrentLine = !this.documentViewerOptionsService.Value.Default.EnableHighlightCurrentLine;
		}

		// Token: 0x06002F22 RID: 12066 RVA: 0x000BEBE8 File Offset: 0x000BCDE8
		public override bool IsChecked(IMenuItemContext context)
		{
			return this.documentViewerOptionsService.Value.Default.EnableHighlightCurrentLine;
		}

		// Token: 0x04001208 RID: 4616
		private readonly Lazy<IDocumentViewerOptionsService> documentViewerOptionsService;
	}
}
