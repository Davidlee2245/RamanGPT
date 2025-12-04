using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200022B RID: 555
	public abstract class TextCollapsingProperties
	{
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001AF6 RID: 6902
		public abstract double Width { get; }

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001AF7 RID: 6903
		public abstract TextRun Symbol { get; }

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001AF8 RID: 6904
		public abstract TextCollapsingStyle Style { get; }
	}
}
