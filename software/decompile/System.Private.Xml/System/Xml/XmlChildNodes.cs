using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x0200024F RID: 591
	internal class XmlChildNodes : XmlNodeList
	{
		// Token: 0x06001914 RID: 6420 RVA: 0x000E88FA File Offset: 0x000E74FA
		public XmlChildNodes(XmlNode container)
		{
			this._container = container;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000E890C File Offset: 0x000E750C
		public override XmlNode Item(int i)
		{
			if (i < 0)
			{
				return null;
			}
			XmlNode xmlNode = this._container.FirstChild;
			while (xmlNode != null)
			{
				if (i == 0)
				{
					return xmlNode;
				}
				xmlNode = xmlNode.NextSibling;
				i--;
			}
			return null;
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x000E8944 File Offset: 0x000E7544
		public override int Count
		{
			get
			{
				int num = 0;
				for (XmlNode xmlNode = this._container.FirstChild; xmlNode != null; xmlNode = xmlNode.NextSibling)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x06001917 RID: 6423 RVA: 0x000E8970 File Offset: 0x000E7570
		public override IEnumerator GetEnumerator()
		{
			if (this._container.FirstChild == null)
			{
				return XmlDocument.EmptyEnumerator;
			}
			return new XmlChildEnumerator(this._container);
		}

		// Token: 0x04000D42 RID: 3394
		private readonly XmlNode _container;
	}
}
