using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FF RID: 767
	internal class Datatype_token : Datatype_normalizedString
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x0010D984 File Offset: 0x0010C584
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Token;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x000705DA File Offset: 0x0006F1DA
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}
	}
}
