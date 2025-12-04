using System;
using MS.Internal.Text.TextInterface;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000216 RID: 534
	public abstract class TextRunTypographyProperties
	{
		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001A01 RID: 6657
		public abstract bool StandardLigatures { get; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001A02 RID: 6658
		public abstract bool ContextualLigatures { get; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001A03 RID: 6659
		public abstract bool DiscretionaryLigatures { get; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001A04 RID: 6660
		public abstract bool HistoricalLigatures { get; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001A05 RID: 6661
		public abstract bool ContextualAlternates { get; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06001A06 RID: 6662
		public abstract bool HistoricalForms { get; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06001A07 RID: 6663
		public abstract bool Kerning { get; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06001A08 RID: 6664
		public abstract bool CapitalSpacing { get; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001A09 RID: 6665
		public abstract bool CaseSensitiveForms { get; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06001A0A RID: 6666
		public abstract bool StylisticSet1 { get; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06001A0B RID: 6667
		public abstract bool StylisticSet2 { get; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06001A0C RID: 6668
		public abstract bool StylisticSet3 { get; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06001A0D RID: 6669
		public abstract bool StylisticSet4 { get; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06001A0E RID: 6670
		public abstract bool StylisticSet5 { get; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06001A0F RID: 6671
		public abstract bool StylisticSet6 { get; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06001A10 RID: 6672
		public abstract bool StylisticSet7 { get; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001A11 RID: 6673
		public abstract bool StylisticSet8 { get; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001A12 RID: 6674
		public abstract bool StylisticSet9 { get; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06001A13 RID: 6675
		public abstract bool StylisticSet10 { get; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06001A14 RID: 6676
		public abstract bool StylisticSet11 { get; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06001A15 RID: 6677
		public abstract bool StylisticSet12 { get; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06001A16 RID: 6678
		public abstract bool StylisticSet13 { get; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06001A17 RID: 6679
		public abstract bool StylisticSet14 { get; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06001A18 RID: 6680
		public abstract bool StylisticSet15 { get; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06001A19 RID: 6681
		public abstract bool StylisticSet16 { get; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06001A1A RID: 6682
		public abstract bool StylisticSet17 { get; }

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06001A1B RID: 6683
		public abstract bool StylisticSet18 { get; }

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06001A1C RID: 6684
		public abstract bool StylisticSet19 { get; }

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06001A1D RID: 6685
		public abstract bool StylisticSet20 { get; }

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001A1E RID: 6686
		public abstract bool SlashedZero { get; }

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001A1F RID: 6687
		public abstract bool MathematicalGreek { get; }

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001A20 RID: 6688
		public abstract bool EastAsianExpertForms { get; }

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001A21 RID: 6689
		public abstract FontVariants Variants { get; }

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001A22 RID: 6690
		public abstract FontCapitals Capitals { get; }

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001A23 RID: 6691
		public abstract FontFraction Fraction { get; }

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06001A24 RID: 6692
		public abstract FontNumeralStyle NumeralStyle { get; }

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06001A25 RID: 6693
		public abstract FontNumeralAlignment NumeralAlignment { get; }

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06001A26 RID: 6694
		public abstract FontEastAsianWidths EastAsianWidths { get; }

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06001A27 RID: 6695
		public abstract FontEastAsianLanguage EastAsianLanguage { get; }

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06001A28 RID: 6696
		public abstract int StandardSwashes { get; }

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06001A29 RID: 6697
		public abstract int ContextualSwashes { get; }

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06001A2A RID: 6698
		public abstract int StylisticAlternates { get; }

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06001A2B RID: 6699
		public abstract int AnnotationAlternates { get; }

		// Token: 0x06001A2C RID: 6700 RVA: 0x000D5601 File Offset: 0x000D3C01
		protected void OnPropertiesChanged()
		{
			this._features = null;
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x000D560A File Offset: 0x000D3C0A
		// (set) Token: 0x06001A2E RID: 6702 RVA: 0x000D5612 File Offset: 0x000D3C12
		internal DWriteFontFeature[] CachedFeatureSet
		{
			get
			{
				return this._features;
			}
			set
			{
				this._features = value;
			}
		}

		// Token: 0x04000FF8 RID: 4088
		private DWriteFontFeature[] _features;
	}
}
