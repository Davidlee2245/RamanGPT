using System;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.ToolBars
{
	// Token: 0x0200001A RID: 26
	internal sealed class ToolBarObjectMD : ToolBarItemMD
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000044CC File Offset: 0x000026CC
		public override IToolBarItem ToolBarItem
		{
			get
			{
				return this.md.Value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000103 RID: 259 RVA: 0x000044D9 File Offset: 0x000026D9
		public override IToolBarItemMetadata Metadata
		{
			get
			{
				return this.md.Metadata;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000044E6 File Offset: 0x000026E6
		public ToolBarObjectMD(Lazy<IToolBarObject, IToolBarObjectMetadata> md)
		{
			this.md = md;
		}

		// Token: 0x04000036 RID: 54
		private readonly Lazy<IToolBarObject, IToolBarObjectMetadata> md;
	}
}
