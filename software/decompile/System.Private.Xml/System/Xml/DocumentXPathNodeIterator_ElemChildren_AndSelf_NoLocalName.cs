using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000246 RID: 582
	internal sealed class DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName : DocumentXPathNodeIterator_ElemChildren_NoLocalName
	{
		// Token: 0x0600189D RID: 6301 RVA: 0x000E7446 File Offset: 0x000E6046
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(DocumentXPathNavigator nav, string nsAtom) : base(nav, nsAtom)
		{
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000E7450 File Offset: 0x000E6050
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName other) : base(other)
		{
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x000E7459 File Offset: 0x000E6059
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren_AndSelf_NoLocalName(this);
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x000E73B8 File Offset: 0x000E5FB8
		public override bool MoveNext()
		{
			if (this.CurrentPosition == 0)
			{
				DocumentXPathNavigator documentXPathNavigator = (DocumentXPathNavigator)this.Current;
				XmlNode xmlNode = (XmlNode)documentXPathNavigator.UnderlyingObject;
				if (xmlNode.NodeType == XmlNodeType.Element && this.Match(xmlNode))
				{
					base.SetPosition(1);
					return true;
				}
			}
			return base.MoveNext();
		}
	}
}
