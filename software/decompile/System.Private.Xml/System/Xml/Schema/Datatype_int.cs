using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030D RID: 781
	internal class Datatype_int : Datatype_long
	{
		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001F8E RID: 8078 RVA: 0x0010DC51 File Offset: 0x0010C851
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_int.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001F8F RID: 8079 RVA: 0x0010DC58 File Offset: 0x0010C858
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Int;
			}
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0010DC5C File Offset: 0x0010C85C
		internal override int Compare(object value1, object value2)
		{
			return ((int)value1).CompareTo((int)value2);
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x0010DC7D File Offset: 0x0010C87D
		public override Type ValueType
		{
			get
			{
				return Datatype_int.s_atomicValueType;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001F92 RID: 8082 RVA: 0x0010DC84 File Offset: 0x0010C884
		internal override Type ListValueType
		{
			get
			{
				return Datatype_int.s_listValueType;
			}
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x0010DC8C File Offset: 0x0010C88C
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_int.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				int num;
				ex = XmlConvert.TryToInt32(s, out num);
				if (ex == null)
				{
					ex = Datatype_int.s_numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010CC RID: 4300
		private static readonly Type s_atomicValueType = typeof(int);

		// Token: 0x040010CD RID: 4301
		private static readonly Type s_listValueType = typeof(int[]);

		// Token: 0x040010CE RID: 4302
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(-2147483648m, 2147483647m);
	}
}
