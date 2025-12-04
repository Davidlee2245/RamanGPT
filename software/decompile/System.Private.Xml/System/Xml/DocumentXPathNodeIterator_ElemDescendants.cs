using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000242 RID: 578
	internal abstract class DocumentXPathNodeIterator_ElemDescendants : XPathNodeIterator
	{
		// Token: 0x0600188A RID: 6282 RVA: 0x000E7266 File Offset: 0x000E5E66
		internal DocumentXPathNodeIterator_ElemDescendants(DocumentXPathNavigator nav)
		{
			this._nav = (DocumentXPathNavigator)nav.Clone();
			this._level = 0;
			this._position = 0;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000E728D File Offset: 0x000E5E8D
		internal DocumentXPathNodeIterator_ElemDescendants(DocumentXPathNodeIterator_ElemDescendants other)
		{
			this._nav = (DocumentXPathNavigator)other._nav.Clone();
			this._level = other._level;
			this._position = other._position;
		}

		// Token: 0x0600188C RID: 6284
		protected abstract bool Match(XmlNode node);

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600188D RID: 6285 RVA: 0x000E72C3 File Offset: 0x000E5EC3
		public override XPathNavigator Current
		{
			get
			{
				return this._nav;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600188E RID: 6286 RVA: 0x000E72CB File Offset: 0x000E5ECB
		public override int CurrentPosition
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000E72D3 File Offset: 0x000E5ED3
		protected void SetPosition(int pos)
		{
			this._position = pos;
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000E72DC File Offset: 0x000E5EDC
		public override bool MoveNext()
		{
			for (;;)
			{
				if (this._nav.MoveToFirstChild())
				{
					this._level++;
				}
				else
				{
					if (this._level == 0)
					{
						break;
					}
					while (!this._nav.MoveToNext())
					{
						this._level--;
						if (this._level == 0)
						{
							return false;
						}
						if (!this._nav.MoveToParent())
						{
							return false;
						}
					}
				}
				XmlNode xmlNode = (XmlNode)this._nav.UnderlyingObject;
				if (xmlNode.NodeType == XmlNodeType.Element && this.Match(xmlNode))
				{
					goto Block_5;
				}
			}
			return false;
			Block_5:
			this._position++;
			return true;
		}

		// Token: 0x04000D31 RID: 3377
		private readonly DocumentXPathNavigator _nav;

		// Token: 0x04000D32 RID: 3378
		private int _level;

		// Token: 0x04000D33 RID: 3379
		private int _position;
	}
}
