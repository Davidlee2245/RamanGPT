using System;
using System.Collections.Generic;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200051E RID: 1310
	internal interface ITreeNodeGroup2 : ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x06002A3C RID: 10812
		// (set) Token: 0x06002A3D RID: 10813
		double Order { get; set; }
	}
}
