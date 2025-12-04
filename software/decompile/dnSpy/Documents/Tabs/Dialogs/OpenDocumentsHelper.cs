using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066D RID: 1645
	internal static class OpenDocumentsHelper
	{
		// Token: 0x060031CF RID: 12751 RVA: 0x000C8728 File Offset: 0x000C6928
		internal static IDsDocument[] OpenDocuments(IDocumentTreeView documentTreeView, Window ownerWindow, AssemblyExplorerMostRecentlyUsedList mruList, IEnumerable<string> filenames, bool selectDocument = true)
		{
			IDsDocument[] loadedDocuments = new DsDocumentLoader(documentTreeView.DocumentService, ownerWindow, mruList).Load(from a in filenames
			select new DocumentToLoad(DsDocumentInfo.CreateDocument(a), false));
			IDsDocument document = (loadedDocuments.Length == 0) ? null : loadedDocuments[loadedDocuments.Length - 1];
			if (selectDocument && document != null)
			{
				Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
				{
					DsDocumentNode node = documentTreeView.FindNode(document);
					if (node != null)
					{
						documentTreeView.TreeView.SelectItems(new DsDocumentNode[]
						{
							node
						});
					}
				}));
			}
			return loadedDocuments;
		}
	}
}
