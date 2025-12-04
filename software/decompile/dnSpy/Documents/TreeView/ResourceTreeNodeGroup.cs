using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000530 RID: 1328
	internal sealed class ResourceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A84 RID: 10884 RVA: 0x000AF22D File Offset: 0x000AD42D
		public ResourceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06002A85 RID: 10885 RVA: 0x000AF23C File Offset: 0x000AD43C
		// (set) Token: 0x06002A86 RID: 10886 RVA: 0x000AF244 File Offset: 0x000AD444
		public double Order { get; set; }

		// Token: 0x06002A87 RID: 10887 RVA: 0x000AF250 File Offset: 0x000AD450
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			Resource ra = ResourceNode.GetResource((DocumentTreeNodeData)x);
			Resource rb = ResourceNode.GetResource((DocumentTreeNodeData)y);
			if (ra == null)
			{
				return -1;
			}
			if (rb == null)
			{
				return 1;
			}
			int c = StringComparer.OrdinalIgnoreCase.Compare(ra.Name, rb.Name);
			if (c != 0)
			{
				return c;
			}
			return ra.MDToken.Raw.CompareTo(rb.MDToken.Raw);
		}
	}
}
