using System;

namespace System.Xml.Schema
{
	// Token: 0x02000307 RID: 775
	internal class Datatype_ENTITY : Datatype_NCName
	{
		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0010DA05 File Offset: 0x0010C605
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Entity;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06001F6B RID: 8043 RVA: 0x00072107 File Offset: 0x00070D07
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.ENTITY;
			}
		}
	}
}
