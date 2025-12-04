using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.DnSpy.Text.WPF;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Controls
{
	// Token: 0x020006C9 RID: 1737
	internal static class TextElementFactory
	{
		// Token: 0x0600348C RID: 13452 RVA: 0x000D264C File Offset: 0x000D084C
		private static string ToString(string s, bool filterOutNewLines)
		{
			if (!filterOutNewLines)
			{
				return s;
			}
			if (s.IndexOfAny(LineConstants.newLineChars) < 0)
			{
				return s;
			}
			StringBuilder sb = new StringBuilder(s.Length);
			foreach (char c in s)
			{
				if (Array.IndexOf<char>(LineConstants.newLineChars, c) >= 0)
				{
					sb.Append(' ');
				}
				else
				{
					sb.Append(c);
				}
			}
			return sb.ToString();
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x000D26BC File Offset: 0x000D08BC
		private static TextTrimming GetTextTrimming(TextElementFlags flags)
		{
			TextElementFlags textElementFlags = flags & TextElementFlags.TrimmingMask;
			if (textElementFlags == TextElementFlags.None)
			{
				return TextTrimming.None;
			}
			if (textElementFlags == TextElementFlags.CharacterEllipsis)
			{
				return TextTrimming.CharacterEllipsis;
			}
			if (textElementFlags != TextElementFlags.WordEllipsis)
			{
				throw new ArgumentOutOfRangeException("flags");
			}
			return TextTrimming.WordEllipsis;
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x000D26F0 File Offset: 0x000D08F0
		private static TextWrapping GetTextWrapping(TextElementFlags flags)
		{
			TextElementFlags textElementFlags = flags & TextElementFlags.WrapMask;
			if (textElementFlags == TextElementFlags.None)
			{
				return TextWrapping.NoWrap;
			}
			if (textElementFlags == TextElementFlags.WrapWithOverflow)
			{
				return TextWrapping.WrapWithOverflow;
			}
			if (textElementFlags != TextElementFlags.Wrap)
			{
				throw new ArgumentOutOfRangeException("flags");
			}
			return TextWrapping.Wrap;
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000D2720 File Offset: 0x000D0920
		public static FrameworkElement Create(IClassificationFormatMap classificationFormatMap, string text, IList<TextClassificationTag> tags, TextElementFlags flags)
		{
			bool useFastTextBlock = (flags & (TextElementFlags.FilterOutNewLines | TextElementFlags.WrapMask | TextElementFlags.TrimmingMask)) == TextElementFlags.FilterOutNewLines;
			bool filterOutNewLines = (flags & TextElementFlags.FilterOutNewLines) > TextElementFlags.None;
			if (tags.Count == 0)
			{
				FrameworkElement fwElem;
				if (useFastTextBlock)
				{
					fwElem = new FastTextBlock
					{
						Text = TextElementFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines)
					};
				}
				else
				{
					fwElem = new TextBlock
					{
						Text = TextElementFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines),
						TextTrimming = TextElementFactory.GetTextTrimming(flags),
						TextWrapping = TextElementFactory.GetTextWrapping(flags)
					};
				}
				return TextElementFactory.InitializeDefault(classificationFormatMap, fwElem);
			}
			if (useFastTextBlock)
			{
				return new FastTextBlock(new TextElementFactory.TextSrc
				{
					text = TextElementFactory.ToString(WpfUnicodeUtils.ReplaceBadChars(text), filterOutNewLines),
					classificationFormatMap = classificationFormatMap,
					tagsList = tags.ToArray<TextClassificationTag>()
				});
			}
			IEnumerable<TextRunPropertiesAndSpan> propsSpans = from a in tags
			select new TextRunPropertiesAndSpan(a.Span, classificationFormatMap.GetTextProperties(a.ClassificationType));
			TextBlock textBlock = TextBlockFactory.Create(text, classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize | (filterOutNewLines ? TextBlockFactory.Flags.FilterOutNewlines : TextBlockFactory.Flags.None));
			textBlock.TextTrimming = TextElementFactory.GetTextTrimming(flags);
			textBlock.TextWrapping = TextElementFactory.GetTextWrapping(flags);
			return textBlock;
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000D2830 File Offset: 0x000D0A30
		private static FrameworkElement InitializeDefault(IClassificationFormatMap classificationFormatMap, FrameworkElement fwElem)
		{
			TextFormattingRunProperties defaultProperties = classificationFormatMap.DefaultTextProperties;
			bool setFontFamily = false;
			bool setFontSize = false;
			if (!defaultProperties.BackgroundBrushEmpty)
			{
				fwElem.SetValue(TextElement.BackgroundProperty, defaultProperties.BackgroundBrush);
			}
			if (!defaultProperties.ForegroundBrushEmpty)
			{
				fwElem.SetValue(TextElement.ForegroundProperty, defaultProperties.ForegroundBrush);
			}
			if (!defaultProperties.BoldEmpty)
			{
				fwElem.SetValue(TextElement.FontWeightProperty, defaultProperties.Bold ? FontWeights.Bold : FontWeights.Normal);
			}
			if (!defaultProperties.ItalicEmpty)
			{
				fwElem.SetValue(TextElement.FontStyleProperty, defaultProperties.Italic ? FontStyles.Italic : FontStyles.Normal);
			}
			if (!defaultProperties.FontRenderingEmSizeEmpty && setFontSize)
			{
				fwElem.SetValue(TextElement.FontSizeProperty, defaultProperties.FontRenderingEmSize);
			}
			if (!defaultProperties.TextDecorationsEmpty)
			{
				fwElem.SetValue(TextBlock.TextDecorationsProperty, defaultProperties.TextDecorations);
			}
			if (!defaultProperties.TextEffectsEmpty)
			{
				fwElem.SetValue(TextElement.TextEffectsProperty, defaultProperties.TextEffects);
			}
			if (!defaultProperties.TypefaceEmpty && setFontFamily)
			{
				fwElem.SetValue(TextElement.FontFamilyProperty, defaultProperties.Typeface.FontFamily);
			}
			return fwElem;
		}

		// Token: 0x02000C0F RID: 3087
		private sealed class TextSrc : TextSource, FastTextBlock.IFastTextSource
		{
			// Token: 0x06004ADC RID: 19164 RVA: 0x00110E85 File Offset: 0x0010F085
			public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
			{
				return new TextSpan<CultureSpecificCharacterBufferRange>(0, new CultureSpecificCharacterBufferRange(CultureInfo.CurrentUICulture, new CharacterBufferRange(string.Empty, 0, 0)));
			}

			// Token: 0x06004ADD RID: 19165 RVA: 0x00110EA3 File Offset: 0x0010F0A3
			public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
			{
				throw new NotSupportedException();
			}

			// Token: 0x06004ADE RID: 19166 RVA: 0x00110EAA File Offset: 0x0010F0AA
			public void UpdateParent(FastTextBlock ftb)
			{
				this.parent = ftb;
			}

			// Token: 0x170012E6 RID: 4838
			// (get) Token: 0x06004ADF RID: 19167 RVA: 0x00110EB3 File Offset: 0x0010F0B3
			public TextSource Source
			{
				get
				{
					return this;
				}
			}

			// Token: 0x06004AE0 RID: 19168 RVA: 0x00110EB8 File Offset: 0x0010F0B8
			private TextRunProperties GetDefaultTextRunProperties()
			{
				return new TextElementFactory.TextSrc.TextProps
				{
					background = (Brush)this.parent.GetValue(TextElement.BackgroundProperty),
					foreground = TextElement.GetForeground(this.parent),
					typeface = new Typeface(TextElement.GetFontFamily(this.parent), TextElement.GetFontStyle(this.parent), TextElement.GetFontWeight(this.parent), TextElement.GetFontStretch(this.parent)),
					fontSize = TextElement.GetFontSize(this.parent)
				};
			}

			// Token: 0x06004AE1 RID: 19169 RVA: 0x00110F40 File Offset: 0x0010F140
			private int GetStartIndex(int position)
			{
				TextClassificationTag[] list = this.tagsList;
				int lo = 0;
				int hi = list.Length - 1;
				while (lo <= hi)
				{
					int index = (lo + hi) / 2;
					TextClassificationTag spanData = list[index];
					if (position < spanData.Span.Start)
					{
						hi = index - 1;
					}
					else if (position >= spanData.Span.End)
					{
						lo = index + 1;
					}
					else
					{
						if (index > 0 && list[index - 1].Span.End == position)
						{
							return index - 1;
						}
						return index;
					}
				}
				if (hi < list.Length && list[hi].Span.End == position)
				{
					return hi;
				}
				if (lo >= list.Length)
				{
					return -1;
				}
				return lo;
			}

			// Token: 0x06004AE2 RID: 19170 RVA: 0x00110FE4 File Offset: 0x0010F1E4
			public override TextRun GetTextRun(int textSourceCharacterIndex)
			{
				if (textSourceCharacterIndex >= this.text.Length)
				{
					return new TextEndOfParagraph(1);
				}
				char c = this.text[textSourceCharacterIndex];
				if (c == '\r' || c == '\n' || c == '\u0085' || c == '\u2028' || c == '\u2029')
				{
					return new TextEndOfParagraph((c == '\r' && textSourceCharacterIndex + 1 < this.text.Length && this.text[textSourceCharacterIndex + 1] == '\n') ? 2 : 1);
				}
				int collIndex = this.GetStartIndex(textSourceCharacterIndex);
				if (collIndex < 0)
				{
					return new TextCharacters(this.text.Substring(textSourceCharacterIndex), this.GetDefaultTextRunProperties());
				}
				TextClassificationTag info = this.tagsList[collIndex];
				if (info.Span.End == textSourceCharacterIndex)
				{
					if (collIndex + 1 >= this.tagsList.Length)
					{
						return new TextCharacters(this.text.Substring(textSourceCharacterIndex), this.GetDefaultTextRunProperties());
					}
					info = this.tagsList[collIndex + 1];
				}
				int startIndex = info.Span.Start;
				int endIndex = info.Span.End;
				int nlIndex = this.text.IndexOfAny(LineConstants.newLineChars, textSourceCharacterIndex, endIndex - startIndex);
				if (nlIndex > 0)
				{
					endIndex = nlIndex;
				}
				TextFormattingRunProperties props = this.classificationFormatMap.GetTextProperties(info.ClassificationType);
				string tokenText = this.text.Substring(textSourceCharacterIndex, endIndex - startIndex);
				TextElementFactory.TextSrc.TextProps textProps = new TextElementFactory.TextSrc.TextProps();
				textProps.fontSize = TextElement.GetFontSize(this.parent);
				textProps.foreground = ((props.ForegroundBrushEmpty ? null : props.ForegroundBrush) ?? TextElement.GetForeground(this.parent));
				textProps.background = ((props.BackgroundBrushEmpty ? null : props.BackgroundBrush) ?? ((Brush)this.parent.GetValue(TextElement.BackgroundProperty)));
				textProps.textEffects = (props.TextEffectsEmpty ? null : props.TextEffects);
				textProps.textDecorations = (props.TextDecorationsEmpty ? null : props.TextDecorations);
				textProps.typeface = new Typeface(TextElement.GetFontFamily(this.parent), (props.ItalicEmpty ? null : new FontStyle?(FontStyles.Italic)) ?? TextElement.GetFontStyle(this.parent), (props.BoldEmpty ? null : new FontWeight?(FontWeights.Bold)) ?? TextElement.GetFontWeight(this.parent), TextElement.GetFontStretch(this.parent));
				return new TextCharacters((tokenText.Length == 0) ? " " : tokenText, textProps);
			}

			// Token: 0x04002320 RID: 8992
			private FastTextBlock parent;

			// Token: 0x04002321 RID: 8993
			internal string text;

			// Token: 0x04002322 RID: 8994
			internal IClassificationFormatMap classificationFormatMap;

			// Token: 0x04002323 RID: 8995
			internal TextClassificationTag[] tagsList;

			// Token: 0x02000CA2 RID: 3234
			private sealed class TextProps : TextRunProperties
			{
				// Token: 0x1700137F RID: 4991
				// (get) Token: 0x06004D9A RID: 19866 RVA: 0x001167A3 File Offset: 0x001149A3
				public override Brush BackgroundBrush
				{
					get
					{
						return this.background;
					}
				}

				// Token: 0x17001380 RID: 4992
				// (get) Token: 0x06004D9B RID: 19867 RVA: 0x001167AB File Offset: 0x001149AB
				public override CultureInfo CultureInfo
				{
					get
					{
						return CultureInfo.CurrentUICulture;
					}
				}

				// Token: 0x17001381 RID: 4993
				// (get) Token: 0x06004D9C RID: 19868 RVA: 0x001167B2 File Offset: 0x001149B2
				public override double FontHintingEmSize
				{
					get
					{
						return this.fontSize;
					}
				}

				// Token: 0x17001382 RID: 4994
				// (get) Token: 0x06004D9D RID: 19869 RVA: 0x001167BA File Offset: 0x001149BA
				public override double FontRenderingEmSize
				{
					get
					{
						return this.fontSize;
					}
				}

				// Token: 0x17001383 RID: 4995
				// (get) Token: 0x06004D9E RID: 19870 RVA: 0x001167C2 File Offset: 0x001149C2
				public override Brush ForegroundBrush
				{
					get
					{
						return this.foreground;
					}
				}

				// Token: 0x17001384 RID: 4996
				// (get) Token: 0x06004D9F RID: 19871 RVA: 0x001167CA File Offset: 0x001149CA
				public override TextDecorationCollection TextDecorations
				{
					get
					{
						return this.textDecorations;
					}
				}

				// Token: 0x17001385 RID: 4997
				// (get) Token: 0x06004DA0 RID: 19872 RVA: 0x001167D2 File Offset: 0x001149D2
				public override TextEffectCollection TextEffects
				{
					get
					{
						return this.textEffects;
					}
				}

				// Token: 0x17001386 RID: 4998
				// (get) Token: 0x06004DA1 RID: 19873 RVA: 0x001167DA File Offset: 0x001149DA
				public override Typeface Typeface
				{
					get
					{
						return this.typeface;
					}
				}

				// Token: 0x040024B1 RID: 9393
				internal Brush background;

				// Token: 0x040024B2 RID: 9394
				internal Brush foreground;

				// Token: 0x040024B3 RID: 9395
				internal Typeface typeface;

				// Token: 0x040024B4 RID: 9396
				internal double fontSize;

				// Token: 0x040024B5 RID: 9397
				internal TextDecorationCollection textDecorations;

				// Token: 0x040024B6 RID: 9398
				internal TextEffectCollection textEffects;
			}
		}
	}
}
