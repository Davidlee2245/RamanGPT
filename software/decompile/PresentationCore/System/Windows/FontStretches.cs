using System;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x0200014C RID: 332
	public static class FontStretches
	{
		// Token: 0x1700029C RID: 668
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x000B2C82 File Offset: 0x000B1282
		public static FontStretch UltraCondensed
		{
			get
			{
				return new FontStretch(1);
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x000B2C8A File Offset: 0x000B128A
		public static FontStretch ExtraCondensed
		{
			get
			{
				return new FontStretch(2);
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x000B2C92 File Offset: 0x000B1292
		public static FontStretch Condensed
		{
			get
			{
				return new FontStretch(3);
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x000B2C9A File Offset: 0x000B129A
		public static FontStretch SemiCondensed
		{
			get
			{
				return new FontStretch(4);
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x000B2CA2 File Offset: 0x000B12A2
		public static FontStretch Normal
		{
			get
			{
				return new FontStretch(5);
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x000B2CA2 File Offset: 0x000B12A2
		public static FontStretch Medium
		{
			get
			{
				return new FontStretch(5);
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x000B2CAA File Offset: 0x000B12AA
		public static FontStretch SemiExpanded
		{
			get
			{
				return new FontStretch(6);
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x000B2CB2 File Offset: 0x000B12B2
		public static FontStretch Expanded
		{
			get
			{
				return new FontStretch(7);
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06001172 RID: 4466 RVA: 0x000B2CBA File Offset: 0x000B12BA
		public static FontStretch ExtraExpanded
		{
			get
			{
				return new FontStretch(8);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x000B2CC2 File Offset: 0x000B12C2
		public static FontStretch UltraExpanded
		{
			get
			{
				return new FontStretch(9);
			}
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x000B2CCC File Offset: 0x000B12CC
		internal static bool FontStretchStringToKnownStretch(string s, IFormatProvider provider, ref FontStretch fontStretch)
		{
			switch (s.Length)
			{
			case 6:
				if (s.Equals("Normal", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.Normal;
					return true;
				}
				if (s.Equals("Medium", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.Medium;
					return true;
				}
				break;
			case 8:
				if (s.Equals("Expanded", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.Expanded;
					return true;
				}
				break;
			case 9:
				if (s.Equals("Condensed", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.Condensed;
					return true;
				}
				break;
			case 12:
				if (s.Equals("SemiExpanded", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.SemiExpanded;
					return true;
				}
				break;
			case 13:
				if (s.Equals("SemiCondensed", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.SemiCondensed;
					return true;
				}
				if (s.Equals("ExtraExpanded", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.ExtraExpanded;
					return true;
				}
				if (s.Equals("UltraExpanded", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.UltraExpanded;
					return true;
				}
				break;
			case 14:
				if (s.Equals("UltraCondensed", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.UltraCondensed;
					return true;
				}
				if (s.Equals("ExtraCondensed", StringComparison.OrdinalIgnoreCase))
				{
					fontStretch = FontStretches.ExtraCondensed;
					return true;
				}
				break;
			}
			int stretchValue;
			if (int.TryParse(s, NumberStyles.Integer, provider, out stretchValue))
			{
				fontStretch = FontStretch.FromOpenTypeStretch(stretchValue);
				return true;
			}
			return false;
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x000B2E48 File Offset: 0x000B1448
		internal static bool FontStretchToString(int stretch, out string convertedValue)
		{
			switch (stretch)
			{
			case 1:
				convertedValue = "UltraCondensed";
				return true;
			case 2:
				convertedValue = "ExtraCondensed";
				return true;
			case 3:
				convertedValue = "Condensed";
				return true;
			case 4:
				convertedValue = "SemiCondensed";
				return true;
			case 5:
				convertedValue = "Normal";
				return true;
			case 6:
				convertedValue = "SemiExpanded";
				return true;
			case 7:
				convertedValue = "Expanded";
				return true;
			case 8:
				convertedValue = "ExtraExpanded";
				return true;
			case 9:
				convertedValue = "UltraExpanded";
				return true;
			default:
				convertedValue = null;
				return false;
			}
		}
	}
}
