using System;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A7 RID: 2215
	internal struct BitmapEffectInputData
	{
		// Token: 0x0600576E RID: 22382 RVA: 0x001A647C File Offset: 0x001A4A7C
		public BitmapEffectInputData(BitmapEffect bitmapEffect, BitmapEffectInput bitmapEffectInput)
		{
			this.BitmapEffect = bitmapEffect;
			this.BitmapEffectInput = bitmapEffectInput;
		}

		// Token: 0x0400306D RID: 12397
		public BitmapEffect BitmapEffect;

		// Token: 0x0400306E RID: 12398
		public BitmapEffectInput BitmapEffectInput;
	}
}
