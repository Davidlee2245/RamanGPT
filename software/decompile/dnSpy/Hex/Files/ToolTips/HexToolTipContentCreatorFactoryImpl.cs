using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Files;
using dnSpy.Contracts.Hex.Files.ToolTips;

namespace dnSpy.Hex.Files.ToolTips
{
	// Token: 0x020003AD RID: 941
	[Export(typeof(HexToolTipContentCreatorFactory))]
	internal sealed class HexToolTipContentCreatorFactoryImpl : HexToolTipContentCreatorFactory
	{
		// Token: 0x0600200D RID: 8205 RVA: 0x0007DFB8 File Offset: 0x0007C1B8
		[ImportingConstructor]
		private HexToolTipContentCreatorFactoryImpl(HexFieldFormatterFactory hexFieldFormatterFactory)
		{
			this.hexFieldFormatterFactory = hexFieldFormatterFactory;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0007DFC7 File Offset: 0x0007C1C7
		public override HexToolTipContentCreator Create()
		{
			return new HexToolTipContentCreatorImpl(this.hexFieldFormatterFactory);
		}

		// Token: 0x04000BD5 RID: 3029
		private readonly HexFieldFormatterFactory hexFieldFormatterFactory;
	}
}
