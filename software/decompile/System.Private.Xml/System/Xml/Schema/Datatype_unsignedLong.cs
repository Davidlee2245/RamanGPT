using System;

namespace System.Xml.Schema
{
	// Token: 0x02000311 RID: 785
	internal class Datatype_unsignedLong : Datatype_nonNegativeInteger
	{
		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001FAB RID: 8107 RVA: 0x0010DED4 File Offset: 0x0010CAD4
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedLong.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x0010DEDB File Offset: 0x0010CADB
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedLong;
			}
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x0010DEE0 File Offset: 0x0010CAE0
		internal override int Compare(object value1, object value2)
		{
			return ((ulong)value1).CompareTo((ulong)value2);
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x0010DF01 File Offset: 0x0010CB01
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedLong.s_atomicValueType;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06001FAF RID: 8111 RVA: 0x0010DF08 File Offset: 0x0010CB08
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedLong.s_listValueType;
			}
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x0010DF10 File Offset: 0x0010CB10
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedLong.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ulong num;
				ex = XmlConvert.TryToUInt64(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedLong.s_numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010D6 RID: 4310
		private static readonly Type s_atomicValueType = typeof(ulong);

		// Token: 0x040010D7 RID: 4311
		private static readonly Type s_listValueType = typeof(ulong[]);

		// Token: 0x040010D8 RID: 4312
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 18446744073709551615m);
	}
}
