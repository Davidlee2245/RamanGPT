using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200039F RID: 927
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaRedefine : XmlSchemaExternal
	{
		// Token: 0x0600250F RID: 9487 RVA: 0x00127CAB File Offset: 0x001268AB
		public XmlSchemaRedefine()
		{
			base.Compositor = Compositor.Redefine;
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002510 RID: 9488 RVA: 0x00127CE6 File Offset: 0x001268E6
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		[XmlElement("group", typeof(XmlSchemaGroup))]
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002511 RID: 9489 RVA: 0x00127CEE File Offset: 0x001268EE
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			get
			{
				return this._attributeGroups;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002512 RID: 9490 RVA: 0x00127CF6 File Offset: 0x001268F6
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			get
			{
				return this._types;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x00127CFE File Offset: 0x001268FE
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			get
			{
				return this._groups;
			}
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x00127D06 File Offset: 0x00126906
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this._items.Add(annotation);
		}

		// Token: 0x04001437 RID: 5175
		private readonly XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();

		// Token: 0x04001438 RID: 5176
		private readonly XmlSchemaObjectTable _attributeGroups = new XmlSchemaObjectTable();

		// Token: 0x04001439 RID: 5177
		private readonly XmlSchemaObjectTable _types = new XmlSchemaObjectTable();

		// Token: 0x0400143A RID: 5178
		private readonly XmlSchemaObjectTable _groups = new XmlSchemaObjectTable();
	}
}
