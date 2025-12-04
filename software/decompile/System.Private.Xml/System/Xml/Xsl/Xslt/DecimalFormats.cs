using System;
using System.Collections.ObjectModel;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000407 RID: 1031
	internal class DecimalFormats : KeyedCollection<XmlQualifiedName, DecimalFormatDecl>
	{
		// Token: 0x06002A7B RID: 10875 RVA: 0x00147DB9 File Offset: 0x001469B9
		protected override XmlQualifiedName GetKeyForItem(DecimalFormatDecl format)
		{
			return format.Name;
		}
	}
}
