using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000538 RID: 1336
	internal sealed class PropertyReferenceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002AA4 RID: 10916 RVA: 0x000AF561 File Offset: 0x000AD761
		public PropertyReferenceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x000AF570 File Offset: 0x000AD770
		// (set) Token: 0x06002AA6 RID: 10918 RVA: 0x000AF578 File Offset: 0x000AD778
		public double Order { get; set; }

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000AF584 File Offset: 0x000AD784
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			PropertyReferenceNode a = x as PropertyReferenceNode;
			PropertyReferenceNode b = y as PropertyReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return PropertyRefComparer.Instance.Compare(a.PropertyRef, b.PropertyRef);
		}
	}
}
