using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035C RID: 860
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaAnnotated : XmlSchemaObject
	{
		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x060022DD RID: 8925 RVA: 0x001247A2 File Offset: 0x001233A2
		// (set) Token: 0x060022DE RID: 8926 RVA: 0x001247AA File Offset: 0x001233AA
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

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x060022DF RID: 8927 RVA: 0x001247B3 File Offset: 0x001233B3
		// (set) Token: 0x060022E0 RID: 8928 RVA: 0x001247BB File Offset: 0x001233BB
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		public XmlSchemaAnnotation Annotation
		{
			get
			{
				return this._annotation;
			}
			set
			{
				this._annotation = value;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x060022E1 RID: 8929 RVA: 0x001247C4 File Offset: 0x001233C4
		// (set) Token: 0x060022E2 RID: 8930 RVA: 0x001247CC File Offset: 0x001233CC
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

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x060022E3 RID: 8931 RVA: 0x001247D5 File Offset: 0x001233D5
		// (set) Token: 0x060022E4 RID: 8932 RVA: 0x001247DD File Offset: 0x001233DD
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

		// Token: 0x060022E5 RID: 8933 RVA: 0x001247CC File Offset: 0x001233CC
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this._moreAttributes = moreAttributes;
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x001247BB File Offset: 0x001233BB
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this._annotation = annotation;
		}

		// Token: 0x04001361 RID: 4961
		private string _id;

		// Token: 0x04001362 RID: 4962
		private XmlSchemaAnnotation _annotation;

		// Token: 0x04001363 RID: 4963
		private XmlAttribute[] _moreAttributes;
	}
}
