using System;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnlib.DotNet;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Documents.TreeView;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066E RID: 1646
	[Export(typeof(IOpenFromGAC))]
	internal sealed class OpenFromGAC : IOpenFromGAC
	{
		// Token: 0x060031D0 RID: 12752 RVA: 0x000C87B8 File Offset: 0x000C69B8
		[ImportingConstructor]
		private OpenFromGAC(IAppWindow appWindow, IDocumentTreeView documentTreeView, AssemblyExplorerMostRecentlyUsedList mruList, IClassificationFormatMapService classificationFormatMapService, ITextElementProvider textElementProvider)
		{
			this.appWindow = appWindow;
			this.documentTreeView = documentTreeView;
			this.mruList = mruList;
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.textElementProvider = textElementProvider;
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x000C87F0 File Offset: 0x000C69F0
		public string[] GetPaths(Window ownerWindow)
		{
			OpenFromGACDlg win = new OpenFromGACDlg();
			OpenFromGACVM vm = new OpenFromGACVM(true, this.classificationFormatMap, this.textElementProvider);
			win.DataContext = vm;
			win.Owner = (ownerWindow ?? this.appWindow.MainWindow);
			bool? flag = win.ShowDialog();
			bool flag2 = true;
			if (!(flag.GetValueOrDefault() == flag2 & flag != null))
			{
				return Array.Empty<string>();
			}
			return (from a in win.SelectedItems
			select a.Path).ToArray<string>();
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x000C8888 File Offset: 0x000C6A88
		public ModuleDef[] OpenAssemblies(bool selectAssembly, Window ownerWindow)
		{
			return (from a in OpenDocumentsHelper.OpenDocuments(this.documentTreeView, this.appWindow.MainWindow, this.mruList, this.GetPaths(ownerWindow), selectAssembly)
			select a.ModuleDef).OfType<ModuleDef>().ToArray<ModuleDef>();
		}

		// Token: 0x04001322 RID: 4898
		private readonly IAppWindow appWindow;

		// Token: 0x04001323 RID: 4899
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x04001324 RID: 4900
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;

		// Token: 0x04001325 RID: 4901
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04001326 RID: 4902
		private readonly ITextElementProvider textElementProvider;
	}
}
