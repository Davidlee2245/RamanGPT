using System;

namespace System.Xml.Schema
{
	// Token: 0x0200033F RID: 831
	internal enum AttributeMatchState
	{
		// Token: 0x04001189 RID: 4489
		AttributeFound,
		// Token: 0x0400118A RID: 4490
		AnyIdAttributeFound,
		// Token: 0x0400118B RID: 4491
		UndeclaredElementAndAttribute,
		// Token: 0x0400118C RID: 4492
		UndeclaredAttribute,
		// Token: 0x0400118D RID: 4493
		AnyAttributeLax,
		// Token: 0x0400118E RID: 4494
		AnyAttributeSkip,
		// Token: 0x0400118F RID: 4495
		ProhibitedAnyAttribute,
		// Token: 0x04001190 RID: 4496
		ProhibitedAttribute,
		// Token: 0x04001191 RID: 4497
		AttributeNameMismatch,
		// Token: 0x04001192 RID: 4498
		ValidateAttributeInvalidCall
	}
}
