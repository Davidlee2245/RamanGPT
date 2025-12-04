using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000475 RID: 1141
	internal readonly struct WpfHexViewMarginInfo
	{
		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06002664 RID: 9828 RVA: 0x000A2098 File Offset: 0x000A0298
		public WpfHexViewMarginProvider Provider { get; }

		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x000A20A0 File Offset: 0x000A02A0
		public IWpfHexViewMarginMetadata Metadata { get; }

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06002666 RID: 9830 RVA: 0x000A20A8 File Offset: 0x000A02A8
		public WpfHexViewMargin Margin { get; }

		// Token: 0x06002667 RID: 9831 RVA: 0x000A20B0 File Offset: 0x000A02B0
		public WpfHexViewMarginInfo(WpfHexViewMarginProvider provider, IWpfHexViewMarginMetadata metadata, WpfHexViewMargin margin)
		{
			this.Provider = provider;
			this.Metadata = metadata;
			this.Margin = margin;
		}
	}
}
