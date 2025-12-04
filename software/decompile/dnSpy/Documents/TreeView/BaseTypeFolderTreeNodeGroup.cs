using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000524 RID: 1316
	internal sealed class BaseTypeFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A51 RID: 10833 RVA: 0x000AEBFA File Offset: 0x000ACDFA
		public BaseTypeFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x000AEC09 File Offset: 0x000ACE09
		// (set) Token: 0x06002A53 RID: 10835 RVA: 0x000AEC11 File Offset: 0x000ACE11
		public double Order { get; set; }

		// Token: 0x06002A54 RID: 10836 RVA: 0x000AEC1C File Offset: 0x000ACE1C
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is BaseTypeFolderNode;
			BaseTypeFolderNode b = y as BaseTypeFolderNode;
			if (!flag)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return -1;
		}
	}
}
