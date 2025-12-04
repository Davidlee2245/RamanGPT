using System;

namespace System.Xml.Schema
{
	// Token: 0x02000306 RID: 774
	internal class Datatype_IDREF : Datatype_NCName
	{
		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06001F67 RID: 8039 RVA: 0x0010DA01 File Offset: 0x0010C601
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Idref;
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001F68 RID: 8040 RVA: 0x000705DA File Offset: 0x0006F1DA
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.IDREF;
			}
		}
	}
}
