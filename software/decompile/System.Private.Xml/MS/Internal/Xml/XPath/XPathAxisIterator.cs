using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200004D RID: 77
	internal abstract class XPathAxisIterator : XPathNodeIterator
	{
		// Token: 0x060001FE RID: 510 RVA: 0x00075643 File Offset: 0x00074243
		public XPathAxisIterator(XPathNavigator nav, bool matchSelf)
		{
			this.nav = nav;
			this.matchSelf = matchSelf;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00075660 File Offset: 0x00074260
		public XPathAxisIterator(XPathNavigator nav, XPathNodeType type, bool matchSelf) : this(nav, matchSelf)
		{
			this.type = type;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00075671 File Offset: 0x00074271
		public XPathAxisIterator(XPathNavigator nav, string name, string namespaceURI, bool matchSelf) : this(nav, matchSelf)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (namespaceURI == null)
			{
				throw new ArgumentNullException("namespaceURI");
			}
			this.name = name;
			this.uri = namespaceURI;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x000756A8 File Offset: 0x000742A8
		public XPathAxisIterator(XPathAxisIterator it)
		{
			this.nav = it.nav.Clone();
			this.type = it.type;
			this.name = it.name;
			this.uri = it.uri;
			this.position = it.position;
			this.matchSelf = it.matchSelf;
			this.first = it.first;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0007571B File Offset: 0x0007431B
		public override XPathNavigator Current
		{
			get
			{
				return this.nav;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00075723 File Offset: 0x00074323
		public override int CurrentPosition
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0007572C File Offset: 0x0007432C
		protected virtual bool Matches
		{
			get
			{
				if (this.name == null)
				{
					return this.type == this.nav.NodeType || this.type == XPathNodeType.All || (this.type == XPathNodeType.Text && (this.nav.NodeType == XPathNodeType.Whitespace || this.nav.NodeType == XPathNodeType.SignificantWhitespace));
				}
				return this.nav.NodeType == XPathNodeType.Element && (this.name.Length == 0 || this.name == this.nav.LocalName) && this.uri == this.nav.NamespaceURI;
			}
		}

		// Token: 0x040000D8 RID: 216
		internal XPathNavigator nav;

		// Token: 0x040000D9 RID: 217
		internal XPathNodeType type;

		// Token: 0x040000DA RID: 218
		internal string name;

		// Token: 0x040000DB RID: 219
		internal string uri;

		// Token: 0x040000DC RID: 220
		internal int position;

		// Token: 0x040000DD RID: 221
		internal bool matchSelf;

		// Token: 0x040000DE RID: 222
		internal bool first = true;
	}
}
