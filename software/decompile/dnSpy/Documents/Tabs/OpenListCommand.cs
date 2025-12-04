using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Documents.Tabs.Dialogs;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000570 RID: 1392
	[ExportMenuItem(OwnerGuid = "DC3B8109-21BB-40E8-9999-FC6526C3DD15", Header = "res:OpenListCommand", Group = "1000,636D9C45-00A9-461F-8947-E01755929A5B", Order = 20.0)]
	internal sealed class OpenListCommand : MenuItemBase
	{
		// Token: 0x06002C52 RID: 11346 RVA: 0x000B49B0 File Offset: 0x000B2BB0
		[ImportingConstructor]
		private OpenListCommand(IAppWindow appWindow, IDocumentListLoader documentListLoader, DocumentListService documentListService, IMessageBoxService messageBoxService, IDsDocumentService documentService, IClassificationFormatMapService classificationFormatMapService, ITextElementProvider textElementProvider)
		{
			this.appWindow = appWindow;
			this.documentListLoader = documentListLoader;
			this.documentListService = documentListService;
			this.messageBoxService = messageBoxService;
			this.documentService = documentService;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.textElementProvider = textElementProvider;
		}

		// Token: 0x06002C53 RID: 11347 RVA: 0x000B4A02 File Offset: 0x000B2C02
		public override bool IsEnabled(IMenuItemContext context)
		{
			return this.documentListLoader.CanLoad;
		}

		// Token: 0x06002C54 RID: 11348 RVA: 0x000B4A10 File Offset: 0x000B2C10
		public override void Execute(IMenuItemContext context)
		{
			if (!this.documentListLoader.CanLoad)
			{
				return;
			}
			this.documentListLoader.SaveCurrentDocumentsToList();
			OpenDocumentListDlg win = new OpenDocumentListDlg();
			OpenDocumentListVM vm = new OpenDocumentListVM(true, this.classificationFormatMap, this.textElementProvider, this.documentListService, (string labelMsg) => this.messageBoxService.Ask<string>(labelMsg, null, null, null, delegate(string s)
			{
				if (!string.IsNullOrEmpty(s))
				{
					return string.Empty;
				}
				return dnSpy_Resources.OpenList_MissingName;
			}, win));
			win.DataContext = vm;
			win.Owner = this.appWindow.MainWindow;
			bool? flag = win.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return;
			}
			DocumentListVM flvm = win.SelectedItems.FirstOrDefault<DocumentListVM>();
			DocumentList oldSelected = this.documentListService.SelectedDocumentList;
			if (flvm != null)
			{
				this.documentListLoader.SaveCurrentDocumentsToList();
				this.documentListService.Add(flvm.DocumentList);
				this.documentListService.SelectedDocumentList = flvm.DocumentList;
			}
			vm.Save();
			if (flvm == null)
			{
				return;
			}
			DocumentList documentList = flvm.DocumentList;
			if (documentList == oldSelected)
			{
				return;
			}
			this.documentListLoader.Load(documentList, new DsDocumentLoader(this.documentService, this.appWindow.MainWindow, null));
		}

		// Token: 0x04001108 RID: 4360
		private readonly IAppWindow appWindow;

		// Token: 0x04001109 RID: 4361
		private readonly IDocumentListLoader documentListLoader;

		// Token: 0x0400110A RID: 4362
		private readonly DocumentListService documentListService;

		// Token: 0x0400110B RID: 4363
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x0400110C RID: 4364
		private readonly IDsDocumentService documentService;

		// Token: 0x0400110D RID: 4365
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x0400110E RID: 4366
		private readonly ITextElementProvider textElementProvider;
	}
}
