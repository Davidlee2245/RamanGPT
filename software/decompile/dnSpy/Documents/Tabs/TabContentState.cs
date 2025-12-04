using System;
using dnSpy.Contracts.Documents.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DE RID: 1502
	internal readonly struct TabContentState
	{
		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x000BC5B5 File Offset: 0x000BA7B5
		public DocumentTabContent DocumentTabContent { get; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06002E8A RID: 11914 RVA: 0x000BC5BD File Offset: 0x000BA7BD
		public object UIState { get; }

		// Token: 0x06002E8B RID: 11915 RVA: 0x000BC5C5 File Offset: 0x000BA7C5
		public TabContentState(DocumentTabContent documentTabContent, object uiState)
		{
			this.DocumentTabContent = documentTabContent;
			this.UIState = uiState;
		}
	}
}
