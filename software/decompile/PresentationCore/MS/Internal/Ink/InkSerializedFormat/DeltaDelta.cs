using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200034F RID: 847
	internal class DeltaDelta : DataXform
	{
		// Token: 0x060023F9 RID: 9209 RVA: 0x000FDE4E File Offset: 0x000FC44E
		internal DeltaDelta()
		{
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000FDE58 File Offset: 0x000FC458
		internal override void Transform(int data, ref int xfData, ref int extra)
		{
			long num = (long)data + this._d_i_2 - (this._d_i_1 << 1);
			this._d_i_2 = this._d_i_1;
			this._d_i_1 = (long)data;
			if (2147483647L >= MathHelper.AbsNoThrow(num))
			{
				extra = 0;
				xfData = (int)num;
				return;
			}
			long num2 = MathHelper.AbsNoThrow(num);
			extra = (int)(num2 >> 32);
			extra = (extra << 1 | ((num < 0L) ? 1 : 0));
			xfData = (int)((ulong)-1 & (ulong)num2);
		}

		// Token: 0x060023FB RID: 9211 RVA: 0x000FDEC7 File Offset: 0x000FC4C7
		internal override void ResetState()
		{
			this._d_i_1 = 0L;
			this._d_i_2 = 0L;
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x000FDEDC File Offset: 0x000FC4DC
		internal override int InverseTransform(int xfData, int extra)
		{
			long num;
			if (extra != 0)
			{
				bool flag = (extra & 1) != 0;
				num = ((long)extra >> 1 << 32 | (long)((ulong)-1 & (ulong)((long)xfData)));
				num = (flag ? (-num) : num);
			}
			else
			{
				num = (long)xfData;
			}
			long num2 = num - this._d_i_2 + (this._d_i_1 << 1);
			this._d_i_2 = this._d_i_1;
			this._d_i_1 = num2;
			return (int)num2;
		}

		// Token: 0x040016D4 RID: 5844
		private long _d_i_1;

		// Token: 0x040016D5 RID: 5845
		private long _d_i_2;
	}
}
