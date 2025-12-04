using System;

namespace System.Xml.Schema
{
	// Token: 0x02000302 RID: 770
	internal class Datatype_NMTOKEN : Datatype_token
	{
		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06001F5C RID: 8028 RVA: 0x000A81A2 File Offset: 0x000A6DA2
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NmToken;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06001F5D RID: 8029 RVA: 0x00074775 File Offset: 0x00073375
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.NMTOKEN;
			}
		}
	}
}
