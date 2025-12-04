using System;

namespace System.Windows.Media.Effects
{
	// Token: 0x020006E3 RID: 1763
	internal class BitmapEffectState
	{
		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x0600444D RID: 17485 RVA: 0x0016D07B File Offset: 0x0016B67B
		// (set) Token: 0x0600444E RID: 17486 RVA: 0x0016D083 File Offset: 0x0016B683
		public BitmapEffect BitmapEffect
		{
			get
			{
				return this._bitmapEffect;
			}
			set
			{
				this._bitmapEffect = value;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x0016D08C File Offset: 0x0016B68C
		// (set) Token: 0x06004450 RID: 17488 RVA: 0x0016D094 File Offset: 0x0016B694
		public BitmapEffectInput BitmapEffectInput
		{
			get
			{
				return this._bitmapEffectInput;
			}
			set
			{
				this._bitmapEffectInput = value;
			}
		}

		// Token: 0x04002B69 RID: 11113
		private BitmapEffect _bitmapEffect;

		// Token: 0x04002B6A RID: 11114
		private BitmapEffectInput _bitmapEffectInput;
	}
}
