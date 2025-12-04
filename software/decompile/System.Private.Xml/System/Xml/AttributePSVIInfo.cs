using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000220 RID: 544
	internal class AttributePSVIInfo
	{
		// Token: 0x06001705 RID: 5893 RVA: 0x000DDAD3 File Offset: 0x000DC6D3
		internal AttributePSVIInfo()
		{
			this.attributeSchemaInfo = new XmlSchemaInfo();
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x000DDAE6 File Offset: 0x000DC6E6
		internal void Reset()
		{
			this.typedAttributeValue = null;
			this.localName = string.Empty;
			this.namespaceUri = string.Empty;
			this.attributeSchemaInfo.Clear();
		}

		// Token: 0x04000C36 RID: 3126
		internal string localName;

		// Token: 0x04000C37 RID: 3127
		internal string namespaceUri;

		// Token: 0x04000C38 RID: 3128
		internal object typedAttributeValue;

		// Token: 0x04000C39 RID: 3129
		internal XmlSchemaInfo attributeSchemaInfo;
	}
}
