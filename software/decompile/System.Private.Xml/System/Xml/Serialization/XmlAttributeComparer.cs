using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020005F5 RID: 1525
	internal class XmlAttributeComparer : IComparer
	{
		// Token: 0x06003DA2 RID: 15778 RVA: 0x0019F354 File Offset: 0x0019DF54
		public int Compare(object o1, object o2)
		{
			XmlAttribute xmlAttribute = (XmlAttribute)o1;
			XmlAttribute xmlAttribute2 = (XmlAttribute)o2;
			int num = string.Compare(xmlAttribute.NamespaceURI, xmlAttribute2.NamespaceURI, StringComparison.Ordinal);
			if (num == 0)
			{
				return string.Compare(xmlAttribute.Name, xmlAttribute2.Name, StringComparison.Ordinal);
			}
			return num;
		}
	}
}
