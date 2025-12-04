using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A6 RID: 934
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaSimpleType : XmlSchemaType
	{
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600256A RID: 9578 RVA: 0x00129D68 File Offset: 0x00128968
		// (set) Token: 0x0600256B RID: 9579 RVA: 0x00129D70 File Offset: 0x00128970
		[XmlElement("restriction", typeof(XmlSchemaSimpleTypeRestriction))]
		[XmlElement("list", typeof(XmlSchemaSimpleTypeList))]
		[XmlElement("union", typeof(XmlSchemaSimpleTypeUnion))]
		public XmlSchemaSimpleTypeContent Content
		{
			get
			{
				return this._content;
			}
			set
			{
				this._content = value;
			}
		}

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600256C RID: 9580 RVA: 0x00129D79 File Offset: 0x00128979
		[Nullable(1)]
		internal override XmlQualifiedName DerivedFrom
		{
			get
			{
				if (this._content == null)
				{
					return XmlQualifiedName.Empty;
				}
				if (this._content is XmlSchemaSimpleTypeRestriction)
				{
					return ((XmlSchemaSimpleTypeRestriction)this._content).BaseTypeName;
				}
				return XmlQualifiedName.Empty;
			}
		}

		// Token: 0x0600256D RID: 9581 RVA: 0x00129DAC File Offset: 0x001289AC
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)base.MemberwiseClone();
			if (this._content != null)
			{
				xmlSchemaSimpleType.Content = (XmlSchemaSimpleTypeContent)this._content.Clone();
			}
			return xmlSchemaSimpleType;
		}

		// Token: 0x0400145A RID: 5210
		private XmlSchemaSimpleTypeContent _content;
	}
}
