using System;
using System.Globalization;
using MS.Internal.FontCache;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000173 RID: 371
	public abstract class TextRunProperties
	{
		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600125A RID: 4698
		public abstract Typeface Typeface { get; }

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600125B RID: 4699
		public abstract double FontRenderingEmSize { get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600125C RID: 4700
		public abstract double FontHintingEmSize { get; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600125D RID: 4701
		public abstract TextDecorationCollection TextDecorations { get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x0600125E RID: 4702
		public abstract Brush ForegroundBrush { get; }

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x0600125F RID: 4703
		public abstract Brush BackgroundBrush { get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001260 RID: 4704
		public abstract CultureInfo CultureInfo { get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001261 RID: 4705
		public abstract TextEffectCollection TextEffects { get; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001262 RID: 4706 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		public virtual BaselineAlignment BaselineAlignment
		{
			get
			{
				return BaselineAlignment.Baseline;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001263 RID: 4707 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual TextRunTypographyProperties TypographyProperties
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x000884F9 File Offset: 0x00086AF9
		public virtual NumberSubstitution NumberSubstitution
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x000B6CA4 File Offset: 0x000B52A4
		// (set) Token: 0x06001266 RID: 4710 RVA: 0x000B6CAC File Offset: 0x000B52AC
		public double PixelsPerDip
		{
			get
			{
				return this._pixelsPerDip;
			}
			set
			{
				this._pixelsPerDip = value;
			}
		}

		// Token: 0x04000CB2 RID: 3250
		private double _pixelsPerDip = (double)Util.PixelsPerDip;
	}
}
