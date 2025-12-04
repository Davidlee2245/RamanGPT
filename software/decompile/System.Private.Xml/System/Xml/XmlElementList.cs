using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x02000258 RID: 600
	internal class XmlElementList : XmlNodeList
	{
		// Token: 0x06001A2E RID: 6702 RVA: 0x000EC854 File Offset: 0x000EB454
		private XmlElementList(XmlNode parent)
		{
			this._rootNode = parent;
			this._curInd = -1;
			this._curElem = this._rootNode;
			this._changeCount = 0;
			this._empty = false;
			this._atomized = true;
			this._matchCount = -1;
			this._listener = new WeakReference(new XmlElementListListener(parent.Document, this));
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x000EC8B4 File Offset: 0x000EB4B4
		~XmlElementList()
		{
			this.Dispose(false);
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x000EC8E4 File Offset: 0x000EB4E4
		internal void ConcurrencyCheck(XmlNodeChangedEventArgs args)
		{
			if (!this._atomized)
			{
				XmlNameTable nameTable = this._rootNode.Document.NameTable;
				this._localName = nameTable.Add(this._localName);
				this._namespaceURI = nameTable.Add(this._namespaceURI);
				this._atomized = true;
			}
			if (this.IsMatch(args.Node))
			{
				this._changeCount++;
				this._curInd = -1;
				this._curElem = this._rootNode;
				if (args.Action == XmlNodeChangedAction.Insert)
				{
					this._empty = false;
				}
			}
			this._matchCount = -1;
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x000EC97C File Offset: 0x000EB57C
		internal XmlElementList(XmlNode parent, string name) : this(parent)
		{
			XmlNameTable nameTable = parent.Document.NameTable;
			this._asterisk = nameTable.Add("*");
			this._name = nameTable.Add(name);
			this._localName = null;
			this._namespaceURI = null;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x000EC9C8 File Offset: 0x000EB5C8
		internal XmlElementList(XmlNode parent, string localName, string namespaceURI) : this(parent)
		{
			XmlNameTable nameTable = parent.Document.NameTable;
			this._asterisk = nameTable.Add("*");
			this._localName = nameTable.Get(localName);
			this._namespaceURI = nameTable.Get(namespaceURI);
			if (this._localName == null || this._namespaceURI == null)
			{
				this._empty = true;
				this._atomized = false;
				this._localName = localName;
				this._namespaceURI = namespaceURI;
			}
			this._name = null;
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x000ECA46 File Offset: 0x000EB646
		internal int ChangeCount
		{
			get
			{
				return this._changeCount;
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x000ECA50 File Offset: 0x000EB650
		private XmlNode NextElemInPreOrder(XmlNode curNode)
		{
			XmlNode xmlNode = curNode.FirstChild;
			if (xmlNode == null)
			{
				xmlNode = curNode;
				while (xmlNode != null && xmlNode != this._rootNode && xmlNode.NextSibling == null)
				{
					xmlNode = xmlNode.ParentNode;
				}
				if (xmlNode != null && xmlNode != this._rootNode)
				{
					xmlNode = xmlNode.NextSibling;
				}
			}
			if (xmlNode == this._rootNode)
			{
				xmlNode = null;
			}
			return xmlNode;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x000ECAA8 File Offset: 0x000EB6A8
		private XmlNode PrevElemInPreOrder(XmlNode curNode)
		{
			XmlNode xmlNode = curNode.PreviousSibling;
			while (xmlNode != null && xmlNode.LastChild != null)
			{
				xmlNode = xmlNode.LastChild;
			}
			if (xmlNode == null)
			{
				xmlNode = curNode.ParentNode;
			}
			if (xmlNode == this._rootNode)
			{
				xmlNode = null;
			}
			return xmlNode;
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x000ECAE8 File Offset: 0x000EB6E8
		private bool IsMatch(XmlNode curNode)
		{
			if (curNode.NodeType == XmlNodeType.Element)
			{
				if (this._name != null)
				{
					if (Ref.Equal(this._name, this._asterisk) || Ref.Equal(curNode.Name, this._name))
					{
						return true;
					}
				}
				else if ((Ref.Equal(this._localName, this._asterisk) || Ref.Equal(curNode.LocalName, this._localName)) && (Ref.Equal(this._namespaceURI, this._asterisk) || curNode.NamespaceURI == this._namespaceURI))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x000ECB80 File Offset: 0x000EB780
		private XmlNode GetMatchingNode(XmlNode n, bool bNext)
		{
			XmlNode xmlNode = n;
			do
			{
				if (bNext)
				{
					xmlNode = this.NextElemInPreOrder(xmlNode);
				}
				else
				{
					xmlNode = this.PrevElemInPreOrder(xmlNode);
				}
			}
			while (xmlNode != null && !this.IsMatch(xmlNode));
			return xmlNode;
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x000ECBB4 File Offset: 0x000EB7B4
		private XmlNode GetNthMatchingNode(XmlNode n, bool bNext, int nCount)
		{
			XmlNode xmlNode = n;
			for (int i = 0; i < nCount; i++)
			{
				xmlNode = this.GetMatchingNode(xmlNode, bNext);
				if (xmlNode == null)
				{
					return null;
				}
			}
			return xmlNode;
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x000ECBE0 File Offset: 0x000EB7E0
		public XmlNode GetNextNode(XmlNode n)
		{
			if (this._empty)
			{
				return null;
			}
			XmlNode n2 = (n == null) ? this._rootNode : n;
			return this.GetMatchingNode(n2, true);
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x000ECC0C File Offset: 0x000EB80C
		public override XmlNode Item(int index)
		{
			if (this._rootNode == null || index < 0)
			{
				return null;
			}
			if (this._empty)
			{
				return null;
			}
			if (this._curInd == index)
			{
				return this._curElem;
			}
			int num = index - this._curInd;
			bool bNext = num > 0;
			if (num < 0)
			{
				num = -num;
			}
			XmlNode nthMatchingNode;
			if ((nthMatchingNode = this.GetNthMatchingNode(this._curElem, bNext, num)) != null)
			{
				this._curInd = index;
				this._curElem = nthMatchingNode;
				return this._curElem;
			}
			return null;
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000ECC80 File Offset: 0x000EB880
		public override int Count
		{
			get
			{
				if (this._empty)
				{
					return 0;
				}
				if (this._matchCount < 0)
				{
					int num = 0;
					int changeCount = this._changeCount;
					XmlNode n = this._rootNode;
					while ((n = this.GetMatchingNode(n, true)) != null)
					{
						num++;
					}
					if (changeCount != this._changeCount)
					{
						return num;
					}
					this._matchCount = num;
				}
				return this._matchCount;
			}
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x000ECCDA File Offset: 0x000EB8DA
		public override IEnumerator GetEnumerator()
		{
			if (this._empty)
			{
				return new XmlEmptyElementListEnumerator(this);
			}
			return new XmlElementListEnumerator(this);
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x000ECCF1 File Offset: 0x000EB8F1
		protected override void PrivateDisposeNodeList()
		{
			GC.SuppressFinalize(this);
			this.Dispose(true);
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x000ECD00 File Offset: 0x000EB900
		protected virtual void Dispose(bool disposing)
		{
			if (this._listener != null)
			{
				XmlElementListListener xmlElementListListener = (XmlElementListListener)this._listener.Target;
				if (xmlElementListListener != null)
				{
					xmlElementListListener.Unregister();
				}
				this._listener = null;
			}
		}

		// Token: 0x04000D94 RID: 3476
		private readonly string _asterisk;

		// Token: 0x04000D95 RID: 3477
		private int _changeCount;

		// Token: 0x04000D96 RID: 3478
		private readonly string _name;

		// Token: 0x04000D97 RID: 3479
		private string _localName;

		// Token: 0x04000D98 RID: 3480
		private string _namespaceURI;

		// Token: 0x04000D99 RID: 3481
		private readonly XmlNode _rootNode;

		// Token: 0x04000D9A RID: 3482
		private int _curInd;

		// Token: 0x04000D9B RID: 3483
		private XmlNode _curElem;

		// Token: 0x04000D9C RID: 3484
		private bool _empty;

		// Token: 0x04000D9D RID: 3485
		private bool _atomized;

		// Token: 0x04000D9E RID: 3486
		private int _matchCount;

		// Token: 0x04000D9F RID: 3487
		private WeakReference _listener;
	}
}
