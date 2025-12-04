using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000529 RID: 1321
	internal sealed class BaseTypeTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A65 RID: 10853 RVA: 0x000AEDBD File Offset: 0x000ACFBD
		public BaseTypeTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x000AEDCC File Offset: 0x000ACFCC
		// (set) Token: 0x06002A67 RID: 10855 RVA: 0x000AEDD4 File Offset: 0x000ACFD4
		public double Order { get; set; }

		// Token: 0x06002A68 RID: 10856 RVA: 0x000AEDE0 File Offset: 0x000ACFE0
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			BaseTypeNode a = x as BaseTypeNode;
			BaseTypeNode b = y as BaseTypeNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			string an = a.TypeDefOrRef.Name;
			string bn = b.TypeDefOrRef.Name;
			return StringComparer.OrdinalIgnoreCase.Compare(an, bn);
		}
	}
}
