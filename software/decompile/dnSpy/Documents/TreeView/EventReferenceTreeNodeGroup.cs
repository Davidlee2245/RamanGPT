using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x02000539 RID: 1337
	internal sealed class EventReferenceTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002AA8 RID: 10920 RVA: 0x000AF5C5 File Offset: 0x000AD7C5
		public EventReferenceTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002AA9 RID: 10921 RVA: 0x000AF5D4 File Offset: 0x000AD7D4
		// (set) Token: 0x06002AAA RID: 10922 RVA: 0x000AF5DC File Offset: 0x000AD7DC
		public double Order { get; set; }

		// Token: 0x06002AAB RID: 10923 RVA: 0x000AF5E8 File Offset: 0x000AD7E8
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			EventReferenceNode a = x as EventReferenceNode;
			EventReferenceNode b = y as EventReferenceNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return EventRefComparer.Instance.Compare(a.EventRef, b.EventRef);
		}
	}
}
