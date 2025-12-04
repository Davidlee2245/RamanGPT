using System;

namespace System.Xml.Schema
{
	// Token: 0x020003B1 RID: 945
	[Flags]
	public enum XmlSchemaValidationFlags
	{
		// Token: 0x04001478 RID: 5240
		None = 0,
		// Token: 0x04001479 RID: 5241
		ProcessInlineSchema = 1,
		// Token: 0x0400147A RID: 5242
		ProcessSchemaLocation = 2,
		// Token: 0x0400147B RID: 5243
		ReportValidationWarnings = 4,
		// Token: 0x0400147C RID: 5244
		ProcessIdentityConstraints = 8,
		// Token: 0x0400147D RID: 5245
		AllowXmlAttributes = 16
	}
}
