using System;

namespace dnSpy.Text.Tagging.Xml
{
	// Token: 0x0200005B RID: 91
	internal enum XmlKind
	{
		// Token: 0x04000124 RID: 292
		EntityReference,
		// Token: 0x04000125 RID: 293
		Text,
		// Token: 0x04000126 RID: 294
		TextWhitespace,
		// Token: 0x04000127 RID: 295
		Delimiter,
		// Token: 0x04000128 RID: 296
		Comment,
		// Token: 0x04000129 RID: 297
		ElementWhitespace,
		// Token: 0x0400012A RID: 298
		ElementName,
		// Token: 0x0400012B RID: 299
		AttributeName,
		// Token: 0x0400012C RID: 300
		AttributeQuote,
		// Token: 0x0400012D RID: 301
		AttributeValue,
		// Token: 0x0400012E RID: 302
		AttributeValueXaml
	}
}
