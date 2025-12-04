using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace System.Xml.Schema
{
	// Token: 0x02000334 RID: 820
	internal sealed class Preprocessor : BaseProcessor
	{
		// Token: 0x06002090 RID: 8336 RVA: 0x00112F6C File Offset: 0x00111B6C
		public Preprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler) : this(nameTable, schemaNames, eventHandler, new XmlSchemaCompilationSettings())
		{
		}

		// Token: 0x06002091 RID: 8337 RVA: 0x00112F7C File Offset: 0x00111B7C
		public Preprocessor(XmlNameTable nameTable, SchemaNames schemaNames, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings) : base(nameTable, schemaNames, eventHandler, compilationSettings)
		{
			this._referenceNamespaces = new Hashtable();
			this._processedExternals = new Hashtable();
			this._lockList = new SortedList();
		}

		// Token: 0x06002092 RID: 8338 RVA: 0x00112FAC File Offset: 0x00111BAC
		public bool Execute(XmlSchema schema, string targetNamespace, bool loadExternals)
		{
			this._rootSchema = schema;
			this._xmlns = base.NameTable.Add("xmlns");
			this._nsXsi = base.NameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this._rootSchema.ImportedSchemas.Clear();
			this._rootSchema.ImportedNamespaces.Clear();
			if (this._rootSchema.BaseUri != null && this._schemaLocations[this._rootSchema.BaseUri] == null)
			{
				this._schemaLocations.Add(this._rootSchema.BaseUri, this._rootSchema);
			}
			if (this._rootSchema.TargetNamespace != null)
			{
				if (targetNamespace == null)
				{
					targetNamespace = this._rootSchema.TargetNamespace;
				}
				else if (targetNamespace != this._rootSchema.TargetNamespace)
				{
					base.SendValidationEvent(SR.Sch_MismatchTargetNamespaceEx, targetNamespace, this._rootSchema.TargetNamespace, this._rootSchema);
				}
			}
			else if (targetNamespace != null && targetNamespace.Length != 0)
			{
				this._rootSchema = this.GetChameleonSchema(targetNamespace, this._rootSchema);
			}
			if (loadExternals && this._xmlResolver != null)
			{
				this.LoadExternals(this._rootSchema);
			}
			this.BuildSchemaList(this._rootSchema);
			int i = 0;
			try
			{
				for (i = 0; i < this._lockList.Count; i++)
				{
					XmlSchema xmlSchema = (XmlSchema)this._lockList.GetByIndex(i);
					Monitor.Enter(xmlSchema);
					xmlSchema.IsProcessing = false;
				}
				this._rootSchemaForRedefine = this._rootSchema;
				this.Preprocess(this._rootSchema, targetNamespace, this._rootSchema.ImportedSchemas);
				if (this._redefinedList != null)
				{
					for (int j = 0; j < this._redefinedList.Count; j++)
					{
						this.PreprocessRedefine((RedefineEntry)this._redefinedList[j]);
					}
				}
			}
			finally
			{
				if (i == this._lockList.Count)
				{
					i--;
				}
				while (i >= 0)
				{
					XmlSchema xmlSchema = (XmlSchema)this._lockList.GetByIndex(i);
					xmlSchema.IsProcessing = false;
					if (xmlSchema == Preprocessor.GetBuildInSchema())
					{
						Monitor.Exit(xmlSchema);
					}
					else
					{
						xmlSchema.IsCompiledBySet = false;
						xmlSchema.IsPreprocessed = !base.HasErrors;
						Monitor.Exit(xmlSchema);
					}
					i--;
				}
			}
			this._rootSchema.IsPreprocessed = !base.HasErrors;
			return !base.HasErrors;
		}

		// Token: 0x06002093 RID: 8339 RVA: 0x00113208 File Offset: 0x00111E08
		private void Cleanup(XmlSchema schema)
		{
			if (schema == Preprocessor.GetBuildInSchema())
			{
				return;
			}
			schema.Attributes.Clear();
			schema.AttributeGroups.Clear();
			schema.SchemaTypes.Clear();
			schema.Elements.Clear();
			schema.Groups.Clear();
			schema.Notations.Clear();
			schema.Ids.Clear();
			schema.IdentityConstraints.Clear();
			schema.IsRedefined = false;
			schema.IsCompiledBySet = false;
		}

		// Token: 0x06002094 RID: 8340 RVA: 0x00113284 File Offset: 0x00111E84
		private void CleanupRedefine(XmlSchemaExternal include)
		{
			XmlSchemaRedefine xmlSchemaRedefine = include as XmlSchemaRedefine;
			xmlSchemaRedefine.AttributeGroups.Clear();
			xmlSchemaRedefine.Groups.Clear();
			xmlSchemaRedefine.SchemaTypes.Clear();
		}

		// Token: 0x170009FC RID: 2556
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x001132B9 File Offset: 0x00111EB9
		internal XmlResolver XmlResolver
		{
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x001132C2 File Offset: 0x00111EC2
		internal XmlReaderSettings ReaderSettings
		{
			set
			{
				this._readerSettings = value;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (set) Token: 0x06002097 RID: 8343 RVA: 0x001132CB File Offset: 0x00111ECB
		internal Hashtable SchemaLocations
		{
			set
			{
				this._schemaLocations = value;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (set) Token: 0x06002098 RID: 8344 RVA: 0x001132D4 File Offset: 0x00111ED4
		internal Hashtable ChameleonSchemas
		{
			set
			{
				this._chameleonSchemas = value;
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x001132DD File Offset: 0x00111EDD
		internal XmlSchema RootSchema
		{
			get
			{
				return this._rootSchema;
			}
		}

		// Token: 0x0600209A RID: 8346 RVA: 0x001132E8 File Offset: 0x00111EE8
		private void BuildSchemaList(XmlSchema schema)
		{
			if (this._lockList.Contains(schema.SchemaId))
			{
				return;
			}
			this._lockList.Add(schema.SchemaId, schema);
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if (xmlSchemaExternal.Schema != null)
				{
					this.BuildSchemaList(xmlSchemaExternal.Schema);
				}
			}
		}

		// Token: 0x0600209B RID: 8347 RVA: 0x00113364 File Offset: 0x00111F64
		private void LoadExternals(XmlSchema schema)
		{
			if (schema.IsProcessing)
			{
				return;
			}
			schema.IsProcessing = true;
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				XmlSchema xmlSchema = xmlSchemaExternal.Schema;
				if (xmlSchema != null)
				{
					Uri baseUri = xmlSchema.BaseUri;
					if (baseUri != null && this._schemaLocations[baseUri] == null)
					{
						this._schemaLocations.Add(baseUri, xmlSchema);
					}
					this.LoadExternals(xmlSchema);
				}
				else
				{
					string schemaLocation = xmlSchemaExternal.SchemaLocation;
					Uri uri = null;
					Exception innerException = null;
					if (schemaLocation != null)
					{
						try
						{
							uri = this.ResolveSchemaLocationUri(schema, schemaLocation);
						}
						catch (Exception ex)
						{
							uri = null;
							innerException = ex;
						}
					}
					if (xmlSchemaExternal.Compositor == Compositor.Import)
					{
						XmlSchemaImport xmlSchemaImport = xmlSchemaExternal as XmlSchemaImport;
						string text = (xmlSchemaImport.Namespace != null) ? xmlSchemaImport.Namespace : string.Empty;
						if (!schema.ImportedNamespaces.Contains(text))
						{
							schema.ImportedNamespaces.Add(text);
						}
						if (text == "http://www.w3.org/XML/1998/namespace" && uri == null)
						{
							xmlSchemaExternal.Schema = Preprocessor.GetBuildInSchema();
							goto IL_392;
						}
					}
					if (uri == null)
					{
						if (schemaLocation != null)
						{
							base.SendValidationEvent(new XmlSchemaException(SR.Sch_InvalidIncludeLocation, null, innerException, xmlSchemaExternal.SourceUri, xmlSchemaExternal.LineNumber, xmlSchemaExternal.LinePosition, xmlSchemaExternal), XmlSeverityType.Warning);
						}
					}
					else if (this._schemaLocations[uri] == null)
					{
						object obj = null;
						try
						{
							obj = this.GetSchemaEntity(uri);
						}
						catch (Exception ex2)
						{
							innerException = ex2;
							obj = null;
						}
						if (obj != null)
						{
							xmlSchemaExternal.BaseUri = uri;
							Type type = obj.GetType();
							if (typeof(XmlSchema).IsAssignableFrom(type))
							{
								xmlSchemaExternal.Schema = (XmlSchema)obj;
								this._schemaLocations.Add(uri, xmlSchemaExternal.Schema);
								this.LoadExternals(xmlSchemaExternal.Schema);
								goto IL_392;
							}
							XmlReader xmlReader = null;
							if (type.IsSubclassOf(typeof(Stream)))
							{
								this._readerSettings.CloseInput = true;
								this._readerSettings.XmlResolver = this._xmlResolver;
								xmlReader = XmlReader.Create((Stream)obj, this._readerSettings, uri.ToString());
							}
							else if (type.IsSubclassOf(typeof(XmlReader)))
							{
								xmlReader = (XmlReader)obj;
							}
							else if (type.IsSubclassOf(typeof(TextReader)))
							{
								this._readerSettings.CloseInput = true;
								this._readerSettings.XmlResolver = this._xmlResolver;
								xmlReader = XmlReader.Create((TextReader)obj, this._readerSettings, uri.ToString());
							}
							if (xmlReader == null)
							{
								base.SendValidationEvent(SR.Sch_InvalidIncludeLocation, xmlSchemaExternal, XmlSeverityType.Warning);
								goto IL_392;
							}
							try
							{
								Parser parser = new Parser(SchemaType.XSD, base.NameTable, base.SchemaNames, base.EventHandler);
								parser.Parse(xmlReader, null);
								while (xmlReader.Read())
								{
								}
								xmlSchema = parser.XmlSchema;
								xmlSchemaExternal.Schema = xmlSchema;
								this._schemaLocations.Add(uri, xmlSchema);
								this.LoadExternals(xmlSchema);
								goto IL_392;
							}
							catch (XmlSchemaException ex3)
							{
								base.SendValidationEvent(SR.Sch_CannotLoadSchemaLocation, schemaLocation, ex3.Message, ex3.SourceUri, ex3.LineNumber, ex3.LinePosition);
								goto IL_392;
							}
							catch (Exception innerException2)
							{
								base.SendValidationEvent(new XmlSchemaException(SR.Sch_InvalidIncludeLocation, null, innerException2, xmlSchemaExternal.SourceUri, xmlSchemaExternal.LineNumber, xmlSchemaExternal.LinePosition, xmlSchemaExternal), XmlSeverityType.Warning);
								goto IL_392;
							}
							finally
							{
								xmlReader.Close();
							}
						}
						base.SendValidationEvent(new XmlSchemaException(SR.Sch_InvalidIncludeLocation, null, innerException, xmlSchemaExternal.SourceUri, xmlSchemaExternal.LineNumber, xmlSchemaExternal.LinePosition, xmlSchemaExternal), XmlSeverityType.Warning);
					}
					else
					{
						xmlSchemaExternal.Schema = (XmlSchema)this._schemaLocations[uri];
					}
				}
				IL_392:;
			}
		}

		// Token: 0x0600209C RID: 8348 RVA: 0x00113758 File Offset: 0x00112358
		internal static XmlSchema GetBuildInSchema()
		{
			if (Preprocessor.s_builtInSchemaForXmlNS == null)
			{
				XmlSchema xmlSchema = new XmlSchema();
				xmlSchema.TargetNamespace = "http://www.w3.org/XML/1998/namespace";
				xmlSchema.Namespaces.Add("xml", "http://www.w3.org/XML/1998/namespace");
				XmlSchemaAttribute xmlSchemaAttribute = new XmlSchemaAttribute();
				xmlSchemaAttribute.Name = "lang";
				xmlSchemaAttribute.SchemaTypeName = new XmlQualifiedName("language", "http://www.w3.org/2001/XMLSchema");
				xmlSchema.Items.Add(xmlSchemaAttribute);
				XmlSchemaAttribute xmlSchemaAttribute2 = new XmlSchemaAttribute();
				xmlSchemaAttribute2.Name = "base";
				xmlSchemaAttribute2.SchemaTypeName = new XmlQualifiedName("anyURI", "http://www.w3.org/2001/XMLSchema");
				xmlSchema.Items.Add(xmlSchemaAttribute2);
				XmlSchemaAttribute xmlSchemaAttribute3 = new XmlSchemaAttribute();
				xmlSchemaAttribute3.Name = "space";
				XmlSchemaSimpleType xmlSchemaSimpleType = new XmlSchemaSimpleType();
				XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = new XmlSchemaSimpleTypeRestriction();
				xmlSchemaSimpleTypeRestriction.BaseTypeName = new XmlQualifiedName("NCName", "http://www.w3.org/2001/XMLSchema");
				XmlSchemaEnumerationFacet xmlSchemaEnumerationFacet = new XmlSchemaEnumerationFacet();
				xmlSchemaEnumerationFacet.Value = "default";
				xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaEnumerationFacet);
				XmlSchemaEnumerationFacet xmlSchemaEnumerationFacet2 = new XmlSchemaEnumerationFacet();
				xmlSchemaEnumerationFacet2.Value = "preserve";
				xmlSchemaSimpleTypeRestriction.Facets.Add(xmlSchemaEnumerationFacet2);
				xmlSchemaSimpleType.Content = xmlSchemaSimpleTypeRestriction;
				xmlSchemaAttribute3.SchemaType = xmlSchemaSimpleType;
				xmlSchemaAttribute3.DefaultValue = "preserve";
				xmlSchema.Items.Add(xmlSchemaAttribute3);
				XmlSchemaAttributeGroup xmlSchemaAttributeGroup = new XmlSchemaAttributeGroup();
				xmlSchemaAttributeGroup.Name = "specialAttrs";
				XmlSchemaAttribute xmlSchemaAttribute4 = new XmlSchemaAttribute();
				xmlSchemaAttribute4.RefName = new XmlQualifiedName("lang", "http://www.w3.org/XML/1998/namespace");
				xmlSchemaAttributeGroup.Attributes.Add(xmlSchemaAttribute4);
				XmlSchemaAttribute xmlSchemaAttribute5 = new XmlSchemaAttribute();
				xmlSchemaAttribute5.RefName = new XmlQualifiedName("space", "http://www.w3.org/XML/1998/namespace");
				xmlSchemaAttributeGroup.Attributes.Add(xmlSchemaAttribute5);
				XmlSchemaAttribute xmlSchemaAttribute6 = new XmlSchemaAttribute();
				xmlSchemaAttribute6.RefName = new XmlQualifiedName("base", "http://www.w3.org/XML/1998/namespace");
				xmlSchemaAttributeGroup.Attributes.Add(xmlSchemaAttribute6);
				xmlSchema.Items.Add(xmlSchemaAttributeGroup);
				xmlSchema.IsPreprocessed = true;
				xmlSchema.CompileSchemaInSet(new NameTable(), null, null);
				Interlocked.CompareExchange<XmlSchema>(ref Preprocessor.s_builtInSchemaForXmlNS, xmlSchema, null);
			}
			return Preprocessor.s_builtInSchemaForXmlNS;
		}

		// Token: 0x0600209D RID: 8349 RVA: 0x00113968 File Offset: 0x00112568
		private void BuildRefNamespaces(XmlSchema schema)
		{
			this._referenceNamespaces.Clear();
			this._referenceNamespaces.Add("http://www.w3.org/2001/XMLSchema", "http://www.w3.org/2001/XMLSchema");
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if (xmlSchemaExternal is XmlSchemaImport)
				{
					XmlSchemaImport xmlSchemaImport = xmlSchemaExternal as XmlSchemaImport;
					string text = xmlSchemaImport.Namespace;
					if (text == null)
					{
						text = string.Empty;
					}
					if (this._referenceNamespaces[text] == null)
					{
						this._referenceNamespaces.Add(text, text);
					}
				}
			}
			string text2 = schema.TargetNamespace;
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			if (this._referenceNamespaces[text2] == null)
			{
				this._referenceNamespaces.Add(text2, text2);
			}
		}

		// Token: 0x0600209E RID: 8350 RVA: 0x00113A28 File Offset: 0x00112628
		private void ParseUri(string uri, string code, XmlSchemaObject sourceSchemaObject)
		{
			try
			{
				XmlConvert.ToUri(uri);
			}
			catch (FormatException innerException)
			{
				base.SendValidationEvent(code, new string[]
				{
					uri
				}, innerException, sourceSchemaObject);
			}
		}

		// Token: 0x0600209F RID: 8351 RVA: 0x00113A64 File Offset: 0x00112664
		private void Preprocess(XmlSchema schema, string targetNamespace, ArrayList imports)
		{
			if (schema.IsProcessing)
			{
				return;
			}
			schema.IsProcessing = true;
			string text = schema.TargetNamespace;
			if (text != null)
			{
				text = (schema.TargetNamespace = base.NameTable.Add(text));
				if (text.Length == 0)
				{
					base.SendValidationEvent(SR.Sch_InvalidTargetNamespaceAttribute, schema);
				}
				else
				{
					this.ParseUri(text, SR.Sch_InvalidNamespace, schema);
				}
			}
			if (schema.Version != null)
			{
				XmlSchemaDatatype datatype = DatatypeImplementation.GetSimpleTypeFromTypeCode(XmlTypeCode.Token).Datatype;
				object obj;
				Exception ex = datatype.TryParseValue(schema.Version, null, null, out obj);
				if (ex != null)
				{
					base.SendValidationEvent(SR.Sch_AttributeValueDataTypeDetailed, new string[]
					{
						"version",
						schema.Version,
						datatype.TypeCodeString,
						ex.Message
					}, ex, schema);
				}
				else
				{
					schema.Version = (string)obj;
				}
			}
			this.Cleanup(schema);
			int i = 0;
			while (i < schema.Includes.Count)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				XmlSchema xmlSchema = xmlSchemaExternal.Schema;
				this.SetParent(xmlSchemaExternal, schema);
				this.PreprocessAnnotation(xmlSchemaExternal);
				string schemaLocation = xmlSchemaExternal.SchemaLocation;
				if (schemaLocation != null)
				{
					this.ParseUri(schemaLocation, SR.Sch_InvalidSchemaLocation, xmlSchemaExternal);
				}
				else if ((xmlSchemaExternal.Compositor == Compositor.Include || xmlSchemaExternal.Compositor == Compositor.Redefine) && xmlSchema == null)
				{
					base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "schemaLocation", xmlSchemaExternal);
				}
				switch (xmlSchemaExternal.Compositor)
				{
				case Compositor.Include:
				{
					XmlSchema schema2 = xmlSchemaExternal.Schema;
					if (schema2 != null)
					{
						goto IL_241;
					}
					break;
				}
				case Compositor.Import:
				{
					XmlSchemaImport xmlSchemaImport = xmlSchemaExternal as XmlSchemaImport;
					string @namespace = xmlSchemaImport.Namespace;
					if (@namespace == schema.TargetNamespace)
					{
						base.SendValidationEvent(SR.Sch_ImportTargetNamespace, xmlSchemaExternal);
					}
					if (xmlSchema != null)
					{
						if (@namespace != xmlSchema.TargetNamespace)
						{
							base.SendValidationEvent(SR.Sch_MismatchTargetNamespaceImport, @namespace, xmlSchema.TargetNamespace, xmlSchemaImport);
						}
						XmlSchema rootSchemaForRedefine = this._rootSchemaForRedefine;
						this._rootSchemaForRedefine = xmlSchema;
						this.Preprocess(xmlSchema, @namespace, imports);
						this._rootSchemaForRedefine = rootSchemaForRedefine;
					}
					else if (@namespace != null)
					{
						if (@namespace.Length == 0)
						{
							base.SendValidationEvent(SR.Sch_InvalidNamespaceAttribute, @namespace, xmlSchemaExternal);
						}
						else
						{
							this.ParseUri(@namespace, SR.Sch_InvalidNamespace, xmlSchemaExternal);
						}
					}
					break;
				}
				case Compositor.Redefine:
					if (xmlSchema != null)
					{
						this.CleanupRedefine(xmlSchemaExternal);
						goto IL_241;
					}
					break;
				default:
					goto IL_241;
				}
				IL_2A8:
				i++;
				continue;
				IL_241:
				if (xmlSchema.TargetNamespace != null)
				{
					if (schema.TargetNamespace != xmlSchema.TargetNamespace)
					{
						base.SendValidationEvent(SR.Sch_MismatchTargetNamespaceInclude, xmlSchema.TargetNamespace, schema.TargetNamespace, xmlSchemaExternal);
					}
				}
				else if (targetNamespace != null && targetNamespace.Length != 0)
				{
					xmlSchema = this.GetChameleonSchema(targetNamespace, xmlSchema);
					xmlSchemaExternal.Schema = xmlSchema;
				}
				this.Preprocess(xmlSchema, schema.TargetNamespace, imports);
				goto IL_2A8;
			}
			this._currentSchema = schema;
			this.BuildRefNamespaces(schema);
			this.ValidateIdAttribute(schema);
			this._targetNamespace = ((targetNamespace == null) ? string.Empty : targetNamespace);
			this.SetSchemaDefaults(schema);
			this._processedExternals.Clear();
			int j = 0;
			while (j < schema.Includes.Count)
			{
				XmlSchemaExternal xmlSchemaExternal2 = (XmlSchemaExternal)schema.Includes[j];
				XmlSchema schema3 = xmlSchemaExternal2.Schema;
				if (schema3 != null)
				{
					switch (xmlSchemaExternal2.Compositor)
					{
					case Compositor.Include:
						if (this._processedExternals[schema3] == null)
						{
							this._processedExternals.Add(schema3, xmlSchemaExternal2);
							this.CopyIncludedComponents(schema3, schema);
							goto IL_499;
						}
						break;
					case Compositor.Import:
					{
						if (schema3 == this._rootSchema)
						{
							goto IL_499;
						}
						XmlSchemaImport xmlSchemaImport2 = xmlSchemaExternal2 as XmlSchemaImport;
						string text2 = (xmlSchemaImport2.Namespace != null) ? xmlSchemaImport2.Namespace : string.Empty;
						if (!imports.Contains(schema3))
						{
							imports.Add(schema3);
						}
						if (!this._rootSchema.ImportedNamespaces.Contains(text2))
						{
							this._rootSchema.ImportedNamespaces.Add(text2);
							goto IL_499;
						}
						goto IL_499;
					}
					case Compositor.Redefine:
						if (this._redefinedList == null)
						{
							this._redefinedList = new ArrayList();
						}
						this._redefinedList.Add(new RedefineEntry(xmlSchemaExternal2 as XmlSchemaRedefine, this._rootSchemaForRedefine));
						if (this._processedExternals[schema3] == null)
						{
							this._processedExternals.Add(schema3, xmlSchemaExternal2);
							this.CopyIncludedComponents(schema3, schema);
							goto IL_499;
						}
						break;
					default:
						goto IL_499;
					}
				}
				else
				{
					if (xmlSchemaExternal2.Compositor != Compositor.Redefine)
					{
						goto IL_499;
					}
					XmlSchemaRedefine xmlSchemaRedefine = xmlSchemaExternal2 as XmlSchemaRedefine;
					if (xmlSchemaRedefine.BaseUri == null)
					{
						for (int k = 0; k < xmlSchemaRedefine.Items.Count; k++)
						{
							if (!(xmlSchemaRedefine.Items[k] is XmlSchemaAnnotation))
							{
								base.SendValidationEvent(SR.Sch_RedefineNoSchema, xmlSchemaRedefine);
								break;
							}
						}
						goto IL_499;
					}
					goto IL_499;
				}
				IL_4A0:
				j++;
				continue;
				IL_499:
				this.ValidateIdAttribute(xmlSchemaExternal2);
				goto IL_4A0;
			}
			List<XmlSchemaObject> list = new List<XmlSchemaObject>();
			XmlSchemaObjectCollection items = schema.Items;
			for (int l = 0; l < items.Count; l++)
			{
				this.SetParent(items[l], schema);
				XmlSchemaAttribute xmlSchemaAttribute = items[l] as XmlSchemaAttribute;
				if (xmlSchemaAttribute != null)
				{
					this.PreprocessAttribute(xmlSchemaAttribute);
					base.AddToTable(schema.Attributes, xmlSchemaAttribute.QualifiedName, xmlSchemaAttribute);
				}
				else
				{
					XmlSchemaAttributeGroup xmlSchemaAttributeGroup = items[l] as XmlSchemaAttributeGroup;
					if (xmlSchemaAttributeGroup != null)
					{
						this.PreprocessAttributeGroup(xmlSchemaAttributeGroup);
						base.AddToTable(schema.AttributeGroups, xmlSchemaAttributeGroup.QualifiedName, xmlSchemaAttributeGroup);
					}
					else
					{
						XmlSchemaComplexType xmlSchemaComplexType = items[l] as XmlSchemaComplexType;
						if (xmlSchemaComplexType != null)
						{
							this.PreprocessComplexType(xmlSchemaComplexType, false);
							base.AddToTable(schema.SchemaTypes, xmlSchemaComplexType.QualifiedName, xmlSchemaComplexType);
						}
						else
						{
							XmlSchemaSimpleType xmlSchemaSimpleType = items[l] as XmlSchemaSimpleType;
							if (xmlSchemaSimpleType != null)
							{
								this.PreprocessSimpleType(xmlSchemaSimpleType, false);
								base.AddToTable(schema.SchemaTypes, xmlSchemaSimpleType.QualifiedName, xmlSchemaSimpleType);
							}
							else
							{
								XmlSchemaElement xmlSchemaElement = items[l] as XmlSchemaElement;
								if (xmlSchemaElement != null)
								{
									this.PreprocessElement(xmlSchemaElement);
									base.AddToTable(schema.Elements, xmlSchemaElement.QualifiedName, xmlSchemaElement);
								}
								else
								{
									XmlSchemaGroup xmlSchemaGroup = items[l] as XmlSchemaGroup;
									if (xmlSchemaGroup != null)
									{
										this.PreprocessGroup(xmlSchemaGroup);
										base.AddToTable(schema.Groups, xmlSchemaGroup.QualifiedName, xmlSchemaGroup);
									}
									else
									{
										XmlSchemaNotation xmlSchemaNotation = items[l] as XmlSchemaNotation;
										if (xmlSchemaNotation != null)
										{
											this.PreprocessNotation(xmlSchemaNotation);
											base.AddToTable(schema.Notations, xmlSchemaNotation.QualifiedName, xmlSchemaNotation);
										}
										else
										{
											XmlSchemaAnnotation xmlSchemaAnnotation = items[l] as XmlSchemaAnnotation;
											if (xmlSchemaAnnotation != null)
											{
												this.PreprocessAnnotation(xmlSchemaAnnotation);
											}
											else
											{
												base.SendValidationEvent(SR.Sch_InvalidCollection, items[l]);
												list.Add(items[l]);
											}
										}
									}
								}
							}
						}
					}
				}
			}
			for (int m = 0; m < list.Count; m++)
			{
				schema.Items.Remove(list[m]);
			}
		}

		// Token: 0x060020A0 RID: 8352 RVA: 0x00114144 File Offset: 0x00112D44
		private void CopyIncludedComponents(XmlSchema includedSchema, XmlSchema schema)
		{
			foreach (object obj in includedSchema.Elements.Values)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)obj;
				base.AddToTable(schema.Elements, xmlSchemaElement.QualifiedName, xmlSchemaElement);
			}
			foreach (object obj2 in includedSchema.Attributes.Values)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)obj2;
				base.AddToTable(schema.Attributes, xmlSchemaAttribute.QualifiedName, xmlSchemaAttribute);
			}
			foreach (object obj3 in includedSchema.Groups.Values)
			{
				XmlSchemaGroup xmlSchemaGroup = (XmlSchemaGroup)obj3;
				base.AddToTable(schema.Groups, xmlSchemaGroup.QualifiedName, xmlSchemaGroup);
			}
			foreach (object obj4 in includedSchema.AttributeGroups.Values)
			{
				XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)obj4;
				base.AddToTable(schema.AttributeGroups, xmlSchemaAttributeGroup.QualifiedName, xmlSchemaAttributeGroup);
			}
			foreach (object obj5 in includedSchema.SchemaTypes.Values)
			{
				XmlSchemaType xmlSchemaType = (XmlSchemaType)obj5;
				base.AddToTable(schema.SchemaTypes, xmlSchemaType.QualifiedName, xmlSchemaType);
			}
			foreach (object obj6 in includedSchema.Notations.Values)
			{
				XmlSchemaNotation xmlSchemaNotation = (XmlSchemaNotation)obj6;
				base.AddToTable(schema.Notations, xmlSchemaNotation.QualifiedName, xmlSchemaNotation);
			}
		}

		// Token: 0x060020A1 RID: 8353 RVA: 0x0011438C File Offset: 0x00112F8C
		private void PreprocessRedefine(RedefineEntry redefineEntry)
		{
			XmlSchemaRedefine redefine = redefineEntry.redefine;
			XmlSchema schema = redefine.Schema;
			this._currentSchema = Preprocessor.GetParentSchema(redefine);
			this.SetSchemaDefaults(this._currentSchema);
			if (schema.IsRedefined)
			{
				base.SendValidationEvent(SR.Sch_MultipleRedefine, redefine, XmlSeverityType.Warning);
				return;
			}
			schema.IsRedefined = true;
			XmlSchema schemaToUpdate = redefineEntry.schemaToUpdate;
			ArrayList arrayList = new ArrayList();
			this.GetIncludedSet(schema, arrayList);
			string @namespace = (schemaToUpdate.TargetNamespace == null) ? string.Empty : schemaToUpdate.TargetNamespace;
			XmlSchemaObjectCollection items = redefine.Items;
			for (int i = 0; i < items.Count; i++)
			{
				this.SetParent(items[i], redefine);
				XmlSchemaGroup xmlSchemaGroup = items[i] as XmlSchemaGroup;
				if (xmlSchemaGroup != null)
				{
					this.PreprocessGroup(xmlSchemaGroup);
					xmlSchemaGroup.QualifiedName.SetNamespace(@namespace);
					if (redefine.Groups[xmlSchemaGroup.QualifiedName] != null)
					{
						base.SendValidationEvent(SR.Sch_GroupDoubleRedefine, xmlSchemaGroup);
					}
					else
					{
						base.AddToTable(redefine.Groups, xmlSchemaGroup.QualifiedName, xmlSchemaGroup);
						XmlSchemaGroup xmlSchemaGroup2 = (XmlSchemaGroup)schemaToUpdate.Groups[xmlSchemaGroup.QualifiedName];
						XmlSchema parentSchema = Preprocessor.GetParentSchema(xmlSchemaGroup2);
						if (xmlSchemaGroup2 == null || (parentSchema != schema && !arrayList.Contains(parentSchema)))
						{
							base.SendValidationEvent(SR.Sch_ComponentRedefineNotFound, "<group>", xmlSchemaGroup.QualifiedName.ToString(), xmlSchemaGroup);
						}
						else
						{
							xmlSchemaGroup.Redefined = xmlSchemaGroup2;
							schemaToUpdate.Groups.Insert(xmlSchemaGroup.QualifiedName, xmlSchemaGroup);
							this.CheckRefinedGroup(xmlSchemaGroup);
						}
					}
				}
				else if (items[i] is XmlSchemaAttributeGroup)
				{
					XmlSchemaAttributeGroup xmlSchemaAttributeGroup = (XmlSchemaAttributeGroup)items[i];
					this.PreprocessAttributeGroup(xmlSchemaAttributeGroup);
					xmlSchemaAttributeGroup.QualifiedName.SetNamespace(@namespace);
					if (redefine.AttributeGroups[xmlSchemaAttributeGroup.QualifiedName] != null)
					{
						base.SendValidationEvent(SR.Sch_AttrGroupDoubleRedefine, xmlSchemaAttributeGroup);
					}
					else
					{
						base.AddToTable(redefine.AttributeGroups, xmlSchemaAttributeGroup.QualifiedName, xmlSchemaAttributeGroup);
						XmlSchemaAttributeGroup xmlSchemaAttributeGroup2 = (XmlSchemaAttributeGroup)schemaToUpdate.AttributeGroups[xmlSchemaAttributeGroup.QualifiedName];
						XmlSchema parentSchema2 = Preprocessor.GetParentSchema(xmlSchemaAttributeGroup2);
						if (xmlSchemaAttributeGroup2 == null || (parentSchema2 != schema && !arrayList.Contains(parentSchema2)))
						{
							base.SendValidationEvent(SR.Sch_ComponentRedefineNotFound, "<attributeGroup>", xmlSchemaAttributeGroup.QualifiedName.ToString(), xmlSchemaAttributeGroup);
						}
						else
						{
							xmlSchemaAttributeGroup.Redefined = xmlSchemaAttributeGroup2;
							schemaToUpdate.AttributeGroups.Insert(xmlSchemaAttributeGroup.QualifiedName, xmlSchemaAttributeGroup);
							this.CheckRefinedAttributeGroup(xmlSchemaAttributeGroup);
						}
					}
				}
				else if (items[i] is XmlSchemaComplexType)
				{
					XmlSchemaComplexType xmlSchemaComplexType = (XmlSchemaComplexType)items[i];
					this.PreprocessComplexType(xmlSchemaComplexType, false);
					xmlSchemaComplexType.QualifiedName.SetNamespace(@namespace);
					if (redefine.SchemaTypes[xmlSchemaComplexType.QualifiedName] != null)
					{
						base.SendValidationEvent(SR.Sch_ComplexTypeDoubleRedefine, xmlSchemaComplexType);
					}
					else
					{
						base.AddToTable(redefine.SchemaTypes, xmlSchemaComplexType.QualifiedName, xmlSchemaComplexType);
						XmlSchemaType xmlSchemaType = (XmlSchemaType)schemaToUpdate.SchemaTypes[xmlSchemaComplexType.QualifiedName];
						XmlSchema parentSchema3 = Preprocessor.GetParentSchema(xmlSchemaType);
						if (xmlSchemaType == null || (parentSchema3 != schema && !arrayList.Contains(parentSchema3)))
						{
							base.SendValidationEvent(SR.Sch_ComponentRedefineNotFound, "<complexType>", xmlSchemaComplexType.QualifiedName.ToString(), xmlSchemaComplexType);
						}
						else if (xmlSchemaType is XmlSchemaComplexType)
						{
							xmlSchemaComplexType.Redefined = xmlSchemaType;
							schemaToUpdate.SchemaTypes.Insert(xmlSchemaComplexType.QualifiedName, xmlSchemaComplexType);
							this.CheckRefinedComplexType(xmlSchemaComplexType);
						}
						else
						{
							base.SendValidationEvent(SR.Sch_SimpleToComplexTypeRedefine, xmlSchemaComplexType);
						}
					}
				}
				else if (items[i] is XmlSchemaSimpleType)
				{
					XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)items[i];
					this.PreprocessSimpleType(xmlSchemaSimpleType, false);
					xmlSchemaSimpleType.QualifiedName.SetNamespace(@namespace);
					if (redefine.SchemaTypes[xmlSchemaSimpleType.QualifiedName] != null)
					{
						base.SendValidationEvent(SR.Sch_SimpleTypeDoubleRedefine, xmlSchemaSimpleType);
					}
					else
					{
						base.AddToTable(redefine.SchemaTypes, xmlSchemaSimpleType.QualifiedName, xmlSchemaSimpleType);
						XmlSchemaType xmlSchemaType2 = (XmlSchemaType)schemaToUpdate.SchemaTypes[xmlSchemaSimpleType.QualifiedName];
						XmlSchema parentSchema4 = Preprocessor.GetParentSchema(xmlSchemaType2);
						if (xmlSchemaType2 == null || (parentSchema4 != schema && !arrayList.Contains(parentSchema4)))
						{
							base.SendValidationEvent(SR.Sch_ComponentRedefineNotFound, "<simpleType>", xmlSchemaSimpleType.QualifiedName.ToString(), xmlSchemaSimpleType);
						}
						else if (xmlSchemaType2 is XmlSchemaSimpleType)
						{
							xmlSchemaSimpleType.Redefined = xmlSchemaType2;
							schemaToUpdate.SchemaTypes.Insert(xmlSchemaSimpleType.QualifiedName, xmlSchemaSimpleType);
							this.CheckRefinedSimpleType(xmlSchemaSimpleType);
						}
						else
						{
							base.SendValidationEvent(SR.Sch_ComplexToSimpleTypeRedefine, xmlSchemaSimpleType);
						}
					}
				}
			}
		}

		// Token: 0x060020A2 RID: 8354 RVA: 0x00114838 File Offset: 0x00113438
		private void GetIncludedSet(XmlSchema schema, ArrayList includesList)
		{
			if (includesList.Contains(schema))
			{
				return;
			}
			includesList.Add(schema);
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if ((xmlSchemaExternal.Compositor == Compositor.Include || xmlSchemaExternal.Compositor == Compositor.Redefine) && xmlSchemaExternal.Schema != null)
				{
					this.GetIncludedSet(xmlSchemaExternal.Schema, includesList);
				}
			}
		}

		// Token: 0x060020A3 RID: 8355 RVA: 0x001148A8 File Offset: 0x001134A8
		internal static XmlSchema GetParentSchema(XmlSchemaObject currentSchemaObject)
		{
			XmlSchema xmlSchema = null;
			while (xmlSchema == null && currentSchemaObject != null)
			{
				currentSchemaObject = currentSchemaObject.Parent;
				xmlSchema = (currentSchemaObject as XmlSchema);
			}
			return xmlSchema;
		}

		// Token: 0x060020A4 RID: 8356 RVA: 0x001148D0 File Offset: 0x001134D0
		private void SetSchemaDefaults(XmlSchema schema)
		{
			if (schema.BlockDefault == XmlSchemaDerivationMethod.All)
			{
				this._blockDefault = XmlSchemaDerivationMethod.All;
			}
			else if (schema.BlockDefault == XmlSchemaDerivationMethod.None)
			{
				this._blockDefault = XmlSchemaDerivationMethod.Empty;
			}
			else
			{
				if ((schema.BlockDefault & ~(XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction)) != XmlSchemaDerivationMethod.Empty)
				{
					base.SendValidationEvent(SR.Sch_InvalidBlockDefaultValue, schema);
				}
				this._blockDefault = (schema.BlockDefault & (XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
			}
			if (schema.FinalDefault == XmlSchemaDerivationMethod.All)
			{
				this._finalDefault = XmlSchemaDerivationMethod.All;
			}
			else if (schema.FinalDefault == XmlSchemaDerivationMethod.None)
			{
				this._finalDefault = XmlSchemaDerivationMethod.Empty;
			}
			else
			{
				if ((schema.FinalDefault & ~(XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction | XmlSchemaDerivationMethod.List | XmlSchemaDerivationMethod.Union)) != XmlSchemaDerivationMethod.Empty)
				{
					base.SendValidationEvent(SR.Sch_InvalidFinalDefaultValue, schema);
				}
				this._finalDefault = (schema.FinalDefault & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction | XmlSchemaDerivationMethod.List | XmlSchemaDerivationMethod.Union));
			}
			this._elementFormDefault = schema.ElementFormDefault;
			if (this._elementFormDefault == XmlSchemaForm.None)
			{
				this._elementFormDefault = XmlSchemaForm.Unqualified;
			}
			this._attributeFormDefault = schema.AttributeFormDefault;
			if (this._attributeFormDefault == XmlSchemaForm.None)
			{
				this._attributeFormDefault = XmlSchemaForm.Unqualified;
			}
		}

		// Token: 0x060020A5 RID: 8357 RVA: 0x001149C0 File Offset: 0x001135C0
		private int CountGroupSelfReference(XmlSchemaObjectCollection items, XmlQualifiedName name, XmlSchemaGroup redefined)
		{
			int num = 0;
			for (int i = 0; i < items.Count; i++)
			{
				XmlSchemaGroupRef xmlSchemaGroupRef = items[i] as XmlSchemaGroupRef;
				if (xmlSchemaGroupRef != null)
				{
					if (xmlSchemaGroupRef.RefName == name)
					{
						xmlSchemaGroupRef.Redefined = redefined;
						if (xmlSchemaGroupRef.MinOccurs != 1m || xmlSchemaGroupRef.MaxOccurs != 1m)
						{
							base.SendValidationEvent(SR.Sch_MinMaxGroupRedefine, xmlSchemaGroupRef);
						}
						num++;
					}
				}
				else if (items[i] is XmlSchemaGroupBase)
				{
					num += this.CountGroupSelfReference(((XmlSchemaGroupBase)items[i]).Items, name, redefined);
				}
				if (num > 1)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x060020A6 RID: 8358 RVA: 0x00114A70 File Offset: 0x00113670
		private void CheckRefinedGroup(XmlSchemaGroup group)
		{
			int num = 0;
			if (group.Particle != null)
			{
				num = this.CountGroupSelfReference(group.Particle.Items, group.QualifiedName, group.Redefined);
			}
			if (num > 1)
			{
				base.SendValidationEvent(SR.Sch_MultipleGroupSelfRef, group);
			}
			group.SelfReferenceCount = num;
		}

		// Token: 0x060020A7 RID: 8359 RVA: 0x00114ABC File Offset: 0x001136BC
		private void CheckRefinedAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
			int num = 0;
			for (int i = 0; i < attributeGroup.Attributes.Count; i++)
			{
				XmlSchemaAttributeGroupRef xmlSchemaAttributeGroupRef = attributeGroup.Attributes[i] as XmlSchemaAttributeGroupRef;
				if (xmlSchemaAttributeGroupRef != null && xmlSchemaAttributeGroupRef.RefName == attributeGroup.QualifiedName)
				{
					num++;
				}
			}
			if (num > 1)
			{
				base.SendValidationEvent(SR.Sch_MultipleAttrGroupSelfRef, attributeGroup);
			}
			attributeGroup.SelfReferenceCount = num;
		}

		// Token: 0x060020A8 RID: 8360 RVA: 0x00114B24 File Offset: 0x00113724
		private void CheckRefinedSimpleType(XmlSchemaSimpleType stype)
		{
			if (stype.Content != null && stype.Content is XmlSchemaSimpleTypeRestriction)
			{
				XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = (XmlSchemaSimpleTypeRestriction)stype.Content;
				if (xmlSchemaSimpleTypeRestriction.BaseTypeName == stype.QualifiedName)
				{
					return;
				}
			}
			base.SendValidationEvent(SR.Sch_InvalidTypeRedefine, stype);
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x00114B74 File Offset: 0x00113774
		private void CheckRefinedComplexType(XmlSchemaComplexType ctype)
		{
			if (ctype.ContentModel != null)
			{
				XmlQualifiedName baseTypeName;
				if (ctype.ContentModel is XmlSchemaComplexContent)
				{
					XmlSchemaComplexContent xmlSchemaComplexContent = (XmlSchemaComplexContent)ctype.ContentModel;
					if (xmlSchemaComplexContent.Content is XmlSchemaComplexContentRestriction)
					{
						baseTypeName = ((XmlSchemaComplexContentRestriction)xmlSchemaComplexContent.Content).BaseTypeName;
					}
					else
					{
						baseTypeName = ((XmlSchemaComplexContentExtension)xmlSchemaComplexContent.Content).BaseTypeName;
					}
				}
				else
				{
					XmlSchemaSimpleContent xmlSchemaSimpleContent = (XmlSchemaSimpleContent)ctype.ContentModel;
					if (xmlSchemaSimpleContent.Content is XmlSchemaSimpleContentRestriction)
					{
						baseTypeName = ((XmlSchemaSimpleContentRestriction)xmlSchemaSimpleContent.Content).BaseTypeName;
					}
					else
					{
						baseTypeName = ((XmlSchemaSimpleContentExtension)xmlSchemaSimpleContent.Content).BaseTypeName;
					}
				}
				if (baseTypeName == ctype.QualifiedName)
				{
					return;
				}
			}
			base.SendValidationEvent(SR.Sch_InvalidTypeRedefine, ctype);
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x00114C30 File Offset: 0x00113830
		private void PreprocessAttribute(XmlSchemaAttribute attribute)
		{
			if (attribute.Name != null)
			{
				this.ValidateNameAttribute(attribute);
				attribute.SetQualifiedName(new XmlQualifiedName(attribute.Name, this._targetNamespace));
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", attribute);
			}
			if (attribute.Use != XmlSchemaUse.None)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "use", attribute);
			}
			if (attribute.Form != XmlSchemaForm.None)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "form", attribute);
			}
			this.PreprocessAttributeContent(attribute);
			this.ValidateIdAttribute(attribute);
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x00114CB8 File Offset: 0x001138B8
		private void PreprocessLocalAttribute(XmlSchemaAttribute attribute)
		{
			if (attribute.Name != null)
			{
				this.ValidateNameAttribute(attribute);
				this.PreprocessAttributeContent(attribute);
				attribute.SetQualifiedName(new XmlQualifiedName(attribute.Name, (attribute.Form == XmlSchemaForm.Qualified || (attribute.Form == XmlSchemaForm.None && this._attributeFormDefault == XmlSchemaForm.Qualified)) ? this._targetNamespace : null));
			}
			else
			{
				this.PreprocessAnnotation(attribute);
				if (attribute.RefName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_AttributeNameRef, "???", attribute);
				}
				else
				{
					this.ValidateQNameAttribute(attribute, "ref", attribute.RefName);
				}
				if (!attribute.SchemaTypeName.IsEmpty || attribute.SchemaType != null || attribute.Form != XmlSchemaForm.None)
				{
					base.SendValidationEvent(SR.Sch_InvalidAttributeRef, attribute);
				}
				attribute.SetQualifiedName(attribute.RefName);
			}
			this.ValidateIdAttribute(attribute);
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x00114D88 File Offset: 0x00113988
		private void PreprocessAttributeContent(XmlSchemaAttribute attribute)
		{
			this.PreprocessAnnotation(attribute);
			if (Ref.Equal(this._currentSchema.TargetNamespace, this._nsXsi))
			{
				base.SendValidationEvent(SR.Sch_TargetNamespaceXsi, attribute);
			}
			if (!attribute.RefName.IsEmpty)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "ref", attribute);
			}
			if (attribute.DefaultValue != null && attribute.FixedValue != null)
			{
				base.SendValidationEvent(SR.Sch_DefaultFixedAttributes, attribute);
			}
			if (attribute.DefaultValue != null && attribute.Use != XmlSchemaUse.Optional && attribute.Use != XmlSchemaUse.None)
			{
				base.SendValidationEvent(SR.Sch_OptionalDefaultAttribute, attribute);
			}
			if (attribute.Name == this._xmlns)
			{
				base.SendValidationEvent(SR.Sch_XmlNsAttribute, attribute);
			}
			if (attribute.SchemaType != null)
			{
				this.SetParent(attribute.SchemaType, attribute);
				if (!attribute.SchemaTypeName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_TypeMutualExclusive, attribute);
				}
				this.PreprocessSimpleType(attribute.SchemaType, true);
			}
			if (!attribute.SchemaTypeName.IsEmpty)
			{
				this.ValidateQNameAttribute(attribute, "type", attribute.SchemaTypeName);
			}
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x00114E98 File Offset: 0x00113A98
		private void PreprocessAttributeGroup(XmlSchemaAttributeGroup attributeGroup)
		{
			if (attributeGroup.Name != null)
			{
				this.ValidateNameAttribute(attributeGroup);
				attributeGroup.SetQualifiedName(new XmlQualifiedName(attributeGroup.Name, this._targetNamespace));
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", attributeGroup);
			}
			this.PreprocessAttributes(attributeGroup.Attributes, attributeGroup.AnyAttribute, attributeGroup);
			this.PreprocessAnnotation(attributeGroup);
			this.ValidateIdAttribute(attributeGroup);
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x00114F00 File Offset: 0x00113B00
		private void PreprocessElement(XmlSchemaElement element)
		{
			if (element.Name != null)
			{
				this.ValidateNameAttribute(element);
				element.SetQualifiedName(new XmlQualifiedName(element.Name, this._targetNamespace));
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", element);
			}
			this.PreprocessElementContent(element);
			if (element.Final == XmlSchemaDerivationMethod.All)
			{
				element.SetFinalResolved(XmlSchemaDerivationMethod.All);
			}
			else if (element.Final == XmlSchemaDerivationMethod.None)
			{
				if (this._finalDefault == XmlSchemaDerivationMethod.All)
				{
					element.SetFinalResolved(XmlSchemaDerivationMethod.All);
				}
				else
				{
					element.SetFinalResolved(this._finalDefault & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
				}
			}
			else
			{
				if ((element.Final & ~(XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction)) != XmlSchemaDerivationMethod.Empty)
				{
					base.SendValidationEvent(SR.Sch_InvalidElementFinalValue, element);
				}
				element.SetFinalResolved(element.Final & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
			}
			if (element.Form != XmlSchemaForm.None)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "form", element);
			}
			if (element.MinOccursString != null)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "minOccurs", element);
			}
			if (element.MaxOccursString != null)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "maxOccurs", element);
			}
			if (!element.SubstitutionGroup.IsEmpty)
			{
				this.ValidateQNameAttribute(element, "type", element.SubstitutionGroup);
			}
			this.ValidateIdAttribute(element);
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x00115034 File Offset: 0x00113C34
		private void PreprocessLocalElement(XmlSchemaElement element)
		{
			if (element.Name != null)
			{
				this.ValidateNameAttribute(element);
				this.PreprocessElementContent(element);
				element.SetQualifiedName(new XmlQualifiedName(element.Name, (element.Form == XmlSchemaForm.Qualified || (element.Form == XmlSchemaForm.None && this._elementFormDefault == XmlSchemaForm.Qualified)) ? this._targetNamespace : null));
			}
			else
			{
				this.PreprocessAnnotation(element);
				if (element.RefName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_ElementNameRef, element);
				}
				else
				{
					this.ValidateQNameAttribute(element, "ref", element.RefName);
				}
				if (!element.SchemaTypeName.IsEmpty || element.HasAbstractAttribute || element.Block != XmlSchemaDerivationMethod.None || element.SchemaType != null || element.HasConstraints || element.DefaultValue != null || element.Form != XmlSchemaForm.None || element.FixedValue != null || element.HasNillableAttribute)
				{
					base.SendValidationEvent(SR.Sch_InvalidElementRef, element);
				}
				if (element.DefaultValue != null && element.FixedValue != null)
				{
					base.SendValidationEvent(SR.Sch_DefaultFixedAttributes, element);
				}
				element.SetQualifiedName(element.RefName);
			}
			if (element.MinOccurs > element.MaxOccurs)
			{
				element.MinOccurs = 0m;
				base.SendValidationEvent(SR.Sch_MinGtMax, element);
			}
			if (element.HasAbstractAttribute)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "abstract", element);
			}
			if (element.Final != XmlSchemaDerivationMethod.None)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "final", element);
			}
			if (!element.SubstitutionGroup.IsEmpty)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "substitutionGroup", element);
			}
			this.ValidateIdAttribute(element);
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x001151D0 File Offset: 0x00113DD0
		private void PreprocessElementContent(XmlSchemaElement element)
		{
			this.PreprocessAnnotation(element);
			if (!element.RefName.IsEmpty)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "ref", element);
			}
			if (element.Block == XmlSchemaDerivationMethod.All)
			{
				element.SetBlockResolved(XmlSchemaDerivationMethod.All);
			}
			else if (element.Block == XmlSchemaDerivationMethod.None)
			{
				if (this._blockDefault == XmlSchemaDerivationMethod.All)
				{
					element.SetBlockResolved(XmlSchemaDerivationMethod.All);
				}
				else
				{
					element.SetBlockResolved(this._blockDefault & (XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
				}
			}
			else
			{
				if ((element.Block & ~(XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction)) != XmlSchemaDerivationMethod.Empty)
				{
					base.SendValidationEvent(SR.Sch_InvalidElementBlockValue, element);
				}
				element.SetBlockResolved(element.Block & (XmlSchemaDerivationMethod.Substitution | XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
			}
			if (element.SchemaType != null)
			{
				this.SetParent(element.SchemaType, element);
				if (!element.SchemaTypeName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_TypeMutualExclusive, element);
				}
				if (element.SchemaType is XmlSchemaComplexType)
				{
					this.PreprocessComplexType((XmlSchemaComplexType)element.SchemaType, true);
				}
				else
				{
					this.PreprocessSimpleType((XmlSchemaSimpleType)element.SchemaType, true);
				}
			}
			if (!element.SchemaTypeName.IsEmpty)
			{
				this.ValidateQNameAttribute(element, "type", element.SchemaTypeName);
			}
			if (element.DefaultValue != null && element.FixedValue != null)
			{
				base.SendValidationEvent(SR.Sch_DefaultFixedAttributes, element);
			}
			for (int i = 0; i < element.Constraints.Count; i++)
			{
				XmlSchemaIdentityConstraint xmlSchemaIdentityConstraint = (XmlSchemaIdentityConstraint)element.Constraints[i];
				this.SetParent(xmlSchemaIdentityConstraint, element);
				this.PreprocessIdentityConstraint(xmlSchemaIdentityConstraint);
			}
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x0011534C File Offset: 0x00113F4C
		private void PreprocessIdentityConstraint(XmlSchemaIdentityConstraint constraint)
		{
			bool flag = true;
			this.PreprocessAnnotation(constraint);
			if (constraint.Name != null)
			{
				this.ValidateNameAttribute(constraint);
				constraint.SetQualifiedName(new XmlQualifiedName(constraint.Name, this._targetNamespace));
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", constraint);
				flag = false;
			}
			if (this._rootSchema.IdentityConstraints[constraint.QualifiedName] != null)
			{
				base.SendValidationEvent(SR.Sch_DupIdentityConstraint, constraint.QualifiedName.ToString(), constraint);
				flag = false;
			}
			else
			{
				this._rootSchema.IdentityConstraints.Add(constraint.QualifiedName, constraint);
			}
			if (constraint.Selector == null)
			{
				base.SendValidationEvent(SR.Sch_IdConstraintNoSelector, constraint);
				flag = false;
			}
			if (constraint.Fields.Count == 0)
			{
				base.SendValidationEvent(SR.Sch_IdConstraintNoFields, constraint);
				flag = false;
			}
			if (constraint is XmlSchemaKeyref)
			{
				XmlSchemaKeyref xmlSchemaKeyref = (XmlSchemaKeyref)constraint;
				if (xmlSchemaKeyref.Refer.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_IdConstraintNoRefer, constraint);
					flag = false;
				}
				else
				{
					this.ValidateQNameAttribute(xmlSchemaKeyref, "refer", xmlSchemaKeyref.Refer);
				}
			}
			if (flag)
			{
				this.ValidateIdAttribute(constraint);
				this.ValidateIdAttribute(constraint.Selector);
				this.SetParent(constraint.Selector, constraint);
				for (int i = 0; i < constraint.Fields.Count; i++)
				{
					this.SetParent(constraint.Fields[i], constraint);
					this.ValidateIdAttribute(constraint.Fields[i]);
				}
			}
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x001154B4 File Offset: 0x001140B4
		private void PreprocessSimpleType(XmlSchemaSimpleType simpleType, bool local)
		{
			if (local)
			{
				if (simpleType.Name != null)
				{
					base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "name", simpleType);
				}
			}
			else
			{
				if (simpleType.Name != null)
				{
					this.ValidateNameAttribute(simpleType);
					simpleType.SetQualifiedName(new XmlQualifiedName(simpleType.Name, this._targetNamespace));
				}
				else
				{
					base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", simpleType);
				}
				if (simpleType.Final == XmlSchemaDerivationMethod.All)
				{
					simpleType.SetFinalResolved(XmlSchemaDerivationMethod.All);
				}
				else if (simpleType.Final == XmlSchemaDerivationMethod.None)
				{
					if (this._finalDefault == XmlSchemaDerivationMethod.All)
					{
						simpleType.SetFinalResolved(XmlSchemaDerivationMethod.All);
					}
					else
					{
						simpleType.SetFinalResolved(this._finalDefault & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction | XmlSchemaDerivationMethod.List | XmlSchemaDerivationMethod.Union));
					}
				}
				else
				{
					if ((simpleType.Final & ~(XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction | XmlSchemaDerivationMethod.List | XmlSchemaDerivationMethod.Union)) != XmlSchemaDerivationMethod.Empty)
					{
						base.SendValidationEvent(SR.Sch_InvalidSimpleTypeFinalValue, simpleType);
					}
					simpleType.SetFinalResolved(simpleType.Final & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction | XmlSchemaDerivationMethod.List | XmlSchemaDerivationMethod.Union));
				}
			}
			if (simpleType.Content == null)
			{
				base.SendValidationEvent(SR.Sch_NoSimpleTypeContent, simpleType);
			}
			else if (simpleType.Content is XmlSchemaSimpleTypeRestriction)
			{
				XmlSchemaSimpleTypeRestriction xmlSchemaSimpleTypeRestriction = (XmlSchemaSimpleTypeRestriction)simpleType.Content;
				this.SetParent(xmlSchemaSimpleTypeRestriction, simpleType);
				for (int i = 0; i < xmlSchemaSimpleTypeRestriction.Facets.Count; i++)
				{
					this.SetParent(xmlSchemaSimpleTypeRestriction.Facets[i], xmlSchemaSimpleTypeRestriction);
				}
				if (xmlSchemaSimpleTypeRestriction.BaseType != null)
				{
					if (!xmlSchemaSimpleTypeRestriction.BaseTypeName.IsEmpty)
					{
						base.SendValidationEvent(SR.Sch_SimpleTypeRestRefBase, xmlSchemaSimpleTypeRestriction);
					}
					this.PreprocessSimpleType(xmlSchemaSimpleTypeRestriction.BaseType, true);
				}
				else if (xmlSchemaSimpleTypeRestriction.BaseTypeName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_SimpleTypeRestRefBaseNone, xmlSchemaSimpleTypeRestriction);
				}
				else
				{
					this.ValidateQNameAttribute(xmlSchemaSimpleTypeRestriction, "base", xmlSchemaSimpleTypeRestriction.BaseTypeName);
				}
				this.PreprocessAnnotation(xmlSchemaSimpleTypeRestriction);
				this.ValidateIdAttribute(xmlSchemaSimpleTypeRestriction);
			}
			else if (simpleType.Content is XmlSchemaSimpleTypeList)
			{
				XmlSchemaSimpleTypeList xmlSchemaSimpleTypeList = (XmlSchemaSimpleTypeList)simpleType.Content;
				this.SetParent(xmlSchemaSimpleTypeList, simpleType);
				if (xmlSchemaSimpleTypeList.ItemType != null)
				{
					if (!xmlSchemaSimpleTypeList.ItemTypeName.IsEmpty)
					{
						base.SendValidationEvent(SR.Sch_SimpleTypeListRefBase, xmlSchemaSimpleTypeList);
					}
					this.SetParent(xmlSchemaSimpleTypeList.ItemType, xmlSchemaSimpleTypeList);
					this.PreprocessSimpleType(xmlSchemaSimpleTypeList.ItemType, true);
				}
				else if (xmlSchemaSimpleTypeList.ItemTypeName.IsEmpty)
				{
					base.SendValidationEvent(SR.Sch_SimpleTypeListRefBaseNone, xmlSchemaSimpleTypeList);
				}
				else
				{
					this.ValidateQNameAttribute(xmlSchemaSimpleTypeList, "itemType", xmlSchemaSimpleTypeList.ItemTypeName);
				}
				this.PreprocessAnnotation(xmlSchemaSimpleTypeList);
				this.ValidateIdAttribute(xmlSchemaSimpleTypeList);
			}
			else
			{
				XmlSchemaSimpleTypeUnion xmlSchemaSimpleTypeUnion = (XmlSchemaSimpleTypeUnion)simpleType.Content;
				this.SetParent(xmlSchemaSimpleTypeUnion, simpleType);
				int num = xmlSchemaSimpleTypeUnion.BaseTypes.Count;
				if (xmlSchemaSimpleTypeUnion.MemberTypes != null)
				{
					num += xmlSchemaSimpleTypeUnion.MemberTypes.Length;
					XmlQualifiedName[] memberTypes = xmlSchemaSimpleTypeUnion.MemberTypes;
					for (int j = 0; j < memberTypes.Length; j++)
					{
						this.ValidateQNameAttribute(xmlSchemaSimpleTypeUnion, "memberTypes", memberTypes[j]);
					}
				}
				if (num == 0)
				{
					base.SendValidationEvent(SR.Sch_SimpleTypeUnionNoBase, xmlSchemaSimpleTypeUnion);
				}
				for (int k = 0; k < xmlSchemaSimpleTypeUnion.BaseTypes.Count; k++)
				{
					XmlSchemaSimpleType xmlSchemaSimpleType = (XmlSchemaSimpleType)xmlSchemaSimpleTypeUnion.BaseTypes[k];
					this.SetParent(xmlSchemaSimpleType, xmlSchemaSimpleTypeUnion);
					this.PreprocessSimpleType(xmlSchemaSimpleType, true);
				}
				this.PreprocessAnnotation(xmlSchemaSimpleTypeUnion);
				this.ValidateIdAttribute(xmlSchemaSimpleTypeUnion);
			}
			this.ValidateIdAttribute(simpleType);
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x001157D4 File Offset: 0x001143D4
		private void PreprocessComplexType(XmlSchemaComplexType complexType, bool local)
		{
			if (local)
			{
				if (complexType.Name != null)
				{
					base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "name", complexType);
				}
			}
			else
			{
				if (complexType.Name != null)
				{
					this.ValidateNameAttribute(complexType);
					complexType.SetQualifiedName(new XmlQualifiedName(complexType.Name, this._targetNamespace));
				}
				else
				{
					base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", complexType);
				}
				if (complexType.Block == XmlSchemaDerivationMethod.All)
				{
					complexType.SetBlockResolved(XmlSchemaDerivationMethod.All);
				}
				else if (complexType.Block == XmlSchemaDerivationMethod.None)
				{
					complexType.SetBlockResolved(this._blockDefault & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
				}
				else
				{
					if ((complexType.Block & ~(XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction)) != XmlSchemaDerivationMethod.Empty)
					{
						base.SendValidationEvent(SR.Sch_InvalidComplexTypeBlockValue, complexType);
					}
					complexType.SetBlockResolved(complexType.Block & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
				}
				if (complexType.Final == XmlSchemaDerivationMethod.All)
				{
					complexType.SetFinalResolved(XmlSchemaDerivationMethod.All);
				}
				else if (complexType.Final == XmlSchemaDerivationMethod.None)
				{
					if (this._finalDefault == XmlSchemaDerivationMethod.All)
					{
						complexType.SetFinalResolved(XmlSchemaDerivationMethod.All);
					}
					else
					{
						complexType.SetFinalResolved(this._finalDefault & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
					}
				}
				else
				{
					if ((complexType.Final & ~(XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction)) != XmlSchemaDerivationMethod.Empty)
					{
						base.SendValidationEvent(SR.Sch_InvalidComplexTypeFinalValue, complexType);
					}
					complexType.SetFinalResolved(complexType.Final & (XmlSchemaDerivationMethod.Extension | XmlSchemaDerivationMethod.Restriction));
				}
			}
			if (complexType.ContentModel != null)
			{
				this.SetParent(complexType.ContentModel, complexType);
				this.PreprocessAnnotation(complexType.ContentModel);
				if (complexType.Particle == null)
				{
					XmlSchemaObjectCollection attributes = complexType.Attributes;
				}
				if (complexType.ContentModel is XmlSchemaSimpleContent)
				{
					XmlSchemaSimpleContent xmlSchemaSimpleContent = (XmlSchemaSimpleContent)complexType.ContentModel;
					if (xmlSchemaSimpleContent.Content == null)
					{
						if (complexType.QualifiedName == XmlQualifiedName.Empty)
						{
							base.SendValidationEvent(SR.Sch_NoRestOrExt, complexType);
						}
						else
						{
							base.SendValidationEvent(SR.Sch_NoRestOrExtQName, complexType.QualifiedName.Name, complexType.QualifiedName.Namespace, complexType);
						}
					}
					else
					{
						this.SetParent(xmlSchemaSimpleContent.Content, xmlSchemaSimpleContent);
						this.PreprocessAnnotation(xmlSchemaSimpleContent.Content);
						if (xmlSchemaSimpleContent.Content is XmlSchemaSimpleContentExtension)
						{
							XmlSchemaSimpleContentExtension xmlSchemaSimpleContentExtension = (XmlSchemaSimpleContentExtension)xmlSchemaSimpleContent.Content;
							if (xmlSchemaSimpleContentExtension.BaseTypeName.IsEmpty)
							{
								base.SendValidationEvent(SR.Sch_MissAttribute, "base", xmlSchemaSimpleContentExtension);
							}
							else
							{
								this.ValidateQNameAttribute(xmlSchemaSimpleContentExtension, "base", xmlSchemaSimpleContentExtension.BaseTypeName);
							}
							this.PreprocessAttributes(xmlSchemaSimpleContentExtension.Attributes, xmlSchemaSimpleContentExtension.AnyAttribute, xmlSchemaSimpleContentExtension);
							this.ValidateIdAttribute(xmlSchemaSimpleContentExtension);
						}
						else
						{
							XmlSchemaSimpleContentRestriction xmlSchemaSimpleContentRestriction = (XmlSchemaSimpleContentRestriction)xmlSchemaSimpleContent.Content;
							if (xmlSchemaSimpleContentRestriction.BaseTypeName.IsEmpty)
							{
								base.SendValidationEvent(SR.Sch_MissAttribute, "base", xmlSchemaSimpleContentRestriction);
							}
							else
							{
								this.ValidateQNameAttribute(xmlSchemaSimpleContentRestriction, "base", xmlSchemaSimpleContentRestriction.BaseTypeName);
							}
							if (xmlSchemaSimpleContentRestriction.BaseType != null)
							{
								this.SetParent(xmlSchemaSimpleContentRestriction.BaseType, xmlSchemaSimpleContentRestriction);
								this.PreprocessSimpleType(xmlSchemaSimpleContentRestriction.BaseType, true);
							}
							this.PreprocessAttributes(xmlSchemaSimpleContentRestriction.Attributes, xmlSchemaSimpleContentRestriction.AnyAttribute, xmlSchemaSimpleContentRestriction);
							this.ValidateIdAttribute(xmlSchemaSimpleContentRestriction);
						}
					}
					this.ValidateIdAttribute(xmlSchemaSimpleContent);
				}
				else
				{
					XmlSchemaComplexContent xmlSchemaComplexContent = (XmlSchemaComplexContent)complexType.ContentModel;
					if (xmlSchemaComplexContent.Content == null)
					{
						if (complexType.QualifiedName == XmlQualifiedName.Empty)
						{
							base.SendValidationEvent(SR.Sch_NoRestOrExt, complexType);
						}
						else
						{
							base.SendValidationEvent(SR.Sch_NoRestOrExtQName, complexType.QualifiedName.Name, complexType.QualifiedName.Namespace, complexType);
						}
					}
					else
					{
						if (!xmlSchemaComplexContent.HasMixedAttribute && complexType.IsMixed)
						{
							xmlSchemaComplexContent.IsMixed = true;
						}
						this.SetParent(xmlSchemaComplexContent.Content, xmlSchemaComplexContent);
						this.PreprocessAnnotation(xmlSchemaComplexContent.Content);
						if (xmlSchemaComplexContent.Content is XmlSchemaComplexContentExtension)
						{
							XmlSchemaComplexContentExtension xmlSchemaComplexContentExtension = (XmlSchemaComplexContentExtension)xmlSchemaComplexContent.Content;
							if (xmlSchemaComplexContentExtension.BaseTypeName.IsEmpty)
							{
								base.SendValidationEvent(SR.Sch_MissAttribute, "base", xmlSchemaComplexContentExtension);
							}
							else
							{
								this.ValidateQNameAttribute(xmlSchemaComplexContentExtension, "base", xmlSchemaComplexContentExtension.BaseTypeName);
							}
							if (xmlSchemaComplexContentExtension.Particle != null)
							{
								this.SetParent(xmlSchemaComplexContentExtension.Particle, xmlSchemaComplexContentExtension);
								this.PreprocessParticle(xmlSchemaComplexContentExtension.Particle);
							}
							this.PreprocessAttributes(xmlSchemaComplexContentExtension.Attributes, xmlSchemaComplexContentExtension.AnyAttribute, xmlSchemaComplexContentExtension);
							this.ValidateIdAttribute(xmlSchemaComplexContentExtension);
						}
						else
						{
							XmlSchemaComplexContentRestriction xmlSchemaComplexContentRestriction = (XmlSchemaComplexContentRestriction)xmlSchemaComplexContent.Content;
							if (xmlSchemaComplexContentRestriction.BaseTypeName.IsEmpty)
							{
								base.SendValidationEvent(SR.Sch_MissAttribute, "base", xmlSchemaComplexContentRestriction);
							}
							else
							{
								this.ValidateQNameAttribute(xmlSchemaComplexContentRestriction, "base", xmlSchemaComplexContentRestriction.BaseTypeName);
							}
							if (xmlSchemaComplexContentRestriction.Particle != null)
							{
								this.SetParent(xmlSchemaComplexContentRestriction.Particle, xmlSchemaComplexContentRestriction);
								this.PreprocessParticle(xmlSchemaComplexContentRestriction.Particle);
							}
							this.PreprocessAttributes(xmlSchemaComplexContentRestriction.Attributes, xmlSchemaComplexContentRestriction.AnyAttribute, xmlSchemaComplexContentRestriction);
							this.ValidateIdAttribute(xmlSchemaComplexContentRestriction);
						}
						this.ValidateIdAttribute(xmlSchemaComplexContent);
					}
				}
			}
			else
			{
				if (complexType.Particle != null)
				{
					this.SetParent(complexType.Particle, complexType);
					this.PreprocessParticle(complexType.Particle);
				}
				this.PreprocessAttributes(complexType.Attributes, complexType.AnyAttribute, complexType);
			}
			this.ValidateIdAttribute(complexType);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00115CAC File Offset: 0x001148AC
		private void PreprocessGroup(XmlSchemaGroup group)
		{
			if (group.Name != null)
			{
				this.ValidateNameAttribute(group);
				group.SetQualifiedName(new XmlQualifiedName(group.Name, this._targetNamespace));
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", group);
			}
			if (group.Particle == null)
			{
				base.SendValidationEvent(SR.Sch_NoGroupParticle, group);
				return;
			}
			if (group.Particle.MinOccursString != null)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "minOccurs", group.Particle);
			}
			if (group.Particle.MaxOccursString != null)
			{
				base.SendValidationEvent(SR.Sch_ForbiddenAttribute, "maxOccurs", group.Particle);
			}
			this.PreprocessParticle(group.Particle);
			this.PreprocessAnnotation(group);
			this.ValidateIdAttribute(group);
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00115D68 File Offset: 0x00114968
		private void PreprocessNotation(XmlSchemaNotation notation)
		{
			if (notation.Name != null)
			{
				this.ValidateNameAttribute(notation);
				notation.QualifiedName = new XmlQualifiedName(notation.Name, this._targetNamespace);
			}
			else
			{
				base.SendValidationEvent(SR.Sch_MissRequiredAttribute, "name", notation);
			}
			if (notation.Public == null && notation.System == null)
			{
				base.SendValidationEvent(SR.Sch_MissingPublicSystemAttribute, notation);
			}
			else
			{
				if (notation.Public != null)
				{
					try
					{
						XmlConvert.VerifyTOKEN(notation.Public);
					}
					catch (XmlException innerException)
					{
						base.SendValidationEvent(SR.Sch_InvalidPublicAttribute, new string[]
						{
							notation.Public
						}, innerException, notation);
					}
				}
				if (notation.System != null)
				{
					this.ParseUri(notation.System, SR.Sch_InvalidSystemAttribute, notation);
				}
			}
			this.PreprocessAnnotation(notation);
			this.ValidateIdAttribute(notation);
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00115E3C File Offset: 0x00114A3C
		private void PreprocessParticle(XmlSchemaParticle particle)
		{
			if (particle is XmlSchemaAll)
			{
				if (particle.MinOccurs != 0m && particle.MinOccurs != 1m)
				{
					particle.MinOccurs = 1m;
					base.SendValidationEvent(SR.Sch_InvalidAllMin, particle);
				}
				if (particle.MaxOccurs != 1m)
				{
					particle.MaxOccurs = 1m;
					base.SendValidationEvent(SR.Sch_InvalidAllMax, particle);
				}
				XmlSchemaObjectCollection items = ((XmlSchemaAll)particle).Items;
				for (int i = 0; i < items.Count; i++)
				{
					XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)items[i];
					if (xmlSchemaElement.MaxOccurs != 0m && xmlSchemaElement.MaxOccurs != 1m)
					{
						xmlSchemaElement.MaxOccurs = 1m;
						base.SendValidationEvent(SR.Sch_InvalidAllElementMax, xmlSchemaElement);
					}
					this.SetParent(xmlSchemaElement, particle);
					this.PreprocessLocalElement(xmlSchemaElement);
				}
			}
			else
			{
				if (particle.MinOccurs > particle.MaxOccurs)
				{
					particle.MinOccurs = particle.MaxOccurs;
					base.SendValidationEvent(SR.Sch_MinGtMax, particle);
				}
				if (particle is XmlSchemaChoice)
				{
					XmlSchemaObjectCollection items = ((XmlSchemaChoice)particle).Items;
					for (int j = 0; j < items.Count; j++)
					{
						this.SetParent(items[j], particle);
						XmlSchemaElement xmlSchemaElement2 = items[j] as XmlSchemaElement;
						if (xmlSchemaElement2 != null)
						{
							this.PreprocessLocalElement(xmlSchemaElement2);
						}
						else
						{
							this.PreprocessParticle((XmlSchemaParticle)items[j]);
						}
					}
				}
				else if (particle is XmlSchemaSequence)
				{
					XmlSchemaObjectCollection items = ((XmlSchemaSequence)particle).Items;
					for (int k = 0; k < items.Count; k++)
					{
						this.SetParent(items[k], particle);
						XmlSchemaElement xmlSchemaElement3 = items[k] as XmlSchemaElement;
						if (xmlSchemaElement3 != null)
						{
							this.PreprocessLocalElement(xmlSchemaElement3);
						}
						else
						{
							this.PreprocessParticle((XmlSchemaParticle)items[k]);
						}
					}
				}
				else if (particle is XmlSchemaGroupRef)
				{
					XmlSchemaGroupRef xmlSchemaGroupRef = (XmlSchemaGroupRef)particle;
					if (xmlSchemaGroupRef.RefName.IsEmpty)
					{
						base.SendValidationEvent(SR.Sch_MissAttribute, "ref", xmlSchemaGroupRef);
					}
					else
					{
						this.ValidateQNameAttribute(xmlSchemaGroupRef, "ref", xmlSchemaGroupRef.RefName);
					}
				}
				else if (particle is XmlSchemaAny)
				{
					try
					{
						((XmlSchemaAny)particle).BuildNamespaceList(this._targetNamespace);
					}
					catch (FormatException ex)
					{
						base.SendValidationEvent(SR.Sch_InvalidAnyDetailed, new string[]
						{
							ex.Message
						}, ex, particle);
					}
				}
			}
			this.PreprocessAnnotation(particle);
			this.ValidateIdAttribute(particle);
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x001160D4 File Offset: 0x00114CD4
		private void PreprocessAttributes(XmlSchemaObjectCollection attributes, XmlSchemaAnyAttribute anyAttribute, XmlSchemaObject parent)
		{
			for (int i = 0; i < attributes.Count; i++)
			{
				this.SetParent(attributes[i], parent);
				XmlSchemaAttribute xmlSchemaAttribute = attributes[i] as XmlSchemaAttribute;
				if (xmlSchemaAttribute != null)
				{
					this.PreprocessLocalAttribute(xmlSchemaAttribute);
				}
				else
				{
					XmlSchemaAttributeGroupRef xmlSchemaAttributeGroupRef = (XmlSchemaAttributeGroupRef)attributes[i];
					if (xmlSchemaAttributeGroupRef.RefName.IsEmpty)
					{
						base.SendValidationEvent(SR.Sch_MissAttribute, "ref", xmlSchemaAttributeGroupRef);
					}
					else
					{
						this.ValidateQNameAttribute(xmlSchemaAttributeGroupRef, "ref", xmlSchemaAttributeGroupRef.RefName);
					}
					this.PreprocessAnnotation(attributes[i]);
					this.ValidateIdAttribute(attributes[i]);
				}
			}
			if (anyAttribute != null)
			{
				try
				{
					this.SetParent(anyAttribute, parent);
					this.PreprocessAnnotation(anyAttribute);
					anyAttribute.BuildNamespaceList(this._targetNamespace);
				}
				catch (FormatException ex)
				{
					base.SendValidationEvent(SR.Sch_InvalidAnyDetailed, new string[]
					{
						ex.Message
					}, ex, anyAttribute);
				}
				this.ValidateIdAttribute(anyAttribute);
			}
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x001161D0 File Offset: 0x00114DD0
		private void ValidateIdAttribute(XmlSchemaObject xso)
		{
			if (xso.IdAttribute != null)
			{
				try
				{
					xso.IdAttribute = base.NameTable.Add(XmlConvert.VerifyNCName(xso.IdAttribute));
				}
				catch (XmlException ex)
				{
					base.SendValidationEvent(SR.Sch_InvalidIdAttribute, new string[]
					{
						ex.Message
					}, ex, xso);
					return;
				}
				catch (ArgumentNullException)
				{
					base.SendValidationEvent(SR.Sch_InvalidIdAttribute, SR.Sch_NullValue, xso);
					return;
				}
				try
				{
					this._currentSchema.Ids.Add(xso.IdAttribute, xso);
				}
				catch (ArgumentException)
				{
					base.SendValidationEvent(SR.Sch_DupIdAttribute, xso);
				}
			}
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x00116288 File Offset: 0x00114E88
		private void ValidateNameAttribute(XmlSchemaObject xso)
		{
			string text = xso.NameAttribute;
			if (text == null || text.Length == 0)
			{
				base.SendValidationEvent(SR.Sch_InvalidNameAttributeEx, null, SR.Sch_NullValue, xso);
			}
			text = XmlComplianceUtil.NonCDataNormalize(text ?? string.Empty);
			int num = ValidateNames.ParseNCName(text, 0);
			if (num != text.Length)
			{
				string[] array = XmlException.BuildCharExceptionArgs(text, num);
				string msg = SR.Format(SR.Xml_BadNameCharWithPos, array[0], array[1], num);
				base.SendValidationEvent(SR.Sch_InvalidNameAttributeEx, text, msg, xso);
				return;
			}
			xso.NameAttribute = base.NameTable.Add(text);
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x0011631C File Offset: 0x00114F1C
		private void ValidateQNameAttribute(XmlSchemaObject xso, string attributeName, XmlQualifiedName value)
		{
			try
			{
				value.Verify();
				value.Atomize(base.NameTable);
				if (this._currentSchema.IsChameleon && value.Namespace.Length == 0)
				{
					value.SetNamespace(this._currentSchema.TargetNamespace);
				}
				if (this._referenceNamespaces[value.Namespace] == null)
				{
					base.SendValidationEvent(SR.Sch_UnrefNS, value.Namespace, xso, XmlSeverityType.Warning);
				}
			}
			catch (FormatException ex)
			{
				base.SendValidationEvent(SR.Sch_InvalidAttribute, new string[]
				{
					attributeName,
					ex.Message
				}, ex, xso);
			}
			catch (XmlException ex2)
			{
				base.SendValidationEvent(SR.Sch_InvalidAttribute, new string[]
				{
					attributeName,
					ex2.Message
				}, ex2, xso);
			}
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x001163F0 File Offset: 0x00114FF0
		private Uri ResolveSchemaLocationUri(XmlSchema enclosingSchema, string location)
		{
			if (location.Length == 0)
			{
				return null;
			}
			return this._xmlResolver.ResolveUri(enclosingSchema.BaseUri, location);
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x0011640E File Offset: 0x0011500E
		private object GetSchemaEntity(Uri ruri)
		{
			return this._xmlResolver.GetEntity(ruri, null, null);
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x00116420 File Offset: 0x00115020
		private XmlSchema GetChameleonSchema(string targetNamespace, XmlSchema schema)
		{
			ChameleonKey key = new ChameleonKey(targetNamespace, schema);
			XmlSchema xmlSchema = (XmlSchema)this._chameleonSchemas[key];
			if (xmlSchema == null)
			{
				xmlSchema = schema.DeepClone();
				xmlSchema.IsChameleon = true;
				xmlSchema.TargetNamespace = targetNamespace;
				this._chameleonSchemas.Add(key, xmlSchema);
				xmlSchema.SourceUri = schema.SourceUri;
				schema.IsProcessing = false;
			}
			return xmlSchema;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x00116480 File Offset: 0x00115080
		private void SetParent(XmlSchemaObject child, XmlSchemaObject parent)
		{
			child.Parent = parent;
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x0011648C File Offset: 0x0011508C
		private void PreprocessAnnotation(XmlSchemaObject schemaObject)
		{
			XmlSchemaAnnotated xmlSchemaAnnotated = schemaObject as XmlSchemaAnnotated;
			if (xmlSchemaAnnotated != null)
			{
				XmlSchemaAnnotation annotation = xmlSchemaAnnotated.Annotation;
				if (annotation != null)
				{
					this.PreprocessAnnotation(annotation);
					annotation.Parent = schemaObject;
				}
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x001164BC File Offset: 0x001150BC
		private void PreprocessAnnotation(XmlSchemaAnnotation annotation)
		{
			this.ValidateIdAttribute(annotation);
			for (int i = 0; i < annotation.Items.Count; i++)
			{
				annotation.Items[i].Parent = annotation;
			}
		}

		// Token: 0x04001129 RID: 4393
		private string _xmlns;

		// Token: 0x0400112A RID: 4394
		private string _nsXsi;

		// Token: 0x0400112B RID: 4395
		private string _targetNamespace;

		// Token: 0x0400112C RID: 4396
		private XmlSchema _rootSchema;

		// Token: 0x0400112D RID: 4397
		private XmlSchema _currentSchema;

		// Token: 0x0400112E RID: 4398
		private XmlSchemaForm _elementFormDefault;

		// Token: 0x0400112F RID: 4399
		private XmlSchemaForm _attributeFormDefault;

		// Token: 0x04001130 RID: 4400
		private XmlSchemaDerivationMethod _blockDefault;

		// Token: 0x04001131 RID: 4401
		private XmlSchemaDerivationMethod _finalDefault;

		// Token: 0x04001132 RID: 4402
		private Hashtable _schemaLocations;

		// Token: 0x04001133 RID: 4403
		private Hashtable _chameleonSchemas;

		// Token: 0x04001134 RID: 4404
		private readonly Hashtable _referenceNamespaces;

		// Token: 0x04001135 RID: 4405
		private readonly Hashtable _processedExternals;

		// Token: 0x04001136 RID: 4406
		private readonly SortedList _lockList;

		// Token: 0x04001137 RID: 4407
		private XmlReaderSettings _readerSettings;

		// Token: 0x04001138 RID: 4408
		private XmlSchema _rootSchemaForRedefine;

		// Token: 0x04001139 RID: 4409
		private ArrayList _redefinedList;

		// Token: 0x0400113A RID: 4410
		private static XmlSchema s_builtInSchemaForXmlNS;

		// Token: 0x0400113B RID: 4411
		private XmlResolver _xmlResolver;
	}
}
