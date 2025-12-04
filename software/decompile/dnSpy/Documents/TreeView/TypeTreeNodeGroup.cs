using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052A RID: 1322
	internal sealed class TypeTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A69 RID: 10857 RVA: 0x000AEE39 File Offset: 0x000AD039
		public TypeTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x000AEE48 File Offset: 0x000AD048
		// (set) Token: 0x06002A6B RID: 10859 RVA: 0x000AEE50 File Offset: 0x000AD050
		public double Order { get; set; }

		// Token: 0x06002A6C RID: 10860 RVA: 0x000AEE5C File Offset: 0x000AD05C
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			TypeNode a = x as TypeNode;
			TypeNode b = y as TypeNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			string an = a.TypeDef.FullName;
			string bn = b.TypeDef.FullName;
			return StringComparer.OrdinalIgnoreCase.Compare(an, bn);
		}
	}
}
