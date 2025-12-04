using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005AD RID: 1453
	internal class AttributeAccessor : Accessor
	{
		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x00197497 File Offset: 0x00196097
		internal bool IsSpecialXmlNamespace
		{
			get
			{
				return this._isSpecial;
			}
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x0019749F File Offset: 0x0019609F
		// (set) Token: 0x06003BFE RID: 15358 RVA: 0x001974A7 File Offset: 0x001960A7
		internal bool IsList
		{
			get
			{
				return this._isList;
			}
			set
			{
				this._isList = value;
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x001974B0 File Offset: 0x001960B0
		internal void CheckSpecial()
		{
			int num = this.Name.LastIndexOf(':');
			if (num >= 0)
			{
				if (!this.Name.StartsWith("xml:", StringComparison.Ordinal))
				{
					throw new InvalidOperationException(SR.Format(SR.Xml_InvalidNameChars, this.Name));
				}
				this.Name = this.Name.Substring("xml:".Length);
				base.Namespace = "http://www.w3.org/XML/1998/namespace";
				this._isSpecial = true;
			}
			else if (base.Namespace == "http://www.w3.org/XML/1998/namespace")
			{
				this._isSpecial = true;
			}
			else
			{
				this._isSpecial = false;
			}
			if (this._isSpecial)
			{
				base.Form = XmlSchemaForm.Qualified;
			}
		}

		// Token: 0x0400210D RID: 8461
		private bool _isSpecial;

		// Token: 0x0400210E RID: 8462
		private bool _isList;
	}
}
