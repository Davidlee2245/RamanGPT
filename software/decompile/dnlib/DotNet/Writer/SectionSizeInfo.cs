using System;

namespace dnlib.DotNet.Writer
{
	// Token: 0x020001AB RID: 427
	internal readonly struct SectionSizeInfo
	{
		// Token: 0x0600177C RID: 6012 RVA: 0x00048B76 File Offset: 0x00046D76
		public SectionSizeInfo(uint length, uint characteristics)
		{
			this.length = length;
			this.characteristics = characteristics;
		}

		// Token: 0x040007EF RID: 2031
		public readonly uint length;

		// Token: 0x040007F0 RID: 2032
		public readonly uint characteristics;
	}
}
