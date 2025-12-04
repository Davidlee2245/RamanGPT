using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000244 RID: 580
	internal sealed class DocumentXPathNodeIterator_AllElemChildren_AndSelf : DocumentXPathNodeIterator_AllElemChildren
	{
		// Token: 0x06001895 RID: 6293 RVA: 0x000E739B File Offset: 0x000E5F9B
		internal DocumentXPathNodeIterator_AllElemChildren_AndSelf(DocumentXPathNavigator nav) : base(nav)
		{
		}

		// Token: 0x06001896 RID: 6294 RVA: 0x000E73A4 File Offset: 0x000E5FA4
		internal DocumentXPathNodeIterator_AllElemChildren_AndSelf(DocumentXPathNodeIterator_AllElemChildren_AndSelf other) : base(other)
		{
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x000E73AD File Offset: 0x000E5FAD
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_AllElemChildren_AndSelf(this);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x000E73B8 File Offset: 0x000E5FB8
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
