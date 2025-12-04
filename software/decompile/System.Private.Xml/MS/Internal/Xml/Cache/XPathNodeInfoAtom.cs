using System;
using System.Text;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000067 RID: 103
	internal sealed class XPathNodeInfoAtom : IEquatable<XPathNodeInfoAtom>
	{
		// Token: 0x0600032E RID: 814 RVA: 0x0007A28E File Offset: 0x00078E8E
		public XPathNodeInfoAtom(XPathNodePageInfo pageInfo)
		{
			this._pageInfo = pageInfo;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0007A2A0 File Offset: 0x00078EA0
		public XPathNodeInfoAtom(string localName, string namespaceUri, string prefix, string baseUri, XPathNode[] pageParent, XPathNode[] pageSibling, XPathNode[] pageSimilar, XPathDocument doc, int lineNumBase, int linePosBase)
		{
			this.Init(localName, namespaceUri, prefix, baseUri, pageParent, pageSibling, pageSimilar, doc, lineNumBase, linePosBase);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0007A2CC File Offset: 0x00078ECC
		public void Init(string localName, string namespaceUri, string prefix, string baseUri, XPathNode[] pageParent, XPathNode[] pageSibling, XPathNode[] pageSimilar, XPathDocument doc, int lineNumBase, int linePosBase)
		{
			this._localName = localName;
			this._namespaceUri = namespaceUri;
			this._prefix = prefix;
			this._baseUri = baseUri;
			this._pageParent = pageParent;
			this._pageSibling = pageSibling;
			this._pageSimilar = pageSimilar;
			this._doc = doc;
			this._lineNumBase = lineNumBase;
			this._linePosBase = linePosBase;
			this._next = null;
			this._pageInfo = null;
			this._hashCode = 0;
			this._localNameHash = 0;
			for (int i = 0; i < this._localName.Length; i++)
			{
				this._localNameHash += (this._localNameHash << 7 ^ (int)this._localName[i]);
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0007A37A File Offset: 0x00078F7A
		public XPathNodePageInfo PageInfo
		{
			get
			{
				return this._pageInfo;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000332 RID: 818 RVA: 0x0007A382 File Offset: 0x00078F82
		public string LocalName
		{
			get
			{
				return this._localName;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0007A38A File Offset: 0x00078F8A
		public string NamespaceUri
		{
			get
			{
				return this._namespaceUri;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0007A392 File Offset: 0x00078F92
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0007A39A File Offset: 0x00078F9A
		public string BaseUri
		{
			get
			{
				return this._baseUri;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000336 RID: 822 RVA: 0x0007A3A2 File Offset: 0x00078FA2
		public XPathNode[] SiblingPage
		{
			get
			{
				return this._pageSibling;
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0007A3AA File Offset: 0x00078FAA
		public XPathNode[] SimilarElementPage
		{
			get
			{
				return this._pageSimilar;
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0007A3B2 File Offset: 0x00078FB2
		public XPathNode[] ParentPage
		{
			get
			{
				return this._pageParent;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0007A3BA File Offset: 0x00078FBA
		public XPathDocument Document
		{
			get
			{
				return this._doc;
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600033A RID: 826 RVA: 0x0007A3C2 File Offset: 0x00078FC2
		public int LineNumberBase
		{
			get
			{
				return this._lineNumBase;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600033B RID: 827 RVA: 0x0007A3CA File Offset: 0x00078FCA
		public int LinePositionBase
		{
			get
			{
				return this._linePosBase;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0007A3D2 File Offset: 0x00078FD2
		public int LocalNameHashCode
		{
			get
			{
				return this._localNameHash;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0007A3DA File Offset: 0x00078FDA
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0007A3E2 File Offset: 0x00078FE2
		public XPathNodeInfoAtom Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0007A3EC File Offset: 0x00078FEC
		public override int GetHashCode()
		{
			if (this._hashCode == 0)
			{
				int num = this._localNameHash;
				if (this._pageSibling != null)
				{
					num += (num << 7 ^ this._pageSibling[0].PageInfo.PageNumber);
				}
				if (this._pageParent != null)
				{
					num += (num << 7 ^ this._pageParent[0].PageInfo.PageNumber);
				}
				if (this._pageSimilar != null)
				{
					num += (num << 7 ^ this._pageSimilar[0].PageInfo.PageNumber);
				}
				this._hashCode = ((num == 0) ? 1 : num);
			}
			return this._hashCode;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0007A48D File Offset: 0x0007908D
		public override bool Equals(object other)
		{
			return this.Equals(other as XPathNodeInfoAtom);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0007A49C File Offset: 0x0007909C
		public bool Equals(XPathNodeInfoAtom other)
		{
			return this.GetHashCode() == other.GetHashCode() && this._localName == other._localName && this._pageSibling == other._pageSibling && this._namespaceUri == other._namespaceUri && this._pageParent == other._pageParent && this._pageSimilar == other._pageSimilar && this._prefix == other._prefix && this._baseUri == other._baseUri && this._lineNumBase == other._lineNumBase && this._linePosBase == other._linePosBase;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0007A53C File Offset: 0x0007913C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("hash=");
			stringBuilder.Append(this.GetHashCode());
			stringBuilder.Append(", ");
			if (this._localName.Length != 0)
			{
				stringBuilder.Append('{');
				stringBuilder.Append(this._namespaceUri);
				stringBuilder.Append('}');
				if (this._prefix.Length != 0)
				{
					stringBuilder.Append(this._prefix);
					stringBuilder.Append(':');
				}
				stringBuilder.Append(this._localName);
				stringBuilder.Append(", ");
			}
			if (this._pageParent != null)
			{
				stringBuilder.Append("parent=");
				stringBuilder.Append(this._pageParent[0].PageInfo.PageNumber);
				stringBuilder.Append(", ");
			}
			if (this._pageSibling != null)
			{
				stringBuilder.Append("sibling=");
				stringBuilder.Append(this._pageSibling[0].PageInfo.PageNumber);
				stringBuilder.Append(", ");
			}
			if (this._pageSimilar != null)
			{
				stringBuilder.Append("similar=");
				stringBuilder.Append(this._pageSimilar[0].PageInfo.PageNumber);
				stringBuilder.Append(", ");
			}
			stringBuilder.Append("lineNum=");
			stringBuilder.Append(this._lineNumBase);
			stringBuilder.Append(", ");
			stringBuilder.Append("linePos=");
			stringBuilder.Append(this._linePosBase);
			return stringBuilder.ToString();
		}

		// Token: 0x04000163 RID: 355
		private string _localName;

		// Token: 0x04000164 RID: 356
		private string _namespaceUri;

		// Token: 0x04000165 RID: 357
		private string _prefix;

		// Token: 0x04000166 RID: 358
		private string _baseUri;

		// Token: 0x04000167 RID: 359
		private XPathNode[] _pageParent;

		// Token: 0x04000168 RID: 360
		private XPathNode[] _pageSibling;

		// Token: 0x04000169 RID: 361
		private XPathNode[] _pageSimilar;

		// Token: 0x0400016A RID: 362
		private XPathDocument _doc;

		// Token: 0x0400016B RID: 363
		private int _lineNumBase;

		// Token: 0x0400016C RID: 364
		private int _linePosBase;

		// Token: 0x0400016D RID: 365
		private int _hashCode;

		// Token: 0x0400016E RID: 366
		private int _localNameHash;

		// Token: 0x0400016F RID: 367
		private XPathNodeInfoAtom _next;

		// Token: 0x04000170 RID: 368
		private XPathNodePageInfo _pageInfo;
	}
}
