using System;
using System.Collections.Generic;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000663 RID: 1635
	internal interface IGACFileReceiver
	{
		// Token: 0x06003181 RID: 12673
		void AddFiles(IEnumerable<GacFileInfo> files);
	}
}
