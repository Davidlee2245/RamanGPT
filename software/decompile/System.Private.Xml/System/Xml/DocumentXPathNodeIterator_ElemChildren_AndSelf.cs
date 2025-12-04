using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000248 RID: 584
	internal sealed class DocumentXPathNodeIterator_ElemChildren_AndSelf : DocumentXPathNodeIterator_ElemChildren
	{
		// Token: 0x060018A5 RID: 6309 RVA: 0x000E74C9 File Offset: 0x000E60C9
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf(DocumentXPathNavigator nav, string localNameAtom, string nsAtom) : base(nav, localNameAtom, nsAtom)
		{
		}

		// Token: 0x060018A6 RID: 6310 RVA: 0x000E74D4 File Offset: 0x000E60D4
		internal DocumentXPathNodeIterator_ElemChildren_AndSelf(DocumentXPathNodeIterator_ElemChildren_AndSelf other) : base(other)
		{
		}

		// Token: 0x060018A7 RID: 6311 RVA: 0x000E74DD File Offset: 0x000E60DD
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_ElemChildren_AndSelf(this);
		}

		// Token: 0x060018A8 RID: 6312 RVA: 0x000E73B8 File Offset: 0x000E5FB8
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
