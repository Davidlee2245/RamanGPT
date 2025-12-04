using System;

namespace System.Xml
{
	// Token: 0x02000270 RID: 624
	internal class XmlUnspecifiedAttribute : XmlAttribute
	{
		// Token: 0x06001BC1 RID: 7105 RVA: 0x000F272F File Offset: 0x000F132F
		protected internal XmlUnspecifiedAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) : base(prefix, localName, namespaceURI, doc)
		{
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x000F273C File Offset: 0x000F133C
		public override bool Specified
		{
			get
			{
				return this._fSpecified;
			}
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000F2744 File Offset: 0x000F1344
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlUnspecifiedAttribute xmlUnspecifiedAttribute = (XmlUnspecifiedAttribute)ownerDocument.CreateDefaultAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			xmlUnspecifiedAttribute.CopyChildren(ownerDocument, this, true);
			xmlUnspecifiedAttribute._fSpecified = true;
			return xmlUnspecifiedAttribute;
		}

		// Token: 0x170008C5 RID: 2245
		// (set) Token: 0x06001BC4 RID: 7108 RVA: 0x000F2787 File Offset: 0x000F1387
		public override string InnerText
		{
			set
			{
				base.InnerText = value;
				this._fSpecified = true;
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000F2798 File Offset: 0x000F1398
		public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			XmlNode result = base.InsertBefore(newChild, refChild);
			this._fSpecified = true;
			return result;
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000F27B8 File Offset: 0x000F13B8
		public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			XmlNode result = base.InsertAfter(newChild, refChild);
			this._fSpecified = true;
			return result;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000F27D8 File Offset: 0x000F13D8
		public override XmlNode ReplaceChild(XmlNode newChild, XmlNode oldChild)
		{
			XmlNode result = base.ReplaceChild(newChild, oldChild);
			this._fSpecified = true;
			return result;
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000F27F8 File Offset: 0x000F13F8
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			XmlNode result = base.RemoveChild(oldChild);
			this._fSpecified = true;
			return result;
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000F2818 File Offset: 0x000F1418
		public override XmlNode AppendChild(XmlNode newChild)
		{
			XmlNode result = base.AppendChild(newChild);
			this._fSpecified = true;
			return result;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000F2835 File Offset: 0x000F1435
		public override void WriteTo(XmlWriter w)
		{
			if (this._fSpecified)
			{
				base.WriteTo(w);
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000F2846 File Offset: 0x000F1446
		internal void SetSpecified(bool f)
		{
			this._fSpecified = f;
		}

		// Token: 0x04000DEC RID: 3564
		private bool _fSpecified;
	}
}
