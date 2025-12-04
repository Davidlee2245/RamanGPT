using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Documents.TreeView
{
	// Token: 0x0200052E RID: 1326
	internal sealed class EventTreeNodeGroup : ITreeNodeGroup2, ITreeNodeGroup, IComparer<TreeNodeData>
	{
		// Token: 0x06002A7C RID: 10876 RVA: 0x000AF165 File Offset: 0x000AD365
		public EventTreeNodeGroup(double order)
		{
			this.Order = order;
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06002A7D RID: 10877 RVA: 0x000AF174 File Offset: 0x000AD374
		// (set) Token: 0x06002A7E RID: 10878 RVA: 0x000AF17C File Offset: 0x000AD37C
		public double Order { get; set; }

		// Token: 0x06002A7F RID: 10879 RVA: 0x000AF188 File Offset: 0x000AD388
		public int Compare([AllowNull] TreeNodeData x, [AllowNull] TreeNodeData y)
		{
			if (x == y)
			{
				return 0;
			}
			EventNode a = x as EventNode;
			EventNode b = y as EventNode;
			if (a == null)
			{
				return -1;
			}
			if (b == null)
			{
				return 1;
			}
			return EventDefComparer.Instance.Compare(a.EventDef, b.EventDef);
		}
	}
}
