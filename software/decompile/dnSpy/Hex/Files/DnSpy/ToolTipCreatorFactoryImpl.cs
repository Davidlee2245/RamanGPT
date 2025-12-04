using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.ToolTips;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x02000409 RID: 1033
	[Export(typeof(ToolTipCreatorFactory))]
	internal sealed class ToolTipCreatorFactoryImpl : ToolTipCreatorFactory
	{
		// Token: 0x0600228B RID: 8843 RVA: 0x0008E251 File Offset: 0x0008C451
		[ImportingConstructor]
		private ToolTipCreatorFactoryImpl(ToolTipObjectFactory toolTipObjectFactory, HexToolTipContentCreatorFactory hexToolTipContentCreatorFactory)
		{
			this.toolTipObjectFactory = toolTipObjectFactory;
			this.hexToolTipContentCreatorFactory = hexToolTipContentCreatorFactory;
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x0008E267 File Offset: 0x0008C467
		public override ToolTipCreator Create()
		{
			return new ToolTipCreatorImpl(this.toolTipObjectFactory, this.hexToolTipContentCreatorFactory.Create());
		}

		// Token: 0x04000D67 RID: 3431
		private readonly ToolTipObjectFactory toolTipObjectFactory;

		// Token: 0x04000D68 RID: 3432
		private readonly HexToolTipContentCreatorFactory hexToolTipContentCreatorFactory;
	}
}
