using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200053A RID: 1338
	internal sealed class FieldReferenceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x000AF629 File Offset: 0x000AD829
		public FieldReferenceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06002AAD RID: 10925 RVA: 0x000AF638 File Offset: 0x000AD838
		// (set) Token: 0x06002AAE RID: 10926 RVA: 0x000AF640 File Offset: 0x000AD840
		public double Order { get; set; }

		// Token: 0x06002AAF RID: 10927 RVA: 0x000AF64C File Offset: 0x000AD84C
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			FieldReferenceNode a = x as FieldReferenceNode;
			FieldReferenceNode b = y as FieldReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return MemberRefComparer.Instance.Compare(a.FieldRef, b.FieldRef);
		}
	}
}
