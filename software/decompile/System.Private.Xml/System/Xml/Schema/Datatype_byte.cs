using System;

namespace System.Xml.Schema
{
	// Token: 0x0200030F RID: 783
	internal class Datatype_byte : Datatype_short
	{
		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x0010DDE8 File Offset: 0x0010C9E8
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return Datatype_byte.s_numeric10FacetsChecker;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001F9F RID: 8095 RVA: 0x0010DDEF File Offset: 0x0010C9EF
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Byte;
			}
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x0010DDF4 File Offset: 0x0010C9F4
		internal override int Compare(object value1, object value2)
		{
			return ((sbyte)value1).CompareTo((sbyte)value2);
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001FA1 RID: 8097 RVA: 0x0010DE15 File Offset: 0x0010CA15
		public override Type ValueType
		{
			get
			{
				return Datatype_byte.s_atomicValueType;
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001FA2 RID: 8098 RVA: 0x0010DE1C File Offset: 0x0010CA1C
		internal override Type ListValueType
		{
			get
			{
				return Datatype_byte.s_listValueType;
			}
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x0010DE24 File Offset: 0x0010CA24
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = Datatype_byte.s_numeric10FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				sbyte b;
				ex = XmlConvert.TryToSByte(s, out b);
				if (ex == null)
				{
					ex = Datatype_byte.s_numeric10FacetsChecker.CheckValueFacets((short)b, this);
					if (ex == null)
					{
						typedValue = b;
						return null;
					}
				}
			}
			return ex;
		}

		// Token: 0x040010D2 RID: 4306
		private static readonly Type s_atomicValueType = typeof(sbyte);

		// Token: 0x040010D3 RID: 4307
		private static readonly Type s_listValueType = typeof(sbyte[]);

		// Token: 0x040010D4 RID: 4308
		private static readonly FacetsChecker s_numeric10FacetsChecker = new Numeric10FacetsChecker(-128m, 127m);
	}
}
