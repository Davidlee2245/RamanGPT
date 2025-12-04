using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000243 RID: 579
	internal class DocumentXPathNodeIterator_AllElemChildren : DocumentXPathNodeIterator_ElemDescendants
	{
		// Token: 0x06001891 RID: 6289 RVA: 0x000E7376 File Offset: 0x000E5F76
		internal DocumentXPathNodeIterator_AllElemChildren(DocumentXPathNavigator nav) : base(nav)
		{
		}

		// Token: 0x06001892 RID: 6290 RVA: 0x000E737F File Offset: 0x000E5F7F
		internal DocumentXPathNodeIterator_AllElemChildren(DocumentXPathNodeIterator_AllElemChildren other) : base(other)
		{
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x000E7388 File Offset: 0x000E5F88
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_AllElemChildren(this);
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x000E7390 File Offset: 0x000E5F90
		protected override bool Match(XmlNode node)
		{
			return node.NodeType == XmlNodeType.Element;
		}
	}
}
