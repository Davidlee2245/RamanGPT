using System;

namespace System.Xml.Schema
{
	// Token: 0x020003B2 RID: 946
	internal enum ValidatorState
	{
		// Token: 0x0400147F RID: 5247
		None,
		// Token: 0x04001480 RID: 5248
		Start,
		// Token: 0x04001481 RID: 5249
		TopLevelAttribute,
		// Token: 0x04001482 RID: 5250
		TopLevelTextOrWS,
		// Token: 0x04001483 RID: 5251
		Element,
		// Token: 0x04001484 RID: 5252
		Attribute,
		// Token: 0x04001485 RID: 5253
		EndOfAttributes,
		// Token: 0x04001486 RID: 5254
		Text,
		// Token: 0x04001487 RID: 5255
		Whitespace,
		// Token: 0x04001488 RID: 5256
		EndElement,
		// Token: 0x04001489 RID: 5257
		SkipToEndElement,
		// Token: 0x0400148A RID: 5258
		Finish
	}
}
