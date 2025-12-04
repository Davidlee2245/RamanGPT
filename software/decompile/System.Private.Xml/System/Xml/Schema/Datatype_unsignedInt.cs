using System;

namespace System.Xml.Schema
{
	// Token: 0x02000312 RID: 786
	internal class Datatype_unsignedInt : Datatype_unsignedLong
	{
		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06001FB3 RID: 8115 RVA: 0x0010DF9D File Offset: 0x0010CB9D
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_unsignedInt.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001FB4 RID: 8116 RVA: 0x0010DFA4 File Offset: 0x0010CBA4
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.UnsignedInt;
			}
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x0010DFA8 File Offset: 0x0010CBA8
		internal override int Compare(object value1, object value2)
		{
			return ((uint)value1).CompareTo((uint)value2);
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x0010DFC9 File Offset: 0x0010CBC9
		public override Type ValueType
		{
			get
			{
				return Datatype_unsignedInt.s_atomicValueType;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x0010DFD0 File Offset: 0x0010CBD0
		internal override Type ListValueType
		{
			get
			{
				return Datatype_unsignedInt.s_listValueType;
			}
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x0010DFD8 File Offset: 0x0010CBD8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_unsignedInt.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				uint num;
				ex = XmlConvert.TryToUInt32(s, out num);
				if (ex == null)
				{
					ex = Datatype_unsignedInt.s_numeric10FacetsChecker.CheckValueFacets((long)((ulong)num), this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010D9 RID: 4313
		private static readonly Type s_atomicValueType = typeof(uint);

		// Token: 0x040010DA RID: 4314
		private static readonly Type s_listValueType = typeof(uint[]);

		// Token: 0x040010DB RID: 4315
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(0m, 4294967295m);
	}
}
