using System;

namespace System.Xml.Schema
{
	// Token: 0x02000304 RID: 772
	internal class Datatype_NCName : Datatype_Name
	{
		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06001F61 RID: 8033 RVA: 0x0010D9A8 File Offset: 0x0010C5A8
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.NCName;
			}
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x0010D9AC File Offset: 0x0010C5AC
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			Exception ex = DatatypeImplementation.stringFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				ex = DatatypeImplementation.stringFacetsChecker.CheckValueFacets(s, this);
				if (ex == null)
				{
					nameTable.Add(s);
					typedValue = s;
					return null;
				}
			}
			return ex;
		}
	}
}
