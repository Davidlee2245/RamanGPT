using System;

namespace System.Xml.Schema
{
	// Token: 0x020002FD RID: 765
	internal class Datatype_normalizedString : Datatype_string
	{
		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06001F4E RID: 8014 RVA: 0x0010D978 File Offset: 0x0010C578
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NormalizedString;
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001F4F RID: 8015 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Replace;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001F50 RID: 8016 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}
	}
}
