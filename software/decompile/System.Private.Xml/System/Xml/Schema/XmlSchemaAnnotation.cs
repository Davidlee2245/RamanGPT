using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035D RID: 861
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaAnnotation : XmlSchemaObject
	{
		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x001247EE File Offset: 0x001233EE
		// (set) Token: 0x060022E9 RID: 8937 RVA: 0x001247F6 File Offset: 0x001233F6
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x001247FF File Offset: 0x001233FF
		[Nullable(1)]
		[XmlElement("documentation", typeof(XmlSchemaDocumentation))]
		[XmlElement("appinfo", typeof(XmlSchemaAppInfo))]
		public XmlSchemaObjectCollection Items
		{
			[NullableContext(1)]
			get
			{
				return this._items;
			}
		}

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x060022EB RID: 8939 RVA: 0x00124807 File Offset: 0x00123407
		// (set) Token: 0x060022EC RID: 8940 RVA: 0x0012480F File Offset: 0x0012340F
		[Nullable(new byte[]
		{
			2,
			1
		})]
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			[return: Nullable(new byte[]
			{
				2,
				1
			})]
			get
			{
				return this._moreAttributes;
			}
			[param: Nullable(new byte[]
			{
				2,
				1
			})]
			set
			{
				this._moreAttributes = value;
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x060022ED RID: 8941 RVA: 0x00124818 File Offset: 0x00123418
		// (set) Token: 0x060022EE RID: 8942 RVA: 0x00124820 File Offset: 0x00123420
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x0012480F File Offset: 0x0012340F
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this._moreAttributes = moreAttributes;
		}

		// Token: 0x04001364 RID: 4964
		private string _id;

		// Token: 0x04001365 RID: 4965
		private readonly XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();

		// Token: 0x04001366 RID: 4966
		private XmlAttribute[] _moreAttributes;
	}
}
