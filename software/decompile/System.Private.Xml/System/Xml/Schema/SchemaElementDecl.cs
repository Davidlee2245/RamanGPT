using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x0200033D RID: 829
	internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo
	{
		// Token: 0x06002168 RID: 8552 RVA: 0x0011DBB0 File Offset: 0x0011C7B0
		internal SchemaElementDecl()
		{
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x0011DBCE File Offset: 0x0011C7CE
		internal SchemaElementDecl(XmlSchemaDatatype dtype)
		{
			base.Datatype = dtype;
			this._contentValidator = ContentValidator.TextOnly;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0011DBFE File Offset: 0x0011C7FE
		internal SchemaElementDecl(XmlQualifiedName name, string prefix) : base(name, prefix)
		{
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0011DC20 File Offset: 0x0011C820
		internal static SchemaElementDecl CreateAnyTypeElementDecl()
		{
			return new SchemaElementDecl
			{
				Datatype = DatatypeImplementation.AnySimpleType.Datatype
			};
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600216C RID: 8556 RVA: 0x00116514 File Offset: 0x00115114
		string IDtdAttributeListInfo.Prefix
		{
			get
			{
				return this.Prefix;
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x0011651C File Offset: 0x0011511C
		string IDtdAttributeListInfo.LocalName
		{
			get
			{
				return this.Name.Name;
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x0600216E RID: 8558 RVA: 0x0011DC44 File Offset: 0x0011C844
		bool IDtdAttributeListInfo.HasNonCDataAttributes
		{
			get
			{
				return this._hasNonCDataAttribute;
			}
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0011DC4C File Offset: 0x0011C84C
		IDtdAttributeInfo IDtdAttributeListInfo.LookupAttribute(string prefix, string localName)
		{
			XmlQualifiedName key = new XmlQualifiedName(localName, prefix);
			SchemaAttDef result;
			if (this._attdefs.TryGetValue(key, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0011DC74 File Offset: 0x0011C874
		IEnumerable<IDtdDefaultAttributeInfo> IDtdAttributeListInfo.LookupDefaultAttributes()
		{
			return this._defaultAttdefs;
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0011DC7C File Offset: 0x0011C87C
		IDtdAttributeInfo IDtdAttributeListInfo.LookupIdAttribute()
		{
			foreach (SchemaAttDef schemaAttDef in this._attdefs.Values)
			{
				if (schemaAttDef.TokenizedType == XmlTokenizedType.ID)
				{
					return schemaAttDef;
				}
			}
			return null;
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x0011DCE0 File Offset: 0x0011C8E0
		// (set) Token: 0x06002173 RID: 8563 RVA: 0x0011DCE8 File Offset: 0x0011C8E8
		internal bool IsIdDeclared
		{
			get
			{
				return this._isIdDeclared;
			}
			set
			{
				this._isIdDeclared = value;
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x0011DC44 File Offset: 0x0011C844
		// (set) Token: 0x06002175 RID: 8565 RVA: 0x0011DCF1 File Offset: 0x0011C8F1
		internal bool HasNonCDataAttribute
		{
			get
			{
				return this._hasNonCDataAttribute;
			}
			set
			{
				this._hasNonCDataAttribute = value;
			}
		}

		// Token: 0x06002176 RID: 8566 RVA: 0x0011DCFA File Offset: 0x0011C8FA
		internal SchemaElementDecl Clone()
		{
			return (SchemaElementDecl)base.MemberwiseClone();
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x0011DD07 File Offset: 0x0011C907
		// (set) Token: 0x06002178 RID: 8568 RVA: 0x0011DD0F File Offset: 0x0011C90F
		internal bool IsAbstract
		{
			get
			{
				return this._isAbstract;
			}
			set
			{
				this._isAbstract = value;
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x0011DD18 File Offset: 0x0011C918
		// (set) Token: 0x0600217A RID: 8570 RVA: 0x0011DD20 File Offset: 0x0011C920
		internal bool IsNillable
		{
			get
			{
				return this._isNillable;
			}
			set
			{
				this._isNillable = value;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x0600217B RID: 8571 RVA: 0x0011DD29 File Offset: 0x0011C929
		// (set) Token: 0x0600217C RID: 8572 RVA: 0x0011DD31 File Offset: 0x0011C931
		internal XmlSchemaDerivationMethod Block
		{
			get
			{
				return this._block;
			}
			set
			{
				this._block = value;
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x0011DD3A File Offset: 0x0011C93A
		// (set) Token: 0x0600217E RID: 8574 RVA: 0x0011DD42 File Offset: 0x0011C942
		internal bool IsNotationDeclared
		{
			get
			{
				return this._isNotationDeclared;
			}
			set
			{
				this._isNotationDeclared = value;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x0011DD4B File Offset: 0x0011C94B
		internal bool HasDefaultAttribute
		{
			get
			{
				return this._defaultAttdefs != null;
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x0011DD56 File Offset: 0x0011C956
		internal bool HasRequiredAttribute
		{
			get
			{
				return this._hasRequiredAttribute;
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x0011DD5E File Offset: 0x0011C95E
		// (set) Token: 0x06002182 RID: 8578 RVA: 0x0011DD66 File Offset: 0x0011C966
		internal ContentValidator ContentValidator
		{
			get
			{
				return this._contentValidator;
			}
			set
			{
				this._contentValidator = value;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x0011DD6F File Offset: 0x0011C96F
		// (set) Token: 0x06002184 RID: 8580 RVA: 0x0011DD77 File Offset: 0x0011C977
		internal XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this._anyAttribute;
			}
			set
			{
				this._anyAttribute = value;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x0011DD80 File Offset: 0x0011C980
		// (set) Token: 0x06002186 RID: 8582 RVA: 0x0011DD88 File Offset: 0x0011C988
		internal CompiledIdentityConstraint[] Constraints
		{
			get
			{
				return this._constraints;
			}
			set
			{
				this._constraints = value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x0011DD91 File Offset: 0x0011C991
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x0011DD99 File Offset: 0x0011C999
		internal XmlSchemaElement SchemaElement
		{
			get
			{
				return this._schemaElement;
			}
			set
			{
				this._schemaElement = value;
			}
		}

		// Token: 0x06002189 RID: 8585 RVA: 0x0011DDA4 File Offset: 0x0011C9A4
		internal void AddAttDef(SchemaAttDef attdef)
		{
			this._attdefs.Add(attdef.Name, attdef);
			if (attdef.Presence == SchemaDeclBase.Use.Required || attdef.Presence == SchemaDeclBase.Use.RequiredFixed)
			{
				this._hasRequiredAttribute = true;
			}
			if (attdef.Presence == SchemaDeclBase.Use.Default || attdef.Presence == SchemaDeclBase.Use.Fixed)
			{
				if (this._defaultAttdefs == null)
				{
					this._defaultAttdefs = new List<IDtdDefaultAttributeInfo>();
				}
				this._defaultAttdefs.Add(attdef);
			}
		}

		// Token: 0x0600218A RID: 8586 RVA: 0x0011DE0C File Offset: 0x0011CA0C
		internal SchemaAttDef GetAttDef(XmlQualifiedName qname)
		{
			SchemaAttDef result;
			if (this._attdefs.TryGetValue(qname, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x0011DC74 File Offset: 0x0011C874
		internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
		{
			get
			{
				return this._defaultAttdefs;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0011DE2C File Offset: 0x0011CA2C
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
		{
			get
			{
				return this._attdefs;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x0011DE34 File Offset: 0x0011CA34
		internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
		{
			get
			{
				return this._prohibitedAttributes;
			}
		}

		// Token: 0x0600218E RID: 8590 RVA: 0x0011DE3C File Offset: 0x0011CA3C
		internal void CheckAttributes(Hashtable presence, bool standalone)
		{
			foreach (SchemaAttDef schemaAttDef in this._attdefs.Values)
			{
				if (presence[schemaAttDef.Name] == null)
				{
					if (schemaAttDef.Presence == SchemaDeclBase.Use.Required)
					{
						throw new XmlSchemaException(SR.Sch_MissRequiredAttribute, schemaAttDef.Name.ToString());
					}
					if (standalone && schemaAttDef.IsDeclaredInExternal && (schemaAttDef.Presence == SchemaDeclBase.Use.Default || schemaAttDef.Presence == SchemaDeclBase.Use.Fixed))
					{
						throw new XmlSchemaException(SR.Sch_StandAlone, string.Empty);
					}
				}
			}
		}

		// Token: 0x0400116C RID: 4460
		private readonly Dictionary<XmlQualifiedName, SchemaAttDef> _attdefs = new Dictionary<XmlQualifiedName, SchemaAttDef>();

		// Token: 0x0400116D RID: 4461
		private List<IDtdDefaultAttributeInfo> _defaultAttdefs;

		// Token: 0x0400116E RID: 4462
		private bool _isIdDeclared;

		// Token: 0x0400116F RID: 4463
		private bool _hasNonCDataAttribute;

		// Token: 0x04001170 RID: 4464
		private bool _isAbstract;

		// Token: 0x04001171 RID: 4465
		private bool _isNillable;

		// Token: 0x04001172 RID: 4466
		private bool _hasRequiredAttribute;

		// Token: 0x04001173 RID: 4467
		private bool _isNotationDeclared;

		// Token: 0x04001174 RID: 4468
		private readonly Dictionary<XmlQualifiedName, XmlQualifiedName> _prohibitedAttributes = new Dictionary<XmlQualifiedName, XmlQualifiedName>();

		// Token: 0x04001175 RID: 4469
		private ContentValidator _contentValidator;

		// Token: 0x04001176 RID: 4470
		private XmlSchemaAnyAttribute _anyAttribute;

		// Token: 0x04001177 RID: 4471
		private XmlSchemaDerivationMethod _block;

		// Token: 0x04001178 RID: 4472
		private CompiledIdentityConstraint[] _constraints;

		// Token: 0x04001179 RID: 4473
		private XmlSchemaElement _schemaElement;

		// Token: 0x0400117A RID: 4474
		internal static readonly SchemaElementDecl Empty = new SchemaElementDecl();
	}
}
