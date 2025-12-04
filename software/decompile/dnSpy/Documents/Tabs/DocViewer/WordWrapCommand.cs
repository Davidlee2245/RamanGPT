using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Menus;
using dnSpy.Documents.Tabs.DocViewer.Settings;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005FA RID: 1530
	[ExportMenuItem(OwnerGuid = "235BDFD8-A065-4E89-B041-C40A90526AF9", Header = "res:WordWrapHeader", Icon = "img:dnSpy.Images,WordWrap", InputGestureText = "res:ShortCutKeyCtrlECtrlW", Group = "0,FCBA133F-F62B-4DB2-BEC9-5AE11C95873B", Order = 0.0)]
	internal sealed class WordWrapCommand : MenuItemBase
	{
		// Token: 0x06002F1D RID: 12061 RVA: 0x000BEB60 File Offset: 0x000BCD60
		[ImportingConstructor]
		private WordWrapCommand(Lazy<IDocumentViewerOptionsService> documentViewerOptionsService)
		{
			this.documentViewerOptionsService = documentViewerOptionsService;
		}

		// Token: 0x06002F1E RID: 12062 RVA: 0x000BEB6F File Offset: 0x000BCD6F
		public override void Execute(IMenuItemContext context)
		{
			this.documentViewerOptionsService.Value.Default.WordWrapStyle ^= WordWrapStyles.WordWrap;
		}

		// Token: 0x06002F1F RID: 12063 RVA: 0x000BEB8E File Offset: 0x000BCD8E
		public override bool IsChecked(IMenuItemContext context)
		{
			return (this.documentViewerOptionsService.Value.Default.WordWrapStyle & WordWrapStyles.WordWrap) > WordWrapStyles.None;
		}

		// Token: 0x04001207 RID: 4615
		private readonly Lazy<IDocumentViewerOptionsService> documentViewerOptionsService;
	}
}
