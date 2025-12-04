using System;
using System.Globalization;
using System.Text;
using System.Windows.Markup;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020002BC RID: 700
	public class CharacterMetrics
	{
		// Token: 0x06001E1A RID: 7706 RVA: 0x00084533 File Offset: 0x00082B33
		public CharacterMetrics()
		{
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x000E32E2 File Offset: 0x000E18E2
		public CharacterMetrics(string metrics)
		{
			if (metrics == null)
			{
				throw new ArgumentNullException("metrics");
			}
			this.Metrics = metrics;
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000E3300 File Offset: 0x000E1900
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x000E33A0 File Offset: 0x000E19A0
		public string Metrics
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(this._blackBoxWidth.ToString(TypeConverterHelper.InvariantEnglishUS));
				stringBuilder.Append(',');
				stringBuilder.Append(this._blackBoxHeight.ToString(TypeConverterHelper.InvariantEnglishUS));
				int num = 1;
				CharacterMetrics.AppendField(this._baseline, CharacterMetrics.FieldIndex.Baseline, ref num, stringBuilder);
				CharacterMetrics.AppendField(this._leftSideBearing, CharacterMetrics.FieldIndex.LeftSideBearing, ref num, stringBuilder);
				CharacterMetrics.AppendField(this._rightSideBearing, CharacterMetrics.FieldIndex.RightSideBearing, ref num, stringBuilder);
				CharacterMetrics.AppendField(this._topSideBearing, CharacterMetrics.FieldIndex.TopSideBearing, ref num, stringBuilder);
				CharacterMetrics.AppendField(this._bottomSideBearing, CharacterMetrics.FieldIndex.BottomSideBearing, ref num, stringBuilder);
				return stringBuilder.ToString();
			}
			set
			{
				double[] array = CharacterMetrics.ParseMetrics(value);
				CompositeFontParser.VerifyNonNegativeMultiplierOfEm("BlackBoxWidth", ref array[0]);
				CompositeFontParser.VerifyNonNegativeMultiplierOfEm("BlackBoxHeight", ref array[1]);
				CompositeFontParser.VerifyMultiplierOfEm("Baseline", ref array[2]);
				CompositeFontParser.VerifyMultiplierOfEm("LeftSideBearing", ref array[3]);
				CompositeFontParser.VerifyMultiplierOfEm("RightSideBearing", ref array[4]);
				CompositeFontParser.VerifyMultiplierOfEm("TopSideBearing", ref array[5]);
				CompositeFontParser.VerifyMultiplierOfEm("BottomSideBearing", ref array[6]);
				if (array[0] + array[3] + array[4] < 0.0)
				{
					throw new ArgumentException(SR.Get("CharacterMetrics_NegativeHorizontalAdvance"));
				}
				if (array[1] + array[5] + array[6] < 0.0)
				{
					throw new ArgumentException(SR.Get("CharacterMetrics_NegativeVerticalAdvance"));
				}
				this._blackBoxWidth = array[0];
				this._blackBoxHeight = array[1];
				this._baseline = array[2];
				this._leftSideBearing = array[3];
				this._rightSideBearing = array[4];
				this._topSideBearing = array[5];
				this._bottomSideBearing = array[6];
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x000E34B6 File Offset: 0x000E1AB6
		private static void AppendField(double value, CharacterMetrics.FieldIndex fieldIndex, ref int lastIndex, StringBuilder s)
		{
			if (value != 0.0)
			{
				s.Append(',', fieldIndex - (CharacterMetrics.FieldIndex)lastIndex);
				lastIndex = (int)fieldIndex;
				s.Append(value.ToString(TypeConverterHelper.InvariantEnglishUS));
			}
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x000E34E8 File Offset: 0x000E1AE8
		private static double[] ParseMetrics(string s)
		{
			double[] array = new double[7];
			int num = 0;
			int num2 = 0;
			string text;
			for (;;)
			{
				if (num >= s.Length || s[num] != ' ')
				{
					int num3 = num;
					while (num3 < s.Length && s[num3] != ',')
					{
						num3++;
					}
					int num4 = num3;
					while (num4 > num && s[num4 - 1] == ' ')
					{
						num4--;
					}
					if (num4 > num)
					{
						text = s.Substring(num, num4 - num);
						if (!double.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, TypeConverterHelper.InvariantEnglishUS, out array[num2]))
						{
							break;
						}
					}
					else if (num2 < 2)
					{
						goto Block_6;
					}
					num2++;
					if (num3 >= s.Length)
					{
						goto IL_E9;
					}
					if (num2 == 7)
					{
						goto Block_8;
					}
					num = num3 + 1;
				}
				else
				{
					num++;
				}
			}
			throw new ArgumentException(SR.Get("CannotConvertStringToType", new object[]
			{
				text,
				"double"
			}));
			Block_6:
			throw new ArgumentException(SR.Get("CharacterMetrics_MissingRequiredField"));
			Block_8:
			throw new ArgumentException(SR.Get("CharacterMetrics_TooManyFields"));
			IL_E9:
			if (num2 < 2)
			{
				throw new ArgumentException(SR.Get("CharacterMetrics_MissingRequiredField"));
			}
			return array;
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x000E35F3 File Offset: 0x000E1BF3
		public double BlackBoxWidth
		{
			get
			{
				return this._blackBoxWidth;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000E35FB File Offset: 0x000E1BFB
		public double BlackBoxHeight
		{
			get
			{
				return this._blackBoxHeight;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x000E3603 File Offset: 0x000E1C03
		public double Baseline
		{
			get
			{
				return this._baseline;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x000E360B File Offset: 0x000E1C0B
		public double LeftSideBearing
		{
			get
			{
				return this._leftSideBearing;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001E24 RID: 7716 RVA: 0x000E3613 File Offset: 0x000E1C13
		public double RightSideBearing
		{
			get
			{
				return this._rightSideBearing;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001E25 RID: 7717 RVA: 0x000E361B File Offset: 0x000E1C1B
		public double TopSideBearing
		{
			get
			{
				return this._topSideBearing;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x000E3623 File Offset: 0x000E1C23
		public double BottomSideBearing
		{
			get
			{
				return this._bottomSideBearing;
			}
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x000E362C File Offset: 0x000E1C2C
		public override bool Equals(object obj)
		{
			CharacterMetrics characterMetrics = obj as CharacterMetrics;
			return characterMetrics != null && characterMetrics._blackBoxWidth == this._blackBoxWidth && characterMetrics._blackBoxHeight == this._blackBoxHeight && characterMetrics._leftSideBearing == this._leftSideBearing && characterMetrics._rightSideBearing == this._rightSideBearing && characterMetrics._topSideBearing == this._topSideBearing && characterMetrics._bottomSideBearing == this._bottomSideBearing;
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x000E369C File Offset: 0x000E1C9C
		public override int GetHashCode()
		{
			return ((((((int)(this._blackBoxWidth * 300.0) * 101 + (int)(this._blackBoxHeight * 300.0)) * 101 + (int)(this._baseline * 300.0)) * 101 + (int)(this._leftSideBearing * 300.0)) * 101 + (int)(this._rightSideBearing * 300.0)) * 101 + (int)(this._topSideBearing * 300.0)) * 101 + (int)(this._bottomSideBearing * 300.0);
		}

		// Token: 0x0400144F RID: 5199
		private double _blackBoxWidth;

		// Token: 0x04001450 RID: 5200
		private double _blackBoxHeight;

		// Token: 0x04001451 RID: 5201
		private double _baseline;

		// Token: 0x04001452 RID: 5202
		private double _leftSideBearing;

		// Token: 0x04001453 RID: 5203
		private double _rightSideBearing;

		// Token: 0x04001454 RID: 5204
		private double _topSideBearing;

		// Token: 0x04001455 RID: 5205
		private double _bottomSideBearing;

		// Token: 0x04001456 RID: 5206
		private const int NumFields = 7;

		// Token: 0x04001457 RID: 5207
		private const int NumRequiredFields = 2;

		// Token: 0x04001458 RID: 5208
		private const int HashMultiplier = 101;

		// Token: 0x02000605 RID: 1541
		private enum FieldIndex
		{
			// Token: 0x040027C2 RID: 10178
			BlackBoxWidth,
			// Token: 0x040027C3 RID: 10179
			BlackBoxHeight,
			// Token: 0x040027C4 RID: 10180
			Baseline,
			// Token: 0x040027C5 RID: 10181
			LeftSideBearing,
			// Token: 0x040027C6 RID: 10182
			RightSideBearing,
			// Token: 0x040027C7 RID: 10183
			TopSideBearing,
			// Token: 0x040027C8 RID: 10184
			BottomSideBearing
		}
	}
}
