using System;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000E6 RID: 230
	internal abstract class XamlFrame
	{
		// Token: 0x06000ADB RID: 2779 RVA: 0x0003D27A File Offset: 0x0003C07A
		protected XamlFrame()
		{
			this._depth = -1;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0003D289 File Offset: 0x0003C089
		protected XamlFrame(XamlFrame source)
		{
			this._depth = source._depth;
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0001F206 File Offset: 0x0001E006
		public virtual XamlFrame Clone()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000ADE RID: 2782
		public abstract void Reset();

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x0003D29D File Offset: 0x0003C09D
		public int Depth
		{
			get
			{
				return this._depth;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0003D2A5 File Offset: 0x0003C0A5
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x0003D2AD File Offset: 0x0003C0AD
		public XamlFrame Previous
		{
			get
			{
				return this._previous;
			}
			set
			{
				this._previous = value;
				this._depth = ((this._previous == null) ? 0 : (this._previous._depth + 1));
			}
		}

		// Token: 0x040004F1 RID: 1265
		private int _depth;

		// Token: 0x040004F2 RID: 1266
		private XamlFrame _previous;
	}
}
