using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020003A8 RID: 936
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaSimpleTypeList : XmlSchemaSimpleTypeContent
	{
		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x00129DE4 File Offset: 0x001289E4
		// (set) Token: 0x06002570 RID: 9584 RVA: 0x00129DEC File Offset: 0x001289EC
		[XmlAttribute("itemType")]
		[Nullable(1)]
		public XmlQualifiedName ItemTypeName
		{
			[NullableContext(1)]
			get
			{
				return this._itemTypeName;
			}
			[NullableContext(1)]
			set
			{
				this._itemTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06002571 RID: 9585 RVA: 0x00129E05 File Offset: 0x00128A05
		// (set) Token: 0x06002572 RID: 9586 RVA: 0x00129E0D File Offset: 0x00128A0D
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaSimpleType ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				this._itemType = value;
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06002573 RID: 9587 RVA: 0x00129E16 File Offset: 0x00128A16
		// (set) Token: 0x06002574 RID: 9588 RVA: 0x00129E1E File Offset: 0x00128A1E
		[XmlIgnore]
		public XmlSchemaSimpleType BaseItemType
		{
			get
			{
				return this._baseItemType;
			}
			set
			{
				this._baseItemType = value;
			}
		}

		// Token: 0x06002575 RID: 9589 RVA: 0x00129E28 File Offset: 0x00128A28
		internal override XmlSchemaObject Clone()
		{
			XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = (XmlSchemaSimpleTypeList)base.MemberwiseClone();
			xmlSchemaSimpleTypeList.ItemTypeName = this._itemTypeName.Clone();
			return xmlSchemaSimpleTypeList;
		}

		// Token: 0x0400145B RID: 5211
		private XmlQualifiedName _itemTypeName = XmlQualifiedName.Empty;

		// Token: 0x0400145C RID: 5212
		private XmlSchemaSimpleType _itemType;

		// Token: 0x0400145D RID: 5213
		private XmlSchemaSimpleType _baseItemType;
	}
}
