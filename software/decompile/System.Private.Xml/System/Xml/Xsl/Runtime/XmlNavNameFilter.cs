using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x0200050A RID: 1290
	internal class XmlNavNameFilter : XmlNavigatorFilter
	{
		// Token: 0x06003290 RID: 12944 RVA: 0x00170E61 File Offset: 0x0016FA61
		public static XmlNavigatorFilter Create(string localName, string namespaceUri)
		{
			return new XmlNavNameFilter(localName, namespaceUri);
		}

		// Token: 0x06003291 RID: 12945 RVA: 0x00170E6A File Offset: 0x0016FA6A
		private XmlNavNameFilter(string localName, string namespaceUri)
		{
			this._localName = localName;
			this._namespaceUri = namespaceUri;
		}

		// Token: 0x06003292 RID: 12946 RVA: 0x00170E80 File Offset: 0x0016FA80
		public override bool MoveToContent(XPathNavigator navigator)
		{
			return navigator.MoveToChild(this._localName, this._namespaceUri);
		}

		// Token: 0x06003293 RID: 12947 RVA: 0x00170E94 File Offset: 0x0016FA94
		public override bool MoveToNextContent(XPathNavigator navigator)
		{
			return navigator.MoveToNext(this._localName, this._namespaceUri);
		}

		// Token: 0x06003294 RID: 12948 RVA: 0x00170E94 File Offset: 0x0016FA94
		public override bool MoveToFollowingSibling(XPathNavigator navigator)
		{
			return navigator.MoveToNext(this._localName, this._namespaceUri);
		}

		// Token: 0x06003295 RID: 12949 RVA: 0x00170EA8 File Offset: 0x0016FAA8
		public override bool MoveToPreviousSibling(XPathNavigator navigator)
		{
			return navigator.MoveToPrevious(this._localName, this._namespaceUri);
		}

		// Token: 0x06003296 RID: 12950 RVA: 0x00170EBC File Offset: 0x0016FABC
		public override bool MoveToFollowing(XPathNavigator navigator, XPathNavigator navEnd)
		{
			return navigator.MoveToFollowing(this._localName, this._namespaceUri, navEnd);
		}

		// Token: 0x06003297 RID: 12951 RVA: 0x00170ED1 File Offset: 0x0016FAD1
		public override bool IsFiltered(XPathNavigator navigator)
		{
			return navigator.LocalName != this._localName || navigator.NamespaceURI != this._namespaceUri;
		}

		// Token: 0x04001CBD RID: 7357
		private readonly string _localName;

		// Token: 0x04001CBE RID: 7358
		private readonly string _namespaceUri;
	}
}
