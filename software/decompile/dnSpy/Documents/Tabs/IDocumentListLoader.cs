using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000585 RID: 1413
	internal interface IDocumentListLoader
	{
		// Token: 0x06002CA3 RID: 11427
		IEnumerable<object> Load(ISettingsSection section, bool loadDocuments);

		// Token: 0x06002CA4 RID: 11428
		void Save(ISettingsSection section);

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06002CA5 RID: 11429
		bool CanLoad { get; }

		// Token: 0x06002CA6 RID: 11430
		bool Load(DocumentList documentList, IDsDocumentLoader documentLoader = null);

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002CA7 RID: 11431
		bool CanReload { get; }

		// Token: 0x06002CA8 RID: 11432
		bool Reload(IDsDocumentLoader documentLoader = null);

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002CA9 RID: 11433
		bool CanCloseAll { get; }

		// Token: 0x06002CAA RID: 11434
		void CloseAll();

		// Token: 0x06002CAB RID: 11435
		void SaveCurrentDocumentsToList();
	}
}
