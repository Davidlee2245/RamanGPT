using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000390 RID: 912
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaInfo : IXmlSchemaInfo
	{
		// Token: 0x0600248D RID: 9357 RVA: 0x00127034 File Offset: 0x00125C34
		public XmlSchemaInfo()
		{
			this.Clear();
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x00127042 File Offset: 0x00125C42
		internal XmlSchemaInfo(XmlSchemaValidity validity) : this()
		{
			this._validity = validity;
		}

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x00127051 File Offset: 0x00125C51
		// (set) Token: 0x06002490 RID: 9360 RVA: 0x00127059 File Offset: 0x00125C59
		public XmlSchemaValidity Validity
		{
			get
			{
				return this._validity;
			}
			set
			{
				this._validity = value;
			}
		}

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x00127062 File Offset: 0x00125C62
		// (set) Token: 0x06002492 RID: 9362 RVA: 0x0012706A File Offset: 0x00125C6A
		public bool IsDefault
		{
			get
			{
				return this._isDefault;
			}
			set
			{
				this._isDefault = value;
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x00127073 File Offset: 0x00125C73
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x0012707B File Offset: 0x00125C7B
		public bool IsNil
		{
			get
			{
				return this._isNil;
			}
			set
			{
				this._isNil = value;
			}
		}

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002495 RID: 9365 RVA: 0x00127084 File Offset: 0x00125C84
		// (set) Token: 0x06002496 RID: 9366 RVA: 0x0012708C File Offset: 0x00125C8C
		public XmlSchemaSimpleType MemberType
		{
			get
			{
				return this._memberType;
			}
			set
			{
				this._memberType = value;
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002497 RID: 9367 RVA: 0x00127095 File Offset: 0x00125C95
		// (set) Token: 0x06002498 RID: 9368 RVA: 0x0012709D File Offset: 0x00125C9D
		public XmlSchemaType SchemaType
		{
			get
			{
				return this._schemaType;
			}
			set
			{
				this._schemaType = value;
				if (this._schemaType != null)
				{
					this._contentType = this._schemaType.SchemaContentType;
					return;
				}
				this._contentType = XmlSchemaContentType.Empty;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002499 RID: 9369 RVA: 0x001270C7 File Offset: 0x00125CC7
		// (set) Token: 0x0600249A RID: 9370 RVA: 0x001270CF File Offset: 0x00125CCF
		public XmlSchemaElement SchemaElement
		{
			get
			{
				return this._schemaElement;
			}
			set
			{
				this._schemaElement = value;
				if (value != null)
				{
					this._schemaAttribute = null;
				}
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x001270E2 File Offset: 0x00125CE2
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x001270EA File Offset: 0x00125CEA
		public XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this._schemaAttribute;
			}
			set
			{
				this._schemaAttribute = value;
				if (value != null)
				{
					this._schemaElement = null;
				}
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x001270FD File Offset: 0x00125CFD
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x00127105 File Offset: 0x00125D05
		public XmlSchemaContentType ContentType
		{
			get
			{
				return this._contentType;
			}
			set
			{
				this._contentType = value;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x0012710E File Offset: 0x00125D0E
		internal XmlSchemaType XmlType
		{
			get
			{
				if (this._memberType != null)
				{
					return this._memberType;
				}
				return this._schemaType;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060024A0 RID: 9376 RVA: 0x00127125 File Offset: 0x00125D25
		internal bool HasDefaultValue
		{
			get
			{
				return this._schemaElement != null && this._schemaElement.ElementDecl.DefaultValueTyped != null;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x00127144 File Offset: 0x00125D44
		internal bool IsUnionType
		{
			get
			{
				return this._schemaType != null && this._schemaType.Datatype != null && this._schemaType.Datatype.Variety == XmlSchemaDatatypeVariety.Union;
			}
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x00127170 File Offset: 0x00125D70
		internal void Clear()
		{
			this._isNil = false;
			this._isDefault = false;
			this._schemaType = null;
			this._schemaElement = null;
			this._schemaAttribute = null;
			this._memberType = null;
			this._validity = XmlSchemaValidity.NotKnown;
			this._contentType = XmlSchemaContentType.Empty;
		}

		// Token: 0x04001409 RID: 5129
		private bool _isDefault;

		// Token: 0x0400140A RID: 5130
		private bool _isNil;

		// Token: 0x0400140B RID: 5131
		private XmlSchemaElement _schemaElement;

		// Token: 0x0400140C RID: 5132
		private XmlSchemaAttribute _schemaAttribute;

		// Token: 0x0400140D RID: 5133
		private XmlSchemaType _schemaType;

		// Token: 0x0400140E RID: 5134
		private XmlSchemaSimpleType _memberType;

		// Token: 0x0400140F RID: 5135
		private XmlSchemaValidity _validity;

		// Token: 0x04001410 RID: 5136
		private XmlSchemaContentType _contentType;
	}
}
