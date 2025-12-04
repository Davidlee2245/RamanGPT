using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Metadata;
using dnSpy.UI;

namespace dnSpy.Bookmarks.DotNet.TextEditor
{
	// Token: 0x02000741 RID: 1857
	[Export(typeof(IBookmarksServiceListener))]
	internal sealed class DeleteBookmarksInRemovedModules : IBookmarksServiceListener
	{
		// Token: 0x060037E6 RID: 14310 RVA: 0x000DAA76 File Offset: 0x000D8C76
		[ImportingConstructor]
		private DeleteBookmarksInRemovedModules(UIDispatcher uiDispatcher, Lazy<IDocumentTabService> documentTabService, Lazy<IModuleIdProvider> moduleIdProvider)
		{
			this.uiDispatcher = uiDispatcher;
			this.documentTabService = documentTabService;
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x060037E7 RID: 14311 RVA: 0x000DAA93 File Offset: 0x000D8C93
		void IBookmarksServiceListener.Initialize(BookmarksService bookmarksService)
		{
			this.bookmarksService = bookmarksService;
			this.uiDispatcher.UI(delegate
			{
				this.Initialize_UI();
			});
		}

		// Token: 0x060037E8 RID: 14312 RVA: 0x000DAAB3 File Offset: 0x000D8CB3
		private void Initialize_UI()
		{
			this.uiDispatcher.VerifyAccess();
			this.documentTabService.Value.DocumentCollectionChanged += this.DocumentTabService_FileCollectionChanged;
		}

		// Token: 0x060037E9 RID: 14313 RVA: 0x000DAADC File Offset: 0x000D8CDC
		private void DocumentTabService_FileCollectionChanged(object sender, NotifyDocumentCollectionChangedEventArgs e)
		{
			if (this.bookmarksService == null)
			{
				return;
			}
			switch (e.Type)
			{
			case NotifyDocumentCollectionType.Clear:
			case NotifyDocumentCollectionType.Remove:
			{
				HashSet<ModuleId> existing = new HashSet<ModuleId>(from a in this.documentTabService.Value.DocumentTreeView.GetAllModuleNodes()
				select this.moduleIdProvider.Value.Create(a.Document.ModuleDef));
				HashSet<ModuleId> removed = new HashSet<ModuleId>(from a in e.Documents
				select this.moduleIdProvider.Value.Create(a.ModuleDef));
				existing.Remove(default(ModuleId));
				removed.Remove(default(ModuleId));
				List<Bookmark> bookmarksToRemove = null;
				foreach (Bookmark bm in this.bookmarksService.Bookmarks)
				{
					IDotNetBookmarkLocation loc = bm.Location as IDotNetBookmarkLocation;
					if (loc != null && !loc.Module.IsDynamic && !existing.Contains(loc.Module) && removed.Contains(loc.Module))
					{
						if (bookmarksToRemove == null)
						{
							bookmarksToRemove = new List<Bookmark>();
						}
						bookmarksToRemove.Add(bm);
					}
				}
				if (bookmarksToRemove != null)
				{
					this.bookmarksService.Remove(bookmarksToRemove.ToArray());
				}
				break;
			}
			case NotifyDocumentCollectionType.Add:
				break;
			default:
				return;
			}
		}

		// Token: 0x04001571 RID: 5489
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x04001572 RID: 5490
		private readonly Lazy<IDocumentTabService> documentTabService;

		// Token: 0x04001573 RID: 5491
		private readonly Lazy<IModuleIdProvider> moduleIdProvider;

		// Token: 0x04001574 RID: 5492
		private BookmarksService bookmarksService;
	}
}
