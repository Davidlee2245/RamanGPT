using System;

namespace System.Xml.Schema
{
	// Token: 0x0200031A RID: 794
	internal class Datatype_char : Datatype_anySimpleType
	{
		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x0010E382 File Offset: 0x0010CF82
		public override Type ValueType
		{
			get
			{
				return Datatype_char.s_atomicValueType;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0010E389 File Offset: 0x0010CF89
		internal override Type ListValueType
		{
			get
			{
				return Datatype_char.s_listValueType;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x0010E390 File Offset: 0x0010CF90
		internal override int Compare(object value1, object value2)
		{
			return ((char)value1).CompareTo((char)value2);
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x0010E3B4 File Offset: 0x0010CFB4
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			object result;
			try
			{
				result = XmlConvert.ToChar(s);
			}
			catch (XmlSchemaException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				throw new XmlSchemaException(SR.Format(SR.Sch_InvalidValue, s), innerException);
			}
			return result;
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x0010E404 File Offset: 0x0010D004
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			char c;
			Exception ex = XmlConvert.TryToChar(s, out c);
			if (ex == null)
			{
				typedValue = c;
				return null;
			}
			return ex;
		}

		// Token: 0x040010E5 RID: 4325
		private static readonly Type s_atomicValueType = typeof(char);

		// Token: 0x040010E6 RID: 4326
		private static readonly Type s_listValueType = typeof(char[]);
	}
}
