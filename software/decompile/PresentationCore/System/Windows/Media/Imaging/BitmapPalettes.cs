using System;
using MS.Internal;

namespace System.Windows.Media.Imaging
{
	// Token: 0x02000892 RID: 2194
	public static class BitmapPalettes
	{
		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x060056B7 RID: 22199 RVA: 0x001A3CA6 File Offset: 0x001A22A6
		public static BitmapPalette BlackAndWhite
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedBW, false);
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x060056B8 RID: 22200 RVA: 0x001A3CAF File Offset: 0x001A22AF
		public static BitmapPalette BlackAndWhiteTransparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedBW, true);
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x060056B9 RID: 22201 RVA: 0x001A3CB8 File Offset: 0x001A22B8
		public static BitmapPalette Halftone8
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone8, false);
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x060056BA RID: 22202 RVA: 0x001A3CC1 File Offset: 0x001A22C1
		public static BitmapPalette Halftone8Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone8, true);
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x060056BB RID: 22203 RVA: 0x001A3CCA File Offset: 0x001A22CA
		public static BitmapPalette Halftone27
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone27, false);
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x060056BC RID: 22204 RVA: 0x001A3CD3 File Offset: 0x001A22D3
		public static BitmapPalette Halftone27Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone27, true);
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x060056BD RID: 22205 RVA: 0x001A3CDC File Offset: 0x001A22DC
		public static BitmapPalette Halftone64
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone64, false);
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x060056BE RID: 22206 RVA: 0x001A3CE5 File Offset: 0x001A22E5
		public static BitmapPalette Halftone64Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone64, true);
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x060056BF RID: 22207 RVA: 0x001A3CEE File Offset: 0x001A22EE
		public static BitmapPalette Halftone125
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone125, false);
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x060056C0 RID: 22208 RVA: 0x001A3CF7 File Offset: 0x001A22F7
		public static BitmapPalette Halftone125Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone125, true);
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x060056C1 RID: 22209 RVA: 0x001A3D00 File Offset: 0x001A2300
		public static BitmapPalette Halftone216
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone216, false);
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x060056C2 RID: 22210 RVA: 0x001A3D09 File Offset: 0x001A2309
		public static BitmapPalette Halftone216Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone216, true);
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x060056C3 RID: 22211 RVA: 0x001A3D12 File Offset: 0x001A2312
		public static BitmapPalette Halftone252
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone252, false);
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x060056C4 RID: 22212 RVA: 0x001A3D1B File Offset: 0x001A231B
		public static BitmapPalette Halftone252Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone252, true);
			}
		}

		// Token: 0x17001244 RID: 4676
		// (get) Token: 0x060056C5 RID: 22213 RVA: 0x001A3D24 File Offset: 0x001A2324
		public static BitmapPalette Halftone256
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone256, false);
			}
		}

		// Token: 0x17001245 RID: 4677
		// (get) Token: 0x060056C6 RID: 22214 RVA: 0x001A3D2E File Offset: 0x001A232E
		public static BitmapPalette Halftone256Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone256, true);
			}
		}

		// Token: 0x17001246 RID: 4678
		// (get) Token: 0x060056C7 RID: 22215 RVA: 0x001A3D38 File Offset: 0x001A2338
		public static BitmapPalette Gray4
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray4, false);
			}
		}

		// Token: 0x17001247 RID: 4679
		// (get) Token: 0x060056C8 RID: 22216 RVA: 0x001A3D42 File Offset: 0x001A2342
		public static BitmapPalette Gray4Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray4, true);
			}
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x060056C9 RID: 22217 RVA: 0x001A3D4C File Offset: 0x001A234C
		public static BitmapPalette Gray16
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray16, false);
			}
		}

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x060056CA RID: 22218 RVA: 0x001A3D56 File Offset: 0x001A2356
		public static BitmapPalette Gray16Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray16, true);
			}
		}

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x060056CB RID: 22219 RVA: 0x001A3D60 File Offset: 0x001A2360
		public static BitmapPalette Gray256
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray256, false);
			}
		}

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x060056CC RID: 22220 RVA: 0x001A3D6A File Offset: 0x001A236A
		public static BitmapPalette Gray256Transparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedGray256, true);
			}
		}

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x060056CD RID: 22221 RVA: 0x001A3D00 File Offset: 0x001A2300
		public static BitmapPalette WebPalette
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone216, false);
			}
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060056CE RID: 22222 RVA: 0x001A3D09 File Offset: 0x001A2309
		public static BitmapPalette WebPaletteTransparent
		{
			get
			{
				return BitmapPalettes.FromMILPaletteType(WICPaletteType.WICPaletteTypeFixedHalftone216, true);
			}
		}

		// Token: 0x060056CF RID: 22223 RVA: 0x001A3D74 File Offset: 0x001A2374
		internal static BitmapPalette FromMILPaletteType(WICPaletteType type, bool hasAlpha)
		{
			BitmapPalette[] array;
			if (hasAlpha)
			{
				array = BitmapPalettes.transparentPalettes;
			}
			else
			{
				array = BitmapPalettes.opaquePalettes;
			}
			BitmapPalette bitmapPalette = array[(int)type];
			if (bitmapPalette == null)
			{
				BitmapPalette[] obj = array;
				lock (obj)
				{
					bitmapPalette = array[(int)type];
					if (bitmapPalette == null)
					{
						bitmapPalette = new BitmapPalette(type, hasAlpha);
						array[(int)type] = bitmapPalette;
					}
				}
			}
			return bitmapPalette;
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060056D0 RID: 22224 RVA: 0x001A3DDC File Offset: 0x001A23DC
		private static BitmapPalette[] transparentPalettes
		{
			get
			{
				if (BitmapPalettes.s_transparentPalettes == null)
				{
					BitmapPalettes.s_transparentPalettes = new BitmapPalette[64];
				}
				return BitmapPalettes.s_transparentPalettes;
			}
		}

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060056D1 RID: 22225 RVA: 0x001A3DF6 File Offset: 0x001A23F6
		private static BitmapPalette[] opaquePalettes
		{
			get
			{
				if (BitmapPalettes.s_opaquePalettes == null)
				{
					BitmapPalettes.s_opaquePalettes = new BitmapPalette[64];
				}
				return BitmapPalettes.s_opaquePalettes;
			}
		}

		// Token: 0x04003027 RID: 12327
		private static BitmapPalette[] s_transparentPalettes;

		// Token: 0x04003028 RID: 12328
		private static BitmapPalette[] s_opaquePalettes;

		// Token: 0x04003029 RID: 12329
		private const int c_maxPalettes = 64;
	}
}
