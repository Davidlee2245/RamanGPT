using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000527 RID: 1319
	internal sealed class DerivedTypeTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A5D RID: 10845 RVA: 0x000AECDE File Offset: 0x000ACEDE
		public DerivedTypeTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x06002A5E RID: 10846 RVA: 0x000AECED File Offset: 0x000ACEED
		// (set) Token: 0x06002A5F RID: 10847 RVA: 0x000AECF5 File Offset: 0x000ACEF5
		public double Order { get; set; }

		// Token: 0x06002A60 RID: 10848 RVA: 0x000AED00 File Offset: 0x000ACF00
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			DerivedTypeNode a = x as DerivedTypeNode;
			DerivedTypeNode b = y as DerivedTypeNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			string an = a.TypeDef.Name;
			string bn = b.TypeDef.Name;
			return StringComparer.OrdinalIgnoreCase.Compare(an, bn);
		}
	}
}
