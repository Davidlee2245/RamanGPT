using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x02000340 RID: 832
	internal class SchemaInfo : IDtdInfo
	{
		// Token: 0x060021B5 RID: 8629 RVA: 0x0011E0C0 File Offset: 0x0011CCC0
		internal SchemaInfo()
		{
			this._schemaType = SchemaType.None;
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x0011E127 File Offset: 0x0011CD27
		// (set) Token: 0x060021B7 RID: 8631 RVA: 0x0011E12F File Offset: 0x0011CD2F
		public XmlQualifiedName DocTypeName
		{
			get
			{
				return this._docTypeName;
			}
			set
			{
				this._docTypeName = value;
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (set) Token: 0x060021B8 RID: 8632 RVA: 0x0011E138 File Offset: 0x0011CD38
		internal string InternalDtdSubset
		{
			set
			{
				this._internalDtdSubset = value;
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060021B9 RID: 8633 RVA: 0x0011E141 File Offset: 0x0011CD41
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
		{
			get
			{
				return this._elementDecls;
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x0011E149 File Offset: 0x0011CD49
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
		{
			get
			{
				return this._undeclaredElementDecls;
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x060021BB RID: 8635 RVA: 0x0011E151 File Offset: 0x0011CD51
		internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
		{
			get
			{
				if (this._generalEntities == null)
				{
					this._generalEntities = new Dictionary<XmlQualifiedName, SchemaEntity>();
				}
				return this._generalEntities;
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x0011E16C File Offset: 0x0011CD6C
		internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
		{
			get
			{
				if (this._parameterEntities == null)
				{
					this._parameterEntities = new Dictionary<XmlQualifiedName, SchemaEntity>();
				}
				return this._parameterEntities;
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x0011E187 File Offset: 0x0011CD87
		// (set) Token: 0x060021BE RID: 8638 RVA: 0x0011E18F File Offset: 0x0011CD8F
		internal SchemaType SchemaType
		{
			get
			{
				return this._schemaType;
			}
			set
			{
				this._schemaType = value;
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x0011E198 File Offset: 0x0011CD98
		internal Dictionary<string, bool> TargetNamespaces
		{
			get
			{
				return this._targetNamespaces;
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x0011E1A0 File Offset: 0x0011CDA0
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
		{
			get
			{
				return this._elementDeclsByType;
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x060021C1 RID: 8641 RVA: 0x0011E1A8 File Offset: 0x0011CDA8
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
		{
			get
			{
				return this._attributeDecls;
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x0011E1B0 File Offset: 0x0011CDB0
		internal Dictionary<string, SchemaNotation> Notations
		{
			get
			{
				if (this._notations == null)
				{
					this._notations = new Dictionary<string, SchemaNotation>();
				}
				return this._notations;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x0011E1CB File Offset: 0x0011CDCB
		// (set) Token: 0x060021C4 RID: 8644 RVA: 0x0011E1D3 File Offset: 0x0011CDD3
		internal int ErrorCount
		{
			get
			{
				return this._errorCount;
			}
			set
			{
				this._errorCount = value;
			}
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x0011E1DC File Offset: 0x0011CDDC
		internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname)
		{
			SchemaElementDecl result;
			if (this._elementDecls.TryGetValue(qname, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x0011E1FC File Offset: 0x0011CDFC
		internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname)
		{
			SchemaElementDecl result;
			if (this._elementDeclsByType.TryGetValue(qname, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x0011E21C File Offset: 0x0011CE1C
		internal XmlSchemaElement GetElement(XmlQualifiedName qname)
		{
			SchemaElementDecl elementDecl = this.GetElementDecl(qname);
			if (elementDecl != null)
			{
				return elementDecl.SchemaElement;
			}
			return null;
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x0011E23C File Offset: 0x0011CE3C
		internal bool HasSchema(string ns)
		{
			return this._targetNamespaces.ContainsKey(ns);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x0011E23C File Offset: 0x0011CE3C
		internal bool Contains(string ns)
		{
			return this._targetNamespaces.ContainsKey(ns);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x0011E24C File Offset: 0x0011CE4C
		internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname)
		{
			SchemaAttDef schemaAttDef = null;
			if (ed != null)
			{
				schemaAttDef = ed.GetAttDef(qname);
				if (schemaAttDef == null)
				{
					if (!ed.ContentValidator.IsOpen || qname.Namespace.Length == 0)
					{
						throw new XmlSchemaException(SR.Sch_UndeclaredAttribute, qname.ToString());
					}
					if (!this._attributeDecls.TryGetValue(qname, out schemaAttDef) && this._targetNamespaces.ContainsKey(qname.Namespace))
					{
						throw new XmlSchemaException(SR.Sch_UndeclaredAttribute, qname.ToString());
					}
				}
			}
			return schemaAttDef;
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x0011E2CC File Offset: 0x0011CECC
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState)
		{
			SchemaAttDef schemaAttDef = null;
			attributeMatchState = AttributeMatchState.UndeclaredAttribute;
			if (ed != null)
			{
				schemaAttDef = ed.GetAttDef(qname);
				if (schemaAttDef != null)
				{
					attributeMatchState = AttributeMatchState.AttributeFound;
					return schemaAttDef;
				}
				XmlSchemaAnyAttribute anyAttribute = ed.AnyAttribute;
				if (anyAttribute != null)
				{
					if (!anyAttribute.NamespaceList.Allows(qname))
					{
						attributeMatchState = AttributeMatchState.ProhibitedAnyAttribute;
					}
					else if (anyAttribute.ProcessContentsCorrect != XmlSchemaContentProcessing.Skip)
					{
						if (this._attributeDecls.TryGetValue(qname, out schemaAttDef))
						{
							if (schemaAttDef.Datatype.TypeCode == XmlTypeCode.Id)
							{
								attributeMatchState = AttributeMatchState.AnyIdAttributeFound;
							}
							else
							{
								attributeMatchState = AttributeMatchState.AttributeFound;
							}
						}
						else if (anyAttribute.ProcessContentsCorrect == XmlSchemaContentProcessing.Lax)
						{
							attributeMatchState = AttributeMatchState.AnyAttributeLax;
						}
					}
					else
					{
						attributeMatchState = AttributeMatchState.AnyAttributeSkip;
					}
				}
				else if (ed.ProhibitedAttributes.ContainsKey(qname))
				{
					attributeMatchState = AttributeMatchState.ProhibitedAttribute;
				}
			}
			else if (partialValidationType != null)
			{
				XmlSchemaAttribute xmlSchemaAttribute = partialValidationType as XmlSchemaAttribute;
				if (xmlSchemaAttribute != null)
				{
					if (qname.Equals(xmlSchemaAttribute.QualifiedName))
					{
						schemaAttDef = xmlSchemaAttribute.AttDef;
						attributeMatchState = AttributeMatchState.AttributeFound;
					}
					else
					{
						attributeMatchState = AttributeMatchState.AttributeNameMismatch;
					}
				}
				else
				{
					attributeMatchState = AttributeMatchState.ValidateAttributeInvalidCall;
				}
			}
			else if (this._attributeDecls.TryGetValue(qname, out schemaAttDef))
			{
				attributeMatchState = AttributeMatchState.AttributeFound;
			}
			else
			{
				attributeMatchState = AttributeMatchState.UndeclaredElementAndAttribute;
			}
			return schemaAttDef;
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x0011E3C4 File Offset: 0x0011CFC4
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip)
		{
			AttributeMatchState attributeMatchState;
			SchemaAttDef attributeXsd = this.GetAttributeXsd(ed, qname, null, out attributeMatchState);
			switch (attributeMatchState)
			{
			case AttributeMatchState.UndeclaredAttribute:
				throw new XmlSchemaException(SR.Sch_UndeclaredAttribute, qname.ToString());
			case AttributeMatchState.AnyAttributeSkip:
				skip = true;
				break;
			case AttributeMatchState.ProhibitedAnyAttribute:
			case AttributeMatchState.ProhibitedAttribute:
				throw new XmlSchemaException(SR.Sch_ProhibitedAttribute, qname.ToString());
			}
			return attributeXsd;
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x0011E42C File Offset: 0x0011D02C
		internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler)
		{
			if (this._schemaType == SchemaType.None)
			{
				this._schemaType = sinfo.SchemaType;
			}
			else if (this._schemaType != sinfo.SchemaType)
			{
				if (eventhandler != null)
				{
					eventhandler(this, new ValidationEventArgs(new XmlSchemaException(SR.Sch_MixSchemaTypes, string.Empty)));
				}
				return;
			}
			foreach (string key in sinfo.TargetNamespaces.Keys)
			{
				if (!this._targetNamespaces.ContainsKey(key))
				{
					this._targetNamespaces.Add(key, true);
				}
			}
			foreach (KeyValuePair<XmlQualifiedName, SchemaElementDecl> keyValuePair in sinfo._elementDecls)
			{
				if (!this._elementDecls.ContainsKey(keyValuePair.Key))
				{
					this._elementDecls.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			foreach (KeyValuePair<XmlQualifiedName, SchemaElementDecl> keyValuePair2 in sinfo._elementDeclsByType)
			{
				if (!this._elementDeclsByType.ContainsKey(keyValuePair2.Key))
				{
					this._elementDeclsByType.Add(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			foreach (SchemaAttDef schemaAttDef in sinfo.AttributeDecls.Values)
			{
				if (!this._attributeDecls.ContainsKey(schemaAttDef.Name))
				{
					this._attributeDecls.Add(schemaAttDef.Name, schemaAttDef);
				}
			}
			foreach (SchemaNotation schemaNotation in sinfo.Notations.Values)
			{
				if (!this.Notations.ContainsKey(schemaNotation.Name.Name))
				{
					this.Notations.Add(schemaNotation.Name.Name, schemaNotation);
				}
			}
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x0011E68C File Offset: 0x0011D28C
		internal void Finish()
		{
			Dictionary<XmlQualifiedName, SchemaElementDecl> dictionary = this._elementDecls;
			for (int i = 0; i < 2; i++)
			{
				foreach (SchemaElementDecl schemaElementDecl in dictionary.Values)
				{
					if (schemaElementDecl.HasNonCDataAttribute)
					{
						this._hasNonCDataAttributes = true;
					}
					if (schemaElementDecl.DefaultAttDefs != null)
					{
						this._hasDefaultAttributes = true;
					}
				}
				dictionary = this._undeclaredElementDecls;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x0011E710 File Offset: 0x0011D310
		bool IDtdInfo.HasDefaultAttributes
		{
			get
			{
				return this._hasDefaultAttributes;
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x0011E718 File Offset: 0x0011D318
		bool IDtdInfo.HasNonCDataAttributes
		{
			get
			{
				return this._hasNonCDataAttributes;
			}
		}

		// Token: 0x060021D1 RID: 8657 RVA: 0x0011E720 File Offset: 0x0011D320
		IDtdAttributeListInfo IDtdInfo.LookupAttributeList(string prefix, string localName)
		{
			XmlQualifiedName key = new XmlQualifiedName(prefix, localName);
			SchemaElementDecl result;
			if (!this._elementDecls.TryGetValue(key, out result))
			{
				this._undeclaredElementDecls.TryGetValue(key, out result);
			}
			return result;
		}

		// Token: 0x060021D2 RID: 8658 RVA: 0x0011E755 File Offset: 0x0011D355
		IEnumerable<IDtdAttributeListInfo> IDtdInfo.GetAttributeLists()
		{
			foreach (SchemaElementDecl schemaElementDecl in this._elementDecls.Values)
			{
				IDtdAttributeListInfo dtdAttributeListInfo = schemaElementDecl;
				yield return dtdAttributeListInfo;
			}
			Dictionary<XmlQualifiedName, SchemaElementDecl>.ValueCollection.Enumerator enumerator = default(Dictionary<XmlQualifiedName, SchemaElementDecl>.ValueCollection.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060021D3 RID: 8659 RVA: 0x0011E768 File Offset: 0x0011D368
		IDtdEntityInfo IDtdInfo.LookupEntity(string name)
		{
			if (this._generalEntities == null)
			{
				return null;
			}
			XmlQualifiedName key = new XmlQualifiedName(name);
			SchemaEntity result;
			if (this._generalEntities.TryGetValue(key, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x0011E127 File Offset: 0x0011CD27
		XmlQualifiedName IDtdInfo.Name
		{
			get
			{
				return this._docTypeName;
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x0011E799 File Offset: 0x0011D399
		string IDtdInfo.InternalDtdSubset
		{
			get
			{
				return this._internalDtdSubset;
			}
		}

		// Token: 0x04001193 RID: 4499
		private readonly Dictionary<XmlQualifiedName, SchemaElementDecl> _elementDecls = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x04001194 RID: 4500
		private readonly Dictionary<XmlQualifiedName, SchemaElementDecl> _undeclaredElementDecls = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x04001195 RID: 4501
		private Dictionary<XmlQualifiedName, SchemaEntity> _generalEntities;

		// Token: 0x04001196 RID: 4502
		private Dictionary<XmlQualifiedName, SchemaEntity> _parameterEntities;

		// Token: 0x04001197 RID: 4503
		private XmlQualifiedName _docTypeName = XmlQualifiedName.Empty;

		// Token: 0x04001198 RID: 4504
		private string _internalDtdSubset = string.Empty;

		// Token: 0x04001199 RID: 4505
		private bool _hasNonCDataAttributes;

		// Token: 0x0400119A RID: 4506
		private bool _hasDefaultAttributes;

		// Token: 0x0400119B RID: 4507
		private readonly Dictionary<string, bool> _targetNamespaces = new Dictionary<string, bool>();

		// Token: 0x0400119C RID: 4508
		private readonly Dictionary<XmlQualifiedName, SchemaAttDef> _attributeDecls = new Dictionary<XmlQualifiedName, SchemaAttDef>();

		// Token: 0x0400119D RID: 4509
		private int _errorCount;

		// Token: 0x0400119E RID: 4510
		private SchemaType _schemaType;

		// Token: 0x0400119F RID: 4511
		private readonly Dictionary<XmlQualifiedName, SchemaElementDecl> _elementDeclsByType = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x040011A0 RID: 4512
		private Dictionary<string, SchemaNotation> _notations;
	}
}
