using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnlib.DotNet.Resources;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Documents.TreeView.Resources;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000531 RID: 1329
	internal sealed class ResourceElementTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A88 RID: 10888 RVA: 0x000AF2DA File Offset: 0x000AD4DA
		public ResourceElementTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06002A89 RID: 10889 RVA: 0x000AF2E9 File Offset: 0x000AD4E9
		// (set) Token: 0x06002A8A RID: 10890 RVA: 0x000AF2F1 File Offset: 0x000AD4F1
		public double Order { get; set; }

		// Token: 0x06002A8B RID: 10891 RVA: 0x000AF2FC File Offset: 0x000AD4FC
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
			ResourceElement ra = ResourceElementNode.GetResourceElement((DocumentTreeNodeData)x);
			ResourceElement rb = ResourceElementNode.GetResourceElement((DocumentTreeNodeData)y);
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
			int cx = (int)ra.ResourceData.Code.FixUserType();
			int cy = (int)rb.ResourceData.Code.FixUserType();
			return cx.CompareTo(cy);
		}
	}
}
