using System;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000062 RID: 98
	internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo
	{
		// Token: 0x060002B6 RID: 694 RVA: 0x00078805 File Offset: 0x00077405
		public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent)
		{
			this._pageCurrent = pageCurrent;
			this._pageParent = pageParent;
			this._idxCurrent = idxCurrent;
			this._idxParent = idxParent;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0007882A File Offset: 0x0007742A
		public XPathDocumentNavigator(XPathDocumentNavigator nav) : this(nav._pageCurrent, nav._idxCurrent, nav._pageParent, nav._idxParent)
		{
			this._atomizedLocalName = nav._atomizedLocalName;
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x00078858 File Offset: 0x00077458
		public override string Value
		{
			get
			{
				string value = this._pageCurrent[this._idxCurrent].Value;
				if (value != null)
				{
					return value;
				}
				if (this._idxParent != 0)
				{
					return this._pageParent[this._idxParent].Value;
				}
				string text = string.Empty;
				StringBuilder stringBuilder = null;
				XPathNode[] pageCurrent;
				XPathNode[] pageEnd = pageCurrent = this._pageCurrent;
				int idxCurrent;
				int idxEnd = idxCurrent = this._idxCurrent;
				if (!XPathNodeHelper.GetNonDescendant(ref pageEnd, ref idxEnd))
				{
					pageEnd = null;
					idxEnd = 0;
				}
				while (XPathNodeHelper.GetTextFollowing(ref pageCurrent, ref idxCurrent, pageEnd, idxEnd))
				{
					value = pageCurrent[idxCurrent].Value;
					if (text.Length == 0)
					{
						text = value;
					}
					else
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder();
							stringBuilder.Append(text);
						}
						stringBuilder.Append(value);
					}
				}
				if (stringBuilder == null)
				{
					return text;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00078926 File Offset: 0x00077526
		public override XPathNavigator Clone()
		{
			return new XPathDocumentNavigator(this._pageCurrent, this._idxCurrent, this._pageParent, this._idxParent);
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002BA RID: 698 RVA: 0x00078945 File Offset: 0x00077545
		public override XPathNodeType NodeType
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].NodeType;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0007895D File Offset: 0x0007755D
		public override string LocalName
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].LocalName;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00078975 File Offset: 0x00077575
		public override string NamespaceURI
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].NamespaceUri;
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0007898D File Offset: 0x0007758D
		public override string Name
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].Name;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002BE RID: 702 RVA: 0x000789A5 File Offset: 0x000775A5
		public override string Prefix
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].Prefix;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002BF RID: 703 RVA: 0x000789C0 File Offset: 0x000775C0
		public override string BaseURI
		{
			get
			{
				XPathNode[] array;
				int num;
				if (this._idxParent != 0)
				{
					array = this._pageParent;
					num = this._idxParent;
				}
				else
				{
					array = this._pageCurrent;
					num = this._idxCurrent;
				}
				for (;;)
				{
					XPathNodeType nodeType = array[num].NodeType;
					if (nodeType <= XPathNodeType.Element || nodeType == XPathNodeType.ProcessingInstruction)
					{
						break;
					}
					num = array[num].GetParent(out array);
					if (num == 0)
					{
						goto Block_3;
					}
				}
				return array[num].BaseUri;
				Block_3:
				return string.Empty;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00078A2C File Offset: 0x0007762C
		public override bool IsEmptyElement
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].AllowShortcutTag;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00078A44 File Offset: 0x00077644
		public override XmlNameTable NameTable
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].Document.NameTable;
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00078A64 File Offset: 0x00077664
		public override bool MoveToFirstAttribute()
		{
			XPathNode[] pageCurrent = this._pageCurrent;
			int idxCurrent = this._idxCurrent;
			if (XPathNodeHelper.GetFirstAttribute(ref this._pageCurrent, ref this._idxCurrent))
			{
				this._pageParent = pageCurrent;
				this._idxParent = idxCurrent;
				return true;
			}
			return false;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00078AA3 File Offset: 0x000776A3
		public override bool MoveToNextAttribute()
		{
			return XPathNodeHelper.GetNextAttribute(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00078AB6 File Offset: 0x000776B6
		public override bool HasAttributes
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].HasAttribute;
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00078AD0 File Offset: 0x000776D0
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			XPathNode[] pageCurrent = this._pageCurrent;
			int idxCurrent = this._idxCurrent;
			if (localName != this._atomizedLocalName)
			{
				this._atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			if (XPathNodeHelper.GetAttribute(ref this._pageCurrent, ref this._idxCurrent, this._atomizedLocalName, namespaceURI))
			{
				this._pageParent = pageCurrent;
				this._idxParent = idxCurrent;
				return true;
			}
			return false;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00078B38 File Offset: 0x00077738
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			XPathNode[] array;
			int num;
			if (namespaceScope == XPathNamespaceScope.Local)
			{
				num = XPathNodeHelper.GetLocalNamespaces(this._pageCurrent, this._idxCurrent, out array);
			}
			else
			{
				num = XPathNodeHelper.GetInScopeNamespaces(this._pageCurrent, this._idxCurrent, out array);
			}
			while (num != 0)
			{
				if (namespaceScope != XPathNamespaceScope.ExcludeXml || !array[num].IsXmlNamespaceNode)
				{
					this._pageParent = this._pageCurrent;
					this._idxParent = this._idxCurrent;
					this._pageCurrent = array;
					this._idxCurrent = num;
					return true;
				}
				num = array[num].GetSibling(out array);
			}
			return false;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00078BC4 File Offset: 0x000777C4
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			XPathNode[] pageCurrent = this._pageCurrent;
			int num = this._idxCurrent;
			if (pageCurrent[num].NodeType != XPathNodeType.Namespace)
			{
				return false;
			}
			for (;;)
			{
				num = pageCurrent[num].GetSibling(out pageCurrent);
				if (num == 0)
				{
					break;
				}
				if (scope != XPathNamespaceScope.ExcludeXml)
				{
					goto Block_3;
				}
				if (!pageCurrent[num].IsXmlNamespaceNode)
				{
					goto IL_6C;
				}
			}
			return false;
			Block_3:
			if (scope == XPathNamespaceScope.Local)
			{
				XPathNode[] array;
				int parent = pageCurrent[num].GetParent(out array);
				if (parent != this._idxParent || array != this._pageParent)
				{
					return false;
				}
			}
			IL_6C:
			this._pageCurrent = pageCurrent;
			this._idxCurrent = num;
			return true;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00078C4C File Offset: 0x0007784C
		public override bool MoveToNext()
		{
			return XPathNodeHelper.GetContentSibling(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00078C5F File Offset: 0x0007785F
		public override bool MoveToPrevious()
		{
			return this._idxParent == 0 && XPathNodeHelper.GetPreviousContentSibling(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00078C7C File Offset: 0x0007787C
		public override bool MoveToFirstChild()
		{
			if (this._pageCurrent[this._idxCurrent].HasCollapsedText)
			{
				this._pageParent = this._pageCurrent;
				this._idxParent = this._idxCurrent;
				this._idxCurrent = this._pageCurrent[this._idxCurrent].Document.GetCollapsedTextNode(out this._pageCurrent);
				return true;
			}
			return XPathNodeHelper.GetContentChild(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00078CF4 File Offset: 0x000778F4
		public override bool MoveToParent()
		{
			if (this._idxParent != 0)
			{
				this._pageCurrent = this._pageParent;
				this._idxCurrent = this._idxParent;
				this._pageParent = null;
				this._idxParent = 0;
				return true;
			}
			return XPathNodeHelper.GetParent(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00078D44 File Offset: 0x00077944
		public override bool MoveTo(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				this._pageCurrent = xpathDocumentNavigator._pageCurrent;
				this._idxCurrent = xpathDocumentNavigator._idxCurrent;
				this._pageParent = xpathDocumentNavigator._pageParent;
				this._idxParent = xpathDocumentNavigator._idxParent;
				return true;
			}
			return false;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00078D90 File Offset: 0x00077990
		public override bool MoveToId(string id)
		{
			XPathNode[] pageCurrent;
			int num = this._pageCurrent[this._idxCurrent].Document.LookupIdElement(id, out pageCurrent);
			if (num != 0)
			{
				this._pageCurrent = pageCurrent;
				this._idxCurrent = num;
				this._pageParent = null;
				this._idxParent = 0;
				return true;
			}
			return false;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x00078DE0 File Offset: 0x000779E0
		public override bool IsSamePosition(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			return xpathDocumentNavigator != null && (this._idxCurrent == xpathDocumentNavigator._idxCurrent && this._pageCurrent == xpathDocumentNavigator._pageCurrent && this._idxParent == xpathDocumentNavigator._idxParent) && this._pageParent == xpathDocumentNavigator._pageParent;
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00078E33 File Offset: 0x00077A33
		public override bool HasChildren
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].HasContentChild;
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00078E4B File Offset: 0x00077A4B
		public override void MoveToRoot()
		{
			if (this._idxParent != 0)
			{
				this._pageParent = null;
				this._idxParent = 0;
			}
			this._idxCurrent = this._pageCurrent[this._idxCurrent].GetRoot(out this._pageCurrent);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00078E85 File Offset: 0x00077A85
		public override bool MoveToChild(string localName, string namespaceURI)
		{
			if (localName != this._atomizedLocalName)
			{
				this._atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return XPathNodeHelper.GetElementChild(ref this._pageCurrent, ref this._idxCurrent, this._atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00078EC0 File Offset: 0x00077AC0
		public override bool MoveToNext(string localName, string namespaceURI)
		{
			if (localName != this._atomizedLocalName)
			{
				this._atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return XPathNodeHelper.GetElementSibling(ref this._pageCurrent, ref this._idxCurrent, this._atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00078EFC File Offset: 0x00077AFC
		public override bool MoveToChild(XPathNodeType type)
		{
			if (!this._pageCurrent[this._idxCurrent].HasCollapsedText)
			{
				return XPathNodeHelper.GetContentChild(ref this._pageCurrent, ref this._idxCurrent, type);
			}
			if (type != XPathNodeType.Text && type != XPathNodeType.All)
			{
				return false;
			}
			this._pageParent = this._pageCurrent;
			this._idxParent = this._idxCurrent;
			this._idxCurrent = this._pageCurrent[this._idxCurrent].Document.GetCollapsedTextNode(out this._pageCurrent);
			return true;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00078F7F File Offset: 0x00077B7F
		public override bool MoveToNext(XPathNodeType type)
		{
			return XPathNodeHelper.GetContentSibling(ref this._pageCurrent, ref this._idxCurrent, type);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00078F94 File Offset: 0x00077B94
		public override bool MoveToFollowing(string localName, string namespaceURI, XPathNavigator end)
		{
			if (localName != this._atomizedLocalName)
			{
				this._atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			XPathNode[] pageEnd;
			int followingEnd = this.GetFollowingEnd(end as XPathDocumentNavigator, false, out pageEnd);
			if (this._idxParent == 0)
			{
				return XPathNodeHelper.GetElementFollowing(ref this._pageCurrent, ref this._idxCurrent, pageEnd, followingEnd, this._atomizedLocalName, namespaceURI);
			}
			if (!XPathNodeHelper.GetElementFollowing(ref this._pageParent, ref this._idxParent, pageEnd, followingEnd, this._atomizedLocalName, namespaceURI))
			{
				return false;
			}
			this._pageCurrent = this._pageParent;
			this._idxCurrent = this._idxParent;
			this._pageParent = null;
			this._idxParent = 0;
			return true;
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0007903C File Offset: 0x00077C3C
		public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end)
		{
			XPathDocumentNavigator xpathDocumentNavigator = end as XPathDocumentNavigator;
			XPathNode[] array;
			int followingEnd;
			if (type == XPathNodeType.Text || type == XPathNodeType.All)
			{
				if (this._pageCurrent[this._idxCurrent].HasCollapsedText)
				{
					if (xpathDocumentNavigator != null && this._idxCurrent == xpathDocumentNavigator._idxParent && this._pageCurrent == xpathDocumentNavigator._pageParent)
					{
						return false;
					}
					this._pageParent = this._pageCurrent;
					this._idxParent = this._idxCurrent;
					this._idxCurrent = this._pageCurrent[this._idxCurrent].Document.GetCollapsedTextNode(out this._pageCurrent);
					return true;
				}
				else if (type == XPathNodeType.Text)
				{
					followingEnd = this.GetFollowingEnd(xpathDocumentNavigator, true, out array);
					XPathNode[] array2;
					int num;
					if (this._idxParent != 0)
					{
						array2 = this._pageParent;
						num = this._idxParent;
					}
					else
					{
						array2 = this._pageCurrent;
						num = this._idxCurrent;
					}
					if (xpathDocumentNavigator != null && xpathDocumentNavigator._idxParent != 0 && num == followingEnd && array2 == array)
					{
						return false;
					}
					if (!XPathNodeHelper.GetTextFollowing(ref array2, ref num, array, followingEnd))
					{
						return false;
					}
					if (array2[num].NodeType == XPathNodeType.Element)
					{
						this._idxCurrent = array2[num].Document.GetCollapsedTextNode(out this._pageCurrent);
						this._pageParent = array2;
						this._idxParent = num;
					}
					else
					{
						this._pageCurrent = array2;
						this._idxCurrent = num;
						this._pageParent = null;
						this._idxParent = 0;
					}
					return true;
				}
			}
			followingEnd = this.GetFollowingEnd(xpathDocumentNavigator, false, out array);
			if (this._idxParent == 0)
			{
				return XPathNodeHelper.GetContentFollowing(ref this._pageCurrent, ref this._idxCurrent, array, followingEnd, type);
			}
			if (!XPathNodeHelper.GetContentFollowing(ref this._pageParent, ref this._idxParent, array, followingEnd, type))
			{
				return false;
			}
			this._pageCurrent = this._pageParent;
			this._idxCurrent = this._idxParent;
			this._pageParent = null;
			this._idxParent = 0;
			return true;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000791F9 File Offset: 0x00077DF9
		public override XPathNodeIterator SelectChildren(XPathNodeType type)
		{
			return new XPathDocumentKindChildIterator(this, type);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00079202 File Offset: 0x00077E02
		public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
		{
			if (name.Length == 0)
			{
				return base.SelectChildren(name, namespaceURI);
			}
			return new XPathDocumentElementChildIterator(this, name, namespaceURI);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0007921D File Offset: 0x00077E1D
		public override XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf)
		{
			return new XPathDocumentKindDescendantIterator(this, type, matchSelf);
		}

		// Token: 0x060002DA RID: 730 RVA: 0x00079227 File Offset: 0x00077E27
		public override XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf)
		{
			if (name.Length == 0)
			{
				return base.SelectDescendants(name, namespaceURI, matchSelf);
			}
			return new XPathDocumentElementDescendantIterator(this, name, namespaceURI, matchSelf);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00079244 File Offset: 0x00077E44
		public override XmlNodeOrder ComparePosition(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				XPathDocument document = this._pageCurrent[this._idxCurrent].Document;
				XPathDocument document2 = xpathDocumentNavigator._pageCurrent[xpathDocumentNavigator._idxCurrent].Document;
				if (document == document2)
				{
					int num = this.GetPrimaryLocation();
					int num2 = xpathDocumentNavigator.GetPrimaryLocation();
					if (num == num2)
					{
						num = this.GetSecondaryLocation();
						num2 = xpathDocumentNavigator.GetSecondaryLocation();
						if (num == num2)
						{
							return XmlNodeOrder.Same;
						}
					}
					if (num >= num2)
					{
						return XmlNodeOrder.After;
					}
					return XmlNodeOrder.Before;
				}
			}
			return XmlNodeOrder.Unknown;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000792C4 File Offset: 0x00077EC4
		public override bool IsDescendant(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				XPathNode[] pageParent;
				int num;
				if (xpathDocumentNavigator._idxParent != 0)
				{
					pageParent = xpathDocumentNavigator._pageParent;
					num = xpathDocumentNavigator._idxParent;
				}
				else
				{
					num = xpathDocumentNavigator._pageCurrent[xpathDocumentNavigator._idxCurrent].GetParent(out pageParent);
				}
				while (num != 0)
				{
					if (num == this._idxCurrent && pageParent == this._pageCurrent)
					{
						return true;
					}
					num = pageParent[num].GetParent(out pageParent);
				}
			}
			return false;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00079335 File Offset: 0x00077F35
		private int GetPrimaryLocation()
		{
			if (this._idxParent == 0)
			{
				return XPathNodeHelper.GetLocation(this._pageCurrent, this._idxCurrent);
			}
			return XPathNodeHelper.GetLocation(this._pageParent, this._idxParent);
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00079364 File Offset: 0x00077F64
		private int GetSecondaryLocation()
		{
			if (this._idxParent == 0)
			{
				return int.MinValue;
			}
			XPathNodeType nodeType = this._pageCurrent[this._idxCurrent].NodeType;
			int result;
			if (nodeType != XPathNodeType.Attribute)
			{
				if (nodeType == XPathNodeType.Namespace)
				{
					result = -2147483647 + XPathNodeHelper.GetLocation(this._pageCurrent, this._idxCurrent);
				}
				else
				{
					result = int.MaxValue;
				}
			}
			else
			{
				result = XPathNodeHelper.GetLocation(this._pageCurrent, this._idxCurrent);
			}
			return result;
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000793D4 File Offset: 0x00077FD4
		internal override string UniqueId
		{
			get
			{
				char[] array = new char[16];
				int length = 0;
				array[length++] = XPathNavigator.NodeTypeLetter[(int)this._pageCurrent[this._idxCurrent].NodeType];
				int num;
				if (this._idxParent != 0)
				{
					num = (this._pageParent[0].PageInfo.PageNumber - 1 << 16 | this._idxParent - 1);
					do
					{
						array[length++] = XPathNavigator.UniqueIdTbl[num & 31];
						num >>= 5;
					}
					while (num != 0);
					array[length++] = '0';
				}
				num = (this._pageCurrent[0].PageInfo.PageNumber - 1 << 16 | this._idxCurrent - 1);
				do
				{
					array[length++] = XPathNavigator.UniqueIdTbl[num & 31];
					num >>= 5;
				}
				while (num != 0);
				return new string(array, 0, length);
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x000794A1 File Offset: 0x000780A1
		public override object UnderlyingObject
		{
			get
			{
				return this.Clone();
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000794A9 File Offset: 0x000780A9
		public bool HasLineInfo()
		{
			return this._pageCurrent[this._idxCurrent].Document.HasLineInfo;
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x000794C6 File Offset: 0x000780C6
		public int LineNumber
		{
			get
			{
				if (this._idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this._pageParent[this._idxParent].LineNumber;
				}
				return this._pageCurrent[this._idxCurrent].LineNumber;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00079506 File Offset: 0x00078106
		public int LinePosition
		{
			get
			{
				if (this._idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this._pageParent[this._idxParent].CollapsedLinePosition;
				}
				return this._pageCurrent[this._idxCurrent].LinePosition;
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00079546 File Offset: 0x00078146
		public int GetPositionHashCode()
		{
			return this._idxCurrent ^ this._idxParent;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00079558 File Offset: 0x00078158
		public bool IsElementMatch(string localName, string namespaceURI)
		{
			if (localName != this._atomizedLocalName)
			{
				this._atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return this._idxParent == 0 && this._pageCurrent[this._idxCurrent].ElementMatch(this._atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x000795AD File Offset: 0x000781AD
		public bool IsKindMatch(XPathNodeType typ)
		{
			return (1 << (int)this._pageCurrent[this._idxCurrent].NodeType & XPathNavigator.GetKindMask(typ)) != 0;
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000795D4 File Offset: 0x000781D4
		private int GetFollowingEnd(XPathDocumentNavigator end, bool useParentOfVirtual, out XPathNode[] pageEnd)
		{
			if (end == null || this._pageCurrent[this._idxCurrent].Document != end._pageCurrent[end._idxCurrent].Document)
			{
				pageEnd = null;
				return 0;
			}
			if (end._idxParent == 0)
			{
				pageEnd = end._pageCurrent;
				return end._idxCurrent;
			}
			pageEnd = end._pageParent;
			if (!useParentOfVirtual)
			{
				return end._idxParent + 1;
			}
			return end._idxParent;
		}

		// Token: 0x04000151 RID: 337
		private XPathNode[] _pageCurrent;

		// Token: 0x04000152 RID: 338
		private XPathNode[] _pageParent;

		// Token: 0x04000153 RID: 339
		private int _idxCurrent;

		// Token: 0x04000154 RID: 340
		private int _idxParent;

		// Token: 0x04000155 RID: 341
		private string _atomizedLocalName;
	}
}
