using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x02000116 RID: 278
	internal static class Parsers
	{
		// Token: 0x06000DDC RID: 3548 RVA: 0x000A577C File Offset: 0x000A3D7C
		private static int ParseHexChar(char c)
		{
			if (c >= '0' && c <= '9')
			{
				return (int)(c - '0');
			}
			if (c >= 'a' && c <= 'f')
			{
				return (int)(c - 'a' + '\n');
			}
			if (c >= 'A' && c <= 'F')
			{
				return (int)(c - 'A' + '\n');
			}
			throw new FormatException(SR.Get("Parsers_IllegalToken"));
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x000A57D0 File Offset: 0x000A3DD0
		private static Color ParseHexColor(string trimmedColor)
		{
			int num = 255;
			int num2;
			int num3;
			int num4;
			if (trimmedColor.Length > 7)
			{
				num = Parsers.ParseHexChar(trimmedColor[1]) * 16 + Parsers.ParseHexChar(trimmedColor[2]);
				num2 = Parsers.ParseHexChar(trimmedColor[3]) * 16 + Parsers.ParseHexChar(trimmedColor[4]);
				num3 = Parsers.ParseHexChar(trimmedColor[5]) * 16 + Parsers.ParseHexChar(trimmedColor[6]);
				num4 = Parsers.ParseHexChar(trimmedColor[7]) * 16 + Parsers.ParseHexChar(trimmedColor[8]);
			}
			else if (trimmedColor.Length > 5)
			{
				num2 = Parsers.ParseHexChar(trimmedColor[1]) * 16 + Parsers.ParseHexChar(trimmedColor[2]);
				num3 = Parsers.ParseHexChar(trimmedColor[3]) * 16 + Parsers.ParseHexChar(trimmedColor[4]);
				num4 = Parsers.ParseHexChar(trimmedColor[5]) * 16 + Parsers.ParseHexChar(trimmedColor[6]);
			}
			else if (trimmedColor.Length > 4)
			{
				num = Parsers.ParseHexChar(trimmedColor[1]);
				num += num * 16;
				num2 = Parsers.ParseHexChar(trimmedColor[2]);
				num2 += num2 * 16;
				num3 = Parsers.ParseHexChar(trimmedColor[3]);
				num3 += num3 * 16;
				num4 = Parsers.ParseHexChar(trimmedColor[4]);
				num4 += num4 * 16;
			}
			else
			{
				num2 = Parsers.ParseHexChar(trimmedColor[1]);
				num2 += num2 * 16;
				num3 = Parsers.ParseHexChar(trimmedColor[2]);
				num3 += num3 * 16;
				num4 = Parsers.ParseHexChar(trimmedColor[3]);
				num4 += num4 * 16;
			}
			return Color.FromArgb((byte)num, (byte)num2, (byte)num3, (byte)num4);
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x000A5970 File Offset: 0x000A3F70
		private static Color ParseContextColor(string trimmedColor, IFormatProvider formatProvider, ITypeDescriptorContext context)
		{
			if (!trimmedColor.StartsWith("ContextColor ", StringComparison.OrdinalIgnoreCase))
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			string text = trimmedColor.Substring("ContextColor ".Length);
			text = text.Trim();
			string[] array = text.Split(new char[]
			{
				' '
			});
			if (array.GetLength(0) < 2)
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			text = text.Substring(array[0].Length);
			TokenizerHelper tokenizerHelper = new TokenizerHelper(text, formatProvider);
			int length = text.Split(new char[]
			{
				',',
				' '
			}, StringSplitOptions.RemoveEmptyEntries).GetLength(0);
			float a = Convert.ToSingle(tokenizerHelper.NextTokenRequired(), formatProvider);
			float[] array2 = new float[length - 1];
			for (int i = 0; i < length - 1; i++)
			{
				array2[i] = Convert.ToSingle(tokenizerHelper.NextTokenRequired(), formatProvider);
			}
			string inputString = array[0];
			UriHolder uriFromUriContext = TypeConverterHelper.GetUriFromUriContext(context, inputString);
			Uri profileUri;
			if (uriFromUriContext.BaseUri != null)
			{
				profileUri = new Uri(uriFromUriContext.BaseUri, uriFromUriContext.OriginalUri);
			}
			else
			{
				profileUri = uriFromUriContext.OriginalUri;
			}
			Color result = Color.FromAValues(a, array2, profileUri);
			if (result.ColorContext.NumChannels != array2.Length)
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return result;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x000A5AC0 File Offset: 0x000A40C0
		private static Color ParseScRgbColor(string trimmedColor, IFormatProvider formatProvider)
		{
			if (!trimmedColor.StartsWith("sc#", StringComparison.Ordinal))
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			TokenizerHelper tokenizerHelper = new TokenizerHelper(trimmedColor.Substring(3, trimmedColor.Length - 3), formatProvider);
			float[] array = new float[4];
			for (int i = 0; i < 3; i++)
			{
				array[i] = Convert.ToSingle(tokenizerHelper.NextTokenRequired(), formatProvider);
			}
			if (!tokenizerHelper.NextToken())
			{
				return Color.FromScRgb(1f, array[0], array[1], array[2]);
			}
			array[3] = Convert.ToSingle(tokenizerHelper.GetCurrentToken(), formatProvider);
			if (tokenizerHelper.NextToken())
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return Color.FromScRgb(array[0], array[1], array[2], array[3]);
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x000A5B77 File Offset: 0x000A4177
		internal static Color ParseColor(string color, IFormatProvider formatProvider)
		{
			return Parsers.ParseColor(color, formatProvider, null);
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x000A5B84 File Offset: 0x000A4184
		internal static Color ParseColor(string color, IFormatProvider formatProvider, ITypeDescriptorContext context)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			string text = KnownColors.MatchColor(color, out flag, out flag2, out flag3, out flag4);
			if (!flag && !flag2 && !flag4 && !flag3)
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			if (flag2)
			{
				return Parsers.ParseHexColor(text);
			}
			if (flag3)
			{
				return Parsers.ParseContextColor(text, formatProvider, context);
			}
			if (flag4)
			{
				return Parsers.ParseScRgbColor(text, formatProvider);
			}
			KnownColor knownColor = KnownColors.ColorStringToKnownColor(text);
			if (knownColor == KnownColor.UnknownColor)
			{
				throw new FormatException(SR.Get("Parsers_IllegalToken"));
			}
			return Color.FromUInt32((uint)knownColor);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x000A5C04 File Offset: 0x000A4204
		internal static Brush ParseBrush(string brush, IFormatProvider formatProvider, ITypeDescriptorContext context)
		{
			bool flag;
			bool flag2;
			bool flag3;
			bool flag4;
			string text = KnownColors.MatchColor(brush, out flag, out flag2, out flag3, out flag4);
			if (text.Length == 0)
			{
				throw new FormatException(SR.Get("Parser_Empty"));
			}
			if (flag2)
			{
				return new SolidColorBrush(Parsers.ParseHexColor(text));
			}
			if (flag3)
			{
				return new SolidColorBrush(Parsers.ParseContextColor(text, formatProvider, context));
			}
			if (flag4)
			{
				return new SolidColorBrush(Parsers.ParseScRgbColor(text, formatProvider));
			}
			if (flag)
			{
				SolidColorBrush solidColorBrush = KnownColors.ColorStringToKnownBrush(text);
				if (solidColorBrush != null)
				{
					return solidColorBrush;
				}
			}
			throw new FormatException(SR.Get("Parsers_IllegalToken"));
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x000A5C8F File Offset: 0x000A428F
		internal static Transform ParseTransform(string transformString, IFormatProvider formatProvider)
		{
			return new MatrixTransform(Matrix.Parse(transformString));
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x000A5C9C File Offset: 0x000A429C
		internal static PathFigureCollection ParsePathFigureCollection(string pathString, IFormatProvider formatProvider)
		{
			PathStreamGeometryContext pathStreamGeometryContext = new PathStreamGeometryContext();
			new AbbreviatedGeometryParser().ParseToGeometryContext(pathStreamGeometryContext, pathString, 0);
			return pathStreamGeometryContext.GetPathGeometry().Figures;
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x000A5CC8 File Offset: 0x000A42C8
		internal static object DeserializeStreamGeometry(BinaryReader reader)
		{
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				ParserStreamGeometryContext.Deserialize(reader, streamGeometryContext, streamGeometry);
			}
			streamGeometry.Freeze();
			return streamGeometry;
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x000A5D10 File Offset: 0x000A4310
		internal static void PathMinilanguageToBinary(BinaryWriter bw, string stringValue)
		{
			ParserStreamGeometryContext parserStreamGeometryContext = new ParserStreamGeometryContext(bw);
			FillRule fillRule = FillRule.EvenOdd;
			Parsers.ParseStringToStreamGeometryContext(parserStreamGeometryContext, stringValue, TypeConverterHelper.InvariantEnglishUS, ref fillRule);
			parserStreamGeometryContext.SetFillRule(fillRule);
			parserStreamGeometryContext.MarkEOF();
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x000A5D40 File Offset: 0x000A4340
		internal static Geometry ParseGeometry(string pathString, IFormatProvider formatProvider)
		{
			FillRule fillRule = FillRule.EvenOdd;
			StreamGeometry streamGeometry = new StreamGeometry();
			Parsers.ParseStringToStreamGeometryContext(streamGeometry.Open(), pathString, formatProvider, ref fillRule);
			streamGeometry.FillRule = fillRule;
			streamGeometry.Freeze();
			return streamGeometry;
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x000A5D70 File Offset: 0x000A4370
		private static void ParseStringToStreamGeometryContext(StreamGeometryContext context, string pathString, IFormatProvider formatProvider, ref FillRule fillRule)
		{
			try
			{
				if (pathString != null)
				{
					int num = 0;
					while (num < pathString.Length && char.IsWhiteSpace(pathString, num))
					{
						num++;
					}
					if (num < pathString.Length && pathString[num] == 'F')
					{
						num++;
						while (num < pathString.Length && char.IsWhiteSpace(pathString, num))
						{
							num++;
						}
						if (num == pathString.Length || (pathString[num] != '0' && pathString[num] != '1'))
						{
							throw new FormatException(SR.Get("Parsers_IllegalToken"));
						}
						fillRule = ((pathString[num] == '0') ? FillRule.EvenOdd : FillRule.Nonzero);
						num++;
					}
					new AbbreviatedGeometryParser().ParseToGeometryContext(context, pathString, num);
				}
			}
			finally
			{
				if (context != null)
				{
					((IDisposable)context).Dispose();
				}
			}
		}

		// Token: 0x04000A4A RID: 2634
		private const int s_zeroChar = 48;

		// Token: 0x04000A4B RID: 2635
		private const int s_aLower = 97;

		// Token: 0x04000A4C RID: 2636
		private const int s_aUpper = 65;

		// Token: 0x04000A4D RID: 2637
		internal const string s_ContextColor = "ContextColor ";

		// Token: 0x04000A4E RID: 2638
		internal const string s_ContextColorNoSpace = "ContextColor";
	}
}
