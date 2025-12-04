using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000533 RID: 1331
	internal sealed class MethodReferencesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A90 RID: 10896 RVA: 0x000AF3CE File Offset: 0x000AD5CE
		public MethodReferencesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000AF3DD File Offset: 0x000AD5DD
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x000AF3E5 File Offset: 0x000AD5E5
		public double Order { get; set; }

		// Token: 0x06002A93 RID: 10899 RVA: 0x000AF3F0 File Offset: 0x000AD5F0
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is MethodReferencesFolderNode;
			MethodReferencesFolderNode b = y as MethodReferencesFolderNode;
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
