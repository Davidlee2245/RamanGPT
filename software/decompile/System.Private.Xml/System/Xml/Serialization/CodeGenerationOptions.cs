using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200058F RID: 1423
	[Flags]
	public enum CodeGenerationOptions
	{
		// Token: 0x0400209B RID: 8347
		[XmlIgnore]
		None = 0,
		// Token: 0x0400209C RID: 8348
		[XmlEnum("properties")]
		GenerateProperties = 1,
		// Token: 0x0400209D RID: 8349
		[XmlEnum("newAsync")]
		GenerateNewAsync = 2,
		// Token: 0x0400209E RID: 8350
		[XmlEnum("oldAsync")]
		GenerateOldAsync = 4,
		// Token: 0x0400209F RID: 8351
		[XmlEnum("order")]
		GenerateOrder = 8,
		// Token: 0x040020A0 RID: 8352
		[XmlEnum("enableDataBinding")]
		EnableDataBinding = 16
	}
}
