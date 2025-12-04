using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030C RID: 780
	internal class Datatype_long : Datatype_integer
	{
		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001F85 RID: 8069 RVA: 0x0010DB78 File Offset: 0x0010C778
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_long.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06001F86 RID: 8070 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool HasValueFacets
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001F87 RID: 8071 RVA: 0x0010DB7F File Offset: 0x0010C77F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Long;
			}
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x0010DB84 File Offset: 0x0010C784
		internal override int Compare(object value1, object value2)
		{
			return ((long)value1).CompareTo((long)value2);
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x0010DBA5 File Offset: 0x0010C7A5
		public override Type ValueType
		{
			get
			{
				return Datatype_long.s_atomicValueType;
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001F8A RID: 8074 RVA: 0x0010DBAC File Offset: 0x0010C7AC
		internal override Type ListValueType
		{
			get
			{
				return Datatype_long.s_listValueType;
			}
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x0010DBB4 File Offset: 0x0010C7B4
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_long.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				long num;
				ex = XmlConvert.TryToInt64(s, out num);
				if (ex == null)
				{
					ex = Datatype_long.s_numeric10FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010C9 RID: 4297
		private static readonly Type s_atomicValueType = typeof(long);

		// Token: 0x040010CA RID: 4298
		private static readonly Type s_listValueType = typeof(long[]);

		// Token: 0x040010CB RID: 4299
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(-9223372036854775808m, 9223372036854775807m);
	}
}
