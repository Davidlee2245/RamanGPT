using System;
using System.Xml.XPath;
using System.Xml.Xsl.Xslt;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200047A RID: 1146
	internal class NavigatorInput
	{
		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x0016074C File Offset: 0x0015F34C
		// (set) Token: 0x06002EA0 RID: 11936 RVA: 0x00160754 File Offset: 0x0015F354
		internal NavigatorInput Next
		{
			get
			{
				return this._Next;
			}
			set
			{
				this._Next = value;
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x0016075D File Offset: 0x0015F35D
		internal string Href
		{
			get
			{
				return this._Href;
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06002EA2 RID: 11938 RVA: 0x00160765 File Offset: 0x0015F365
		internal KeywordsTable Atoms
		{
			get
			{
				return this._Atoms;
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x0016076D File Offset: 0x0015F36D
		internal XPathNavigator Navigator
		{
			get
			{
				return this._Navigator;
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x06002EA4 RID: 11940 RVA: 0x00160775 File Offset: 0x0015F375
		internal InputScopeManager InputScopeManager
		{
			get
			{
				return this._Manager;
			}
		}

		// Token: 0x06002EA5 RID: 11941 RVA: 0x0016077D File Offset: 0x0015F37D
		internal bool Advance()
		{
			return this._Navigator.MoveToNext();
		}

		// Token: 0x06002EA6 RID: 11942 RVA: 0x0016078A File Offset: 0x0015F38A
		internal bool Recurse()
		{
			return this._Navigator.MoveToFirstChild();
		}

		// Token: 0x06002EA7 RID: 11943 RVA: 0x00160797 File Offset: 0x0015F397
		internal bool ToParent()
		{
			return this._Navigator.MoveToParent();
		}

		// Token: 0x06002EA8 RID: 11944 RVA: 0x001607A4 File Offset: 0x0015F3A4
		internal void Close()
		{
			this._Navigator = null;
			this._PositionInfo = null;
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x001607B4 File Offset: 0x0015F3B4
		internal int LineNumber
		{
			get
			{
				return this._PositionInfo.LineNumber;
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002EAA RID: 11946 RVA: 0x001607C1 File Offset: 0x0015F3C1
		internal int LinePosition
		{
			get
			{
				return this._PositionInfo.LinePosition;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x001607CE File Offset: 0x0015F3CE
		internal XPathNodeType NodeType
		{
			get
			{
				return this._Navigator.NodeType;
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x001607DB File Offset: 0x0015F3DB
		internal string Name
		{
			get
			{
				return this._Navigator.Name;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x001607E8 File Offset: 0x0015F3E8
		internal string LocalName
		{
			get
			{
				return this._Navigator.LocalName;
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x001607F5 File Offset: 0x0015F3F5
		internal string NamespaceURI
		{
			get
			{
				return this._Navigator.NamespaceURI;
			}
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x00160802 File Offset: 0x0015F402
		internal string Prefix
		{
			get
			{
				return this._Navigator.Prefix;
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x0016080F File Offset: 0x0015F40F
		internal string Value
		{
			get
			{
				return this._Navigator.Value;
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x0016081C File Offset: 0x0015F41C
		internal bool IsEmptyTag
		{
			get
			{
				return this._Navigator.IsEmptyElement;
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x00160829 File Offset: 0x0015F429
		internal string BaseURI
		{
			get
			{
				return this._Navigator.BaseURI;
			}
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x00160836 File Offset: 0x0015F436
		internal bool MoveToFirstAttribute()
		{
			return this._Navigator.MoveToFirstAttribute();
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x00160843 File Offset: 0x0015F443
		internal bool MoveToNextAttribute()
		{
			return this._Navigator.MoveToNextAttribute();
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x00160850 File Offset: 0x0015F450
		internal bool MoveToFirstNamespace()
		{
			return this._Navigator.MoveToFirstNamespace(XPathNamespaceScope.ExcludeXml);
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x0016085E File Offset: 0x0015F45E
		internal bool MoveToNextNamespace()
		{
			return this._Navigator.MoveToNextNamespace(XPathNamespaceScope.ExcludeXml);
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x0016086C File Offset: 0x0015F46C
		internal NavigatorInput(XPathNavigator navigator, string baseUri, InputScope rootScope)
		{
			if (navigator == null)
			{
				throw new ArgumentNullException("navigator");
			}
			if (baseUri == null)
			{
				throw new ArgumentNullException("baseUri");
			}
			this._Next = null;
			this._Href = baseUri;
			this._Atoms = new KeywordsTable(navigator.NameTable);
			this._Navigator = navigator;
			this._Manager = new InputScopeManager(this._Navigator, rootScope);
			this._PositionInfo = PositionInfo.GetPositionInfo(this._Navigator);
			if (this.NodeType == XPathNodeType.Root)
			{
				this._Navigator.MoveToFirstChild();
			}
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x001608F8 File Offset: 0x0015F4F8
		internal NavigatorInput(XPathNavigator navigator) : this(navigator, navigator.BaseURI, null)
		{
		}

		// Token: 0x040019EF RID: 6639
		private XPathNavigator _Navigator;

		// Token: 0x040019F0 RID: 6640
		private PositionInfo _PositionInfo;

		// Token: 0x040019F1 RID: 6641
		private readonly InputScopeManager _Manager;

		// Token: 0x040019F2 RID: 6642
		private NavigatorInput _Next;

		// Token: 0x040019F3 RID: 6643
		private readonly string _Href;

		// Token: 0x040019F4 RID: 6644
		private readonly KeywordsTable _Atoms;
	}
}
