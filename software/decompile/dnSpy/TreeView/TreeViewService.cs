using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Themes;
using dnSpy.Contracts.TreeView;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.TreeView
{
	// Token: 0x0200000E RID: 14
	[Export(typeof(ITreeViewService))]
	internal sealed class TreeViewService : ITreeViewServiceImpl, ITreeViewService
	{
		// Token: 0x0600007B RID: 123 RVA: 0x000034AC File Offset: 0x000016AC
		[ImportingConstructor]
		private TreeViewService(IThemeService themeService, IClassificationFormatMapService classificationFormatMapService, [ImportMany] IEnumerable<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>> treeNodeDataProviders)
		{
			this.themeService = themeService;
			this.classificationFormatMapService = classificationFormatMapService;
			this.guidToProvider = new Dictionary<Guid, List<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>>>();
			this.InitializeGuidToProvider(treeNodeDataProviders);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000034D4 File Offset: 0x000016D4
		private void InitializeGuidToProvider(IEnumerable<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>> treeNodeDataProviders)
		{
			foreach (Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata> provider in from a in treeNodeDataProviders
			orderby a.Metadata.Order
			select a)
			{
				Guid guid;
				if (Guid.TryParse(provider.Metadata.Guid, out guid))
				{
					List<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>> list;
					if (!this.guidToProvider.TryGetValue(guid, out list))
					{
						this.guidToProvider.Add(guid, list = new List<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>>());
					}
					list.Add(provider);
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003578 File Offset: 0x00001778
		public ITreeView Create(Guid guid, TreeViewOptions options)
		{
			return new TreeViewImpl(this, this.themeService, this.classificationFormatMapService, guid, options);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003590 File Offset: 0x00001790
		public IEnumerable<ITreeNodeDataProvider> GetProviders(Guid guid)
		{
			List<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>> list;
			if (!this.guidToProvider.TryGetValue(guid, out list))
			{
				return Array.Empty<ITreeNodeDataProvider>();
			}
			return from a in list
			select a.Value;
		}

		// Token: 0x04000017 RID: 23
		private readonly IThemeService themeService;

		// Token: 0x04000018 RID: 24
		private readonly IClassificationFormatMapService classificationFormatMapService;

		// Token: 0x04000019 RID: 25
		private readonly Dictionary<Guid, List<Lazy<ITreeNodeDataProvider, ITreeNodeDataProviderMetadata>>> guidToProvider;
	}
}
