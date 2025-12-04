using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200053E RID: 1342
	[Export(typeof(IDocumentTreeViewProvider))]
	internal sealed class DocumentTreeViewProvider : IDocumentTreeViewProvider
	{
		// Token: 0x06002AFC RID: 11004 RVA: 0x000B1524 File Offset: 0x000AF724
		[ImportingConstructor]
		private DocumentTreeViewProvider(ITreeViewService treeViewService, IDecompilerService decompilerService, IDsDocumentServiceProvider documentServiceProvider, IDocumentTreeViewSettings documentTreeViewSettings, IMenuService menuService, IDotNetImageService dotNetImageService, IWpfCommandService wpfCommandService, IResourceNodeFactory resourceNodeFactory, [ImportMany] IEnumerable<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>> dsDocumentNodeProviders, [ImportMany] IEnumerable<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>> mefFinders, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider)
		{
			this.treeViewService = treeViewService;
			this.decompilerService = decompilerService;
			this.documentServiceProvider = documentServiceProvider;
			this.documentTreeViewSettings = documentTreeViewSettings;
			this.menuService = menuService;
			this.dotNetImageService = dotNetImageService;
			this.wpfCommandService = wpfCommandService;
			this.resourceNodeFactory = resourceNodeFactory;
			this.dsDocumentNodeProviders = dsDocumentNodeProviders.ToArray<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>>();
			this.mefFinders = mefFinders.ToArray<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>>();
			this.treeViewNodeTextElementProvider = treeViewNodeTextElementProvider;
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x000B1598 File Offset: 0x000AF798
		public IDocumentTreeView Create(IDocumentTreeNodeFilter filter)
		{
			return new DocumentTreeView(false, filter, this.treeViewService, this.decompilerService, this.documentServiceProvider.Create(), this.documentTreeViewSettings, this.menuService, this.dotNetImageService, this.wpfCommandService, this.resourceNodeFactory, this.dsDocumentNodeProviders.ToArray<Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>>(), this.mefFinders.ToArray<Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>>(), this.treeViewNodeTextElementProvider, null);
		}

		// Token: 0x040010A7 RID: 4263
		private readonly ITreeViewService treeViewService;

		// Token: 0x040010A8 RID: 4264
		private readonly IDecompilerService decompilerService;

		// Token: 0x040010A9 RID: 4265
		private readonly IDsDocumentServiceProvider documentServiceProvider;

		// Token: 0x040010AA RID: 4266
		private readonly IDocumentTreeViewSettings documentTreeViewSettings;

		// Token: 0x040010AB RID: 4267
		private readonly IMenuService menuService;

		// Token: 0x040010AC RID: 4268
		private readonly IDotNetImageService dotNetImageService;

		// Token: 0x040010AD RID: 4269
		private readonly IWpfCommandService wpfCommandService;

		// Token: 0x040010AE RID: 4270
		private readonly IResourceNodeFactory resourceNodeFactory;

		// Token: 0x040010AF RID: 4271
		private readonly Lazy<IDsDocumentNodeProvider, IDsDocumentNodeProviderMetadata>[] dsDocumentNodeProviders;

		// Token: 0x040010B0 RID: 4272
		private readonly Lazy<IDocumentTreeNodeDataFinder, IDocumentTreeNodeDataFinderMetadata>[] mefFinders;

		// Token: 0x040010B1 RID: 4273
		private readonly ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider;
	}
}
