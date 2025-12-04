using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052F RID: 1327
	internal sealed class PropertyTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A80 RID: 10880 RVA: 0x000AF1C9 File Offset: 0x000AD3C9
		public PropertyTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06002A81 RID: 10881 RVA: 0x000AF1D8 File Offset: 0x000AD3D8
		// (set) Token: 0x06002A82 RID: 10882 RVA: 0x000AF1E0 File Offset: 0x000AD3E0
		public double Order { get; set; }

		// Token: 0x06002A83 RID: 10883 RVA: 0x000AF1EC File Offset: 0x000AD3EC
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			PropertyNode a = x as PropertyNode;
			PropertyNode b = y as PropertyNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return PropertyDefComparer.Instance.Compare(a.PropertyDef, b.PropertyDef);
		}
	}
}
