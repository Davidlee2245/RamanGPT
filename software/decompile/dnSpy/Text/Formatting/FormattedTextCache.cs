using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000A5 RID: 165
	internal sealed class FormattedTextCache
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0001C38D File Offset: 0x0001A58D
		public FormattedTextCache(bool useDisplayMode)
		{
			this.textFormattingMode = (useDisplayMode ? TextFormattingMode.Display : TextFormattingMode.Ideal);
			this.dict = new Dictionary<TextFormattingRunProperties, FormattedTextCache.Info>();
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001C3B0 File Offset: 0x0001A5B0
		private FormattedTextCache.Info GetInfo(TextFormattingRunProperties props)
		{
			FormattedTextCache.Info info;
			if (this.dict.TryGetValue(props, out info))
			{
				return info;
			}
			info = new FormattedTextCache.Info(new FormattedText("Xg ", props.CultureInfo, FlowDirection.LeftToRight, props.Typeface, props.FontRenderingEmSize, props.ForegroundBrush, null, this.textFormattingMode));
			this.dict.Add(props, info);
			return info;
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001C40D File Offset: 0x0001A60D
		public double GetColumnWidth(TextFormattingRunProperties props)
		{
			return this.GetInfo(props).ColumnWidth;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001C41B File Offset: 0x0001A61B
		public double GetLineHeight(TextFormattingRunProperties props)
		{
			return this.GetInfo(props).LineHeight;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001C429 File Offset: 0x0001A629
		public double GetTextHeightAboveBaseline(TextFormattingRunProperties props)
		{
			return this.GetInfo(props).TextHeightAboveBaseline;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001C437 File Offset: 0x0001A637
		public double GetTextHeightBelowBaseline(TextFormattingRunProperties props)
		{
			return this.GetInfo(props).TextHeightBelowBaseline;
		}

		// Token: 0x040001ED RID: 493
		private readonly TextFormattingMode textFormattingMode;

		// Token: 0x040001EE RID: 494
		private readonly Dictionary<TextFormattingRunProperties, FormattedTextCache.Info> dict;

		// Token: 0x020007B5 RID: 1973
		private sealed class Info
		{
			// Token: 0x17001009 RID: 4105
			// (get) Token: 0x06003B01 RID: 15105 RVA: 0x000E498C File Offset: 0x000E2B8C
			public double ColumnWidth
			{
				get
				{
					return this.formattedText.WidthIncludingTrailingWhitespace - this.formattedText.Width;
				}
			}

			// Token: 0x1700100A RID: 4106
			// (get) Token: 0x06003B02 RID: 15106 RVA: 0x000E49A5 File Offset: 0x000E2BA5
			public double LineHeight
			{
				get
				{
					return this.formattedText.Height;
				}
			}

			// Token: 0x1700100B RID: 4107
			// (get) Token: 0x06003B03 RID: 15107 RVA: 0x000E49B2 File Offset: 0x000E2BB2
			public double TextHeightAboveBaseline
			{
				get
				{
					return this.formattedText.Baseline;
				}
			}

			// Token: 0x1700100C RID: 4108
			// (get) Token: 0x06003B04 RID: 15108 RVA: 0x000E49BF File Offset: 0x000E2BBF
			public double TextHeightBelowBaseline
			{
				get
				{
					return this.formattedText.Height - this.formattedText.Baseline;
				}
			}

			// Token: 0x06003B05 RID: 15109 RVA: 0x000E49D8 File Offset: 0x000E2BD8
			public Info(FormattedText formattedText)
			{
				this.formattedText = formattedText;
			}

			// Token: 0x040017D6 RID: 6102
			private readonly FormattedText formattedText;
		}
	}
}
