using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058A RID: 1418
	[Export(typeof(IDocumentTabContentFactoryService))]
	internal sealed class DocumentTabContentFactoryService : IDocumentTabContentFactoryService
	{
		// Token: 0x06002CCB RID: 11467 RVA: 0x000B6941 File Offset: 0x000B4B41
		[ImportingConstructor]
		private DocumentTabContentFactoryService([ImportMany] IEnumerable<Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>> mefTabContentFactories)
		{
			this.tabContentFactories = (from a in mefTabContentFactories
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>>();
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000B697C File Offset: 0x000B4B7C
		public DocumentTabContent CreateTabContent(DocumentTreeNodeData[] nodes)
		{
			DocumentTabContentFactoryContext context = new DocumentTabContentFactoryContext(nodes);
			Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>[] array = this.tabContentFactories;
			for (int i = 0; i < array.Length; i++)
			{
				DocumentTabContent tabContent = array[i].Value.Create(context);
				if (tabContent != null)
				{
					return tabContent;
				}
			}
			return null;
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000B69BC File Offset: 0x000B4BBC
		public Guid? Serialize(DocumentTabContent content, ISettingsSection section)
		{
			new DocumentTabContentFactoryContext(content.Nodes.ToArray<DocumentTreeNodeData>());
			Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>[] array = this.tabContentFactories;
			for (int i = 0; i < array.Length; i++)
			{
				Guid? guid = array[i].Value.Serialize(content, section);
				if (guid != null)
				{
					return guid;
				}
			}
			return null;
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000B6A14 File Offset: 0x000B4C14
		public DocumentTabContent Deserialize(Guid guid, ISettingsSection section, DocumentTreeNodeData[] nodes)
		{
			DocumentTabContentFactoryContext context = new DocumentTabContentFactoryContext(nodes);
			Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>[] array = this.tabContentFactories;
			for (int i = 0; i < array.Length; i++)
			{
				DocumentTabContent content = array[i].Value.Deserialize(guid, section, context);
				if (content != null)
				{
					return content;
				}
			}
			return null;
		}

		// Token: 0x04001137 RID: 4407
		private readonly Lazy<IDocumentTabContentFactory, IDocumentTabContentFactoryMetadata>[] tabContentFactories;
	}
}
