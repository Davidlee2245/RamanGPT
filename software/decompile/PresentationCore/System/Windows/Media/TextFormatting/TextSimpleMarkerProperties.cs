using System;
using MS.Internal.PresentationCore;
using MS.Internal.TextFormatting;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000856 RID: 2134
	public class TextSimpleMarkerProperties : TextMarkerProperties
	{
		// Token: 0x06005415 RID: 21525 RVA: 0x0019AD4C File Offset: 0x0019934C
		public TextSimpleMarkerProperties(TextMarkerStyle style, double offset, int autoNumberingIndex, TextParagraphProperties textParagraphProperties)
		{
			if (textParagraphProperties == null)
			{
				throw new ArgumentNullException("textParagraphProperties");
			}
			this._offset = offset;
			if (style != TextMarkerStyle.None)
			{
				if (!TextMarkerSource.IsKnownSymbolMarkerStyle(style))
				{
					if (!TextMarkerSource.IsKnownIndexMarkerStyle(style))
					{
						throw new ArgumentException(SR.Get("Enum_Invalid", new object[]
						{
							typeof(TextMarkerStyle)
						}), "style");
					}
					if (autoNumberingIndex < 1)
					{
						throw new ArgumentOutOfRangeException("autoNumberingIndex", SR.Get("ParameterCannotBeLessThan", new object[]
						{
							1
						}));
					}
				}
				this._textSource = new TextMarkerSource(textParagraphProperties, style, autoNumberingIndex);
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06005416 RID: 21526 RVA: 0x0019ADE7 File Offset: 0x001993E7
		public sealed override double Offset
		{
			get
			{
				return this._offset;
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06005417 RID: 21527 RVA: 0x0019ADEF File Offset: 0x001993EF
		public sealed override TextSource TextSource
		{
			get
			{
				return this._textSource;
			}
		}

		// Token: 0x04002F34 RID: 12084
		private double _offset;

		// Token: 0x04002F35 RID: 12085
		private TextSource _textSource;
	}
}
