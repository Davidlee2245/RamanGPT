using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000221 RID: 545
	internal interface ITextMetrics
	{
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001AB6 RID: 6838
		int Length { get; }

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001AB7 RID: 6839
		int DependentLength { get; }

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001AB8 RID: 6840
		int NewlineLength { get; }

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001AB9 RID: 6841
		double Start { get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001ABA RID: 6842
		double Width { get; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001ABB RID: 6843
		double WidthIncludingTrailingWhitespace { get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001ABC RID: 6844
		double Height { get; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001ABD RID: 6845
		double MarkerHeight { get; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001ABE RID: 6846
		double Baseline { get; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001ABF RID: 6847
		double MarkerBaseline { get; }
	}
}
