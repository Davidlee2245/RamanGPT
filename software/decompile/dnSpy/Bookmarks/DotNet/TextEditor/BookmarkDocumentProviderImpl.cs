using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.DotNet;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Text;

namespace dnSpy.Bookmarks.DotNet.TextEditor
{
	// Token: 0x0200073F RID: 1855
	[ExportBookmarkDocumentProvider(1.7976931348623157E+308)]
	internal sealed class BookmarkDocumentProviderImpl : BookmarkDocumentProvider
	{
		// Token: 0x060037E0 RID: 14304 RVA: 0x000DA870 File Offset: 0x000D8A70
		[ImportingConstructor]
		private BookmarkDocumentProviderImpl(Lazy<IDocumentTabService> documentTabService, Lazy<IModuleIdProvider> moduleIdProvider)
		{
			this.documentTabService = documentTabService;
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x060037E1 RID: 14305 RVA: 0x000DA888 File Offset: 0x000D8A88
		public override BookmarkDocument GetDocument(Bookmark bookmark)
		{
			BookmarkLocation location = bookmark.Location;
			DotNetMethodBodyBookmarkLocation bodyLoc = location as DotNetMethodBodyBookmarkLocation;
			if (bodyLoc != null)
			{
				return this.GetDocument(bodyLoc);
			}
			DotNetTokenBookmarkLocation tokenLoc = location as DotNetTokenBookmarkLocation;
			if (tokenLoc == null)
			{
				return null;
			}
			return this.GetDocument(tokenLoc);
		}

		// Token: 0x060037E2 RID: 14306 RVA: 0x000DA8C4 File Offset: 0x000D8AC4
		private BookmarkDocument GetDocument(DotNetMethodBodyBookmarkLocation bodyLoc)
		{
			IDocumentTab tab = this.documentTabService.Value.ActiveTab;
			IDocumentViewer documentViewer = (tab != null) ? tab.TryGetDocumentViewer() : null;
			if (documentViewer == null)
			{
				return null;
			}
			MethodDebugInfo info = documentViewer.GetMethodDebugService().TryGetMethodDebugInfo(new ModuleTokenId(bodyLoc.Module, bodyLoc.Token));
			if (info == null)
			{
				return null;
			}
			if (info.GetSourceStatementByCodeOffset(bodyLoc.Offset) == null)
			{
				return null;
			}
			return new BookmarkDocumentProviderImpl.BookmarkDocumentImpl(tab);
		}

		// Token: 0x060037E3 RID: 14307 RVA: 0x000DA934 File Offset: 0x000D8B34
		private BookmarkDocument GetDocument(DotNetTokenBookmarkLocation tokenLoc)
		{
			IDocumentTab tab = this.documentTabService.Value.ActiveTab;
			IDocumentViewer documentViewer = (tab != null) ? tab.TryGetDocumentViewer() : null;
			if (documentViewer == null)
			{
				return null;
			}
			foreach (SpanData<ReferenceInfo> info in ((IEnumerable<SpanData<ReferenceInfo>>)documentViewer.ReferenceCollection))
			{
				if (info.Data.IsDefinition)
				{
					IMemberDef def = info.Data.Reference as IMemberDef;
					if (def != null && def.MDToken.Raw == tokenLoc.Token && !(this.moduleIdProvider.Value.Create(def.Module) != tokenLoc.Module))
					{
						return new BookmarkDocumentProviderImpl.BookmarkDocumentImpl(tab);
					}
				}
			}
			return null;
		}

		// Token: 0x0400156F RID: 5487
		private readonly Lazy<IDocumentTabService> documentTabService;

		// Token: 0x04001570 RID: 5488
		private readonly Lazy<IModuleIdProvider> moduleIdProvider;

		// Token: 0x02000C44 RID: 3140
		private sealed class BookmarkDocumentImpl : BookmarkDocument
		{
			// Token: 0x06004BF9 RID: 19449 RVA: 0x0011335C File Offset: 0x0011155C
			public BookmarkDocumentImpl(IDocumentTab tab)
			{
				if (tab == null)
				{
					throw new ArgumentNullException("tab");
				}
				this.tab = tab;
			}

			// Token: 0x06004BFA RID: 19450 RVA: 0x0011337C File Offset: 0x0011157C
			public override bool Equals(object obj)
			{
				BookmarkDocumentProviderImpl.BookmarkDocumentImpl other = obj as BookmarkDocumentProviderImpl.BookmarkDocumentImpl;
				return other != null && this.tab == other.tab;
			}

			// Token: 0x06004BFB RID: 19451 RVA: 0x001133A3 File Offset: 0x001115A3
			public override int GetHashCode()
			{
				return this.tab.GetHashCode();
			}

			// Token: 0x040023B7 RID: 9143
			private readonly IDocumentTab tab;
		}
	}
}
