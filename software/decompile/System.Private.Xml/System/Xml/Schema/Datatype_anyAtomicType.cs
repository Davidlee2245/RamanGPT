using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E2 RID: 738
	internal class Datatype_anyAtomicType : Datatype_anySimpleType
	{
		// Token: 0x06001EB6 RID: 7862 RVA: 0x0010D019 File Offset: 0x0010BC19
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlAnyConverter.AnyAtomic;
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x000EAEFF File Offset: 0x000E9AFF
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}
	}
}
