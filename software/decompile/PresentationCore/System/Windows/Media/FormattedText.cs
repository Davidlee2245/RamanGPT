using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Media.TextFormatting;
using MS.Internal;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media
{
	// Token: 0x02000622 RID: 1570
	public class FormattedText
	{
		// Token: 0x06003E26 RID: 15910 RVA: 0x0015AD04 File Offset: 0x00159304
		[Obsolete("Use the PixelsPerDip override", false)]
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground) : this(textToFormat, culture, flowDirection, typeface, emSize, foreground, null, TextFormattingMode.Ideal)
		{
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x0015AD24 File Offset: 0x00159324
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, double pixelsPerDip) : this(textToFormat, culture, flowDirection, typeface, emSize, foreground, null, TextFormattingMode.Ideal, pixelsPerDip)
		{
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x0015AD44 File Offset: 0x00159344
		[Obsolete("Use the PixelsPerDip override", false)]
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, NumberSubstitution numberSubstitution) : this(textToFormat, culture, flowDirection, typeface, emSize, foreground, numberSubstitution, TextFormattingMode.Ideal)
		{
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x0015AD64 File Offset: 0x00159364
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, NumberSubstitution numberSubstitution, double pixelsPerDip) : this(textToFormat, culture, flowDirection, typeface, emSize, foreground, numberSubstitution, TextFormattingMode.Ideal, pixelsPerDip)
		{
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x0015AD88 File Offset: 0x00159388
		[Obsolete("Use the PixelsPerDip override", false)]
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, NumberSubstitution numberSubstitution, TextFormattingMode textFormattingMode)
		{
			this._pixelsPerDip = (double)Util.PixelsPerDip;
			this._formatRuns = new SpanVector(null);
			this._maxTextHeight = double.MaxValue;
			this._maxLineCount = int.MaxValue;
			this._trimming = TextTrimming.WordEllipsis;
			base..ctor();
			this.InitFormattedText(textToFormat, culture, flowDirection, typeface, emSize, foreground, numberSubstitution, textFormattingMode, this._pixelsPerDip);
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x0015ADF0 File Offset: 0x001593F0
		public FormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, NumberSubstitution numberSubstitution, TextFormattingMode textFormattingMode, double pixelsPerDip)
		{
			this._pixelsPerDip = (double)Util.PixelsPerDip;
			this._formatRuns = new SpanVector(null);
			this._maxTextHeight = double.MaxValue;
			this._maxLineCount = int.MaxValue;
			this._trimming = TextTrimming.WordEllipsis;
			base..ctor();
			this.InitFormattedText(textToFormat, culture, flowDirection, typeface, emSize, foreground, numberSubstitution, textFormattingMode, pixelsPerDip);
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x0015AE54 File Offset: 0x00159454
		private void InitFormattedText(string textToFormat, CultureInfo culture, FlowDirection flowDirection, Typeface typeface, double emSize, Brush foreground, NumberSubstitution numberSubstitution, TextFormattingMode textFormattingMode, double pixelsPerDip)
		{
			if (textToFormat == null)
			{
				throw new ArgumentNullException("textToFormat");
			}
			if (typeface == null)
			{
				throw new ArgumentNullException("typeface");
			}
			FormattedText.ValidateCulture(culture);
			FormattedText.ValidateFlowDirection(flowDirection, "flowDirection");
			FormattedText.ValidateFontSize(emSize);
			this._pixelsPerDip = pixelsPerDip;
			this._textFormattingMode = textFormattingMode;
			this._text = textToFormat;
			GenericTextRunProperties genericTextRunProperties = new GenericTextRunProperties(typeface, emSize, 12.0, this._pixelsPerDip, null, foreground, null, BaselineAlignment.Baseline, culture, numberSubstitution);
			this._latestPosition = this._formatRuns.SetValue(0, this._text.Length, genericTextRunProperties, this._latestPosition);
			this._defaultParaProps = new GenericTextParagraphProperties(flowDirection, TextAlignment.Left, false, false, genericTextRunProperties, TextWrapping.WrapWithOverflow, 0.0, 0.0);
			this.InvalidateMetrics();
		}

		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x06003E2D RID: 15917 RVA: 0x0015AF1B File Offset: 0x0015951B
		public string Text
		{
			get
			{
				return this._text;
			}
		}

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x0015AF23 File Offset: 0x00159523
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x0015AF2B File Offset: 0x0015952B
		public double PixelsPerDip
		{
			get
			{
				return this._pixelsPerDip;
			}
			set
			{
				this._pixelsPerDip = value;
				this._defaultParaProps.DefaultTextRunProperties.PixelsPerDip = this._pixelsPerDip;
			}
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x0015AF4A File Offset: 0x0015954A
		private static void ValidateCulture(CultureInfo culture)
		{
			if (culture == null)
			{
				throw new ArgumentNullException("culture");
			}
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x0015AF5C File Offset: 0x0015955C
		private static void ValidateFontSize(double emSize)
		{
			if (emSize <= 0.0)
			{
				throw new ArgumentOutOfRangeException("emSize", SR.Get("ParameterMustBeGreaterThanZero"));
			}
			if (emSize > 35791.39406666667)
			{
				throw new ArgumentOutOfRangeException("emSize", SR.Get("ParameterCannotBeGreaterThan", new object[]
				{
					35791.39406666667
				}));
			}
			if (DoubleUtil.IsNaN(emSize))
			{
				throw new ArgumentOutOfRangeException("emSize", SR.Get("ParameterValueCannotBeNaN"));
			}
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x0015AFDF File Offset: 0x001595DF
		private static void ValidateFlowDirection(FlowDirection flowDirection, string parameterName)
		{
			if (flowDirection < FlowDirection.LeftToRight || flowDirection > FlowDirection.RightToLeft)
			{
				throw new InvalidEnumArgumentException(parameterName, (int)flowDirection, typeof(FlowDirection));
			}
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x0015AFFC File Offset: 0x001595FC
		private int ValidateRange(int startIndex, int count)
		{
			if (startIndex < 0 || startIndex > this._text.Length)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			int num = startIndex + count;
			if (count < 0 || num < startIndex || num > this._text.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			return num;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x0015B04C File Offset: 0x0015964C
		private void InvalidateMetrics()
		{
			this._metrics = null;
			this._minWidth = double.MinValue;
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x0015B064 File Offset: 0x00159664
		public void SetForegroundBrush(Brush foregroundBrush)
		{
			this.SetForegroundBrush(foregroundBrush, 0, this._text.Length);
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x0015B07C File Offset: 0x0015967C
		public void SetForegroundBrush(Brush foregroundBrush, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (genericTextRunProperties.ForegroundBrush != foregroundBrush)
				{
					GenericTextRunProperties element = new GenericTextRunProperties(genericTextRunProperties.Typeface, genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, foregroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
				}
			}
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x0015B14B File Offset: 0x0015974B
		public void SetFontFamily(string fontFamily)
		{
			this.SetFontFamily(fontFamily, 0, this._text.Length);
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x0015B160 File Offset: 0x00159760
		public void SetFontFamily(string fontFamily, int startIndex, int count)
		{
			if (fontFamily == null)
			{
				throw new ArgumentNullException("fontFamily");
			}
			this.SetFontFamily(new FontFamily(fontFamily), startIndex, count);
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x0015B17E File Offset: 0x0015977E
		public void SetFontFamily(FontFamily fontFamily)
		{
			this.SetFontFamily(fontFamily, 0, this._text.Length);
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x0015B194 File Offset: 0x00159794
		public void SetFontFamily(FontFamily fontFamily, int startIndex, int count)
		{
			if (fontFamily == null)
			{
				throw new ArgumentNullException("fontFamily");
			}
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				Typeface typeface = genericTextRunProperties.Typeface;
				if (!fontFamily.Equals(typeface.FontFamily))
				{
					GenericTextRunProperties element = new GenericTextRunProperties(new Typeface(fontFamily, typeface.Style, typeface.Weight, typeface.Stretch), genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x0015B2A2 File Offset: 0x001598A2
		public void SetFontSize(double emSize)
		{
			this.SetFontSize(emSize, 0, this._text.Length);
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x0015B2B8 File Offset: 0x001598B8
		public void SetFontSize(double emSize, int startIndex, int count)
		{
			FormattedText.ValidateFontSize(emSize);
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (genericTextRunProperties.FontRenderingEmSize != emSize)
				{
					GenericTextRunProperties element = new GenericTextRunProperties(genericTextRunProperties.Typeface, emSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x0015B393 File Offset: 0x00159993
		public void SetCulture(CultureInfo culture)
		{
			this.SetCulture(culture, 0, this._text.Length);
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x0015B3A8 File Offset: 0x001599A8
		public void SetCulture(CultureInfo culture, int startIndex, int count)
		{
			FormattedText.ValidateCulture(culture);
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (!genericTextRunProperties.CultureInfo.Equals(culture))
				{
					GenericTextRunProperties element = new GenericTextRunProperties(genericTextRunProperties.Typeface, genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, culture, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x0015B488 File Offset: 0x00159A88
		public void SetNumberSubstitution(NumberSubstitution numberSubstitution)
		{
			this.SetNumberSubstitution(numberSubstitution, 0, this._text.Length);
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x0015B4A0 File Offset: 0x00159AA0
		public void SetNumberSubstitution(NumberSubstitution numberSubstitution, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (numberSubstitution != null)
				{
					if (numberSubstitution.Equals(genericTextRunProperties.NumberSubstitution))
					{
						continue;
					}
				}
				else if (genericTextRunProperties.NumberSubstitution == null)
				{
					continue;
				}
				GenericTextRunProperties element = new GenericTextRunProperties(genericTextRunProperties.Typeface, genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, numberSubstitution);
				this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
				this.InvalidateMetrics();
			}
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x0015B587 File Offset: 0x00159B87
		public void SetFontWeight(FontWeight weight)
		{
			this.SetFontWeight(weight, 0, this._text.Length);
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x0015B59C File Offset: 0x00159B9C
		public void SetFontWeight(FontWeight weight, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				Typeface typeface = genericTextRunProperties.Typeface;
				if (!(typeface.Weight == weight))
				{
					GenericTextRunProperties element = new GenericTextRunProperties(new Typeface(typeface.FontFamily, typeface.Style, weight, typeface.Stretch), genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x0015B69C File Offset: 0x00159C9C
		public void SetFontStyle(FontStyle style)
		{
			this.SetFontStyle(style, 0, this._text.Length);
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x0015B6B4 File Offset: 0x00159CB4
		public void SetFontStyle(FontStyle style, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				Typeface typeface = genericTextRunProperties.Typeface;
				if (!(typeface.Style == style))
				{
					GenericTextRunProperties element = new GenericTextRunProperties(new Typeface(typeface.FontFamily, style, typeface.Weight, typeface.Stretch), genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x0015B7B4 File Offset: 0x00159DB4
		public void SetFontStretch(FontStretch stretch)
		{
			this.SetFontStretch(stretch, 0, this._text.Length);
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x0015B7CC File Offset: 0x00159DCC
		public void SetFontStretch(FontStretch stretch, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				Typeface typeface = genericTextRunProperties.Typeface;
				if (!(typeface.Stretch == stretch))
				{
					GenericTextRunProperties element = new GenericTextRunProperties(new Typeface(typeface.FontFamily, typeface.Style, typeface.Weight, stretch), genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x0015B8CC File Offset: 0x00159ECC
		public void SetFontTypeface(Typeface typeface)
		{
			this.SetFontTypeface(typeface, 0, this._text.Length);
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x0015B8E4 File Offset: 0x00159EE4
		public void SetFontTypeface(Typeface typeface, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (genericTextRunProperties.Typeface != typeface)
				{
					GenericTextRunProperties element = new GenericTextRunProperties(typeface, genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, genericTextRunProperties.TextDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
					this.InvalidateMetrics();
				}
			}
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x0015B9B9 File Offset: 0x00159FB9
		public void SetTextDecorations(TextDecorationCollection textDecorations)
		{
			this.SetTextDecorations(textDecorations, 0, this._text.Length);
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x0015B9D0 File Offset: 0x00159FD0
		public void SetTextDecorations(TextDecorationCollection textDecorations, int startIndex, int count)
		{
			int num = this.ValidateRange(startIndex, count);
			int i = startIndex;
			while (i < num)
			{
				SpanRider spanRider = new SpanRider(this._formatRuns, this._latestPosition, i);
				i = Math.Min(num, i + spanRider.Length);
				GenericTextRunProperties genericTextRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				Invariant.Assert(genericTextRunProperties != null);
				if (genericTextRunProperties.TextDecorations != textDecorations)
				{
					GenericTextRunProperties element = new GenericTextRunProperties(genericTextRunProperties.Typeface, genericTextRunProperties.FontRenderingEmSize, genericTextRunProperties.FontHintingEmSize, this._pixelsPerDip, textDecorations, genericTextRunProperties.ForegroundBrush, genericTextRunProperties.BackgroundBrush, genericTextRunProperties.BaselineAlignment, genericTextRunProperties.CultureInfo, genericTextRunProperties.NumberSubstitution);
					this._latestPosition = this._formatRuns.SetValue(spanRider.CurrentPosition, i - spanRider.CurrentPosition, element, spanRider.SpanPosition);
				}
			}
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x0015BA9F File Offset: 0x0015A09F
		private FormattedText.LineEnumerator GetEnumerator()
		{
			return new FormattedText.LineEnumerator(this);
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x0015BAA8 File Offset: 0x0015A0A8
		private void AdvanceLineOrigin(ref Point lineOrigin, TextLine currentLine)
		{
			double height = currentLine.Height;
			FlowDirection flowDirection = this._defaultParaProps.FlowDirection;
			if (flowDirection <= FlowDirection.RightToLeft)
			{
				lineOrigin.Y += height;
			}
		}

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003E4E RID: 15950 RVA: 0x0015BAF9 File Offset: 0x0015A0F9
		// (set) Token: 0x06003E4D RID: 15949 RVA: 0x0015BADA File Offset: 0x0015A0DA
		public FlowDirection FlowDirection
		{
			get
			{
				return this._defaultParaProps.FlowDirection;
			}
			set
			{
				FormattedText.ValidateFlowDirection(value, "value");
				this._defaultParaProps.SetFlowDirection(value);
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06003E50 RID: 15952 RVA: 0x0015BB1A File Offset: 0x0015A11A
		// (set) Token: 0x06003E4F RID: 15951 RVA: 0x0015BB06 File Offset: 0x0015A106
		public TextAlignment TextAlignment
		{
			get
			{
				return this._defaultParaProps.TextAlignment;
			}
			set
			{
				this._defaultParaProps.SetTextAlignment(value);
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003E52 RID: 15954 RVA: 0x0015BB5C File Offset: 0x0015A15C
		// (set) Token: 0x06003E51 RID: 15953 RVA: 0x0015BB27 File Offset: 0x0015A127
		public double LineHeight
		{
			get
			{
				return this._defaultParaProps.LineHeight;
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterCannotBeNegative"));
				}
				this._defaultParaProps.SetLineHeight(value);
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x0015BB99 File Offset: 0x0015A199
		// (set) Token: 0x06003E53 RID: 15955 RVA: 0x0015BB69 File Offset: 0x0015A169
		public double MaxTextWidth
		{
			get
			{
				return this._maxTextWidth;
			}
			set
			{
				if (value < 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterCannotBeNegative"));
				}
				this._maxTextWidth = value;
				this.InvalidateMetrics();
			}
		}

		// Token: 0x06003E55 RID: 15957 RVA: 0x0015BBA1 File Offset: 0x0015A1A1
		public void SetMaxTextWidths(double[] maxTextWidths)
		{
			if (maxTextWidths == null || maxTextWidths.Length == 0)
			{
				throw new ArgumentNullException("maxTextWidths");
			}
			this._maxTextWidths = maxTextWidths;
			this.InvalidateMetrics();
		}

		// Token: 0x06003E56 RID: 15958 RVA: 0x0015BBC2 File Offset: 0x0015A1C2
		public double[] GetMaxTextWidths()
		{
			if (this._maxTextWidths != null)
			{
				return (double[])this._maxTextWidths.Clone();
			}
			return null;
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003E58 RID: 15960 RVA: 0x0015BC54 File Offset: 0x0015A254
		// (set) Token: 0x06003E57 RID: 15959 RVA: 0x0015BBE0 File Offset: 0x0015A1E0
		public double MaxTextHeight
		{
			get
			{
				return this._maxTextHeight;
			}
			set
			{
				if (value <= 0.0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("PropertyMustBeGreaterThanZero", new object[]
					{
						"MaxTextHeight"
					}));
				}
				if (DoubleUtil.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("PropertyValueCannotBeNaN", new object[]
					{
						"MaxTextHeight"
					}));
				}
				this._maxTextHeight = value;
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003E5A RID: 15962 RVA: 0x0015BC84 File Offset: 0x0015A284
		// (set) Token: 0x06003E59 RID: 15961 RVA: 0x0015BC5C File Offset: 0x0015A25C
		public int MaxLineCount
		{
			get
			{
				return this._maxLineCount;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("ParameterMustBeGreaterThanZero"));
				}
				this._maxLineCount = value;
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x06003E5C RID: 15964 RVA: 0x0015BCE6 File Offset: 0x0015A2E6
		// (set) Token: 0x06003E5B RID: 15963 RVA: 0x0015BC8C File Offset: 0x0015A28C
		public TextTrimming Trimming
		{
			get
			{
				return this._trimming;
			}
			set
			{
				if (value < TextTrimming.None || value > TextTrimming.WordEllipsis)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(TextTrimming));
				}
				this._trimming = value;
				if (this._trimming == TextTrimming.None)
				{
					this._defaultParaProps.SetTextWrapping(TextWrapping.Wrap);
				}
				else
				{
					this._defaultParaProps.SetTextWrapping(TextWrapping.WrapWithOverflow);
				}
				this.InvalidateMetrics();
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x0015BCF0 File Offset: 0x0015A2F0
		private FormattedText.CachedMetrics Metrics
		{
			get
			{
				if (this._metrics == null)
				{
					this._metrics = this.DrawAndCalculateMetrics(null, default(Point), false);
				}
				return this._metrics;
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003E5E RID: 15966 RVA: 0x0015BD24 File Offset: 0x0015A324
		private FormattedText.CachedMetrics BlackBoxMetrics
		{
			get
			{
				if (this._metrics == null || double.IsNaN(this._metrics.Extent))
				{
					this._metrics = this.DrawAndCalculateMetrics(null, default(Point), true);
				}
				return this._metrics;
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x0015BD68 File Offset: 0x0015A368
		public double Height
		{
			get
			{
				return this.Metrics.Height;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003E60 RID: 15968 RVA: 0x0015BD75 File Offset: 0x0015A375
		public double Extent
		{
			get
			{
				return this.BlackBoxMetrics.Extent;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x0015BD82 File Offset: 0x0015A382
		public double Baseline
		{
			get
			{
				return this.Metrics.Baseline;
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003E62 RID: 15970 RVA: 0x0015BD8F File Offset: 0x0015A38F
		public double OverhangAfter
		{
			get
			{
				return this.BlackBoxMetrics.OverhangAfter;
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003E63 RID: 15971 RVA: 0x0015BD9C File Offset: 0x0015A39C
		public double OverhangLeading
		{
			get
			{
				return this.BlackBoxMetrics.OverhangLeading;
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x0015BDA9 File Offset: 0x0015A3A9
		public double OverhangTrailing
		{
			get
			{
				return this.BlackBoxMetrics.OverhangTrailing;
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003E65 RID: 15973 RVA: 0x0015BDB6 File Offset: 0x0015A3B6
		public double Width
		{
			get
			{
				return this.Metrics.Width;
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x0015BDC3 File Offset: 0x0015A3C3
		public double WidthIncludingTrailingWhitespace
		{
			get
			{
				return this.Metrics.WidthIncludingTrailingWhitespace;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003E67 RID: 15975 RVA: 0x0015BDD0 File Offset: 0x0015A3D0
		public double MinWidth
		{
			get
			{
				if (this._minWidth != -1.7976931348623157E+308)
				{
					return this._minWidth;
				}
				if (this._textSourceImpl == null)
				{
					this._textSourceImpl = new FormattedText.TextSourceImplementation(this);
				}
				this._minWidth = TextFormatter.FromCurrentDispatcher(this._textFormattingMode).FormatMinMaxParagraphWidth(this._textSourceImpl, 0, this._defaultParaProps).MinWidth;
				return this._minWidth;
			}
		}

		// Token: 0x06003E68 RID: 15976 RVA: 0x0015BE3A File Offset: 0x0015A43A
		public Geometry BuildHighlightGeometry(Point origin)
		{
			return this.BuildHighlightGeometry(origin, 0, this._text.Length);
		}

		// Token: 0x06003E69 RID: 15977 RVA: 0x0015BE50 File Offset: 0x0015A450
		public Geometry BuildGeometry(Point origin)
		{
			GeometryGroup geometryGroup = null;
			Point origin2 = origin;
			DrawingGroup drawingGroup = new DrawingGroup();
			DrawingContext drawingContext = drawingGroup.Open();
			foreach (TextLine textLine in this)
			{
				try
				{
					textLine.Draw(drawingContext, origin2, InvertAxes.None);
					this.AdvanceLineOrigin(ref origin2, textLine);
				}
				finally
				{
					if (textLine != null)
					{
						((IDisposable)textLine).Dispose();
					}
				}
			}
			drawingContext.Close();
			this.CombineGeometryRecursive(drawingGroup, ref geometryGroup);
			if (geometryGroup == null || geometryGroup.IsEmpty())
			{
				return Geometry.Empty;
			}
			return geometryGroup;
		}

		// Token: 0x06003E6A RID: 15978 RVA: 0x0015BEFC File Offset: 0x0015A4FC
		public Geometry BuildHighlightGeometry(Point origin, int startIndex, int count)
		{
			this.ValidateRange(startIndex, count);
			PathGeometry pathGeometry = null;
			using (FormattedText.LineEnumerator enumerator = this.GetEnumerator())
			{
				Point point = origin;
				while (enumerator.MoveNext())
				{
					using (TextLine textLine = enumerator.Current)
					{
						int num = Math.Max(enumerator.Position, startIndex);
						int num2 = Math.Min(enumerator.Position + enumerator.Length, startIndex + count);
						if (num < num2)
						{
							IList<TextBounds> textBounds = textLine.GetTextBounds(num, num2 - num);
							if (textBounds != null)
							{
								foreach (TextBounds textBounds2 in textBounds)
								{
									Rect rectangle = textBounds2.Rectangle;
									if (this.FlowDirection == FlowDirection.RightToLeft)
									{
										rectangle.X = enumerator.CurrentParagraphWidth - rectangle.Right;
									}
									rectangle.X += point.X;
									rectangle.Y += point.Y;
									RectangleGeometry rectangleGeometry = new RectangleGeometry(rectangle);
									if (pathGeometry == null)
									{
										pathGeometry = rectangleGeometry.GetAsPathGeometry();
									}
									else
									{
										pathGeometry = Geometry.Combine(pathGeometry, rectangleGeometry, GeometryCombineMode.Union, null);
									}
								}
							}
						}
						this.AdvanceLineOrigin(ref point, textLine);
					}
				}
			}
			if (pathGeometry == null || pathGeometry.IsEmpty())
			{
				return null;
			}
			return pathGeometry;
		}

		// Token: 0x06003E6B RID: 15979 RVA: 0x0015C09C File Offset: 0x0015A69C
		internal void Draw(DrawingContext dc, Point origin)
		{
			Point origin2 = origin;
			if (this._metrics != null && !double.IsNaN(this._metrics.Extent))
			{
				using (FormattedText.LineEnumerator enumerator = this.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						using (TextLine textLine = enumerator.Current)
						{
							textLine.Draw(dc, origin2, InvertAxes.None);
							this.AdvanceLineOrigin(ref origin2, textLine);
						}
					}
					return;
				}
			}
			this._metrics = this.DrawAndCalculateMetrics(dc, origin, true);
		}

		// Token: 0x06003E6C RID: 15980 RVA: 0x0015C138 File Offset: 0x0015A738
		private FormattedText.CachedMetrics DrawAndCalculateMetrics(DrawingContext dc, Point drawingOffset, bool getBlackBoxMetrics)
		{
			FormattedText.CachedMetrics cachedMetrics = new FormattedText.CachedMetrics();
			if (this._text.Length == 0)
			{
				return cachedMetrics;
			}
			using (FormattedText.LineEnumerator enumerator = this.GetEnumerator())
			{
				bool flag = true;
				double num2;
				double num = num2 = double.MaxValue;
				double num4;
				double num3 = num4 = double.MinValue;
				Point point = new Point(0.0, 0.0);
				double num5 = double.MaxValue;
				while (enumerator.MoveNext())
				{
					using (TextLine textLine = enumerator.Current)
					{
						if (dc != null)
						{
							textLine.Draw(dc, new Point(point.X + drawingOffset.X, point.Y + drawingOffset.Y), InvertAxes.None);
						}
						if (getBlackBoxMetrics)
						{
							double val = point.X + textLine.Start + textLine.OverhangLeading;
							double val2 = point.X + textLine.Start + textLine.Width - textLine.OverhangTrailing;
							double num6 = point.Y + textLine.Height + textLine.OverhangAfter;
							double val3 = num6 - textLine.Extent;
							num2 = Math.Min(num2, val);
							num4 = Math.Max(num4, val2);
							num3 = Math.Max(num3, num6);
							num = Math.Min(num, val3);
							cachedMetrics.OverhangAfter = textLine.OverhangAfter;
						}
						cachedMetrics.Height += textLine.Height;
						cachedMetrics.Width = Math.Max(cachedMetrics.Width, textLine.Width);
						cachedMetrics.WidthIncludingTrailingWhitespace = Math.Max(cachedMetrics.WidthIncludingTrailingWhitespace, textLine.WidthIncludingTrailingWhitespace);
						num5 = Math.Min(num5, textLine.Start);
						if (flag)
						{
							cachedMetrics.Baseline = textLine.Baseline;
							flag = false;
						}
						this.AdvanceLineOrigin(ref point, textLine);
					}
				}
				if (getBlackBoxMetrics)
				{
					cachedMetrics.Extent = num3 - num;
					cachedMetrics.OverhangLeading = num2 - num5;
					cachedMetrics.OverhangTrailing = cachedMetrics.Width - (num4 - num5);
				}
				else
				{
					cachedMetrics.Extent = double.NaN;
				}
			}
			return cachedMetrics;
		}

		// Token: 0x06003E6D RID: 15981 RVA: 0x0015C388 File Offset: 0x0015A988
		private void CombineGeometryRecursive(Drawing drawing, ref GeometryGroup accumulatedGeometry)
		{
			DrawingGroup drawingGroup = drawing as DrawingGroup;
			if (drawingGroup != null)
			{
				using (DrawingCollection.Enumerator enumerator = drawingGroup.Children.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Drawing drawing2 = enumerator.Current;
						this.CombineGeometryRecursive(drawing2, ref accumulatedGeometry);
					}
					return;
				}
			}
			GlyphRunDrawing glyphRunDrawing = drawing as GlyphRunDrawing;
			if (glyphRunDrawing != null)
			{
				GlyphRun glyphRun = glyphRunDrawing.GlyphRun;
				if (glyphRun != null)
				{
					Geometry geometry = glyphRun.BuildGeometry();
					if (!geometry.IsEmpty())
					{
						if (accumulatedGeometry == null)
						{
							accumulatedGeometry = new GeometryGroup();
							accumulatedGeometry.FillRule = FillRule.Nonzero;
						}
						accumulatedGeometry.Children.Add(geometry);
						return;
					}
				}
			}
			else
			{
				GeometryDrawing geometryDrawing = drawing as GeometryDrawing;
				if (geometryDrawing != null)
				{
					Geometry geometry2 = geometryDrawing.Geometry;
					if (geometry2 != null)
					{
						LineGeometry lineGeometry = geometry2 as LineGeometry;
						if (lineGeometry != null)
						{
							Rect bounds = lineGeometry.Bounds;
							if (bounds.Height == 0.0)
							{
								bounds.Height = geometryDrawing.Pen.Thickness;
							}
							else if (bounds.Width == 0.0)
							{
								bounds.Width = geometryDrawing.Pen.Thickness;
							}
							geometry2 = new RectangleGeometry(bounds);
						}
						if (accumulatedGeometry == null)
						{
							accumulatedGeometry = new GeometryGroup();
							accumulatedGeometry.FillRule = FillRule.Nonzero;
						}
						accumulatedGeometry.Children.Add(geometry2);
					}
				}
			}
		}

		// Token: 0x0400284D RID: 10317
		private string _text;

		// Token: 0x0400284E RID: 10318
		private double _pixelsPerDip;

		// Token: 0x0400284F RID: 10319
		private SpanVector _formatRuns;

		// Token: 0x04002850 RID: 10320
		private SpanPosition _latestPosition;

		// Token: 0x04002851 RID: 10321
		private GenericTextParagraphProperties _defaultParaProps;

		// Token: 0x04002852 RID: 10322
		private double _maxTextWidth;

		// Token: 0x04002853 RID: 10323
		private double[] _maxTextWidths;

		// Token: 0x04002854 RID: 10324
		private double _maxTextHeight;

		// Token: 0x04002855 RID: 10325
		private int _maxLineCount;

		// Token: 0x04002856 RID: 10326
		private TextTrimming _trimming;

		// Token: 0x04002857 RID: 10327
		private TextFormattingMode _textFormattingMode;

		// Token: 0x04002858 RID: 10328
		private FormattedText.TextSourceImplementation _textSourceImpl;

		// Token: 0x04002859 RID: 10329
		private FormattedText.CachedMetrics _metrics;

		// Token: 0x0400285A RID: 10330
		private double _minWidth;

		// Token: 0x0400285B RID: 10331
		private const double MaxFontEmSize = 35791.39406666667;

		// Token: 0x02000642 RID: 1602
		private struct LineEnumerator : IEnumerator, IDisposable
		{
			// Token: 0x06003FB4 RID: 16308 RVA: 0x0015FC00 File Offset: 0x0015E200
			internal LineEnumerator(FormattedText text)
			{
				this._previousHeight = 0.0;
				this._previousLength = 0;
				this._previousLineBreak = null;
				this._textStorePosition = 0;
				this._lineCount = 0;
				this._totalHeight = 0.0;
				this._currentLine = null;
				this._nextLine = null;
				this._formatter = TextFormatter.FromCurrentDispatcher(text._textFormattingMode);
				this._that = text;
				if (this._that._textSourceImpl == null)
				{
					this._that._textSourceImpl = new FormattedText.TextSourceImplementation(this._that);
				}
			}

			// Token: 0x06003FB5 RID: 16309 RVA: 0x0015FC90 File Offset: 0x0015E290
			public void Dispose()
			{
				if (this._currentLine != null)
				{
					this._currentLine.Dispose();
					this._currentLine = null;
				}
				if (this._nextLine != null)
				{
					this._nextLine.Dispose();
					this._nextLine = null;
				}
			}

			// Token: 0x17000DE2 RID: 3554
			// (get) Token: 0x06003FB6 RID: 16310 RVA: 0x0015FCC6 File Offset: 0x0015E2C6
			internal int Position
			{
				get
				{
					return this._textStorePosition;
				}
			}

			// Token: 0x17000DE3 RID: 3555
			// (get) Token: 0x06003FB7 RID: 16311 RVA: 0x0015FCCE File Offset: 0x0015E2CE
			internal int Length
			{
				get
				{
					return this._previousLength;
				}
			}

			// Token: 0x17000DE4 RID: 3556
			// (get) Token: 0x06003FB8 RID: 16312 RVA: 0x0015FCD6 File Offset: 0x0015E2D6
			public TextLine Current
			{
				get
				{
					return this._currentLine;
				}
			}

			// Token: 0x17000DE5 RID: 3557
			// (get) Token: 0x06003FB9 RID: 16313 RVA: 0x0015FCDE File Offset: 0x0015E2DE
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17000DE6 RID: 3558
			// (get) Token: 0x06003FBA RID: 16314 RVA: 0x0015FCE6 File Offset: 0x0015E2E6
			internal double CurrentParagraphWidth
			{
				get
				{
					return this.MaxLineLength(this._lineCount);
				}
			}

			// Token: 0x06003FBB RID: 16315 RVA: 0x0015FCF4 File Offset: 0x0015E2F4
			private double MaxLineLength(int line)
			{
				if (this._that._maxTextWidths == null)
				{
					return this._that._maxTextWidth;
				}
				return this._that._maxTextWidths[Math.Min(line, this._that._maxTextWidths.Length - 1)];
			}

			// Token: 0x06003FBC RID: 16316 RVA: 0x0015FD30 File Offset: 0x0015E330
			public bool MoveNext()
			{
				if (this._currentLine == null)
				{
					if (this._that._text.Length == 0)
					{
						return false;
					}
					this._currentLine = this.FormatLine(this._that._textSourceImpl, this._textStorePosition, this.MaxLineLength(this._lineCount), this._that._defaultParaProps, null);
					if (this._totalHeight + this._currentLine.Height > this._that._maxTextHeight)
					{
						this._currentLine.Dispose();
						this._currentLine = null;
						return false;
					}
				}
				else
				{
					if (this._nextLine == null)
					{
						return false;
					}
					this._totalHeight += this._previousHeight;
					this._textStorePosition += this._previousLength;
					this._lineCount++;
					this._currentLine = this._nextLine;
					this._nextLine = null;
				}
				TextLineBreak textLineBreak = this._currentLine.GetTextLineBreak();
				if (this._textStorePosition + this._currentLine.Length < this._that._text.Length)
				{
					bool flag;
					if (this._lineCount + 1 >= this._that._maxLineCount)
					{
						flag = false;
					}
					else
					{
						this._nextLine = this.FormatLine(this._that._textSourceImpl, this._textStorePosition + this._currentLine.Length, this.MaxLineLength(this._lineCount + 1), this._that._defaultParaProps, textLineBreak);
						flag = (this._totalHeight + this._currentLine.Height + this._nextLine.Height <= this._that._maxTextHeight);
					}
					if (!flag)
					{
						if (this._nextLine != null)
						{
							this._nextLine.Dispose();
							this._nextLine = null;
						}
						if (this._that._trimming != TextTrimming.None && !this._currentLine.HasCollapsed)
						{
							TextWrapping textWrapping = this._that._defaultParaProps.TextWrapping;
							this._that._defaultParaProps.SetTextWrapping(TextWrapping.NoWrap);
							if (textLineBreak != null)
							{
								textLineBreak.Dispose();
							}
							this._currentLine.Dispose();
							this._currentLine = this.FormatLine(this._that._textSourceImpl, this._textStorePosition, this.MaxLineLength(this._lineCount), this._that._defaultParaProps, this._previousLineBreak);
							textLineBreak = this._currentLine.GetTextLineBreak();
							this._that._defaultParaProps.SetTextWrapping(textWrapping);
						}
					}
				}
				this._previousHeight = this._currentLine.Height;
				this._previousLength = this._currentLine.Length;
				if (this._previousLineBreak != null)
				{
					this._previousLineBreak.Dispose();
				}
				this._previousLineBreak = textLineBreak;
				return true;
			}

			// Token: 0x06003FBD RID: 16317 RVA: 0x0015FFDC File Offset: 0x0015E5DC
			private TextLine FormatLine(TextSource textSource, int textSourcePosition, double maxLineLength, TextParagraphProperties paraProps, TextLineBreak lineBreak)
			{
				TextLine textLine = this._formatter.FormatLine(textSource, textSourcePosition, maxLineLength, paraProps, lineBreak);
				if (this._that._trimming != TextTrimming.None && textLine.HasOverflowed && textLine.Length > 0)
				{
					SpanRider spanRider = new SpanRider(this._that._formatRuns, this._that._latestPosition, Math.Min(textSourcePosition + textLine.Length - 1, this._that._text.Length - 1));
					GenericTextRunProperties textRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
					TextCollapsingProperties textCollapsingProperties;
					if (this._that._trimming == TextTrimming.CharacterEllipsis)
					{
						textCollapsingProperties = new TextTrailingCharacterEllipsis(maxLineLength, textRunProperties);
					}
					else
					{
						textCollapsingProperties = new TextTrailingWordEllipsis(maxLineLength, textRunProperties);
					}
					TextLine textLine2 = textLine.Collapse(new TextCollapsingProperties[]
					{
						textCollapsingProperties
					});
					if (textLine2 != textLine)
					{
						textLine.Dispose();
						textLine = textLine2;
					}
				}
				return textLine;
			}

			// Token: 0x06003FBE RID: 16318 RVA: 0x001600AF File Offset: 0x0015E6AF
			public void Reset()
			{
				this._textStorePosition = 0;
				this._lineCount = 0;
				this._totalHeight = 0.0;
				this._currentLine = null;
				this._nextLine = null;
			}

			// Token: 0x040028B1 RID: 10417
			private int _textStorePosition;

			// Token: 0x040028B2 RID: 10418
			private int _lineCount;

			// Token: 0x040028B3 RID: 10419
			private double _totalHeight;

			// Token: 0x040028B4 RID: 10420
			private TextLine _currentLine;

			// Token: 0x040028B5 RID: 10421
			private TextLine _nextLine;

			// Token: 0x040028B6 RID: 10422
			private TextFormatter _formatter;

			// Token: 0x040028B7 RID: 10423
			private FormattedText _that;

			// Token: 0x040028B8 RID: 10424
			private double _previousHeight;

			// Token: 0x040028B9 RID: 10425
			private int _previousLength;

			// Token: 0x040028BA RID: 10426
			private TextLineBreak _previousLineBreak;
		}

		// Token: 0x02000643 RID: 1603
		private class TextSourceImplementation : TextSource
		{
			// Token: 0x06003FBF RID: 16319 RVA: 0x001600DC File Offset: 0x0015E6DC
			public TextSourceImplementation(FormattedText text)
			{
				this._that = text;
				base.PixelsPerDip = this._that.PixelsPerDip;
			}

			// Token: 0x06003FC0 RID: 16320 RVA: 0x001600FC File Offset: 0x0015E6FC
			public override TextRun GetTextRun(int textSourceCharacterIndex)
			{
				if (textSourceCharacterIndex >= this._that._text.Length)
				{
					return new TextEndOfParagraph(1);
				}
				SpanRider spanRider = new SpanRider(this._that._formatRuns, this._that._latestPosition, textSourceCharacterIndex);
				TextRunProperties textRunProperties = spanRider.CurrentElement as GenericTextRunProperties;
				TextRun result = new TextCharacters(this._that._text, textSourceCharacterIndex, spanRider.Length, textRunProperties);
				textRunProperties.PixelsPerDip = base.PixelsPerDip;
				return result;
			}

			// Token: 0x06003FC1 RID: 16321 RVA: 0x00160174 File Offset: 0x0015E774
			public override TextSpan<CultureSpecificCharacterBufferRange> GetPrecedingText(int textSourceCharacterIndexLimit)
			{
				CharacterBufferRange empty = CharacterBufferRange.Empty;
				CultureInfo culture = null;
				if (textSourceCharacterIndexLimit > 0)
				{
					SpanRider spanRider = new SpanRider(this._that._formatRuns, this._that._latestPosition, textSourceCharacterIndexLimit - 1);
					empty = new CharacterBufferRange(new CharacterBufferReference(this._that._text, spanRider.CurrentSpanStart), textSourceCharacterIndexLimit - spanRider.CurrentSpanStart);
					culture = ((TextRunProperties)spanRider.CurrentElement).CultureInfo;
				}
				return new TextSpan<CultureSpecificCharacterBufferRange>(empty.Length, new CultureSpecificCharacterBufferRange(culture, empty));
			}

			// Token: 0x06003FC2 RID: 16322 RVA: 0x00087AF7 File Offset: 0x000860F7
			public override int GetTextEffectCharacterIndexFromTextSourceCharacterIndex(int textSourceCharacterIndex)
			{
				throw new NotSupportedException();
			}

			// Token: 0x040028BB RID: 10427
			private FormattedText _that;
		}

		// Token: 0x02000646 RID: 1606
		private class CachedMetrics
		{
			// Token: 0x040028C2 RID: 10434
			public double Height;

			// Token: 0x040028C3 RID: 10435
			public double Baseline;

			// Token: 0x040028C4 RID: 10436
			public double Width;

			// Token: 0x040028C5 RID: 10437
			public double WidthIncludingTrailingWhitespace;

			// Token: 0x040028C6 RID: 10438
			public double Extent;

			// Token: 0x040028C7 RID: 10439
			public double OverhangAfter;

			// Token: 0x040028C8 RID: 10440
			public double OverhangLeading;

			// Token: 0x040028C9 RID: 10441
			public double OverhangTrailing;
		}
	}
}
