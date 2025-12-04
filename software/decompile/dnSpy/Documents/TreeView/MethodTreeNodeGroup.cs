using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052C RID: 1324
	internal sealed class MethodTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A74 RID: 10868 RVA: 0x000AF0A0 File Offset: 0x000AD2A0
		public MethodTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06002A75 RID: 10869 RVA: 0x000AF0AF File Offset: 0x000AD2AF
		// (set) Token: 0x06002A76 RID: 10870 RVA: 0x000AF0B7 File Offset: 0x000AD2B7
		public double Order { get; set; }

		// Token: 0x06002A77 RID: 10871 RVA: 0x000AF0C0 File Offset: 0x000AD2C0
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			MethodNode a = x as MethodNode;
			MethodNode b = y as MethodNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return MethodDefComparer.Instance.Compare(a.MethodDef, b.MethodDef);
		}
	}
}
