using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000523 RID: 1315
	internal sealed class ResourcesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A4D RID: 10829 RVA: 0x000AEBAE File Offset: 0x000ACDAE
		public ResourcesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06002A4E RID: 10830 RVA: 0x000AEBBD File Offset: 0x000ACDBD
		// (set) Token: 0x06002A4F RID: 10831 RVA: 0x000AEBC5 File Offset: 0x000ACDC5
		public double Order { get; set; }

		// Token: 0x06002A50 RID: 10832 RVA: 0x000AEBD0 File Offset: 0x000ACDD0
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is ResourcesFolderNode;
			ResourcesFolderNode b = y as ResourcesFolderNode;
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
