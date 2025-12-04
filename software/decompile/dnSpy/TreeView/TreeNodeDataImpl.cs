using System;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.TreeView;

namespace dnSpy.TreeView
{
	// Token: 0x0200000A RID: 10
	internal sealed class TreeNodeDataImpl : TreeNodeData
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000028E1 File Offset: 0x00000AE1
		public TreeNodeDataImpl(Guid guid)
		{
			this.Guid = guid;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000028F0 File Offset: 0x00000AF0
		public override object Text
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003E RID: 62 RVA: 0x000028F3 File Offset: 0x00000AF3
		public override object ToolTip
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000028F6 File Offset: 0x00000AF6
		public override Guid Guid { get; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002900 File Offset: 0x00000B00
		public override ImageReference Icon
		{
			get
			{
				return default(ImageReference);
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002916 File Offset: 0x00000B16
		public override void OnRefreshUI()
		{
		}
	}
}
