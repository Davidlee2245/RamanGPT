using System;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000562 RID: 1378
	internal enum PossibleXmlStates
	{
		// Token: 0x04001F5E RID: 8030
		None,
		// Token: 0x04001F5F RID: 8031
		WithinSequence,
		// Token: 0x04001F60 RID: 8032
		EnumAttrs,
		// Token: 0x04001F61 RID: 8033
		WithinContent,
		// Token: 0x04001F62 RID: 8034
		WithinAttr,
		// Token: 0x04001F63 RID: 8035
		WithinComment,
		// Token: 0x04001F64 RID: 8036
		WithinPI,
		// Token: 0x04001F65 RID: 8037
		Any
	}
}
