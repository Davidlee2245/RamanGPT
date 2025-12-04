using System;
using System.Collections.Generic;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005E9 RID: 1513
	internal sealed class BlockStructureServiceDataProvider : IBlockStructureServiceDataProvider
	{
		// Token: 0x06002ED9 RID: 11993 RVA: 0x000BD97B File Offset: 0x000BBB7B
		private BlockStructureServiceDataProvider(LazyBlockStructureCollection lazyCollection)
		{
			if (lazyCollection == null)
			{
				throw new ArgumentNullException("lazyCollection");
			}
			this.lazyCollection = lazyCollection;
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000BD99C File Offset: 0x000BBB9C
		public static IBlockStructureServiceDataProvider TryCreate(IDocumentViewer documentViewer)
		{
			LazyBlockStructureCollection lazyColl = documentViewer.Content.GetCustomData<LazyBlockStructureCollection>("BlockStructure-Content");
			if (lazyColl != null)
			{
				return new BlockStructureServiceDataProvider(lazyColl);
			}
			return null;
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x000BD9C5 File Offset: 0x000BBBC5
		public void GetData(SnapshotSpan lineExtent, List<BlockStructureData> list)
		{
			this.lazyCollection.Collection.GetData(lineExtent, list);
		}

		// Token: 0x040011EF RID: 4591
		private readonly LazyBlockStructureCollection lazyCollection;
	}
}
