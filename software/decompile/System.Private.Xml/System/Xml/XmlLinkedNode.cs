using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000260 RID: 608
	[Nullable(0)]
	[NullableContext(2)]
	public abstract class XmlLinkedNode : XmlNode
	{
		// Token: 0x06001A78 RID: 6776 RVA: 0x000ED1FE File Offset: 0x000EBDFE
		internal XmlLinkedNode(XmlDocument doc) : base(doc)
		{
			this.next = null;
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001A79 RID: 6777 RVA: 0x000ED210 File Offset: 0x000EBE10
		public override XmlNode PreviousSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null)
				{
					XmlNode xmlNode;
					XmlNode nextSibling;
					for (xmlNode = parentNode.FirstChild; xmlNode != null; xmlNode = nextSibling)
					{
						nextSibling = xmlNode.NextSibling;
						if (nextSibling == this)
						{
							break;
						}
					}
					return xmlNode;
				}
				return null;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06001A7A RID: 6778 RVA: 0x000ED244 File Offset: 0x000EBE44
		public override XmlNode NextSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null && this.next != parentNode.FirstChild)
				{
					return this.next;
				}
				return null;
			}
		}

		// Token: 0x04000DB4 RID: 3508
		internal XmlLinkedNode next;
	}
}
