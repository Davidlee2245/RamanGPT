using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000114 RID: 276
	internal interface IDtdAttributeListInfo
	{
		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06000CB2 RID: 3250
		string Prefix { get; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06000CB3 RID: 3251
		string LocalName { get; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06000CB4 RID: 3252
		bool HasNonCDataAttributes { get; }

		// Token: 0x06000CB5 RID: 3253
		IDtdAttributeInfo LookupAttribute(string prefix, string localName);

		// Token: 0x06000CB6 RID: 3254
		IEnumerable<IDtdDefaultAttributeInfo> LookupDefaultAttributes();

		// Token: 0x06000CB7 RID: 3255
		IDtdAttributeInfo LookupIdAttribute();
	}
}
