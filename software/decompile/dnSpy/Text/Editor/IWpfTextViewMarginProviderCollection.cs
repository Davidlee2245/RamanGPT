using System;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000180 RID: 384
	internal interface IWpfTextViewMarginProviderCollection
	{
		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000D11 RID: 3345
		WpfTextViewMarginInfo[] Margins { get; }

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06000D12 RID: 3346
		// (remove) Token: 0x06000D13 RID: 3347
		event EventHandler MarginsChanged;

		// Token: 0x06000D14 RID: 3348
		void Dispose();
	}
}
