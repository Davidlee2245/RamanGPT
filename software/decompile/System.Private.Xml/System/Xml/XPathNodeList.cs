using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000272 RID: 626
	internal class XPathNodeList : XmlNodeList
	{
		// Token: 0x06001BD9 RID: 7129 RVA: 0x000F289E File Offset: 0x000F149E
		public XPathNodeList(XPathNodeIterator nodeIterator)
		{
			this._nodeIterator = nodeIterator;
			this._list = new List<XmlNode>();
			this._done = false;
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x000F28BF File Offset: 0x000F14BF
		public override int Count
		{
			get
			{
				if (!this._done)
				{
					this.ReadUntil(int.MaxValue);
				}
				return this._list.Count;
			}
		}

		// Token: 0x06001BDB RID: 7131 RVA: 0x000F28E0 File Offset: 0x000F14E0
		private XmlNode GetNode(XPathNavigator n)
		{
			IHasXmlNode hasXmlNode = (IHasXmlNode)n;
			return hasXmlNode.GetNode();
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x000F28FC File Offset: 0x000F14FC
		internal int ReadUntil(int index)
		{
			int num = this._list.Count;
			while (!this._done && num <= index)
			{
				if (!this._nodeIterator.MoveNext())
				{
					this._done = true;
					break;
				}
				XmlNode node = this.GetNode(this._nodeIterator.Current);
				if (node != null)
				{
					this._list.Add(node);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x000F2961 File Offset: 0x000F1561
		public override XmlNode Item(int index)
		{
			if (this._list.Count <= index)
			{
				this.ReadUntil(index);
			}
			if (index < 0 || this._list.Count <= index)
			{
				return null;
			}
			return this._list[index];
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x000F2999 File Offset: 0x000F1599
		public override IEnumerator GetEnumerator()
		{
			return new XmlNodeListEnumerator(this);
		}

		// Token: 0x04000DED RID: 3565
		private readonly List<XmlNode> _list;

		// Token: 0x04000DEE RID: 3566
		private readonly XPathNodeIterator _nodeIterator;

		// Token: 0x04000DEF RID: 3567
		private bool _done;
	}
}
