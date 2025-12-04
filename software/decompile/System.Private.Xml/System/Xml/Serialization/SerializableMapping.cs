using System;
using System.Collections;
using System.Reflection;
using System.Text;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005BC RID: 1468
	internal class SerializableMapping : SpecialMapping
	{
		// Token: 0x06003C8C RID: 15500 RVA: 0x00198294 File Offset: 0x00196E94
		internal SerializableMapping()
		{
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x001982A3 File Offset: 0x00196EA3
		internal SerializableMapping(MethodInfo getSchemaMethod, bool any, string ns)
		{
			this._getSchemaMethod = getSchemaMethod;
			this._any = any;
			base.Namespace = ns;
			this._needSchema = (getSchemaMethod != null);
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x001982D4 File Offset: 0x00196ED4
		internal SerializableMapping(XmlQualifiedName xsiType, XmlSchemaSet schemas)
		{
			this._xsiType = xsiType;
			this._schemas = schemas;
			base.TypeName = xsiType.Name;
			base.Namespace = xsiType.Namespace;
			this._needSchema = false;
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x00198310 File Offset: 0x00196F10
		internal void SetBaseMapping(SerializableMapping mapping)
		{
			this._baseMapping = mapping;
			if (this._baseMapping != null)
			{
				this._nextDerivedMapping = this._baseMapping._derivedMappings;
				this._baseMapping._derivedMappings = this;
				if (this == this._nextDerivedMapping)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlCircularDerivation, base.TypeDesc.FullName));
				}
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06003C90 RID: 15504 RVA: 0x00198370 File Offset: 0x00196F70
		internal bool IsAny
		{
			get
			{
				if (this._any)
				{
					return true;
				}
				if (this._getSchemaMethod == null)
				{
					return false;
				}
				if (this._needSchema && typeof(XmlSchemaType).IsAssignableFrom(this._getSchemaMethod.ReturnType))
				{
					return false;
				}
				this.RetrieveSerializableSchema();
				return this._any;
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x001983CC File Offset: 0x00196FCC
		internal string NamespaceList
		{
			get
			{
				this.RetrieveSerializableSchema();
				if (this._namespaces == null)
				{
					if (this._schemas != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						foreach (object obj in this._schemas.Schemas())
						{
							XmlSchema xmlSchema = (XmlSchema)obj;
							if (xmlSchema.TargetNamespace != null && xmlSchema.TargetNamespace.Length > 0)
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder.Append(' ');
								}
								stringBuilder.Append(xmlSchema.TargetNamespace);
							}
						}
						this._namespaces = stringBuilder.ToString();
					}
					else
					{
						this._namespaces = string.Empty;
					}
				}
				return this._namespaces;
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06003C92 RID: 15506 RVA: 0x0019849C File Offset: 0x0019709C
		internal SerializableMapping DerivedMappings
		{
			get
			{
				return this._derivedMappings;
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x001984A4 File Offset: 0x001970A4
		internal SerializableMapping NextDerivedMapping
		{
			get
			{
				return this._nextDerivedMapping;
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06003C94 RID: 15508 RVA: 0x001984AC File Offset: 0x001970AC
		// (set) Token: 0x06003C95 RID: 15509 RVA: 0x001984B4 File Offset: 0x001970B4
		internal SerializableMapping Next
		{
			get
			{
				return this._next;
			}
			set
			{
				this._next = value;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06003C96 RID: 15510 RVA: 0x001984BD File Offset: 0x001970BD
		// (set) Token: 0x06003C97 RID: 15511 RVA: 0x001984C5 File Offset: 0x001970C5
		internal Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06003C98 RID: 15512 RVA: 0x001984CE File Offset: 0x001970CE
		internal XmlSchemaSet Schemas
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this._schemas;
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x001984DC File Offset: 0x001970DC
		internal XmlSchema Schema
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this._schema;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003C9A RID: 15514 RVA: 0x001984EC File Offset: 0x001970EC
		internal XmlQualifiedName XsiType
		{
			get
			{
				if (!this._needSchema)
				{
					return this._xsiType;
				}
				if (this._getSchemaMethod == null)
				{
					return null;
				}
				if (typeof(XmlSchemaType).IsAssignableFrom(this._getSchemaMethod.ReturnType))
				{
					return null;
				}
				this.RetrieveSerializableSchema();
				return this._xsiType;
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003C9B RID: 15515 RVA: 0x00198542 File Offset: 0x00197142
		internal XmlSchemaType XsdType
		{
			get
			{
				this.RetrieveSerializableSchema();
				return this._xsdType;
			}
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x00198550 File Offset: 0x00197150
		internal static void ValidationCallbackWithErrorCode(object sender, ValidationEventArgs args)
		{
			if (args.Severity == XmlSeverityType.Error)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlSerializableSchemaError, typeof(IXmlSerializable).Name, args.Message));
			}
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x00198580 File Offset: 0x00197180
		internal void CheckDuplicateElement(XmlSchemaElement element, string elementNs)
		{
			if (element == null)
			{
				return;
			}
			if (element.Parent == null || !(element.Parent is XmlSchema))
			{
				return;
			}
			XmlSchemaObjectTable xmlSchemaObjectTable;
			if (this.Schema != null && this.Schema.TargetNamespace == elementNs)
			{
				XmlSchemas.Preprocess(this.Schema);
				xmlSchemaObjectTable = this.Schema.Elements;
			}
			else
			{
				if (this.Schemas == null)
				{
					return;
				}
				xmlSchemaObjectTable = this.Schemas.GlobalElements;
			}
			foreach (object obj in xmlSchemaObjectTable.Values)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)obj;
				if (xmlSchemaElement.Name == element.Name && xmlSchemaElement.QualifiedName.Namespace == elementNs)
				{
					if (this.Match(xmlSchemaElement, element))
					{
						break;
					}
					throw new InvalidOperationException(SR.Format(SR.XmlSerializableRootDupName, this._getSchemaMethod.DeclaringType.FullName, xmlSchemaElement.Name, elementNs));
				}
			}
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x00198694 File Offset: 0x00197294
		private bool Match(XmlSchemaElement e1, XmlSchemaElement e2)
		{
			return e1.IsNillable == e2.IsNillable && !(e1.RefName != e2.RefName) && e1.SchemaType == e2.SchemaType && !(e1.SchemaTypeName != e2.SchemaTypeName) && !(e1.MinOccurs != e2.MinOccurs) && !(e1.MaxOccurs != e2.MaxOccurs) && e1.IsAbstract == e2.IsAbstract && !(e1.DefaultValue != e2.DefaultValue) && !(e1.SubstitutionGroup != e2.SubstitutionGroup);
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x00198750 File Offset: 0x00197350
		private void RetrieveSerializableSchema()
		{
			if (this._needSchema)
			{
				this._needSchema = false;
				if (this._getSchemaMethod != null)
				{
					if (this._schemas == null)
					{
						this._schemas = new XmlSchemaSet();
					}
					object obj = this._getSchemaMethod.Invoke(null, new object[]
					{
						this._schemas
					});
					this._xsiType = XmlQualifiedName.Empty;
					if (obj != null)
					{
						if (typeof(XmlSchemaType).IsAssignableFrom(this._getSchemaMethod.ReturnType))
						{
							this._xsdType = (XmlSchemaType)obj;
							this._xsiType = this._xsdType.QualifiedName;
						}
						else
						{
							if (!typeof(XmlQualifiedName).IsAssignableFrom(this._getSchemaMethod.ReturnType))
							{
								throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaMethodReturnType, new object[]
								{
									this._type.Name,
									this._getSchemaMethod.Name,
									typeof(XmlSchemaProviderAttribute).Name,
									typeof(XmlQualifiedName).FullName
								}));
							}
							this._xsiType = (XmlQualifiedName)obj;
							if (this._xsiType.IsEmpty)
							{
								throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaEmptyTypeName, this._type.FullName, this._getSchemaMethod.Name));
							}
						}
					}
					else
					{
						this._any = true;
					}
					this._schemas.ValidationEventHandler += SerializableMapping.ValidationCallbackWithErrorCode;
					this._schemas.Compile();
					if (!this._xsiType.IsEmpty && this._xsiType.Namespace != "http://www.w3.org/2001/XMLSchema")
					{
						ArrayList arrayList = (ArrayList)this._schemas.Schemas(this._xsiType.Namespace);
						if (arrayList.Count == 0)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlMissingSchema, this._xsiType.Namespace));
						}
						if (arrayList.Count > 1)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaInclude, this._xsiType.Namespace, this._getSchemaMethod.DeclaringType.FullName, this._getSchemaMethod.Name));
						}
						XmlSchema xmlSchema = (XmlSchema)arrayList[0];
						if (xmlSchema == null)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlMissingSchema, this._xsiType.Namespace));
						}
						this._xsdType = (XmlSchemaType)xmlSchema.SchemaTypes[this._xsiType];
						if (this._xsdType == null)
						{
							throw new InvalidOperationException(SR.Format(SR.XmlGetSchemaTypeMissing, new object[]
							{
								this._getSchemaMethod.DeclaringType.FullName,
								this._getSchemaMethod.Name,
								this._xsiType.Name,
								this._xsiType.Namespace
							}));
						}
						this._xsdType = ((this._xsdType.Redefined != null) ? this._xsdType.Redefined : this._xsdType);
						return;
					}
				}
				else
				{
					IXmlSerializable xmlSerializable = (IXmlSerializable)Activator.CreateInstance(this._type);
					this._schema = xmlSerializable.GetSchema();
					if (this._schema != null && (this._schema.Id == null || this._schema.Id.Length == 0))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlSerializableNameMissing1, this._type.FullName));
					}
				}
			}
		}

		// Token: 0x04002144 RID: 8516
		private XmlSchema _schema;

		// Token: 0x04002145 RID: 8517
		private Type _type;

		// Token: 0x04002146 RID: 8518
		private bool _needSchema = true;

		// Token: 0x04002147 RID: 8519
		private readonly MethodInfo _getSchemaMethod;

		// Token: 0x04002148 RID: 8520
		private XmlQualifiedName _xsiType;

		// Token: 0x04002149 RID: 8521
		private XmlSchemaType _xsdType;

		// Token: 0x0400214A RID: 8522
		private XmlSchemaSet _schemas;

		// Token: 0x0400214B RID: 8523
		private bool _any;

		// Token: 0x0400214C RID: 8524
		private string _namespaces;

		// Token: 0x0400214D RID: 8525
		private SerializableMapping _baseMapping;

		// Token: 0x0400214E RID: 8526
		private SerializableMapping _derivedMappings;

		// Token: 0x0400214F RID: 8527
		private SerializableMapping _nextDerivedMapping;

		// Token: 0x04002150 RID: 8528
		private SerializableMapping _next;
	}
}
