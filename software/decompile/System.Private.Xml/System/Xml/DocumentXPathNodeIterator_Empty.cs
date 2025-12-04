using System;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000241 RID: 577
	internal sealed class DocumentXPathNodeIterator_Empty : XPathNodeIterator
	{
		// Token: 0x06001883 RID: 6275 RVA: 0x000E7229 File Offset: 0x000E5E29
		internal DocumentXPathNodeIterator_Empty(DocumentXPathNavigator nav)
		{
			this._nav = nav.Clone();
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x000E723D File Offset: 0x000E5E3D
		internal DocumentXPathNodeIterator_Empty(DocumentXPathNodeIterator_Empty other)
		{
			this._nav = other._nav.Clone();
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x000E7256 File Offset: 0x000E5E56
		public override XPathNodeIterator Clone()
		{
			return new DocumentXPathNodeIterator_Empty(this);
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00070238 File Offset: 0x0006EE38
		public override bool MoveNext()
		{
			return false;
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001887 RID: 6279 RVA: 0x000E725E File Offset: 0x000E5E5E
		public override XPathNavigator Current
		{
			get
			{
				return this._nav;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001888 RID: 6280 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int CurrentPosition
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001889 RID: 6281 RVA: 0x00070238 File Offset: 0x0006EE38
		public override int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04000D30 RID: 3376
		private readonly XPathNavigator _nav;
	}
}
