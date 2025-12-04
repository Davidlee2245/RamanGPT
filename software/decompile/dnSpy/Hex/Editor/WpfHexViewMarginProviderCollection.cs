using System;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000474 RID: 1140
	internal abstract class WpfHexViewMarginProviderCollection
	{
		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x0600265F RID: 9823
		public abstract WpfHexViewMarginInfo[] Margins { get; }

		// Token: 0x140000BD RID: 189
		// (add) Token: 0x06002660 RID: 9824
		// (remove) Token: 0x06002661 RID: 9825
		public abstract event EventHandler MarginsChanged;

		// Token: 0x06002662 RID: 9826
		public abstract void Dispose();
	}
}
