using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000521 RID: 1313
	internal sealed class ModuleRefTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A45 RID: 10821 RVA: 0x000AEAF7 File Offset: 0x000ACCF7
		public ModuleRefTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x000AEB06 File Offset: 0x000ACD06
		// (set) Token: 0x06002A47 RID: 10823 RVA: 0x000AEB0E File Offset: 0x000ACD0E
		public double Order { get; set; }

		// Token: 0x06002A48 RID: 10824 RVA: 0x000AEB18 File Offset: 0x000ACD18
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			ModuleReferenceNode a = x as ModuleReferenceNode;
			ModuleReferenceNode b = y as ModuleReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(a.ModuleRef.FullName, b.ModuleRef.FullName);
		}
	}
}
