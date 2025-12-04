using System;

namespace System.Windows.Media
{
	// Token: 0x0200061B RID: 1563
	public static class DashStyles
	{
		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003D9F RID: 15775 RVA: 0x001594E0 File Offset: 0x00157AE0
		public static DashStyle Solid
		{
			get
			{
				if (DashStyles._solid == null)
				{
					DashStyle dashStyle = new DashStyle();
					dashStyle.Freeze();
					DashStyles._solid = dashStyle;
				}
				return DashStyles._solid;
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06003DA0 RID: 15776 RVA: 0x00159500 File Offset: 0x00157B00
		public static DashStyle Dash
		{
			get
			{
				if (DashStyles._dash == null)
				{
					DashStyle dashStyle = new DashStyle(new double[]
					{
						2.0,
						2.0
					}, 1.0);
					dashStyle.Freeze();
					DashStyles._dash = dashStyle;
				}
				return DashStyles._dash;
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06003DA1 RID: 15777 RVA: 0x00159550 File Offset: 0x00157B50
		public static DashStyle Dot
		{
			get
			{
				if (DashStyles._dot == null)
				{
					DashStyle dashStyle = new DashStyle(new double[]
					{
						0.0,
						2.0
					}, 0.0);
					dashStyle.Freeze();
					DashStyles._dot = dashStyle;
				}
				return DashStyles._dot;
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x06003DA2 RID: 15778 RVA: 0x00159589 File Offset: 0x00157B89
		public static DashStyle DashDot
		{
			get
			{
				if (DashStyles._dashDot == null)
				{
					DashStyle dashStyle = new DashStyle(new double[]
					{
						2.0,
						2.0,
						0.0,
						2.0
					}, 1.0);
					dashStyle.Freeze();
					DashStyles._dashDot = dashStyle;
				}
				return DashStyles._dashDot;
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x06003DA3 RID: 15779 RVA: 0x001595C1 File Offset: 0x00157BC1
		public static DashStyle DashDotDot
		{
			get
			{
				if (DashStyles._dashDotDot == null)
				{
					DashStyle dashStyle = new DashStyle(new double[]
					{
						2.0,
						2.0,
						0.0,
						2.0,
						0.0,
						2.0
					}, 1.0);
					dashStyle.Freeze();
					DashStyles._dashDotDot = dashStyle;
				}
				return DashStyles._dashDotDot;
			}
		}

		// Token: 0x04002816 RID: 10262
		private static DashStyle _solid;

		// Token: 0x04002817 RID: 10263
		private static DashStyle _dash;

		// Token: 0x04002818 RID: 10264
		private static DashStyle _dot;

		// Token: 0x04002819 RID: 10265
		private static DashStyle _dashDot;

		// Token: 0x0400281A RID: 10266
		private static DashStyle _dashDotDot;
	}
}
