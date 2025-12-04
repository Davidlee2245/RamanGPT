using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000388 RID: 904
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaGroupRef : XmlSchemaParticle
	{
		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06002468 RID: 9320 RVA: 0x00126EC5 File Offset: 0x00125AC5
		// (set) Token: 0x06002469 RID: 9321 RVA: 0x00126ECD File Offset: 0x00125ACD
		[XmlAttribute("ref")]
		public XmlQualifiedName RefName
		{
			get
			{
				return this._refName;
			}
			set
			{
				this._refName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x0600246A RID: 9322 RVA: 0x00126EE6 File Offset: 0x00125AE6
		[XmlIgnore]
		[Nullable(2)]
		public XmlSchemaGroupBase Particle
		{
			[NullableContext(2)]
			get
			{
				return this._particle;
			}
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x00126EEE File Offset: 0x00125AEE
		internal void SetParticle(XmlSchemaGroupBase value)
		{
			this._particle = value;
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x0600246C RID: 9324 RVA: 0x00126EF7 File Offset: 0x00125AF7
		// (set) Token: 0x0600246D RID: 9325 RVA: 0x00126EFF File Offset: 0x00125AFF
		[Nullable(2)]
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			get
			{
				return this._refined;
			}
			set
			{
				this._refined = value;
			}
		}

		// Token: 0x040013FC RID: 5116
		private XmlQualifiedName _refName = XmlQualifiedName.Empty;

		// Token: 0x040013FD RID: 5117
		private XmlSchemaGroupBase _particle;

		// Token: 0x040013FE RID: 5118
		private XmlSchemaGroup _refined;
	}
}
