using System;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.ToolTips;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x0200040A RID: 1034
	internal sealed class ToolTipCreatorImpl : ToolTipCreator
	{
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x0008E27F File Offset: 0x0008C47F
		public override HexToolTipContentCreator ToolTipContentCreator { get; }

		// Token: 0x0600228E RID: 8846 RVA: 0x0008E287 File Offset: 0x0008C487
		public ToolTipCreatorImpl(ToolTipObjectFactory toolTipObjectFactory, HexToolTipContentCreator hexToolTipContentCreator)
		{
			if (toolTipObjectFactory == null)
			{
				throw new ArgumentNullException("toolTipObjectFactory");
			}
			this.toolTipObjectFactory = toolTipObjectFactory;
			if (hexToolTipContentCreator == null)
			{
				throw new ArgumentNullException("hexToolTipContentCreator");
			}
			this.ToolTipContentCreator = hexToolTipContentCreator;
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x0008E2BB File Offset: 0x0008C4BB
		public override object Create()
		{
			return this.toolTipObjectFactory.Create(this.ToolTipContentCreator.Create());
		}

		// Token: 0x04000D6A RID: 3434
		private readonly ToolTipObjectFactory toolTipObjectFactory;
	}
}
