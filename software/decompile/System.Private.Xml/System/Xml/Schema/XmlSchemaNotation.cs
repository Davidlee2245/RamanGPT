using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000391 RID: 913
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaNotation : XmlSchemaAnnotated
	{
		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x001271AA File Offset: 0x00125DAA
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x001271B2 File Offset: 0x00125DB2
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x001271BB File Offset: 0x00125DBB
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x001271C3 File Offset: 0x00125DC3
		[XmlAttribute("public")]
		public string Public
		{
			get
			{
				return this._publicId;
			}
			set
			{
				this._publicId = value;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060024A7 RID: 9383 RVA: 0x001271CC File Offset: 0x00125DCC
		// (set) Token: 0x060024A8 RID: 9384 RVA: 0x001271D4 File Offset: 0x00125DD4
		[XmlAttribute("system")]
		public string System
		{
			get
			{
				return this._systemId;
			}
			set
			{
				this._systemId = value;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060024A9 RID: 9385 RVA: 0x001271DD File Offset: 0x00125DDD
		// (set) Token: 0x060024AA RID: 9386 RVA: 0x001271E5 File Offset: 0x00125DE5
		[Nullable(1)]
		[XmlIgnore]
		internal XmlQualifiedName QualifiedName
		{
			get
			{
				return this._qname;
			}
			set
			{
				this._qname = value;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060024AB RID: 9387 RVA: 0x001271EE File Offset: 0x00125DEE
		// (set) Token: 0x060024AC RID: 9388 RVA: 0x001271F6 File Offset: 0x00125DF6
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x04001411 RID: 5137
		private string _name;

		// Token: 0x04001412 RID: 5138
		private string _publicId;

		// Token: 0x04001413 RID: 5139
		private string _systemId;

		// Token: 0x04001414 RID: 5140
		private XmlQualifiedName _qname = XmlQualifiedName.Empty;
	}
}
