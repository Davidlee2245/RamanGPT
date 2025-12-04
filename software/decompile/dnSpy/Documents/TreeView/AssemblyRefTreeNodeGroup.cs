using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000520 RID: 1312
	internal sealed class AssemblyRefTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A41 RID: 10817 RVA: 0x000AEA8B File Offset: 0x000ACC8B
		public AssemblyRefTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06002A42 RID: 10818 RVA: 0x000AEA9A File Offset: 0x000ACC9A
		// (set) Token: 0x06002A43 RID: 10819 RVA: 0x000AEAA2 File Offset: 0x000ACCA2
		public double Order { get; set; }

		// Token: 0x06002A44 RID: 10820 RVA: 0x000AEAAC File Offset: 0x000ACCAC
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			AssemblyReferenceNode a = x as AssemblyReferenceNode;
			AssemblyReferenceNode b = y as AssemblyReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(a.AssemblyRef.FullName, b.AssemblyRef.FullName);
		}
	}
}
