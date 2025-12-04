using System;
using System.Collections.Generic;
using dnSpy.Contracts.TreeView;

namespace dnSpy.TreeView
{
	// Token: 0x0200000D RID: 13
	internal interface ITreeViewServiceImpl : ITreeViewService
	{
		// Token: 0x0600007A RID: 122
		IEnumerable<ITreeNodeDataProvider> GetProviders(Guid guid);
	}
}
