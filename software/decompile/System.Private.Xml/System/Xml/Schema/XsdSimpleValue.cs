using System;

namespace System.Xml.Schema
{
	// Token: 0x020002D9 RID: 729
	internal class XsdSimpleValue
	{
		// Token: 0x06001E59 RID: 7769 RVA: 0x0010B26C File Offset: 0x00109E6C
		public XsdSimpleValue(XmlSchemaSimpleType st, object value)
		{
			this._xmlType = st;
			this._typedValue = value;
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x0010B282 File Offset: 0x00109E82
		public XmlSchemaSimpleType XmlType
		{
			get
			{
				return this._xmlType;
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001E5B RID: 7771 RVA: 0x0010B28A File Offset: 0x00109E8A
		public object TypedValue
		{
			get
			{
				return this._typedValue;
			}
		}

		// Token: 0x04001029 RID: 4137
		private readonly XmlSchemaSimpleType _xmlType;

		// Token: 0x0400102A RID: 4138
		private readonly object _typedValue;
	}
}
