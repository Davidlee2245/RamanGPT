using System;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x020005F5 RID: 1525
	internal interface IBracePairServiceProvider
	{
		// Token: 0x06002F06 RID: 12038
		IBracePairService GetBracePairService(ITextView textView);
	}
}
