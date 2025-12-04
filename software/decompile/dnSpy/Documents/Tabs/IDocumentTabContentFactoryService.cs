using System;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000589 RID: 1417
	internal interface IDocumentTabContentFactoryService
	{
		// Token: 0x06002CC8 RID: 11464
		DocumentTabContent CreateTabContent(DocumentTreeNodeData[] nodes);

		// Token: 0x06002CC9 RID: 11465
		Guid? Serialize(DocumentTabContent content, ISettingsSection section);

		// Token: 0x06002CCA RID: 11466
		DocumentTabContent Deserialize(Guid guid, ISettingsSection section, DocumentTreeNodeData[] nodes);
	}
}
