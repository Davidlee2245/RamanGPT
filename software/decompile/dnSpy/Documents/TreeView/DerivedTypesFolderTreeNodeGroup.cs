using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000525 RID: 1317
	internal sealed class DerivedTypesFolderTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A55 RID: 10837 RVA: 0x000AEC46 File Offset: 0x000ACE46
		public DerivedTypesFolderTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x000AEC55 File Offset: 0x000ACE55
		// (set) Token: 0x06002A57 RID: 10839 RVA: 0x000AEC5D File Offset: 0x000ACE5D
		public double Order { get; set; }

		// Token: 0x06002A58 RID: 10840 RVA: 0x000AEC68 File Offset: 0x000ACE68
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			bool flag = x is DerivedTypesFolderNode;
			DerivedTypesFolderNode b = y as DerivedTypesFolderNode;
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
