using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.MVVM.Dialogs;
using dnSpy.Documents.TreeView;

namespace dnSpy.Documents
{
	// Token: 0x02000502 RID: 1282
	internal sealed class DsDocumentLoader : IProgressTask, IDsDocumentLoader
	{
		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x000ABFD3 File Offset: 0x000AA1D3
		public bool IsIndeterminate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x000ABFD6 File Offset: 0x000AA1D6
		public double ProgressMinimum
		{
			get
			{
				return 0.0;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x000ABFE1 File Offset: 0x000AA1E1
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x000ABFE9 File Offset: 0x000AA1E9
		public double ProgressMaximum { get; set; }

		// Token: 0x0600297B RID: 10619 RVA: 0x000ABFF2 File Offset: 0x000AA1F2
		public DsDocumentLoader(IDsDocumentService documentService, Window ownerWindow, AssemblyExplorerMostRecentlyUsedList mruList)
		{
			this.documentService = documentService;
			this.ownerWindow = ownerWindow;
			this.mruList = mruList;
			this.loadedDocuments = new List<IDsDocument>();
			this.hash = new HashSet<IDsDocument>();
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x000AC028 File Offset: 0x000AA228
		public IDsDocument[] Load(IEnumerable<DocumentToLoad> documents)
		{
			this.documentsToLoad = documents.ToArray<DocumentToLoad>();
			this.ProgressMaximum = (double)this.documentsToLoad.Length;
			if (this.documentsToLoad.Length <= 10)
			{
				foreach (DocumentToLoad f in this.documentsToLoad)
				{
					this.Load(f);
				}
			}
			else
			{
				ProgressDlg.Show(this, "dnSpy", this.ownerWindow);
			}
			return this.loadedDocuments.ToArray();
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x000AC0A0 File Offset: 0x000AA2A0
		private void Load(DocumentToLoad f)
		{
			if (f.Info.Type == DocumentConstants.DOCUMENTTYPE_FILE && string.IsNullOrEmpty(f.Info.Name))
			{
				return;
			}
			IDsDocument document = this.documentService.TryGetOrCreate(f.Info, f.IsAutoLoaded);
			if (document != null && !this.hash.Contains(document))
			{
				this.loadedDocuments.Add(document);
				this.hash.Add(document);
				if (!f.IsAutoLoaded)
				{
					document.IsAutoLoaded = f.IsAutoLoaded;
					AssemblyExplorerMostRecentlyUsedList assemblyExplorerMostRecentlyUsedList = this.mruList;
					if (assemblyExplorerMostRecentlyUsedList == null)
					{
						return;
					}
					assemblyExplorerMostRecentlyUsedList.Add(document.Filename);
				}
			}
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x000AC148 File Offset: 0x000AA348
		public void Execute(IProgress progress)
		{
			for (int i = 0; i < this.documentsToLoad.Length; i++)
			{
				progress.ThrowIfCancellationRequested();
				DocumentToLoad f = this.documentsToLoad[i];
				progress.SetTotalProgress((double)i);
				progress.SetDescription(this.GetDescription(f.Info));
				this.Load(f);
			}
			progress.SetTotalProgress((double)this.documentsToLoad.Length);
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000AC1AC File Offset: 0x000AA3AC
		private string GetDescription(DsDocumentInfo info)
		{
			if (info.Type == DocumentConstants.DOCUMENTTYPE_REFASM)
			{
				int index = info.Name.LastIndexOf(DocumentConstants.REFERENCE_ASSEMBLY_SEPARATOR);
				if (index >= 0)
				{
					return info.Name.Substring(0, index);
				}
			}
			return info.Name;
		}

		// Token: 0x04000FFA RID: 4090
		private readonly IDsDocumentService documentService;

		// Token: 0x04000FFB RID: 4091
		private readonly Window ownerWindow;

		// Token: 0x04000FFC RID: 4092
		private readonly AssemblyExplorerMostRecentlyUsedList mruList;

		// Token: 0x04000FFD RID: 4093
		private readonly HashSet<IDsDocument> hash;

		// Token: 0x04000FFE RID: 4094
		private readonly List<IDsDocument> loadedDocuments;

		// Token: 0x04000FFF RID: 4095
		private DocumentToLoad[] documentsToLoad;
	}
}
