using System;

namespace System.Xml.Schema
{
	// Token: 0x020002E3 RID: 739
	internal class Datatype_untypedAtomicType : Datatype_anyAtomicType
	{
		// Token: 0x06001EBA RID: 7866 RVA: 0x0010CFBC File Offset: 0x0010BBBC
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06001EBB RID: 7867 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001EBC RID: 7868 RVA: 0x000EAD75 File Offset: 0x000E9975
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UntypedAtomic;
			}
		}
	}
}
