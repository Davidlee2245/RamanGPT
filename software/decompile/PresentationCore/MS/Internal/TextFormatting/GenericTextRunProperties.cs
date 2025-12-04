using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000243 RID: 579
	internal sealed class GenericTextRunProperties : TextRunProperties
	{
		// Token: 0x06001B28 RID: 6952 RVA: 0x000D875C File Offset: 0x000D6D5C
		public GenericTextRunProperties(Typeface typeface, double size, double hintingSize, double pixelsPerDip, TextDecorationCollection textDecorations, Brush foregroundBrush, Brush backgroundBrush, BaselineAlignment baselineAlignment, CultureInfo culture, NumberSubstitution substitution)
		{
			this._typeface = typeface;
			this._emSize = size;
			this._emHintingSize = hintingSize;
			this._textDecorations = textDecorations;
			this._foregroundBrush = foregroundBrush;
			this._backgroundBrush = backgroundBrush;
			this._baselineAlignment = baselineAlignment;
			this._culture = culture;
			this._numberSubstitution = substitution;
			base.PixelsPerDip = pixelsPerDip;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000D87BC File Offset: 0x000D6DBC
		public override int GetHashCode()
		{
			return this._typeface.GetHashCode() ^ this._emSize.GetHashCode() ^ this._emHintingSize.GetHashCode() ^ ((this._foregroundBrush == null) ? 0 : this._foregroundBrush.GetHashCode()) ^ ((this._backgroundBrush == null) ? 0 : this._backgroundBrush.GetHashCode()) ^ ((this._textDecorations == null) ? 0 : this._textDecorations.GetHashCode()) ^ (int)((int)this._baselineAlignment << 3) ^ this._culture.GetHashCode() << 6 ^ ((this._numberSubstitution == null) ? 0 : this._numberSubstitution.GetHashCode());
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000D8860 File Offset: 0x000D6E60
		public override bool Equals(object o)
		{
			if (o == null || !(o is TextRunProperties))
			{
				return false;
			}
			TextRunProperties textRunProperties = (TextRunProperties)o;
			if (this._emSize != textRunProperties.FontRenderingEmSize || this._emHintingSize != textRunProperties.FontHintingEmSize || this._culture != textRunProperties.CultureInfo || !this._typeface.Equals(textRunProperties.Typeface) || !((this._textDecorations == null) ? (textRunProperties.TextDecorations == null) : this._textDecorations.ValueEquals(textRunProperties.TextDecorations)) || this._baselineAlignment != textRunProperties.BaselineAlignment || !((this._foregroundBrush == null) ? (textRunProperties.ForegroundBrush == null) : this._foregroundBrush.Equals(textRunProperties.ForegroundBrush)) || !((this._backgroundBrush == null) ? (textRunProperties.BackgroundBrush == null) : this._backgroundBrush.Equals(textRunProperties.BackgroundBrush)))
			{
				return false;
			}
			if (this._numberSubstitution != null)
			{
				return this._numberSubstitution.Equals(textRunProperties.NumberSubstitution);
			}
			return textRunProperties.NumberSubstitution == null;
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06001B2B RID: 6955 RVA: 0x000D896F File Offset: 0x000D6F6F
		public override Typeface Typeface
		{
			get
			{
				return this._typeface;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06001B2C RID: 6956 RVA: 0x000D8977 File Offset: 0x000D6F77
		public override double FontRenderingEmSize
		{
			get
			{
				return this._emSize;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06001B2D RID: 6957 RVA: 0x000D897F File Offset: 0x000D6F7F
		public override double FontHintingEmSize
		{
			get
			{
				return this._emHintingSize;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06001B2E RID: 6958 RVA: 0x000D8987 File Offset: 0x000D6F87
		public override TextDecorationCollection TextDecorations
		{
			get
			{
				return this._textDecorations;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x000D898F File Offset: 0x000D6F8F
		public override Brush ForegroundBrush
		{
			get
			{
				return this._foregroundBrush;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x000D8997 File Offset: 0x000D6F97
		public override Brush BackgroundBrush
		{
			get
			{
				return this._backgroundBrush;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x000D899F File Offset: 0x000D6F9F
		public override BaselineAlignment BaselineAlignment
		{
			get
			{
				return this._baselineAlignment;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06001B32 RID: 6962 RVA: 0x000D89A7 File Offset: 0x000D6FA7
		public override CultureInfo CultureInfo
		{
			get
			{
				return this._culture;
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x000884F9 File Offset: 0x00086AF9
		public override TextRunTypographyProperties TypographyProperties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000884F9 File Offset: 0x00086AF9
		public override TextEffectCollection TextEffects
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x000D89AF File Offset: 0x000D6FAF
		public override NumberSubstitution NumberSubstitution
		{
			get
			{
				return this._numberSubstitution;
			}
		}

		// Token: 0x04001115 RID: 4373
		private Typeface _typeface;

		// Token: 0x04001116 RID: 4374
		private double _emSize;

		// Token: 0x04001117 RID: 4375
		private double _emHintingSize;

		// Token: 0x04001118 RID: 4376
		private TextDecorationCollection _textDecorations;

		// Token: 0x04001119 RID: 4377
		private Brush _foregroundBrush;

		// Token: 0x0400111A RID: 4378
		private Brush _backgroundBrush;

		// Token: 0x0400111B RID: 4379
		private BaselineAlignment _baselineAlignment;

		// Token: 0x0400111C RID: 4380
		private CultureInfo _culture;

		// Token: 0x0400111D RID: 4381
		private NumberSubstitution _numberSubstitution;
	}
}
