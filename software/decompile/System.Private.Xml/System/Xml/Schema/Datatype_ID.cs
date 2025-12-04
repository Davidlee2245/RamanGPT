using System;

namespace System.Xml.Schema
{
	// Token: 0x02000305 RID: 773
	internal class Datatype_ID : Datatype_NCName
	{
		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06001F64 RID: 8036 RVA: 0x0010D9F5 File Offset: 0x0010C5F5
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Id;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06001F65 RID: 8037 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ID;
			}
		}
	}
}
