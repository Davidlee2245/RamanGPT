using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030E RID: 782
	internal class Datatype_short : Datatype_int
	{
		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001F96 RID: 8086 RVA: 0x0010DD1C File Offset: 0x0010C91C
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_short.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001F97 RID: 8087 RVA: 0x0010DD23 File Offset: 0x0010C923
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Short;
			}
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x0010DD28 File Offset: 0x0010C928
		internal override int Compare(object value1, object value2)
		{
			return ((short)value1).CompareTo((short)value2);
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001F99 RID: 8089 RVA: 0x0010DD49 File Offset: 0x0010C949
		public override Type ValueType
		{
			get
			{
				return Datatype_short.s_atomicValueType;
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001F9A RID: 8090 RVA: 0x0010DD50 File Offset: 0x0010C950
		internal override Type ListValueType
		{
			get
			{
				return Datatype_short.s_listValueType;
			}
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x0010DD58 File Offset: 0x0010C958
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_short.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				short num;
				ex = XmlConvert.TryToInt16(s, out num);
				if (ex == null)
				{
					ex = Datatype_short.s_numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010CF RID: 4303
		private static readonly Type s_atomicValueType = typeof(short);

		// Token: 0x040010D0 RID: 4304
		private static readonly Type s_listValueType = typeof(short[]);

		// Token: 0x040010D1 RID: 4305
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(-32768m, 32767m);
	}
}
