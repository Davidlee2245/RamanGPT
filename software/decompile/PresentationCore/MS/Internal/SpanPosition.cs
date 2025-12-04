using System;

namespace MS.Internal
{
	// Token: 0x020000F0 RID: 240
	internal struct SpanPosition
	{
		// Token: 0x060009B6 RID: 2486 RVA: 0x0009C49F File Offset: 0x0009AA9F
		internal SpanPosition(int spanIndex, int spanCP)
		{
			this._spanIndex = spanIndex;
			this._spanCP = spanCP;
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0009C4AF File Offset: 0x0009AAAF
		internal int Index
		{
			get
			{
				return this._spanIndex;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0009C4B7 File Offset: 0x0009AAB7
		internal int CP
		{
			get
			{
				return this._spanCP;
			}
		}

		// Token: 0x040006A2 RID: 1698
		private int _spanIndex;

		// Token: 0x040006A3 RID: 1699
		private int _spanCP;
	}
}
