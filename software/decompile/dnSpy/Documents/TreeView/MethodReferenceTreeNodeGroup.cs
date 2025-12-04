using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000537 RID: 1335
	internal sealed class MethodReferenceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002AA0 RID: 10912 RVA: 0x000AF4FE File Offset: 0x000AD6FE
		public MethodReferenceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x000AF50D File Offset: 0x000AD70D
		// (set) Token: 0x06002AA2 RID: 10914 RVA: 0x000AF515 File Offset: 0x000AD715
		public double Order { get; set; }

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000AF520 File Offset: 0x000AD720
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			MethodReferenceNode a = x as MethodReferenceNode;
			MethodReferenceNode b = y as MethodReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return MethodRefComparer.Instance.Compare(a.MethodRef, b.MethodRef);
		}
	}
}
