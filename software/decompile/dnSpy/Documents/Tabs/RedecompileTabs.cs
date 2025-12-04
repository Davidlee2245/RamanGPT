using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Extension;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005A4 RID: 1444
	[ExportAutoLoaded(LoadType = AutoLoadedLoadType.BeforeExtensions)]
	internal sealed class RedecompileTabs : IAutoLoaded
	{
		// Token: 0x06002D72 RID: 11634 RVA: 0x000B9216 File Offset: 0x000B7416
		[ImportingConstructor]
		private RedecompileTabs(IDocumentTabService documentTabService, IDecompilerService decompilerService, IAppWindow appWindow)
		{
			this.documentTabService = documentTabService;
			this.appWindow = appWindow;
			decompilerService.DecompilerChanged += this.DecompilerService_DecompilerChanged;
		}

		// Token: 0x06002D73 RID: 11635 RVA: 0x000B9240 File Offset: 0x000B7440
		private void DecompilerService_DecompilerChanged(object sender, EventArgs e)
		{
			if (!this.appWindow.AppLoaded)
			{
				return;
			}
			IDocumentTab tab = this.documentTabService.ActiveTab;
			IDecompilerTabContent decompilerContent = ((tab != null) ? tab.Content : null) as IDecompilerTabContent;
			if (decompilerContent == null)
			{
				return;
			}
			IDecompilerService decompilerService = (IDecompilerService)sender;
			if (decompilerContent.Decompiler == decompilerService.Decompiler)
			{
				return;
			}
			decompilerContent.Decompiler = decompilerService.Decompiler;
			this.documentTabService.Refresh(new IDocumentTab[]
			{
				tab
			});
		}

		// Token: 0x04001184 RID: 4484
		private readonly IDocumentTabService documentTabService;

		// Token: 0x04001185 RID: 4485
		private readonly IAppWindow appWindow;
	}
}
