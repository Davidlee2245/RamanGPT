using System;
using System.Text;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000068 RID: 104
	internal sealed class XPathNodeInfoTable
	{
		// Token: 0x06000343 RID: 835 RVA: 0x0007A6D7 File Offset: 0x000792D7
		public XPathNodeInfoTable()
		{
			this._hashTable = new XPathNodeInfoAtom[32];
			this._sizeTable = 0;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0007A6F4 File Offset: 0x000792F4
		public XPathNodeInfoAtom Create(string localName, string namespaceUri, string prefix, string baseUri, XPathNode[] pageParent, XPathNode[] pageSibling, XPathNode[] pageSimilar, XPathDocument doc, int lineNumBase, int linePosBase)
		{
			XPathNodeInfoAtom xpathNodeInfoAtom;
			if (this._infoCached == null)
			{
				xpathNodeInfoAtom = new XPathNodeInfoAtom(localName, namespaceUri, prefix, baseUri, pageParent, pageSibling, pageSimilar, doc, lineNumBase, linePosBase);
			}
			else
			{
				xpathNodeInfoAtom = this._infoCached;
				this._infoCached = xpathNodeInfoAtom.Next;
				xpathNodeInfoAtom.Init(localName, namespaceUri, prefix, baseUri, pageParent, pageSibling, pageSimilar, doc, lineNumBase, linePosBase);
			}
			return this.Atomize(xpathNodeInfoAtom);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0007A754 File Offset: 0x00079354
		private XPathNodeInfoAtom Atomize(XPathNodeInfoAtom info)
		{
			for (XPathNodeInfoAtom xpathNodeInfoAtom = this._hashTable[info.GetHashCode() & this._hashTable.Length - 1]; xpathNodeInfoAtom != null; xpathNodeInfoAtom = xpathNodeInfoAtom.Next)
			{
				if (info.Equals(xpathNodeInfoAtom))
				{
					info.Next = this._infoCached;
					this._infoCached = info;
					return xpathNodeInfoAtom;
				}
			}
			if (this._sizeTable >= this._hashTable.Length)
			{
				XPathNodeInfoAtom[] hashTable = this._hashTable;
				this._hashTable = new XPathNodeInfoAtom[hashTable.Length * 2];
				foreach (XPathNodeInfoAtom xpathNodeInfoAtom in hashTable)
				{
					while (xpathNodeInfoAtom != null)
					{
						XPathNodeInfoAtom next = xpathNodeInfoAtom.Next;
						this.AddInfo(xpathNodeInfoAtom);
						xpathNodeInfoAtom = next;
					}
				}
			}
			this.AddInfo(info);
			return info;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0007A7FC File Offset: 0x000793FC
		private void AddInfo(XPathNodeInfoAtom info)
		{
			int num = info.GetHashCode() & this._hashTable.Length - 1;
			info.Next = this._hashTable[num];
			this._hashTable[num] = info;
			this._sizeTable++;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0007A840 File Offset: 0x00079440
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this._hashTable.Length; i++)
			{
				stringBuilder.AppendFormat("{0,4}: ", i);
				for (XPathNodeInfoAtom xpathNodeInfoAtom = this._hashTable[i]; xpathNodeInfoAtom != null; xpathNodeInfoAtom = xpathNodeInfoAtom.Next)
				{
					if (xpathNodeInfoAtom != this._hashTable[i])
					{
						stringBuilder.Append("\n      ");
					}
					stringBuilder.Append(xpathNodeInfoAtom);
				}
				stringBuilder.Append('\n');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000171 RID: 369
		private XPathNodeInfoAtom[] _hashTable;

		// Token: 0x04000172 RID: 370
		private int _sizeTable;

		// Token: 0x04000173 RID: 371
		private XPathNodeInfoAtom _infoCached;
	}
}
