using System;
using dnSpy.Contracts.ToolBars;

namespace dnSpy.ToolBars
{
	// Token: 0x02000019 RID: 25
	internal sealed class ToolBarButtonMD : ToolBarItemMD
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000044A3 File Offset: 0x000026A3
		public override IToolBarItem ToolBarItem
		{
			get
			{
				return this.md.Value;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000100 RID: 256 RVA: 0x000044B0 File Offset: 0x000026B0
		public override IToolBarItemMetadata Metadata
		{
			get
			{
				return this.md.Metadata;
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000044BD File Offset: 0x000026BD
		public ToolBarButtonMD(Lazy<IToolBarButton, IToolBarButtonMetadata> md)
		{
			this.md = md;
		}

		// Token: 0x04000035 RID: 53
		private readonly Lazy<IToolBarButton, IToolBarButtonMetadata> md;
	}
}
