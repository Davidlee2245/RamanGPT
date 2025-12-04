using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000371 RID: 881
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		// Token: 0x040013B3 RID: 5043
		[XmlEnum("")]
		Empty = 0,
		// Token: 0x040013B4 RID: 5044
		[XmlEnum("substitution")]
		Substitution = 1,
		// Token: 0x040013B5 RID: 5045
		[XmlEnum("extension")]
		Extension = 2,
		// Token: 0x040013B6 RID: 5046
		[XmlEnum("restriction")]
		Restriction = 4,
		// Token: 0x040013B7 RID: 5047
		[XmlEnum("list")]
		List = 8,
		// Token: 0x040013B8 RID: 5048
		[XmlEnum("union")]
		Union = 16,
		// Token: 0x040013B9 RID: 5049
		[XmlEnum("#all")]
		All = 255,
		// Token: 0x040013BA RID: 5050
		[XmlIgnore]
		None = 256
	}
}
