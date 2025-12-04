using System;

namespace System.Xml.Schema
{
	// Token: 0x02000300 RID: 768
	internal class Datatype_tokenV1Compat : Datatype_normalizedStringV1Compat
	{
		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0010D984 File Offset: 0x0010C584
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}
	}
}
