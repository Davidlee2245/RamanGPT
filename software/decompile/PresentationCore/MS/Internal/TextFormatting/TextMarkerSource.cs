using System;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x020002A9 RID: 681
	internal sealed class TextMarkerSource : TextSource
	{
		// Token: 0x06001D8D RID: 7565 RVA: 0x000E0E68 File Offset: 0x000DF468
		internal TextMarkerSource(TextParagraphProperties textParagraphProperties, TextMarkerStyle markerStyle, int autoNumberingIndex)
		{
			this._textParagraphProperties = textParagraphProperties;
			TextRunProperties defaultTextRunProperties = this._textParagraphProperties.DefaultTextRunProperties;
			base.PixelsPerDip = defaultTextRunProperties.PixelsPerDip;
			string text = null;
			if (TextMarkerSource.IsKnownSymbolMarkerStyle(markerStyle))
			{
				switch (markerStyle)
				{
				case TextMarkerStyle.Disc:
					text = "\u009f";
					break;
				case TextMarkerStyle.Circle:
					text = "¡";
					break;
				case TextMarkerStyle.Square:
					text = "q";
					break;
				case TextMarkerStyle.Box:
					text = "§";
					break;
				}
				Typeface typeface = defaultTextRunProperties.Typeface;
				this._textRunProperties = new GenericTextRunProperties(new Typeface(new FontFamily("Wingdings"), typeface.Style, typeface.Weight, typeface.Stretch), defaultTextRunProperties.FontRenderingEmSize, defaultTextRunProperties.FontHintingEmSize, base.PixelsPerDip, defaultTextRunProperties.TextDecorations, defaultTextRunProperties.ForegroundBrush, defaultTextRunProperties.BackgroundBrush, defaultTextRunProperties.BaselineAlignment, CultureMapper.GetSpecificCulture(defaultTextRunProperties.CultureInfo), null);
			}
			else if (TextMarkerSource.IsKnownIndexMarkerStyle(markerStyle))
			{
				this._textRunProperties = defaultTextRunProperties;
				switch (markerStyle)
				{
				case TextMarkerStyle.LowerRoman:
					text = TextMarkerSource.ConvertNumberToRomanString(autoNumberingIndex, false);
					break;
				case TextMarkerStyle.UpperRoman:
					text = TextMarkerSource.ConvertNumberToRomanString(autoNumberingIndex, true);
					break;
				case TextMarkerStyle.LowerLatin:
					this._characterArray = TextMarkerSource.ConvertNumberToString(autoNumberingIndex, true, "abcdefghijklmnopqrstuvwxyz");
					break;
				case TextMarkerStyle.UpperLatin:
					this._characterArray = TextMarkerSource.ConvertNumberToString(autoNumberingIndex, true, "ABCDEFGHIJKLMNOPQRSTUVWXYZ");
					break;
				case TextMarkerStyle.Decimal:
					this._characterArray = TextMarkerSource.ConvertNumberToString(autoNumberingIndex, false, "0123456789");
					break;
				}
			}
			if (text != null)
			{
				this._characterArray = text.ToCharArray();
			}
		}

		// Token: 0x06001D8E RID: 7566 RVA: 0x000E0FD8 File Offset: 0x000DF5D8
		public override TextRun GetTextRun(int textSourceCharacterIndex)
		{
			if (textSourceCharacterIndex < this._characterArray.Length)
			{
				this._textRunProperties.PixelsPerDip = base.PixelsPerDip;
				return new TextCharacters(this._characterArray, textSourceCharacterIndex, this._characterArray.Length - textSourceCharacterIndex, this._textRunProperties);
			}
			return new TextEndOfParagraph(1);
		}

		// Token: 0x06001D8F RID: 7567 RVA: 0x000E1024 File Offset: 0x000DF624
		public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
		{
			CharacterBufferRange empty = CharacterBufferRange.Empty;
			if (textSourceCharacterIndexLimit > 0)
			{
				empty = new CharacterBufferRange(new CharacterBufferReference(this._characterArray, 0), Math.Min(this._characterArray.Length, textSourceCharacterIndexLimit));
			}
			return new TextSpan<CultureSpecificCharacterBufferRange>(textSourceCharacterIndexLimit, new CultureSpecificCharacterBufferRange(CultureMapper.GetSpecificCulture(this._textRunProperties.CultureInfo), empty));
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x00087AF7 File Offset: 0x000860F7
		public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001D91 RID: 7569 RVA: 0x000E1078 File Offset: 0x000DF678
		private static char[] ConvertNumberToString(int number, bool oneBased, string numericSymbols)
		{
			if (oneBased)
			{
				number--;
			}
			int length = numericSymbols.Length;
			char[] array;
			if (number < length)
			{
				array = new char[]
				{
					numericSymbols[number],
					'.'
				};
			}
			else
			{
				int num = oneBased ? 1 : 0;
				int num2 = 1;
				long num3 = (long)length;
				long num4 = (long)length;
				while ((long)number >= num3)
				{
					num4 *= (long)length;
					num3 = num4 + num3 * (long)num;
					num2++;
				}
				array = new char[num2 + 1];
				array[num2] = '.';
				for (int i = num2 - 1; i >= 0; i--)
				{
					array[i] = numericSymbols[number % length];
					number = number / length - num;
				}
			}
			return array;
		}

		// Token: 0x06001D92 RID: 7570 RVA: 0x000E1114 File Offset: 0x000DF714
		private static string ConvertNumberToRomanString(int number, bool uppercase)
		{
			if (number > 3999)
			{
				return number.ToString(CultureInfo.InvariantCulture);
			}
			StringBuilder stringBuilder = new StringBuilder();
			TextMarkerSource.AddRomanNumeric(stringBuilder, number / 1000, TextMarkerSource.RomanNumerics[uppercase ? 1 : 0][0]);
			number %= 1000;
			TextMarkerSource.AddRomanNumeric(stringBuilder, number / 100, TextMarkerSource.RomanNumerics[uppercase ? 1 : 0][1]);
			number %= 100;
			TextMarkerSource.AddRomanNumeric(stringBuilder, number / 10, TextMarkerSource.RomanNumerics[uppercase ? 1 : 0][2]);
			number %= 10;
			TextMarkerSource.AddRomanNumeric(stringBuilder, number, TextMarkerSource.RomanNumerics[uppercase ? 1 : 0][3]);
			stringBuilder.Append('.');
			return stringBuilder.ToString();
		}

		// Token: 0x06001D93 RID: 7571 RVA: 0x000E11C4 File Offset: 0x000DF7C4
		private static void AddRomanNumeric(StringBuilder builder, int number, string oneFiveTen)
		{
			if (number >= 1 && number <= 9)
			{
				if (number == 4 || number == 9)
				{
					builder.Append(oneFiveTen[0]);
				}
				if (number == 9)
				{
					builder.Append(oneFiveTen[2]);
					return;
				}
				if (number >= 4)
				{
					builder.Append(oneFiveTen[1]);
				}
				int num = number % 5;
				while (num > 0 && num < 4)
				{
					builder.Append(oneFiveTen[0]);
					num--;
				}
			}
		}

		// Token: 0x06001D94 RID: 7572 RVA: 0x000E1237 File Offset: 0x000DF837
		internal static bool IsKnownSymbolMarkerStyle(TextMarkerStyle markerStyle)
		{
			return markerStyle == TextMarkerStyle.Disc || markerStyle == TextMarkerStyle.Circle || markerStyle == TextMarkerStyle.Square || markerStyle == TextMarkerStyle.Box;
		}

		// Token: 0x06001D95 RID: 7573 RVA: 0x000E124B File Offset: 0x000DF84B
		internal static bool IsKnownIndexMarkerStyle(TextMarkerStyle markerStyle)
		{
			return markerStyle == TextMarkerStyle.Decimal || markerStyle == TextMarkerStyle.LowerLatin || markerStyle == TextMarkerStyle.UpperLatin || markerStyle == TextMarkerStyle.LowerRoman || markerStyle == TextMarkerStyle.UpperRoman;
		}

		// Token: 0x040013D2 RID: 5074
		private char[] _characterArray;

		// Token: 0x040013D3 RID: 5075
		private TextRunProperties _textRunProperties;

		// Token: 0x040013D4 RID: 5076
		private TextParagraphProperties _textParagraphProperties;

		// Token: 0x040013D5 RID: 5077
		private const char NumberSuffix = '.';

		// Token: 0x040013D6 RID: 5078
		private const string DecimalNumerics = "0123456789";

		// Token: 0x040013D7 RID: 5079
		private const string LowerLatinNumerics = "abcdefghijklmnopqrstuvwxyz";

		// Token: 0x040013D8 RID: 5080
		private const string UpperLatinNumerics = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

		// Token: 0x040013D9 RID: 5081
		private static string[][] RomanNumerics = new string[][]
		{
			new string[]
			{
				"m??",
				"cdm",
				"xlc",
				"ivx"
			},
			new string[]
			{
				"M??",
				"CDM",
				"XLC",
				"IVX"
			}
		};
	}
}
