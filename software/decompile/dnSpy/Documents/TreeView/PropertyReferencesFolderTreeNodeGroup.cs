using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000534 RID: 1332
	internal sealed class PropertyReferencesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A94 RID: 10900 RVA: 0x000AF41A File Offset: 0x000AD61A
		public PropertyReferencesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x000AF429 File Offset: 0x000AD629
		// (set) Token: 0x06002A96 RID: 10902 RVA: 0x000AF431 File Offset: 0x000AD631
		public double Order { get; set; }

		// Token: 0x06002A97 RID: 10903 RVA: 0x000AF43C File Offset: 0x000AD63C
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is PropertyReferencesFolderNode;
			PropertyReferencesFolderNode b = y as PropertyReferencesFolderNode;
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
