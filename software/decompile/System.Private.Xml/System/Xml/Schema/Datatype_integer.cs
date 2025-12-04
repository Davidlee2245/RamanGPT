using System;

namespace System.Xml.Schema
{
	// Token: 0x02000309 RID: 777
	internal class Datatype_integer : Datatype_decimal
	{
		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001F79 RID: 8057 RVA: 0x0010D08F File Offset: 0x0010BC8F
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.Integer;
			}
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x0010DAC8 File Offset: 0x0010C6C8
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = this.FacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				decimal num;
				ex = XmlConvert.TryToInteger(s, out num);
				if (ex == null)
				{
					ex = this.FacetsChecker.CheckValueFacets(num, this);
					if (ex == null)
					{
						typedValue = num;
						return null;
					}
				}
			}
			return ex;
		}
	}
}
