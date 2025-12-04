using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000536 RID: 1334
	internal sealed class FieldReferencesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A9C RID: 10908 RVA: 0x000AF4B2 File Offset: 0x000AD6B2
		public FieldReferencesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x000AF4C1 File Offset: 0x000AD6C1
		// (set) Token: 0x06002A9E RID: 10910 RVA: 0x000AF4C9 File Offset: 0x000AD6C9
		public double Order { get; set; }

		// Token: 0x06002A9F RID: 10911 RVA: 0x000AF4D4 File Offset: 0x000AD6D4
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is FieldReferencesFolderNode;
			FieldReferencesFolderNode b = y as FieldReferencesFolderNode;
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
