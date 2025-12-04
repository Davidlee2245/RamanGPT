using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x02000113 RID: 275
	internal interface IDtdInfo
	{
		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000CAB RID: 3243
		XmlQualifiedName Name { get; }

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x06000CAC RID: 3244
		string InternalDtdSubset { get; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06000CAD RID: 3245
		bool HasDefaultAttributes { get; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06000CAE RID: 3246
		bool HasNonCDataAttributes { get; }

		// Token: 0x06000CAF RID: 3247
		IDtdAttributeListInfo LookupAttributeList(string prefix, string localName);

		// Token: 0x06000CB0 RID: 3248
		IEnumerable<IDtdAttributeListInfo> GetAttributeLists();

		// Token: 0x06000CB1 RID: 3249
		IDtdEntityInfo LookupEntity(string name);
	}
}
