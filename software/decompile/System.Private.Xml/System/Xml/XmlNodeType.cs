using System;

namespace System.Xml
{
	// Token: 0x02000106 RID: 262
	public enum XmlNodeType
	{
		// Token: 0x040004F9 RID: 1273
		None,
		// Token: 0x040004FA RID: 1274
		Element,
		// Token: 0x040004FB RID: 1275
		Attribute,
		// Token: 0x040004FC RID: 1276
		Text,
		// Token: 0x040004FD RID: 1277
		CDATA,
		// Token: 0x040004FE RID: 1278
		EntityReference,
		// Token: 0x040004FF RID: 1279
		Entity,
		// Token: 0x04000500 RID: 1280
		ProcessingInstruction,
		// Token: 0x04000501 RID: 1281
		Comment,
		// Token: 0x04000502 RID: 1282
		Document,
		// Token: 0x04000503 RID: 1283
		DocumentType,
		// Token: 0x04000504 RID: 1284
		DocumentFragment,
		// Token: 0x04000505 RID: 1285
		Notation,
		// Token: 0x04000506 RID: 1286
		Whitespace,
		// Token: 0x04000507 RID: 1287
		SignificantWhitespace,
		// Token: 0x04000508 RID: 1288
		EndElement,
		// Token: 0x04000509 RID: 1289
		EndEntity,
		// Token: 0x0400050A RID: 1290
		XmlDeclaration
	}
}
