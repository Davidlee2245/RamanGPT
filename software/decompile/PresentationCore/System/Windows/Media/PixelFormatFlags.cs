using System;

namespace System.Windows.Media
{
	// Token: 0x02000696 RID: 1686
	[Flags]
	internal enum PixelFormatFlags
	{
		// Token: 0x04002A59 RID: 10841
		BitsPerPixelMask = 255,
		// Token: 0x04002A5A RID: 10842
		BitsPerPixelUndefined = 0,
		// Token: 0x04002A5B RID: 10843
		BitsPerPixel1 = 1,
		// Token: 0x04002A5C RID: 10844
		BitsPerPixel2 = 2,
		// Token: 0x04002A5D RID: 10845
		BitsPerPixel4 = 4,
		// Token: 0x04002A5E RID: 10846
		BitsPerPixel8 = 8,
		// Token: 0x04002A5F RID: 10847
		BitsPerPixel16 = 16,
		// Token: 0x04002A60 RID: 10848
		BitsPerPixel24 = 24,
		// Token: 0x04002A61 RID: 10849
		BitsPerPixel32 = 32,
		// Token: 0x04002A62 RID: 10850
		BitsPerPixel48 = 48,
		// Token: 0x04002A63 RID: 10851
		BitsPerPixel64 = 64,
		// Token: 0x04002A64 RID: 10852
		BitsPerPixel96 = 96,
		// Token: 0x04002A65 RID: 10853
		BitsPerPixel128 = 128,
		// Token: 0x04002A66 RID: 10854
		IsGray = 256,
		// Token: 0x04002A67 RID: 10855
		IsCMYK = 512,
		// Token: 0x04002A68 RID: 10856
		IsSRGB = 1024,
		// Token: 0x04002A69 RID: 10857
		IsScRGB = 2048,
		// Token: 0x04002A6A RID: 10858
		Premultiplied = 4096,
		// Token: 0x04002A6B RID: 10859
		ChannelOrderMask = 122880,
		// Token: 0x04002A6C RID: 10860
		ChannelOrderRGB = 8192,
		// Token: 0x04002A6D RID: 10861
		ChannelOrderBGR = 16384,
		// Token: 0x04002A6E RID: 10862
		ChannelOrderARGB = 32768,
		// Token: 0x04002A6F RID: 10863
		ChannelOrderABGR = 65536,
		// Token: 0x04002A70 RID: 10864
		Palettized = 131072,
		// Token: 0x04002A71 RID: 10865
		NChannelAlpha = 262144,
		// Token: 0x04002A72 RID: 10866
		IsNChannel = 524288
	}
}
