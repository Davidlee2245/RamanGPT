using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000375 RID: 885
	[NullableContext(2)]
	[Nullable(0)]
	public abstract class XmlSchemaExternal : XmlSchemaObject
	{
		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002430 RID: 9264 RVA: 0x00126C6C File Offset: 0x0012586C
		// (set) Token: 0x06002431 RID: 9265 RVA: 0x00126C74 File Offset: 0x00125874
		[XmlAttribute("schemaLocation", DataType = "anyURI")]
		public string SchemaLocation
		{
			get
			{
				return this._location;
			}
			set
			{
				this._location = value;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x00126C7D File Offset: 0x0012587D
		// (set) Token: 0x06002433 RID: 9267 RVA: 0x00126C85 File Offset: 0x00125885
		[XmlIgnore]
		public XmlSchema Schema
		{
			get
			{
				return this._schema;
			}
			set
			{
				this._schema = value;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06002434 RID: 9268 RVA: 0x00126C8E File Offset: 0x0012588E
		// (set) Token: 0x06002435 RID: 9269 RVA: 0x00126C96 File Offset: 0x00125896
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

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002436 RID: 9270 RVA: 0x00126C9F File Offset: 0x0012589F
		// (set) Token: 0x06002437 RID: 9271 RVA: 0x00126CA7 File Offset: 0x001258A7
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

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x06002438 RID: 9272 RVA: 0x00126CB0 File Offset: 0x001258B0
		// (set) Token: 0x06002439 RID: 9273 RVA: 0x00126CB8 File Offset: 0x001258B8
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this._baseUri;
			}
			set
			{
				this._baseUri = value;
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x0600243A RID: 9274 RVA: 0x00126CC1 File Offset: 0x001258C1
		// (set) Token: 0x0600243B RID: 9275 RVA: 0x00126CC9 File Offset: 0x001258C9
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

		// Token: 0x0600243C RID: 9276 RVA: 0x00126CA7 File Offset: 0x001258A7
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this._moreAttributes = moreAttributes;
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x00126CD2 File Offset: 0x001258D2
		// (set) Token: 0x0600243E RID: 9278 RVA: 0x00126CDA File Offset: 0x001258DA
		internal Compositor Compositor
		{
			get
			{
				return this._compositor;
			}
			set
			{
				this._compositor = value;
			}
		}

		// Token: 0x040013DB RID: 5083
		private string _location;

		// Token: 0x040013DC RID: 5084
		private Uri _baseUri;

		// Token: 0x040013DD RID: 5085
		private XmlSchema _schema;

		// Token: 0x040013DE RID: 5086
		private string _id;

		// Token: 0x040013DF RID: 5087
		private XmlAttribute[] _moreAttributes;

		// Token: 0x040013E0 RID: 5088
		private Compositor _compositor;
	}
}
