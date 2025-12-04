using System;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200024C RID: 588
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlCDataSection : XmlCharacterData
	{
		// Token: 0x060018F4 RID: 6388 RVA: 0x000E840A File Offset: 0x000E700A
		protected internal XmlCDataSection([Nullable(2)] string data, XmlDocument doc) : base(data, doc)
		{
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x060018F5 RID: 6389 RVA: 0x000E8414 File Offset: 0x000E7014
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x000E8414 File Offset: 0x000E7014
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strCDataSectionName;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x00072107 File Offset: 0x00070D07
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.CDATA;
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000E8424 File Offset: 0x000E7024
		[Nullable(2)]
		public override XmlNode ParentNode
		{
			[NullableContext(2)]
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return null;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode parentNode = this.parentNode.parentNode;
				while (parentNode.IsText)
				{
					parentNode = parentNode.parentNode;
				}
				return parentNode;
			}
		}

		// Token: 0x060018F9 RID: 6393 RVA: 0x000E8478 File Offset: 0x000E7078
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateCDataSection(this.Data);
		}

		// Token: 0x060018FA RID: 6394 RVA: 0x000E848B File Offset: 0x000E708B
		public override void WriteTo(XmlWriter w)
		{
			w.WriteCData(this.Data);
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x00072107 File Offset: 0x00070D07
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Text;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000E8499 File Offset: 0x000E7099
		[Nullable(2)]
		public override XmlNode PreviousText
		{
			[NullableContext(2)]
			get
			{
				if (this.parentNode != null && this.parentNode.IsText)
				{
					return this.parentNode;
				}
				return null;
			}
		}
	}
}
