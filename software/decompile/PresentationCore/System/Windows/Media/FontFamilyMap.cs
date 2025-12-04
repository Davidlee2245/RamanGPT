using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Markup;
using MS.Internal.FontFace;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000138 RID: 312
	public class FontFamilyMap
	{
		// Token: 0x06001009 RID: 4105 RVA: 0x000AF4B2 File Offset: 0x000ADAB2
		public FontFamilyMap() : this(0, 1114111, null, null, 1.0)
		{
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x000AF4CC File Offset: 0x000ADACC
		internal FontFamilyMap(int firstChar, int lastChar, XmlLanguage language, string targetFamilyName, double scaleInEm)
		{
			if (firstChar == 0 && lastChar == 1114111)
			{
				this._ranges = FontFamilyMap._defaultRanges;
			}
			else
			{
				this._ranges = new FontFamilyMap.Range[]
				{
					new FontFamilyMap.Range(firstChar, lastChar)
				};
			}
			this._language = language;
			this._scaleInEm = scaleInEm;
			this._targetFamilyName = targetFamilyName;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x000AF540 File Offset: 0x000ADB40
		// (set) Token: 0x0600100B RID: 4107 RVA: 0x000AF524 File Offset: 0x000ADB24
		[DesignerSerializationOptions(DesignerSerializationOptions.SerializeAsAttribute)]
		public string Unicode
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < this._ranges.Length; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.AppendFormat(NumberFormatInfo.InvariantInfo, "{0:x4}-{1:x4}", this._ranges[i].First, this._ranges[i].Last);
				}
				return stringBuilder.ToString();
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._ranges = FontFamilyMap.ParseUnicodeRanges(value);
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x000AF5AD File Offset: 0x000ADBAD
		// (set) Token: 0x0600100E RID: 4110 RVA: 0x000AF5B5 File Offset: 0x000ADBB5
		[DesignerSerializationOptions(DesignerSerializationOptions.SerializeAsAttribute)]
		public string Target
		{
			get
			{
				return this._targetFamilyName;
			}
			set
			{
				this._targetFamilyName = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x000AF5BE File Offset: 0x000ADBBE
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x000AF5C6 File Offset: 0x000ADBC6
		public double Scale
		{
			get
			{
				return this._scaleInEm;
			}
			set
			{
				CompositeFontParser.VerifyPositiveMultiplierOfEm("Scale", ref value);
				this._scaleInEm = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x000AF5DB File Offset: 0x000ADBDB
		// (set) Token: 0x06001012 RID: 4114 RVA: 0x000AF5E3 File Offset: 0x000ADBE3
		public XmlLanguage Language
		{
			get
			{
				return this._language;
			}
			set
			{
				this._language = ((value == XmlLanguage.Empty) ? null : value);
				this._language = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x000AF5FE File Offset: 0x000ADBFE
		internal bool IsSimpleFamilyMap
		{
			get
			{
				return this._language == null && this._scaleInEm == 1.0 && this._ranges == FontFamilyMap._defaultRanges;
			}
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x000AF628 File Offset: 0x000ADC28
		internal static bool MatchLanguage(XmlLanguage familyMapLanguage, XmlLanguage language)
		{
			return familyMapLanguage == null || (language != null && familyMapLanguage.RangeIncludes(language));
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x000AF63B File Offset: 0x000ADC3B
		internal static bool MatchCulture(XmlLanguage familyMapLanguage, CultureInfo culture)
		{
			return familyMapLanguage == null || (culture != null && familyMapLanguage.RangeIncludes(culture));
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x000AF64E File Offset: 0x000ADC4E
		internal FontFamilyMap.Range[] Ranges
		{
			get
			{
				return this._ranges;
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x000AF656 File Offset: 0x000ADC56
		private static void ThrowInvalidUnicodeRange()
		{
			throw new FormatException(SR.Get("CompositeFontInvalidUnicodeRange"));
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x000AF668 File Offset: 0x000ADC68
		private static FontFamilyMap.Range[] ParseUnicodeRanges(string unicodeRanges)
		{
			List<FontFamilyMap.Range> list = new List<FontFamilyMap.Range>(3);
			for (int i = 0; i < unicodeRanges.Length; i++)
			{
				int num;
				if (!FontFamilyMap.ParseHexNumber(unicodeRanges, ref i, out num))
				{
					FontFamilyMap.ThrowInvalidUnicodeRange();
				}
				int num2 = num;
				if (i < unicodeRanges.Length)
				{
					if (unicodeRanges[i] == '?')
					{
						do
						{
							num *= 16;
							num2 = num2 * 16 + 15;
							i++;
							if (i >= unicodeRanges.Length || unicodeRanges[i] != '?')
							{
								break;
							}
						}
						while (num2 <= 1114111);
					}
					else if (unicodeRanges[i] == '-')
					{
						i++;
						if (!FontFamilyMap.ParseHexNumber(unicodeRanges, ref i, out num2))
						{
							FontFamilyMap.ThrowInvalidUnicodeRange();
						}
					}
				}
				if (num > num2 || num2 > 1114111 || (i < unicodeRanges.Length && unicodeRanges[i] != ','))
				{
					FontFamilyMap.ThrowInvalidUnicodeRange();
				}
				list.Add(new FontFamilyMap.Range(num, num2));
			}
			return list.ToArray();
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x000AF744 File Offset: 0x000ADD44
		internal static bool ParseHexNumber(string numString, ref int index, out int number)
		{
			while (index < numString.Length && numString[index] == ' ')
			{
				index++;
			}
			int num = index;
			number = 0;
			while (index < numString.Length)
			{
				int num2 = (int)numString[index];
				if (num2 >= 48 && num2 <= 57)
				{
					number = number * 16 + (num2 - 48);
					index++;
				}
				else
				{
					num2 |= 32;
					if (num2 < 97 || num2 > 102)
					{
						break;
					}
					number = number * 16 + (num2 - 87);
					index++;
				}
			}
			bool result = index > num;
			while (index < numString.Length && numString[index] == ' ')
			{
				index++;
			}
			return result;
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x000AF7F0 File Offset: 0x000ADDF0
		internal bool InRange(int ch)
		{
			for (int i = 0; i < this._ranges.Length; i++)
			{
				if (this._ranges[i].InRange(ch))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000B72 RID: 2930
		private FontFamilyMap.Range[] _ranges;

		// Token: 0x04000B73 RID: 2931
		private XmlLanguage _language;

		// Token: 0x04000B74 RID: 2932
		private double _scaleInEm;

		// Token: 0x04000B75 RID: 2933
		private string _targetFamilyName;

		// Token: 0x04000B76 RID: 2934
		internal const int LastUnicodeScalar = 1114111;

		// Token: 0x04000B77 RID: 2935
		private static readonly FontFamilyMap.Range[] _defaultRanges = new FontFamilyMap.Range[]
		{
			new FontFamilyMap.Range(0, 1114111)
		};

		// Token: 0x04000B78 RID: 2936
		internal static readonly FontFamilyMap Default = new FontFamilyMap(0, 1114111, null, null, 1.0);

		// Token: 0x02000638 RID: 1592
		internal class Range
		{
			// Token: 0x06003F74 RID: 16244 RVA: 0x0015F19D File Offset: 0x0015D79D
			internal Range(int first, int last)
			{
				this._first = first;
				this._delta = (uint)(last - this._first);
			}

			// Token: 0x06003F75 RID: 16245 RVA: 0x0015F1BA File Offset: 0x0015D7BA
			internal bool InRange(int ch)
			{
				return ch - this._first <= (int)this._delta;
			}

			// Token: 0x17000DD4 RID: 3540
			// (get) Token: 0x06003F76 RID: 16246 RVA: 0x0015F1CF File Offset: 0x0015D7CF
			internal int First
			{
				get
				{
					return this._first;
				}
			}

			// Token: 0x17000DD5 RID: 3541
			// (get) Token: 0x06003F77 RID: 16247 RVA: 0x0015F1D7 File Offset: 0x0015D7D7
			internal int Last
			{
				get
				{
					return this._first + (int)this._delta;
				}
			}

			// Token: 0x17000DD6 RID: 3542
			// (get) Token: 0x06003F78 RID: 16248 RVA: 0x0015F1E6 File Offset: 0x0015D7E6
			internal uint Delta
			{
				get
				{
					return this._delta;
				}
			}

			// Token: 0x0400289F RID: 10399
			private int _first;

			// Token: 0x040028A0 RID: 10400
			private uint _delta;
		}
	}
}
