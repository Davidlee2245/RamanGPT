using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Classification
{
	// Token: 0x020001AB RID: 427
	internal static class ClassificationFontUtils
	{
		// Token: 0x06000E75 RID: 3701 RVA: 0x00040DC8 File Offset: 0x0003EFC8
		public static void CopyTo(ResourceDictionary dict, TextFormattingRunProperties textProps)
		{
			dict.Clear();
			if (!textProps.TypefaceEmpty)
			{
				dict["Typeface"] = textProps.Typeface;
			}
			if (!textProps.CultureInfoEmpty)
			{
				dict["CultureInfo"] = textProps.CultureInfo;
			}
			if (!textProps.FontHintingEmSizeEmpty)
			{
				dict["FontHintingSize"] = textProps.FontHintingEmSize;
			}
			if (!textProps.FontRenderingEmSizeEmpty)
			{
				dict["FontRenderingSize"] = textProps.FontRenderingEmSize;
			}
			if (!textProps.BackgroundBrushEmpty)
			{
				dict["Background"] = textProps.BackgroundBrush;
				if (textProps.BackgroundBrush.Opacity < 1.0)
				{
					dict["BackgroundOpacity"] = textProps.BackgroundBrush.Opacity;
				}
			}
			if (!textProps.BackgroundOpacityEmpty)
			{
				dict["BackgroundOpacity"] = textProps.BackgroundOpacity;
			}
			if (!textProps.ForegroundBrushEmpty)
			{
				dict["Foreground"] = textProps.ForegroundBrush;
				if (textProps.ForegroundBrush.Opacity < 1.0)
				{
					dict["ForegroundOpacity"] = textProps.ForegroundBrush.Opacity;
				}
			}
			if (!textProps.ForegroundOpacityEmpty)
			{
				dict["ForegroundOpacity"] = textProps.ForegroundOpacity;
			}
			if (!textProps.BoldEmpty)
			{
				dict["IsBold"] = textProps.Bold;
			}
			if (!textProps.ItalicEmpty)
			{
				dict["IsItalic"] = textProps.Italic;
			}
			if (!textProps.TextDecorationsEmpty)
			{
				dict["TextDecorations"] = textProps.TextDecorations;
			}
			if (!textProps.TextEffectsEmpty)
			{
				dict["TextEffects"] = textProps.TextEffects;
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00040F88 File Offset: 0x0003F188
		public static void CopyTo(ResourceDictionary target, ResourceDictionary source)
		{
			target.Clear();
			foreach (object key in source.Keys)
			{
				target[key] = source[key];
			}
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x00040FEC File Offset: 0x0003F1EC
		public static TextFormattingRunProperties Create(ResourceDictionary dict)
		{
			Brush brush = ClassificationFontUtils.GetBrush(dict, "Foreground", "ForegroundColor", "ForegroundOpacity", null, SystemColors.WindowTextBrush);
			Brush background = ClassificationFontUtils.GetBrush(dict, "Background", "BackgroundColor", "BackgroundOpacity", new double?(0.8), null);
			Typeface typeface = ClassificationFontUtils.GetTypeface(dict);
			double? size = new double?((dict["FontRenderingSize"] as double?) ?? 16.0);
			double? hintingSize = dict["FontHintingSize"] as double?;
			TextDecorationCollection textDecorations = dict["TextDecorations"] as TextDecorationCollection;
			TextEffectCollection textEffects = dict["TextEffects"] as TextEffectCollection;
			CultureInfo cultureInfo = dict["CultureInfo"] as CultureInfo;
			TextFormattingRunProperties textRunProps = TextFormattingRunProperties.CreateTextFormattingRunProperties(brush, background, typeface, size, hintingSize, textDecorations, textEffects, cultureInfo);
			bool? isItalic = dict["IsItalic"] as bool?;
			if (isItalic != null)
			{
				textRunProps = textRunProps.SetItalic(isItalic.Value);
			}
			bool? isBold = dict["IsBold"] as bool?;
			if (isBold != null)
			{
				textRunProps = textRunProps.SetBold(isBold.Value);
			}
			if (brush == null)
			{
				double? num;
				double? opacity = num = (dict["ForegroundOpacity"] as double?);
				if (num != null)
				{
					textRunProps = textRunProps.SetForegroundOpacity(opacity.Value);
				}
			}
			if (background == null)
			{
				double? num;
				double? opacity = num = (dict["BackgroundOpacity"] as double?);
				if (num != null)
				{
					textRunProps = textRunProps.SetBackgroundOpacity(opacity.Value);
				}
			}
			return textRunProps;
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000411B0 File Offset: 0x0003F3B0
		private static Brush GetBrush(ResourceDictionary dict, string brushId, string colorId, string opacityId, double? defaultOpacity, Brush defaultBrush)
		{
			Brush brush = dict[brushId] as Brush;
			if (brush == null)
			{
				Color? color = dict[colorId] as Color?;
				if (color != null)
				{
					brush = new SolidColorBrush(color.Value);
				}
			}
			if (brush == null)
			{
				brush = defaultBrush;
			}
			if (brush == null)
			{
				return brush;
			}
			double? num = dict[opacityId] as double?;
			double? opacity = (num != null) ? num : defaultOpacity;
			if (opacity != null)
			{
				brush = brush.Clone();
				brush.Opacity = opacity.Value;
			}
			if (brush.CanFreeze)
			{
				brush.Freeze();
			}
			return brush;
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x00041250 File Offset: 0x0003F450
		private static Typeface GetTypeface(ResourceDictionary dict)
		{
			Typeface typeface = dict["Typeface"] as Typeface;
			if (typeface == null)
			{
				typeface = new Typeface(ClassificationFontUtils.defaultFontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal, ClassificationFontUtils.DefaultFallbackFontFamily);
			}
			bool? isBold = dict["IsBold"] as bool?;
			FontStyle fontStyle = (dict["IsItalic"] as bool?).GetValueOrDefault() ? FontStyles.Italic : FontStyles.Normal;
			FontWeight fontWeight = isBold.GetValueOrDefault() ? FontWeights.Bold : FontWeights.Normal;
			if (typeface.Style != fontStyle || typeface.Weight != fontWeight)
			{
				typeface = new Typeface(typeface.FontFamily, fontStyle, fontWeight, typeface.Stretch, ClassificationFontUtils.DefaultFallbackFontFamily);
			}
			return typeface;
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00041321 File Offset: 0x0003F521
		public static FontFamily DefaultFallbackFontFamily { get; } = new FontFamily("Global Monospace, Global User Interface");

		// Token: 0x06000E7B RID: 3707 RVA: 0x00041328 File Offset: 0x0003F528
		public static ResourceDictionary CreateResourceDictionary(ResourceDictionary dict, string[] propsToCopy)
		{
			ResourceDictionary res = new ResourceDictionary();
			foreach (string key in propsToCopy)
			{
				if (dict.Contains(key))
				{
					res[key] = dict[key];
				}
			}
			return res;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00041368 File Offset: 0x0003F568
		public static void Merge(ResourceDictionary lowPrioSource, ResourceDictionary hiPrioDest)
		{
			foreach (object key in lowPrioSource.Keys)
			{
				if (!hiPrioDest.Contains(key))
				{
					hiPrioDest[key] = lowPrioSource[key];
				}
			}
		}

		// Token: 0x04000511 RID: 1297
		private static readonly FontFamily defaultFontFamily = new FontFamily("Consolas");
	}
}
