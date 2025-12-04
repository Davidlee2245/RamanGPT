using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052D RID: 1325
	internal sealed class FieldTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A78 RID: 10872 RVA: 0x000AF101 File Offset: 0x000AD301
		public FieldTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000AF110 File Offset: 0x000AD310
		// (set) Token: 0x06002A7A RID: 10874 RVA: 0x000AF118 File Offset: 0x000AD318
		public double Order { get; set; }

		// Token: 0x06002A7B RID: 10875 RVA: 0x000AF124 File Offset: 0x000AD324
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			FieldNode a = x as FieldNode;
			FieldNode b = y as FieldNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return FieldDefComparer.Instance.Compare(a.FieldDef, b.FieldDef);
		}
	}
}
