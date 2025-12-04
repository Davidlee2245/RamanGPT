using System;
using System.Windows;

namespace MS.Internal
{
	// Token: 0x020000DF RID: 223
	internal class DpiScale2 : IEquatable<DpiScale2>, IEquatable<DpiScale>
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x0009B16D File Offset: 0x0009976D
		internal DpiScale2(DpiScale dpiScale)
		{
			this.dpiScale = dpiScale;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0009B17C File Offset: 0x0009977C
		internal DpiScale2(double dpiScaleX, double dpiScaleY) : this(new DpiScale(dpiScaleX, dpiScaleY))
		{
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0009B18B File Offset: 0x0009978B
		internal double DpiScaleX
		{
			get
			{
				return this.dpiScale.DpiScaleX;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0009B198 File Offset: 0x00099798
		internal double DpiScaleY
		{
			get
			{
				return this.dpiScale.DpiScaleY;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000929 RID: 2345 RVA: 0x0009B1A5 File Offset: 0x000997A5
		internal double PixelsPerDip
		{
			get
			{
				return this.dpiScale.PixelsPerDip;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0009B1B2 File Offset: 0x000997B2
		internal double PixelsPerInchX
		{
			get
			{
				return this.dpiScale.PixelsPerInchX;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0009B1BF File Offset: 0x000997BF
		internal double PixelsPerInchY
		{
			get
			{
				return this.dpiScale.PixelsPerInchY;
			}
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0009B1CC File Offset: 0x000997CC
		public static implicit operator DpiScale(DpiScale2 dpiScale2)
		{
			return dpiScale2.dpiScale;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0009B1D4 File Offset: 0x000997D4
		public static bool operator !=(DpiScale2 dpiScaleA, DpiScale2 dpiScaleB)
		{
			return (dpiScaleA == null && dpiScaleB != null) || (dpiScaleA != null && dpiScaleB == null) || !dpiScaleA.Equals(dpiScaleB);
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0009B1EE File Offset: 0x000997EE
		public static bool operator ==(DpiScale2 dpiScaleA, DpiScale2 dpiScaleB)
		{
			return (dpiScaleA == null && dpiScaleB == null) || dpiScaleA.Equals(dpiScaleB);
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0009B1FF File Offset: 0x000997FF
		public bool Equals(DpiScale dpiScale)
		{
			return DoubleUtil.AreClose(this.DpiScaleX, dpiScale.DpiScaleX) && DoubleUtil.AreClose(this.DpiScaleY, dpiScale.DpiScaleY);
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0009B229 File Offset: 0x00099829
		public bool Equals(DpiScale2 dpiScale2)
		{
			return dpiScale2 != null && this.Equals(dpiScale2.dpiScale);
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0009B23C File Offset: 0x0009983C
		public override bool Equals(object obj)
		{
			bool result;
			if (obj is DpiScale)
			{
				result = this.Equals((DpiScale)obj);
			}
			else if (obj is DpiScale2)
			{
				result = this.Equals((DpiScale2)obj);
			}
			else
			{
				result = base.Equals(obj);
			}
			return result;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0009B284 File Offset: 0x00099884
		public override int GetHashCode()
		{
			return ((int)this.PixelsPerInchX).GetHashCode();
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0009B2A0 File Offset: 0x000998A0
		internal static DpiScale2 FromPixelsPerInch(double ppiX, double ppiY)
		{
			if (DoubleUtil.LessThanOrClose(ppiX, 0.0) || DoubleUtil.LessThanOrClose(ppiY, 0.0))
			{
				return null;
			}
			return new DpiScale2(ppiX / 96.0, ppiY / 96.0);
		}

		// Token: 0x04000684 RID: 1668
		private DpiScale dpiScale;
	}
}
