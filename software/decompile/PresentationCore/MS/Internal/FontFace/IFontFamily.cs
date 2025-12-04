using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;

namespace MS.Internal.FontFace
{
	// Token: 0x02000135 RID: 309
	internal interface IFontFamily
	{
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000FCD RID: 4045
		IDictionary<XmlLanguage, string> Names { get; }

		// Token: 0x06000FCE RID: 4046
		double Baseline(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode);

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000FCF RID: 4047
		double BaselineDesign { get; }

		// Token: 0x06000FD0 RID: 4048
		double LineSpacing(double emSize, double toReal, double pixelsPerDip, TextFormattingMode textFormattingMode);

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000FD1 RID: 4049
		double LineSpacingDesign { get; }

		// Token: 0x06000FD2 RID: 4050
		ITypefaceMetrics GetTypefaceMetrics(FontStyle style, FontWeight weight, FontStretch stretch);

		// Token: 0x06000FD3 RID: 4051
		IDeviceFont GetDeviceFont(FontStyle style, FontWeight weight, FontStretch stretch);

		// Token: 0x06000FD4 RID: 4052
		bool GetMapTargetFamilyNameAndScale(CharacterBufferRange unicodeString, CultureInfo culture, CultureInfo digitCulture, double defaultSizeInEm, out int cchAdvance, out string targetFamilyName, out double scaleInEm);

		// Token: 0x06000FD5 RID: 4053
		ICollection<Typeface> GetTypefaces(FontFamilyIdentifier familyIdentifier);
	}
}
