using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FE RID: 766
	internal class Datatype_normalizedStringV1Compat : Datatype_string
	{
		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0010D978 File Offset: 0x0010C578
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
