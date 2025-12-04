using System;

namespace System.Xml
{
	// Token: 0x02000115 RID: 277
	internal interface IDtdAttributeInfo
	{
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000CB8 RID: 3256
		string Prefix { get; }

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000CB9 RID: 3257
		string LocalName { get; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000CBA RID: 3258
		int LineNumber { get; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000CBB RID: 3259
		int LinePosition { get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000CBC RID: 3260
		bool IsNonCDataType { get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000CBD RID: 3261
		bool IsDeclaredInExternal { get; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000CBE RID: 3262
		bool IsXmlAttribute { get; }
	}
}
