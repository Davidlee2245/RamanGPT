using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020005F7 RID: 1527
	internal class QNameComparer : IComparer
	{
		// Token: 0x06003DA6 RID: 15782 RVA: 0x0019F3F4 File Offset: 0x0019DFF4
		public int Compare(object o1, object o2)
		{
			XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)o1;
			XmlQualifiedName xmlQualifiedName2 = (XmlQualifiedName)o2;
			int num = string.Compare(xmlQualifiedName.Namespace, xmlQualifiedName2.Namespace, StringComparison.Ordinal);
			if (num == 0)
			{
				return string.Compare(xmlQualifiedName.Name, xmlQualifiedName2.Name, StringComparison.Ordinal);
			}
			return num;
		}
	}
}
