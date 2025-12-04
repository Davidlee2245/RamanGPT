using System;

namespace System.Xml.Schema
{
	// Token: 0x0200031C RID: 796
	internal class Datatype_uuid : Datatype_anySimpleType
	{
		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x0010E509 File Offset: 0x0010D109
		public override Type ValueType
		{
			get
			{
				return Datatype_uuid.s_atomicValueType;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x0010E510 File Offset: 0x0010D110
		internal override Type ListValueType
		{
			get
			{
				return Datatype_uuid.s_listValueType;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x00070238 File Offset: 0x0006EE38
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x0010E518 File Offset: 0x0010D118
		internal override int Compare(object value1, object value2)
		{
			if (!((Guid)value1).Equals(value2))
			{
				return -1;
			}
			return 0;
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x0010E540 File Offset: 0x0010D140
		public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr)
		{
			object result;
			try
			{
				result = XmlConvert.ToGuid(s);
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

		// Token: 0x06001FEB RID: 8171 RVA: 0x0010E590 File Offset: 0x0010D190
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Guid guid;
			Exception ex = XmlConvert.TryToGuid(s, out guid);
			if (ex == null)
			{
				typedValue = guid;
				return null;
			}
			return ex;
		}

		// Token: 0x040010E7 RID: 4327
		private static readonly Type s_atomicValueType = typeof(Guid);

		// Token: 0x040010E8 RID: 4328
		private static readonly Type s_listValueType = typeof(Guid[]);
	}
}
