using System;

namespace MS.Internal
{
	// Token: 0x02000106 RID: 262
	internal enum DirectionClass : byte
	{
		// Token: 0x040007AA RID: 1962
		Left,
		// Token: 0x040007AB RID: 1963
		Right,
		// Token: 0x040007AC RID: 1964
		ArabicNumber,
		// Token: 0x040007AD RID: 1965
		EuropeanNumber,
		// Token: 0x040007AE RID: 1966
		ArabicLetter,
		// Token: 0x040007AF RID: 1967
		EuropeanSeparator,
		// Token: 0x040007B0 RID: 1968
		CommonSeparator,
		// Token: 0x040007B1 RID: 1969
		EuropeanTerminator,
		// Token: 0x040007B2 RID: 1970
		NonSpacingMark,
		// Token: 0x040007B3 RID: 1971
		BoundaryNeutral,
		// Token: 0x040007B4 RID: 1972
		GenericNeutral,
		// Token: 0x040007B5 RID: 1973
		ParagraphSeparator,
		// Token: 0x040007B6 RID: 1974
		LeftToRightEmbedding,
		// Token: 0x040007B7 RID: 1975
		LeftToRightOverride,
		// Token: 0x040007B8 RID: 1976
		RightToLeftEmbedding,
		// Token: 0x040007B9 RID: 1977
		RightToLeftOverride,
		// Token: 0x040007BA RID: 1978
		PopDirectionalFormat,
		// Token: 0x040007BB RID: 1979
		SegmentSeparator,
		// Token: 0x040007BC RID: 1980
		WhiteSpace,
		// Token: 0x040007BD RID: 1981
		OtherNeutral,
		// Token: 0x040007BE RID: 1982
		ClassInvalid,
		// Token: 0x040007BF RID: 1983
		ClassMax
	}
}
