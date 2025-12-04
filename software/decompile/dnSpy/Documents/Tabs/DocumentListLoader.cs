using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000586 RID: 1414
	[Export(typeof(IDocumentListLoader))]
	internal sealed class DocumentListLoader : IDocumentListLoader
	{
		// Token: 0x06002CAC RID: 11436 RVA: 0x000B60C8 File Offset: 0x000B42C8
		[ImportingConstructor]
		private DocumentListLoader(IAppWindow appWindow, DocumentListService documentListService, DocumentTabService documentTabService, DocumentTabSerializer documentTabSerializer, [ImportMany] IEnumerable<Lazy<IDocumentListListener, IDocumentListListenerMetadata>> documentListListeners)
		{
			this.documentListService = documentListService;
			this.documentTabService = documentTabService;
			this.documentTabSerializer = documentTabSerializer;
			this.documentListListeners = (from a in documentListListeners
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentListListener, IDocumentListListenerMetadata>>();
			appWindow.MainWindowClosed += this.AppWindow_MainWindowClosed;
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x000B6134 File Offset: 0x000B4334
		private void AppWindow_MainWindowClosed(object sender, EventArgs e)
		{
			this.SaveCurrentDocumentsToList();
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x000B613C File Offset: 0x000B433C
		private DocumentListLoader.Disable_SaveCurrentDocumentsToList DisableSaveToList()
		{
			return new DocumentListLoader.Disable_SaveCurrentDocumentsToList(this);
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x000B6144 File Offset: 0x000B4344
		public void SaveCurrentDocumentsToList()
		{
			if (this.disable_SaveCurrentDocumentsToList)
			{
				return;
			}
			this.documentListService.SelectedDocumentList.Update(from a in this.documentTabService.DocumentTreeView.TreeView.Root.DataChildren.OfType<DsDocumentNode>()
			select a.Document);
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x000B61AD File Offset: 0x000B43AD
		public IEnumerable<object> Load(ISettingsSection section, bool loadDocuments)
		{
			DocumentListLoader.Disable_SaveCurrentDocumentsToList disable = this.DisableSaveToList();
			this.documentListService.Load(section);
			yield return null;
			if (loadDocuments)
			{
				foreach (DsDocumentInfo f in this.documentListService.SelectedDocumentList.Documents)
				{
					if (!(f.Type == DocumentConstants.DOCUMENTTYPE_FILE) || !string.IsNullOrEmpty(f.Name))
					{
						this.documentTabService.DocumentTreeView.DocumentService.TryGetOrCreate(f, false);
					}
					yield return null;
				}
				List<DsDocumentInfo>.Enumerator enumerator = default(List<DsDocumentInfo>.Enumerator);
			}
			disable.Dispose();
			yield break;
			yield break;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x000B61CB File Offset: 0x000B43CB
		public void Save(ISettingsSection section)
		{
			this.SaveCurrentDocumentsToList();
			this.documentListService.Save(section);
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000B61E0 File Offset: 0x000B43E0
		private bool CheckCanLoad(bool isReload)
		{
			Lazy<IDocumentListListener, IDocumentListListenerMetadata>[] array = this.documentListListeners;
			for (int i = 0; i < array.Length; i++)
			{
				if (!array[i].Value.CheckCanLoad(isReload))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000B6218 File Offset: 0x000B4418
		private void NotifyBeforeLoad(bool isReload)
		{
			Lazy<IDocumentListListener, IDocumentListListenerMetadata>[] array = this.documentListListeners;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.BeforeLoad(isReload);
			}
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000B6248 File Offset: 0x000B4448
		private void NotifyAfterLoad(bool isReload)
		{
			Lazy<IDocumentListListener, IDocumentListListenerMetadata>[] array = this.documentListListeners;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.AfterLoad(isReload);
			}
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002CB5 RID: 11445 RVA: 0x000B6278 File Offset: 0x000B4478
		public bool CanLoad
		{
			get
			{
				if (!this.disableLoadAndReload)
				{
					return this.documentListListeners.All((Lazy<IDocumentListListener, IDocumentListListenerMetadata> a) => a.Value.CanLoad);
				}
				return false;
			}
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000B62B0 File Offset: 0x000B44B0
		public bool Load(DocumentList documentList, IDsDocumentLoader documentLoader)
		{
			if (documentLoader == null)
			{
				documentLoader = new DefaultDsDocumentLoader(this.documentTabService.DocumentTreeView.DocumentService);
			}
			if (!this.CanLoad)
			{
				return false;
			}
			if (!this.CheckCanLoad(false))
			{
				return false;
			}
			if (documentList != this.documentListService.SelectedDocumentList)
			{
				this.SaveCurrentDocumentsToList();
			}
			this.NotifyBeforeLoad(false);
			using (this.DisableSaveToList())
			{
				this.documentTabService.CloseAll();
				this.documentTabService.DocumentTreeView.DocumentService.Clear();
				documentLoader.Load(from a in documentList.Documents
				select new DocumentToLoad(a, false));
			}
			this.NotifyAfterLoad(false);
			return true;
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06002CB7 RID: 11447 RVA: 0x000B6388 File Offset: 0x000B4588
		public bool CanReload
		{
			get
			{
				if (!this.disableLoadAndReload)
				{
					return this.documentListListeners.All((Lazy<IDocumentListListener, IDocumentListListenerMetadata> a) => a.Value.CanReload);
				}
				return false;
			}
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000B63C0 File Offset: 0x000B45C0
		public bool Reload(IDsDocumentLoader documentLoader)
		{
			if (documentLoader == null)
			{
				documentLoader = new DefaultDsDocumentLoader(this.documentTabService.DocumentTreeView.DocumentService);
			}
			if (!this.CanReload)
			{
				return false;
			}
			if (!this.CheckCanLoad(true))
			{
				return false;
			}
			this.SaveCurrentDocumentsToList();
			this.NotifyBeforeLoad(true);
			List<SerializedTabGroupWindow> tgws = this.documentTabSerializer.SaveTabs();
			using (this.DisableSaveToList())
			{
				using (this.documentTabService.OnReloadAll())
				{
					this.documentTabService.CloseAll();
					this.documentTabService.DocumentTreeView.DocumentService.Clear();
					List<DocumentToLoad> documents = (from a in this.documentListService.SelectedDocumentList.Documents
					select new DocumentToLoad(a, false)).ToList<DocumentToLoad>();
					foreach (SerializedTabGroupWindow serializedTabGroupWindow in tgws)
					{
						foreach (SerializedTabGroup serializedTabGroup in serializedTabGroupWindow.TabGroups)
						{
							foreach (SerializedTab serializedTab in serializedTabGroup.Tabs)
							{
								foreach (DsDocumentInfo f in serializedTab.AutoLoadedDocuments)
								{
									documents.Add(new DocumentToLoad(f, true));
								}
							}
						}
					}
					documentLoader.Load(documents);
				}
			}
			this.NotifyAfterLoad(true);
			this.disableLoadAndReload = true;
			Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				foreach (object obj in this.documentTabSerializer.Restore(tgws))
				{
				}
				this.disableLoadAndReload = false;
			}));
			return true;
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06002CB9 RID: 11449 RVA: 0x000B6640 File Offset: 0x000B4840
		public bool CanCloseAll
		{
			get
			{
				return this.documentTabService.DocumentTreeView.TreeView.Root.Children.Count > 0;
			}
		}

		// Token: 0x06002CBA RID: 11450 RVA: 0x000B6664 File Offset: 0x000B4864
		public void CloseAll()
		{
			if (!this.CanCloseAll)
			{
				return;
			}
			if (!this.CheckCanLoad(false))
			{
				return;
			}
			this.NotifyBeforeLoad(false);
			this.documentTabService.CloseAll();
			this.documentTabService.DocumentTreeView.DocumentService.Clear();
			this.NotifyAfterLoad(false);
		}

		// Token: 0x0400112B RID: 4395
		private readonly DocumentListService documentListService;

		// Token: 0x0400112C RID: 4396
		private readonly DocumentTabService documentTabService;

		// Token: 0x0400112D RID: 4397
		private readonly DocumentTabSerializer documentTabSerializer;

		// Token: 0x0400112E RID: 4398
		private readonly Lazy<IDocumentListListener, IDocumentListListenerMetadata>[] documentListListeners;

		// Token: 0x0400112F RID: 4399
		private bool disable_SaveCurrentDocumentsToList;

		// Token: 0x04001130 RID: 4400
		private bool disableLoadAndReload;

		// Token: 0x02000B4D RID: 2893
		private readonly struct Disable_SaveCurrentDocumentsToList : IDisposable
		{
			// Token: 0x06004797 RID: 18327 RVA: 0x001080CE File Offset: 0x001062CE
			public Disable_SaveCurrentDocumentsToList(DocumentListLoader documentListLoader)
			{
				this.documentListLoader = documentListLoader;
				this.oldValue = documentListLoader.disable_SaveCurrentDocumentsToList;
				documentListLoader.disable_SaveCurrentDocumentsToList = true;
			}

			// Token: 0x06004798 RID: 18328 RVA: 0x001080EA File Offset: 0x001062EA
			public void Dispose()
			{
				this.documentListLoader.disable_SaveCurrentDocumentsToList = this.oldValue;
				this.documentListLoader.SaveCurrentDocumentsToList();
			}

			// Token: 0x04002081 RID: 8321
			private readonly DocumentListLoader documentListLoader;

			// Token: 0x04002082 RID: 8322
			private readonly bool oldValue;
		}
	}
}
