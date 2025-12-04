using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000528 RID: 1320
	internal sealed class NamespaceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A61 RID: 10849 RVA: 0x000AED59 File Offset: 0x000ACF59
		public NamespaceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06002A62 RID: 10850 RVA: 0x000AED68 File Offset: 0x000ACF68
		// (set) Token: 0x06002A63 RID: 10851 RVA: 0x000AED70 File Offset: 0x000ACF70
		public double Order { get; set; }

		// Token: 0x06002A64 RID: 10852 RVA: 0x000AED7C File Offset: 0x000ACF7C
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			NamespaceNode a = x as NamespaceNode;
			NamespaceNode b = y as NamespaceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(a.Name, b.Name);
		}
	}
}
