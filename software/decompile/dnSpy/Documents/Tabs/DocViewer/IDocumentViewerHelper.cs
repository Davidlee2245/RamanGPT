using System;
using dnSpy.Contracts.Documents.Tabs.DocViewer;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200060A RID: 1546
	internal interface IDocumentViewerHelper
	{
		// Token: 0x06002F63 RID: 12131
		void FollowReference(TextReference textRef, bool newTab);

		// Token: 0x06002F64 RID: 12132
		void SetFocus();

		// Token: 0x06002F65 RID: 12133
		void SetActive();
	}
}
