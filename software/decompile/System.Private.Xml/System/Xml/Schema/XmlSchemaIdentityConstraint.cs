using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000389 RID: 905
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
	{
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x0600246F RID: 9327 RVA: 0x00126F1B File Offset: 0x00125B1B
		// (set) Token: 0x06002470 RID: 9328 RVA: 0x00126F23 File Offset: 0x00125B23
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

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002471 RID: 9329 RVA: 0x00126F2C File Offset: 0x00125B2C
		// (set) Token: 0x06002472 RID: 9330 RVA: 0x00126F34 File Offset: 0x00125B34
		[XmlElement("selector", typeof(XmlSchemaXPath))]
		public XmlSchemaXPath Selector
		{
			get
			{
				return this._selector;
			}
			set
			{
				this._selector = value;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002473 RID: 9331 RVA: 0x00126F3D File Offset: 0x00125B3D
		[Nullable(1)]
		[XmlElement("field", typeof(XmlSchemaXPath))]
		public XmlSchemaObjectCollection Fields
		{
			[NullableContext(1)]
			get
			{
				return this._fields;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002474 RID: 9332 RVA: 0x00126F45 File Offset: 0x00125B45
		[XmlIgnore]
		[Nullable(1)]
		public XmlQualifiedName QualifiedName
		{
			[NullableContext(1)]
			get
			{
				return this._qualifiedName;
			}
		}

		// Token: 0x06002475 RID: 9333 RVA: 0x00126F4D File Offset: 0x00125B4D
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this._qualifiedName = value;
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002476 RID: 9334 RVA: 0x00126F56 File Offset: 0x00125B56
		// (set) Token: 0x06002477 RID: 9335 RVA: 0x00126F5E File Offset: 0x00125B5E
		[XmlIgnore]
		internal CompiledIdentityConstraint CompiledConstraint
		{
			get
			{
				return this._compiledConstraint;
			}
			set
			{
				this._compiledConstraint = value;
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002478 RID: 9336 RVA: 0x00126F67 File Offset: 0x00125B67
		// (set) Token: 0x06002479 RID: 9337 RVA: 0x00126F6F File Offset: 0x00125B6F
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

		// Token: 0x040013FF RID: 5119
		private string _name;

		// Token: 0x04001400 RID: 5120
		private XmlSchemaXPath _selector;

		// Token: 0x04001401 RID: 5121
		private readonly XmlSchemaObjectCollection _fields = new XmlSchemaObjectCollection();

		// Token: 0x04001402 RID: 5122
		private XmlQualifiedName _qualifiedName = XmlQualifiedName.Empty;

		// Token: 0x04001403 RID: 5123
		private CompiledIdentityConstraint _compiledConstraint;
	}
}
