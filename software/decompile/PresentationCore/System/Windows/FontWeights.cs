using System;
using System.Globalization;

namespace System.Windows
{
	// Token: 0x0200014B RID: 331
	public static class FontWeights
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x000B2917 File Offset: 0x000B0F17
		public static FontWeight Thin
		{
			get
			{
				return new FontWeight(100);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x000B2920 File Offset: 0x000B0F20
		public static FontWeight ExtraLight
		{
			get
			{
				return new FontWeight(200);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x000B2920 File Offset: 0x000B0F20
		public static FontWeight UltraLight
		{
			get
			{
				return new FontWeight(200);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x000B292C File Offset: 0x000B0F2C
		public static FontWeight Light
		{
			get
			{
				return new FontWeight(300);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x000B2938 File Offset: 0x000B0F38
		public static FontWeight Normal
		{
			get
			{
				return new FontWeight(400);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x000B2938 File Offset: 0x000B0F38
		public static FontWeight Regular
		{
			get
			{
				return new FontWeight(400);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x000B2944 File Offset: 0x000B0F44
		public static FontWeight Medium
		{
			get
			{
				return new FontWeight(500);
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x000B2950 File Offset: 0x000B0F50
		public static FontWeight DemiBold
		{
			get
			{
				return new FontWeight(600);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x000B2950 File Offset: 0x000B0F50
		public static FontWeight SemiBold
		{
			get
			{
				return new FontWeight(600);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x000B295C File Offset: 0x000B0F5C
		public static FontWeight Bold
		{
			get
			{
				return new FontWeight(700);
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x000B2968 File Offset: 0x000B0F68
		public static FontWeight ExtraBold
		{
			get
			{
				return new FontWeight(800);
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x000B2968 File Offset: 0x000B0F68
		public static FontWeight UltraBold
		{
			get
			{
				return new FontWeight(800);
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x000B2974 File Offset: 0x000B0F74
		public static FontWeight Black
		{
			get
			{
				return new FontWeight(900);
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x000B2974 File Offset: 0x000B0F74
		public static FontWeight Heavy
		{
			get
			{
				return new FontWeight(900);
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x000B2980 File Offset: 0x000B0F80
		public static FontWeight ExtraBlack
		{
			get
			{
				return new FontWeight(950);
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x000B2980 File Offset: 0x000B0F80
		public static FontWeight UltraBlack
		{
			get
			{
				return new FontWeight(950);
			}
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x000B298C File Offset: 0x000B0F8C
		internal static bool FontWeightStringToKnownWeight(string s, IFormatProvider provider, ref FontWeight fontWeight)
		{
			switch (s.Length)
			{
			case 4:
				if (s.Equals("Bold", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Bold;
					return true;
				}
				if (s.Equals("Thin", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Thin;
					return true;
				}
				break;
			case 5:
				if (s.Equals("Black", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Black;
					return true;
				}
				if (s.Equals("Light", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Light;
					return true;
				}
				if (s.Equals("Heavy", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Heavy;
					return true;
				}
				break;
			case 6:
				if (s.Equals("Normal", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Normal;
					return true;
				}
				if (s.Equals("Medium", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Medium;
					return true;
				}
				break;
			case 7:
				if (s.Equals("Regular", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.Regular;
					return true;
				}
				break;
			case 8:
				if (s.Equals("SemiBold", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.SemiBold;
					return true;
				}
				if (s.Equals("DemiBold", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.DemiBold;
					return true;
				}
				break;
			case 9:
				if (s.Equals("ExtraBold", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.ExtraBold;
					return true;
				}
				if (s.Equals("UltraBold", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.UltraBold;
					return true;
				}
				break;
			case 10:
				if (s.Equals("ExtraLight", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.ExtraLight;
					return true;
				}
				if (s.Equals("UltraLight", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.UltraLight;
					return true;
				}
				if (s.Equals("ExtraBlack", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.ExtraBlack;
					return true;
				}
				if (s.Equals("UltraBlack", StringComparison.OrdinalIgnoreCase))
				{
					fontWeight = FontWeights.UltraBlack;
					return true;
				}
				break;
			}
			int weightValue;
			if (int.TryParse(s, NumberStyles.Integer, provider, out weightValue))
			{
				fontWeight = FontWeight.FromOpenTypeWeight(weightValue);
				return true;
			}
			return false;
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x000B2BA4 File Offset: 0x000B11A4
		internal static bool FontWeightToString(int weight, out string convertedValue)
		{
			if (weight <= 500)
			{
				if (weight <= 200)
				{
					if (weight == 100)
					{
						convertedValue = "Thin";
						return true;
					}
					if (weight == 200)
					{
						convertedValue = "ExtraLight";
						return true;
					}
				}
				else
				{
					if (weight == 300)
					{
						convertedValue = "Light";
						return true;
					}
					if (weight == 400)
					{
						convertedValue = "Normal";
						return true;
					}
					if (weight == 500)
					{
						convertedValue = "Medium";
						return true;
					}
				}
			}
			else if (weight <= 700)
			{
				if (weight == 600)
				{
					convertedValue = "SemiBold";
					return true;
				}
				if (weight == 700)
				{
					convertedValue = "Bold";
					return true;
				}
			}
			else
			{
				if (weight == 800)
				{
					convertedValue = "ExtraBold";
					return true;
				}
				if (weight == 900)
				{
					convertedValue = "Black";
					return true;
				}
				if (weight == 950)
				{
					convertedValue = "ExtraBlack";
					return true;
				}
			}
			convertedValue = null;
			return false;
		}
	}
}
