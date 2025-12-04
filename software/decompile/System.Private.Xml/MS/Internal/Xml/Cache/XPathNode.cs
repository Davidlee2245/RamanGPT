using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000063 RID: 99
	internal struct XPathNode
	{
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00079648 File Offset: 0x00078248
		public XPathNodeType NodeType
		{
			get
			{
				return (XPathNodeType)(this._props & 15U);
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00079653 File Offset: 0x00078253
		public string Prefix
		{
			get
			{
				return this._info.Prefix;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00079660 File Offset: 0x00078260
		public string LocalName
		{
			get
			{
				return this._info.LocalName;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0007966D File Offset: 0x0007826D
		public string Name
		{
			get
			{
				if (this.Prefix.Length == 0)
				{
					return this.LocalName;
				}
				return this.Prefix + ":" + this.LocalName;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00079699 File Offset: 0x00078299
		public string NamespaceUri
		{
			get
			{
				return this._info.NamespaceUri;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002ED RID: 749 RVA: 0x000796A6 File Offset: 0x000782A6
		public XPathDocument Document
		{
			get
			{
				return this._info.Document;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000796B3 File Offset: 0x000782B3
		public string BaseUri
		{
			get
			{
				return this._info.BaseUri ?? string.Empty;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002EF RID: 751 RVA: 0x000796C9 File Offset: 0x000782C9
		public int LineNumber
		{
			get
			{
				return this._info.LineNumberBase + (int)((this._props & 16776192U) >> 10);
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x000796E6 File Offset: 0x000782E6
		public int LinePosition
		{
			get
			{
				return this._info.LinePositionBase + (int)this._posOffset;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x000796FA File Offset: 0x000782FA
		public int CollapsedLinePosition
		{
			get
			{
				return this.LinePosition + (int)(this._props >> 24);
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0007970C File Offset: 0x0007830C
		public XPathNodePageInfo PageInfo
		{
			get
			{
				return this._info.PageInfo;
			}
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0007971C File Offset: 0x0007831C
		public int GetRoot(out XPathNode[] pageNode)
		{
			return this._info.Document.GetRootNode(out pageNode);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0007973C File Offset: 0x0007833C
		public int GetParent(out XPathNode[] pageNode)
		{
			pageNode = this._info.ParentPage;
			return (int)this._idxParent;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00079751 File Offset: 0x00078351
		public int GetSibling(out XPathNode[] pageNode)
		{
			pageNode = this._info.SiblingPage;
			return (int)this._idxSibling;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00079766 File Offset: 0x00078366
		public int GetSimilarElement(out XPathNode[] pageNode)
		{
			pageNode = this._info.SimilarElementPage;
			return (int)this._idxSimilar;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0007977B File Offset: 0x0007837B
		public bool NameMatch(string localName, string namespaceName)
		{
			return this._info.LocalName == localName && this._info.NamespaceUri == namespaceName;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0007979E File Offset: 0x0007839E
		public bool ElementMatch(string localName, string namespaceName)
		{
			return this.NodeType == XPathNodeType.Element && this._info.LocalName == localName && this._info.NamespaceUri == namespaceName;
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000797CC File Offset: 0x000783CC
		public bool IsXmlNamespaceNode
		{
			get
			{
				string localName = this._info.LocalName;
				return this.NodeType == XPathNodeType.Namespace && localName.Length == 3 && localName == "xml";
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002FA RID: 762 RVA: 0x00079804 File Offset: 0x00078404
		public bool HasSibling
		{
			get
			{
				return this._idxSibling > 0;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0007980F File Offset: 0x0007840F
		public bool HasCollapsedText
		{
			get
			{
				return (this._props & 128U) > 0U;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002FC RID: 764 RVA: 0x00079820 File Offset: 0x00078420
		public bool HasAttribute
		{
			get
			{
				return (this._props & 16U) > 0U;
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0007982E File Offset: 0x0007842E
		public bool HasContentChild
		{
			get
			{
				return (this._props & 32U) > 0U;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0007983C File Offset: 0x0007843C
		public bool HasElementChild
		{
			get
			{
				return (this._props & 64U) > 0U;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0007984C File Offset: 0x0007844C
		public bool IsAttrNmsp
		{
			get
			{
				XPathNodeType nodeType = this.NodeType;
				return nodeType == XPathNodeType.Attribute || nodeType == XPathNodeType.Namespace;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0007986A File Offset: 0x0007846A
		public bool IsText
		{
			get
			{
				return XPathNavigator.IsText(this.NodeType);
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00079877 File Offset: 0x00078477
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00079888 File Offset: 0x00078488
		public bool HasNamespaceDecls
		{
			get
			{
				return (this._props & 512U) > 0U;
			}
			set
			{
				if (value)
				{
					this._props |= 512U;
					return;
				}
				this._props &= 255U;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000303 RID: 771 RVA: 0x000798B2 File Offset: 0x000784B2
		public bool AllowShortcutTag
		{
			get
			{
				return (this._props & 256U) > 0U;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000798C3 File Offset: 0x000784C3
		public int LocalNameHashCode
		{
			get
			{
				return this._info.LocalNameHashCode;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000798D0 File Offset: 0x000784D0
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000798D8 File Offset: 0x000784D8
		public void Create(XPathNodePageInfo pageInfo)
		{
			this._info = new XPathNodeInfoAtom(pageInfo);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x000798E6 File Offset: 0x000784E6
		public void Create(XPathNodeInfoAtom info, XPathNodeType xptyp, int idxParent)
		{
			this._info = info;
			this._props = (uint)xptyp;
			this._idxParent = (ushort)idxParent;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x000798FE File Offset: 0x000784FE
		public void SetLineInfoOffsets(int lineNumOffset, int linePosOffset)
		{
			this._props |= (uint)((uint)lineNumOffset << 10);
			this._posOffset = (ushort)linePosOffset;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00079919 File Offset: 0x00078519
		public void SetCollapsedLineInfoOffset(int posOffset)
		{
			this._props |= (uint)((uint)posOffset << 24);
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0007992C File Offset: 0x0007852C
		public void SetValue(string value)
		{
			this._value = value;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x00079935 File Offset: 0x00078535
		public void SetEmptyValue(bool allowShortcutTag)
		{
			this._value = string.Empty;
			if (allowShortcutTag)
			{
				this._props |= 256U;
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00079957 File Offset: 0x00078557
		public void SetCollapsedValue(string value)
		{
			this._value = value;
			this._props |= 160U;
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00079972 File Offset: 0x00078572
		public void SetParentProperties(XPathNodeType xptyp)
		{
			if (xptyp == XPathNodeType.Attribute)
			{
				this._props |= 16U;
				return;
			}
			this._props |= 32U;
			if (xptyp == XPathNodeType.Element)
			{
				this._props |= 64U;
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000799AC File Offset: 0x000785AC
		public void SetSibling(XPathNodeInfoTable infoTable, XPathNode[] pageSibling, int idxSibling)
		{
			this._idxSibling = (ushort)idxSibling;
			if (pageSibling != this._info.SiblingPage)
			{
				this._info = infoTable.Create(this._info.LocalName, this._info.NamespaceUri, this._info.Prefix, this._info.BaseUri, this._info.ParentPage, pageSibling, this._info.SimilarElementPage, this._info.Document, this._info.LineNumberBase, this._info.LinePositionBase);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00079A40 File Offset: 0x00078640
		public void SetSimilarElement(XPathNodeInfoTable infoTable, XPathNode[] pageSimilar, int idxSimilar)
		{
			this._idxSimilar = (ushort)idxSimilar;
			if (pageSimilar != this._info.SimilarElementPage)
			{
				this._info = infoTable.Create(this._info.LocalName, this._info.NamespaceUri, this._info.Prefix, this._info.BaseUri, this._info.ParentPage, this._info.SiblingPage, pageSimilar, this._info.Document, this._info.LineNumberBase, this._info.LinePositionBase);
			}
		}

		// Token: 0x04000156 RID: 342
		private XPathNodeInfoAtom _info;

		// Token: 0x04000157 RID: 343
		private ushort _idxSibling;

		// Token: 0x04000158 RID: 344
		private ushort _idxParent;

		// Token: 0x04000159 RID: 345
		private ushort _idxSimilar;

		// Token: 0x0400015A RID: 346
		private ushort _posOffset;

		// Token: 0x0400015B RID: 347
		private uint _props;

		// Token: 0x0400015C RID: 348
		private string _value;
	}
}
