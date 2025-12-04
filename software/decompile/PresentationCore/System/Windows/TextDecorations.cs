using System;

namespace System.Windows
{
	// Token: 0x020002A3 RID: 675
	public static class TextDecorations
	{
		// Token: 0x06001D62 RID: 7522 RVA: 0x000E0B04 File Offset: 0x000DF104
		static TextDecorations()
		{
			TextDecoration textDecoration = new TextDecoration();
			textDecoration.Location = TextDecorationLocation.Underline;
			TextDecorations.underline = new TextDecorationCollection();
			TextDecorations.underline.Add(textDecoration);
			TextDecorations.underline.Freeze();
			textDecoration = new TextDecoration();
			textDecoration.Location = TextDecorationLocation.Strikethrough;
			TextDecorations.strikethrough = new TextDecorationCollection();
			TextDecorations.strikethrough.Add(textDecoration);
			TextDecorations.strikethrough.Freeze();
			textDecoration = new TextDecoration();
			textDecoration.Location = TextDecorationLocation.OverLine;
			TextDecorations.overLine = new TextDecorationCollection();
			TextDecorations.overLine.Add(textDecoration);
			TextDecorations.overLine.Freeze();
			textDecoration = new TextDecoration();
			textDecoration.Location = TextDecorationLocation.Baseline;
			TextDecorations.baseline = new TextDecorationCollection();
			TextDecorations.baseline.Add(textDecoration);
			TextDecorations.baseline.Freeze();
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001D63 RID: 7523 RVA: 0x000E0BC1 File Offset: 0x000DF1C1
		public static TextDecorationCollection Underline
		{
			get
			{
				return TextDecorations.underline;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x000E0BC8 File Offset: 0x000DF1C8
		public static TextDecorationCollection Strikethrough
		{
			get
			{
				return TextDecorations.strikethrough;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06001D65 RID: 7525 RVA: 0x000E0BCF File Offset: 0x000DF1CF
		public static TextDecorationCollection OverLine
		{
			get
			{
				return TextDecorations.overLine;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x000E0BD6 File Offset: 0x000DF1D6
		public static TextDecorationCollection Baseline
		{
			get
			{
				return TextDecorations.baseline;
			}
		}

		// Token: 0x040013C7 RID: 5063
		private static readonly TextDecorationCollection underline;

		// Token: 0x040013C8 RID: 5064
		private static readonly TextDecorationCollection strikethrough;

		// Token: 0x040013C9 RID: 5065
		private static readonly TextDecorationCollection overLine;

		// Token: 0x040013CA RID: 5066
		private static readonly TextDecorationCollection baseline;
	}
}
