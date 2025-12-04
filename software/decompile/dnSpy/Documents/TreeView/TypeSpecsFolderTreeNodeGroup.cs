using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000532 RID: 1330
	internal sealed class TypeSpecsFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A8C RID: 10892 RVA: 0x000AF383 File Offset: 0x000AD583
		public TypeSpecsFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x000AF392 File Offset: 0x000AD592
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x000AF39A File Offset: 0x000AD59A
		public double Order { get; set; }

		// Token: 0x06002A8F RID: 10895 RVA: 0x000AF3A4 File Offset: 0x000AD5A4
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is TypeSpecsFolderNode;
			TypeSpecsFolderNode b = y as TypeSpecsFolderNode;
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
