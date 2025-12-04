using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000522 RID: 1314
	internal sealed class ReferencesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A49 RID: 10825 RVA: 0x000AEB63 File Offset: 0x000ACD63
		public ReferencesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x06002A4A RID: 10826 RVA: 0x000AEB72 File Offset: 0x000ACD72
		// (set) Token: 0x06002A4B RID: 10827 RVA: 0x000AEB7A File Offset: 0x000ACD7A
		public double Order { get; set; }

		// Token: 0x06002A4C RID: 10828 RVA: 0x000AEB84 File Offset: 0x000ACD84
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is ReferencesFolderNode;
			ReferencesFolderNode b = y as ReferencesFolderNode;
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
