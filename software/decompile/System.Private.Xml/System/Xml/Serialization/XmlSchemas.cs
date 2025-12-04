using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200062D RID: 1581
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSchemas : CollectionBase, IEnumerable<XmlSchema>, IEnumerable
	{
		// Token: 0x17000FFB RID: 4091
		public XmlSchema this[int index]
		{
			get
			{
				return (XmlSchema)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x17000FFC RID: 4092
		[Nullable(2)]
		public XmlSchema this[string ns]
		{
			[NullableContext(2)]
			get
			{
				IList list = (IList)this.SchemaSet.Schemas(ns);
				if (list.Count == 0)
				{
					return null;
				}
				if (list.Count == 1)
				{
					return (XmlSchema)list[0];
				}
				throw new InvalidOperationException(SR.Format(SR.XmlSchemaDuplicateNamespace, ns));
			}
		}

		// Token: 0x06004075 RID: 16501 RVA: 0x001B2087 File Offset: 0x001B0C87
		public IList GetSchemas([Nullable(2)] string ns)
		{
			return (IList)this.SchemaSet.Schemas(ns);
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06004076 RID: 16502 RVA: 0x001B209A File Offset: 0x001B0C9A
		internal SchemaObjectCache Cache
		{
			get
			{
				if (this._cache == null)
				{
					this._cache = new SchemaObjectCache();
				}
				return this._cache;
			}
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06004077 RID: 16503 RVA: 0x001B20B5 File Offset: 0x001B0CB5
		internal Hashtable MergedSchemas
		{
			get
			{
				if (this._mergedSchemas == null)
				{
					this._mergedSchemas = new Hashtable();
				}
				return this._mergedSchemas;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06004078 RID: 16504 RVA: 0x001B20D0 File Offset: 0x001B0CD0
		internal Hashtable References
		{
			get
			{
				if (this._references == null)
				{
					this._references = new Hashtable();
				}
				return this._references;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06004079 RID: 16505 RVA: 0x001B20EB File Offset: 0x001B0CEB
		internal XmlSchemaSet SchemaSet
		{
			get
			{
				if (this._schemaSet == null)
				{
					this._schemaSet = new XmlSchemaSet();
					this._schemaSet.XmlResolver = null;
					this._schemaSet.ValidationEventHandler += XmlSchemas.IgnoreCompileErrors;
				}
				return this._schemaSet;
			}
		}

		// Token: 0x0600407A RID: 16506 RVA: 0x001B2129 File Offset: 0x001B0D29
		internal int Add(XmlSchema schema, bool delay)
		{
			if (delay)
			{
				if (this.delayedSchemas[schema] == null)
				{
					this.delayedSchemas.Add(schema, schema);
				}
				return -1;
			}
			return this.Add(schema);
		}

		// Token: 0x0600407B RID: 16507 RVA: 0x001B2152 File Offset: 0x001B0D52
		public int Add(XmlSchema schema)
		{
			if (base.List.Contains(schema))
			{
				return base.List.IndexOf(schema);
			}
			return base.List.Add(schema);
		}

		// Token: 0x0600407C RID: 16508 RVA: 0x001B217B File Offset: 0x001B0D7B
		public int Add(XmlSchema schema, [Nullable(2)] Uri baseUri)
		{
			if (base.List.Contains(schema))
			{
				return base.List.IndexOf(schema);
			}
			if (baseUri != null)
			{
				schema.BaseUri = baseUri;
			}
			return base.List.Add(schema);
		}

		// Token: 0x0600407D RID: 16509 RVA: 0x001B21B4 File Offset: 0x001B0DB4
		public void Add(XmlSchemas schemas)
		{
			foreach (object obj in schemas)
			{
				XmlSchema schema = (XmlSchema)obj;
				this.Add(schema);
			}
		}

		// Token: 0x0600407E RID: 16510 RVA: 0x001B220C File Offset: 0x001B0E0C
		public void AddReference(XmlSchema schema)
		{
			this.References[schema] = schema;
		}

		// Token: 0x0600407F RID: 16511 RVA: 0x001272F1 File Offset: 0x00125EF1
		public void Insert(int index, XmlSchema schema)
		{
			base.List.Insert(index, schema);
		}

		// Token: 0x06004080 RID: 16512 RVA: 0x00127300 File Offset: 0x00125F00
		public int IndexOf(XmlSchema schema)
		{
			return base.List.IndexOf(schema);
		}

		// Token: 0x06004081 RID: 16513 RVA: 0x0012730E File Offset: 0x00125F0E
		public bool Contains(XmlSchema schema)
		{
			return base.List.Contains(schema);
		}

		// Token: 0x06004082 RID: 16514 RVA: 0x001B221B File Offset: 0x001B0E1B
		[NullableContext(2)]
		public bool Contains(string targetNamespace)
		{
			return this.SchemaSet.Contains(targetNamespace);
		}

		// Token: 0x06004083 RID: 16515 RVA: 0x0012731C File Offset: 0x00125F1C
		public void Remove(XmlSchema schema)
		{
			base.List.Remove(schema);
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x0012732A File Offset: 0x00125F2A
		public void CopyTo(XmlSchema[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06004085 RID: 16517 RVA: 0x001B2229 File Offset: 0x001B0E29
		[NullableContext(2)]
		protected override void OnInsert(int index, object value)
		{
			this.AddName((XmlSchema)value);
		}

		// Token: 0x06004086 RID: 16518 RVA: 0x001B2237 File Offset: 0x001B0E37
		[NullableContext(2)]
		protected override void OnRemove(int index, object value)
		{
			this.RemoveName((XmlSchema)value);
		}

		// Token: 0x06004087 RID: 16519 RVA: 0x001B2245 File Offset: 0x001B0E45
		protected override void OnClear()
		{
			this._schemaSet = null;
		}

		// Token: 0x06004088 RID: 16520 RVA: 0x001B224E File Offset: 0x001B0E4E
		[NullableContext(2)]
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.RemoveName((XmlSchema)oldValue);
			this.AddName((XmlSchema)newValue);
		}

		// Token: 0x06004089 RID: 16521 RVA: 0x001B2268 File Offset: 0x001B0E68
		private void AddName(XmlSchema schema)
		{
			if (this._isCompiled)
			{
				throw new InvalidOperationException(SR.XmlSchemaCompiled);
			}
			if (this.SchemaSet.Contains(schema))
			{
				this.SchemaSet.Reprocess(schema);
				return;
			}
			this.Prepare(schema);
			this.SchemaSet.Add(schema);
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x001B22B8 File Offset: 0x001B0EB8
		private void Prepare(XmlSchema schema)
		{
			ArrayList arrayList = new ArrayList();
			string targetNamespace = schema.TargetNamespace;
			foreach (XmlSchemaObject xmlSchemaObject in schema.Includes)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
				if (xmlSchemaExternal is XmlSchemaImport && targetNamespace == ((XmlSchemaImport)xmlSchemaExternal).Namespace)
				{
					arrayList.Add(xmlSchemaExternal);
				}
			}
			foreach (object obj in arrayList)
			{
				XmlSchemaObject item = (XmlSchemaObject)obj;
				schema.Includes.Remove(item);
			}
		}

		// Token: 0x0600408B RID: 16523 RVA: 0x001B2390 File Offset: 0x001B0F90
		private void RemoveName(XmlSchema schema)
		{
			this.SchemaSet.Remove(schema);
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x001B239F File Offset: 0x001B0F9F
		[return: Nullable(2)]
		public object Find(XmlQualifiedName name, Type type)
		{
			return this.Find(name, type, true);
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x001B23AC File Offset: 0x001B0FAC
		internal object Find(XmlQualifiedName name, Type type, bool checkCache)
		{
			if (!this.IsCompiled)
			{
				foreach (object obj in base.List)
				{
					XmlSchema schema = (XmlSchema)obj;
					XmlSchemas.Preprocess(schema);
				}
			}
			IList list = (IList)this.SchemaSet.Schemas(name.Namespace);
			if (list == null)
			{
				return null;
			}
			foreach (object obj2 in list)
			{
				XmlSchema xmlSchema = (XmlSchema)obj2;
				XmlSchemas.Preprocess(xmlSchema);
				XmlSchemaObject xmlSchemaObject = null;
				if (typeof(XmlSchemaType).IsAssignableFrom(type))
				{
					xmlSchemaObject = xmlSchema.SchemaTypes[name];
					if (xmlSchemaObject == null)
					{
						continue;
					}
					if (!type.IsAssignableFrom(xmlSchemaObject.GetType()))
					{
						continue;
					}
				}
				else if (type == typeof(XmlSchemaGroup))
				{
					xmlSchemaObject = xmlSchema.Groups[name];
				}
				else if (type == typeof(XmlSchemaAttributeGroup))
				{
					xmlSchemaObject = xmlSchema.AttributeGroups[name];
				}
				else if (type == typeof(XmlSchemaElement))
				{
					xmlSchemaObject = xmlSchema.Elements[name];
				}
				else if (type == typeof(XmlSchemaAttribute))
				{
					xmlSchemaObject = xmlSchema.Attributes[name];
				}
				else if (type == typeof(XmlSchemaNotation))
				{
					xmlSchemaObject = xmlSchema.Notations[name];
				}
				if (xmlSchemaObject != null && this._shareTypes && checkCache && !this.IsReference(xmlSchemaObject))
				{
					xmlSchemaObject = this.Cache.AddItem(xmlSchemaObject, name, this);
				}
				if (xmlSchemaObject != null)
				{
					return xmlSchemaObject;
				}
			}
			return null;
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x001B25BC File Offset: 0x001B11BC
		IEnumerator<XmlSchema> IEnumerable<XmlSchema>.GetEnumerator()
		{
			return new XmlSchemaEnumerator(this);
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x001B25C4 File Offset: 0x001B11C4
		internal static void Preprocess(XmlSchema schema)
		{
			if (!schema.IsPreprocessed)
			{
				try
				{
					XmlNameTable nameTable = new NameTable();
					new Preprocessor(nameTable, new SchemaNames(nameTable), null)
					{
						SchemaLocations = new Hashtable()
					}.Execute(schema, schema.TargetNamespace, false);
				}
				catch (XmlSchemaException ex)
				{
					throw XmlSchemas.CreateValidationException(ex, ex.Message);
				}
			}
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x001B2628 File Offset: 0x001B1228
		public static bool IsDataSet(XmlSchema schema)
		{
			foreach (XmlSchemaObject xmlSchemaObject in schema.Items)
			{
				if (xmlSchemaObject is XmlSchemaElement)
				{
					XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)xmlSchemaObject;
					if (xmlSchemaElement.UnhandledAttributes != null)
					{
						foreach (XmlAttribute xmlAttribute in xmlSchemaElement.UnhandledAttributes)
						{
							if (xmlAttribute.LocalName == "IsDataSet" && xmlAttribute.NamespaceURI == "urn:schemas-microsoft-com:xml-msdata" && (xmlAttribute.Value == "True" || xmlAttribute.Value == "true" || xmlAttribute.Value == "1"))
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x001B2724 File Offset: 0x001B1324
		private void Merge(XmlSchema schema)
		{
			if (this.MergedSchemas[schema] != null)
			{
				return;
			}
			IList list = (IList)this.SchemaSet.Schemas(schema.TargetNamespace);
			if (list != null && list.Count > 0)
			{
				this.MergedSchemas.Add(schema, schema);
				this.Merge(list, schema);
				return;
			}
			this.Add(schema);
			this.MergedSchemas.Add(schema, schema);
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x001B2790 File Offset: 0x001B1390
		private void AddImport(IList schemas, string ns)
		{
			foreach (object obj in schemas)
			{
				XmlSchema xmlSchema = (XmlSchema)obj;
				bool flag = true;
				foreach (XmlSchemaObject xmlSchemaObject in xmlSchema.Includes)
				{
					XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
					if (xmlSchemaExternal is XmlSchemaImport && ((XmlSchemaImport)xmlSchemaExternal).Namespace == ns)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					XmlSchemaImport xmlSchemaImport = new XmlSchemaImport();
					xmlSchemaImport.Namespace = ns;
					xmlSchema.Includes.Add(xmlSchemaImport);
				}
			}
		}

		// Token: 0x06004093 RID: 16531 RVA: 0x001B2870 File Offset: 0x001B1470
		private void Merge(IList originals, XmlSchema schema)
		{
			foreach (object obj in originals)
			{
				XmlSchema xmlSchema = (XmlSchema)obj;
				if (schema == xmlSchema)
				{
					return;
				}
			}
			foreach (XmlSchemaObject xmlSchemaObject in schema.Includes)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)xmlSchemaObject;
				if (xmlSchemaExternal is XmlSchemaImport)
				{
					xmlSchemaExternal.SchemaLocation = null;
					if (xmlSchemaExternal.Schema != null)
					{
						this.Merge(xmlSchemaExternal.Schema);
					}
					else
					{
						this.AddImport(originals, ((XmlSchemaImport)xmlSchemaExternal).Namespace);
					}
				}
				else if (xmlSchemaExternal.Schema == null)
				{
					if (xmlSchemaExternal.SchemaLocation != null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlSchemaIncludeLocation, base.GetType().Name, xmlSchemaExternal.SchemaLocation));
					}
				}
				else
				{
					xmlSchemaExternal.SchemaLocation = null;
					this.Merge(originals, xmlSchemaExternal.Schema);
				}
			}
			bool[] array = new bool[schema.Items.Count];
			int num = 0;
			for (int i = 0; i < schema.Items.Count; i++)
			{
				XmlSchemaObject xmlSchemaObject2 = schema.Items[i];
				XmlSchemaObject xmlSchemaObject3 = this.Find(xmlSchemaObject2, originals);
				if (xmlSchemaObject3 != null)
				{
					if (!this.Cache.Match(xmlSchemaObject3, xmlSchemaObject2, this._shareTypes))
					{
						throw new InvalidOperationException(XmlSchemas.MergeFailedMessage(xmlSchemaObject2, xmlSchemaObject3, schema.TargetNamespace));
					}
					array[i] = true;
					num++;
				}
			}
			if (num != schema.Items.Count)
			{
				XmlSchema xmlSchema2 = (XmlSchema)originals[0];
				for (int j = 0; j < schema.Items.Count; j++)
				{
					if (!array[j])
					{
						xmlSchema2.Items.Add(schema.Items[j]);
					}
				}
				xmlSchema2.IsPreprocessed = false;
				XmlSchemas.Preprocess(xmlSchema2);
			}
		}

		// Token: 0x06004094 RID: 16532 RVA: 0x001B2A88 File Offset: 0x001B1688
		private static string ItemName(XmlSchemaObject o)
		{
			if (o is XmlSchemaNotation)
			{
				return ((XmlSchemaNotation)o).Name;
			}
			if (o is XmlSchemaGroup)
			{
				return ((XmlSchemaGroup)o).Name;
			}
			if (o is XmlSchemaElement)
			{
				return ((XmlSchemaElement)o).Name;
			}
			if (o is XmlSchemaType)
			{
				return ((XmlSchemaType)o).Name;
			}
			if (o is XmlSchemaAttributeGroup)
			{
				return ((XmlSchemaAttributeGroup)o).Name;
			}
			if (o is XmlSchemaAttribute)
			{
				return ((XmlSchemaAttribute)o).Name;
			}
			return null;
		}

		// Token: 0x06004095 RID: 16533 RVA: 0x001B2B10 File Offset: 0x001B1710
		internal static XmlQualifiedName GetParentName(XmlSchemaObject item)
		{
			while (item.Parent != null)
			{
				if (item.Parent is XmlSchemaType)
				{
					XmlSchemaType xmlSchemaType = (XmlSchemaType)item.Parent;
					if (xmlSchemaType.Name != null && xmlSchemaType.Name.Length != 0)
					{
						return xmlSchemaType.QualifiedName;
					}
				}
				item = item.Parent;
			}
			return XmlQualifiedName.Empty;
		}

		// Token: 0x06004096 RID: 16534 RVA: 0x001B2B6C File Offset: 0x001B176C
		[return: NotNullIfNotNull("o")]
		private static string GetSchemaItem(XmlSchemaObject o, string ns, string details)
		{
			if (o == null)
			{
				return null;
			}
			while (o.Parent != null && !(o.Parent is XmlSchema))
			{
				o = o.Parent;
			}
			if (ns == null || ns.Length == 0)
			{
				XmlSchemaObject xmlSchemaObject = o;
				while (xmlSchemaObject.Parent != null)
				{
					xmlSchemaObject = xmlSchemaObject.Parent;
				}
				if (xmlSchemaObject is XmlSchema)
				{
					ns = ((XmlSchema)xmlSchemaObject).TargetNamespace;
				}
			}
			string result;
			if (o is XmlSchemaNotation)
			{
				result = SR.Format(SR.XmlSchemaNamedItem, new object[]
				{
					ns,
					"notation",
					((XmlSchemaNotation)o).Name,
					details
				});
			}
			else if (o is XmlSchemaGroup)
			{
				result = SR.Format(SR.XmlSchemaNamedItem, new object[]
				{
					ns,
					"group",
					((XmlSchemaGroup)o).Name,
					details
				});
			}
			else if (o is XmlSchemaElement)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)o;
				if (xmlSchemaElement.Name == null || xmlSchemaElement.Name.Length == 0)
				{
					XmlQualifiedName parentName = XmlSchemas.GetParentName(o);
					result = SR.Format(SR.XmlSchemaElementReference, xmlSchemaElement.RefName.ToString(), parentName.Name, parentName.Namespace);
				}
				else
				{
					result = SR.Format(SR.XmlSchemaNamedItem, new object[]
					{
						ns,
						"element",
						xmlSchemaElement.Name,
						details
					});
				}
			}
			else if (o is XmlSchemaType)
			{
				string xmlSchemaNamedItem = SR.XmlSchemaNamedItem;
				object[] array = new object[4];
				array[0] = ns;
				array[1] = ((o.GetType() == typeof(XmlSchemaSimpleType)) ? "simpleType" : "complexType");
				array[2] = ((XmlSchemaType)o).Name;
				result = SR.Format(xmlSchemaNamedItem, array);
			}
			else if (o is XmlSchemaAttributeGroup)
			{
				result = SR.Format(SR.XmlSchemaNamedItem, new object[]
				{
					ns,
					"attributeGroup",
					((XmlSchemaAttributeGroup)o).Name,
					details
				});
			}
			else if (o is XmlSchemaAttribute)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)o;
				if (xmlSchemaAttribute.Name == null || xmlSchemaAttribute.Name.Length == 0)
				{
					XmlQualifiedName parentName2 = XmlSchemas.GetParentName(o);
					return SR.Format(SR.XmlSchemaAttributeReference, xmlSchemaAttribute.RefName.ToString(), parentName2.Name, parentName2.Namespace);
				}
				result = SR.Format(SR.XmlSchemaNamedItem, new object[]
				{
					ns,
					"attribute",
					xmlSchemaAttribute.Name,
					details
				});
			}
			else if (o is XmlSchemaContent)
			{
				XmlQualifiedName parentName3 = XmlSchemas.GetParentName(o);
				result = SR.Format(SR.XmlSchemaContentDef, parentName3.Name, parentName3.Namespace, null);
			}
			else if (o is XmlSchemaExternal)
			{
				string p = (o is XmlSchemaImport) ? "import" : ((o is XmlSchemaInclude) ? "include" : ((o is XmlSchemaRedefine) ? "redefine" : o.GetType().Name));
				result = SR.Format(SR.XmlSchemaItem, ns, p, details);
			}
			else if (o is XmlSchema)
			{
				result = SR.Format(SR.XmlSchema, ns, details);
			}
			else
			{
				result = SR.Format(SR.XmlSchemaNamedItem, new object[]
				{
					ns,
					o.GetType().Name,
					null,
					details
				});
			}
			return result;
		}

		// Token: 0x06004097 RID: 16535 RVA: 0x001B2EA0 File Offset: 0x001B1AA0
		private static string Dump(XmlSchemaObject o)
		{
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.OmitXmlDeclaration = true;
			xmlWriterSettings.Indent = true;
			XmlSerializer xmlSerializer = new XmlSerializer(o.GetType());
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			XmlWriter xmlWriter = XmlWriter.Create(stringWriter, xmlWriterSettings);
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			xmlSerializerNamespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
			xmlSerializer.Serialize(xmlWriter, o, xmlSerializerNamespaces);
			return stringWriter.ToString();
		}

		// Token: 0x06004098 RID: 16536 RVA: 0x001B2F08 File Offset: 0x001B1B08
		private static string MergeFailedMessage(XmlSchemaObject src, XmlSchemaObject dest, string ns)
		{
			string str = SR.Format(SR.XmlSerializableMergeItem, ns, XmlSchemas.GetSchemaItem(src, ns, null));
			str = str + "\r\n" + XmlSchemas.Dump(src);
			return str + "\r\n" + XmlSchemas.Dump(dest);
		}

		// Token: 0x06004099 RID: 16537 RVA: 0x001B2F50 File Offset: 0x001B1B50
		internal XmlSchemaObject Find(XmlSchemaObject o, IList originals)
		{
			string text = XmlSchemas.ItemName(o);
			if (text == null)
			{
				return null;
			}
			Type type = o.GetType();
			foreach (object obj in originals)
			{
				XmlSchema xmlSchema = (XmlSchema)obj;
				foreach (XmlSchemaObject xmlSchemaObject in xmlSchema.Items)
				{
					if (xmlSchemaObject.GetType() == type && text == XmlSchemas.ItemName(xmlSchemaObject))
					{
						return xmlSchemaObject;
					}
				}
			}
			return null;
		}

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x0600409A RID: 16538 RVA: 0x001B3020 File Offset: 0x001B1C20
		public bool IsCompiled
		{
			get
			{
				return this._isCompiled;
			}
		}

		// Token: 0x0600409B RID: 16539 RVA: 0x001B3028 File Offset: 0x001B1C28
		[NullableContext(2)]
		public void Compile(ValidationEventHandler handler, bool fullCompile)
		{
			if (this._isCompiled)
			{
				return;
			}
			foreach (object obj in this.delayedSchemas.Values)
			{
				XmlSchema schema = (XmlSchema)obj;
				this.Merge(schema);
			}
			this.delayedSchemas.Clear();
			if (fullCompile)
			{
				this._schemaSet = new XmlSchemaSet();
				this._schemaSet.XmlResolver = null;
				this._schemaSet.ValidationEventHandler += handler;
				foreach (object obj2 in this.References.Values)
				{
					XmlSchema schema2 = (XmlSchema)obj2;
					this._schemaSet.Add(schema2);
				}
				int num = this._schemaSet.Count;
				foreach (object obj3 in base.List)
				{
					XmlSchema schema3 = (XmlSchema)obj3;
					if (!this.SchemaSet.Contains(schema3))
					{
						this._schemaSet.Add(schema3);
						num++;
					}
				}
				if (!this.SchemaSet.Contains("http://www.w3.org/2001/XMLSchema"))
				{
					this.AddReference(XmlSchemas.XsdSchema);
					this._schemaSet.Add(XmlSchemas.XsdSchema);
					num++;
				}
				if (!this.SchemaSet.Contains("http://www.w3.org/XML/1998/namespace"))
				{
					this.AddReference(XmlSchemas.XmlSchema);
					this._schemaSet.Add(XmlSchemas.XmlSchema);
					num++;
				}
				this._schemaSet.Compile();
				this._schemaSet.ValidationEventHandler -= handler;
				this._isCompiled = (this._schemaSet.IsCompiled && num == this._schemaSet.Count);
				return;
			}
			try
			{
				XmlNameTable nameTable = new NameTable();
				Preprocessor preprocessor = new Preprocessor(nameTable, new SchemaNames(nameTable), null);
				preprocessor.XmlResolver = null;
				preprocessor.SchemaLocations = new Hashtable();
				preprocessor.ChameleonSchemas = new Hashtable();
				foreach (object obj4 in this.SchemaSet.Schemas())
				{
					XmlSchema xmlSchema = (XmlSchema)obj4;
					preprocessor.Execute(xmlSchema, xmlSchema.TargetNamespace, true);
				}
			}
			catch (XmlSchemaException ex)
			{
				throw XmlSchemas.CreateValidationException(ex, ex.Message);
			}
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x001B32E4 File Offset: 0x001B1EE4
		internal static Exception CreateValidationException(XmlSchemaException exception, string message)
		{
			XmlSchemaObject xmlSchemaObject = exception.SourceSchemaObject;
			if (exception.LineNumber == 0 && exception.LinePosition == 0)
			{
				throw new InvalidOperationException(XmlSchemas.GetSchemaItem(xmlSchemaObject, null, message), exception);
			}
			string text = null;
			if (xmlSchemaObject != null)
			{
				while (xmlSchemaObject.Parent != null)
				{
					xmlSchemaObject = xmlSchemaObject.Parent;
				}
				if (xmlSchemaObject is XmlSchema)
				{
					text = ((XmlSchema)xmlSchemaObject).TargetNamespace;
				}
			}
			throw new InvalidOperationException(SR.Format(SR.XmlSchemaSyntaxErrorDetails, new object[]
			{
				text,
				message,
				exception.LineNumber,
				exception.LinePosition
			}), exception);
		}

		// Token: 0x0600409D RID: 16541 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal static void IgnoreCompileErrors(object sender, ValidationEventArgs args)
		{
		}

		// Token: 0x17001002 RID: 4098
		// (get) Token: 0x0600409E RID: 16542 RVA: 0x001B337B File Offset: 0x001B1F7B
		internal static XmlSchema XsdSchema
		{
			get
			{
				if (XmlSchemas.s_xsd == null)
				{
					XmlSchemas.s_xsd = XmlSchemas.CreateFakeXsdSchema("http://www.w3.org/2001/XMLSchema", "schema");
				}
				return XmlSchemas.s_xsd;
			}
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x001B33A3 File Offset: 0x001B1FA3
		internal static XmlSchema XmlSchema
		{
			get
			{
				if (XmlSchemas.s_xml == null)
				{
					XmlSchemas.s_xml = XmlSchema.Read(new StringReader("<?xml version='1.0' encoding='UTF-8' ?>\r\n<xs:schema targetNamespace='http://www.w3.org/XML/1998/namespace' xmlns:xs='http://www.w3.org/2001/XMLSchema' xml:lang='en'>\r\n <xs:attribute name='lang' type='xs:language'/>\r\n <xs:attribute name='space'>\r\n  <xs:simpleType>\r\n   <xs:restriction base='xs:NCName'>\r\n    <xs:enumeration value='default'/>\r\n    <xs:enumeration value='preserve'/>\r\n   </xs:restriction>\r\n  </xs:simpleType>\r\n </xs:attribute>\r\n <xs:attribute name='base' type='xs:anyURI'/>\r\n <xs:attribute name='id' type='xs:ID' />\r\n <xs:attributeGroup name='specialAttrs'>\r\n  <xs:attribute ref='xml:base'/>\r\n  <xs:attribute ref='xml:lang'/>\r\n  <xs:attribute ref='xml:space'/>\r\n </xs:attributeGroup>\r\n</xs:schema>"), null);
				}
				return XmlSchemas.s_xml;
			}
		}

		// Token: 0x060040A0 RID: 16544 RVA: 0x001B33CC File Offset: 0x001B1FCC
		private static XmlSchema CreateFakeXsdSchema(string ns, string name)
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.TargetNamespace = ns;
			XmlSchemaElement xmlSchemaElement = new XmlSchemaElement();
			xmlSchemaElement.Name = name;
			XmlSchemaComplexType schemaType = new XmlSchemaComplexType();
			xmlSchemaElement.SchemaType = schemaType;
			xmlSchema.Items.Add(xmlSchemaElement);
			return xmlSchema;
		}

		// Token: 0x060040A1 RID: 16545 RVA: 0x001B340E File Offset: 0x001B200E
		internal void SetCache(SchemaObjectCache cache, bool shareTypes)
		{
			this._shareTypes = shareTypes;
			this._cache = cache;
			if (shareTypes)
			{
				cache.GenerateSchemaGraph(this);
			}
		}

		// Token: 0x060040A2 RID: 16546 RVA: 0x001B3428 File Offset: 0x001B2028
		internal bool IsReference(XmlSchemaObject type)
		{
			XmlSchemaObject xmlSchemaObject = type;
			while (xmlSchemaObject.Parent != null)
			{
				xmlSchemaObject = xmlSchemaObject.Parent;
			}
			return this.References.Contains(xmlSchemaObject);
		}

		// Token: 0x040022BC RID: 8892
		private XmlSchemaSet _schemaSet;

		// Token: 0x040022BD RID: 8893
		private Hashtable _references;

		// Token: 0x040022BE RID: 8894
		private SchemaObjectCache _cache;

		// Token: 0x040022BF RID: 8895
		private bool _shareTypes;

		// Token: 0x040022C0 RID: 8896
		private Hashtable _mergedSchemas;

		// Token: 0x040022C1 RID: 8897
		internal Hashtable delayedSchemas = new Hashtable();

		// Token: 0x040022C2 RID: 8898
		private bool _isCompiled;

		// Token: 0x040022C3 RID: 8899
		private static volatile XmlSchema s_xsd;

		// Token: 0x040022C4 RID: 8900
		private static volatile XmlSchema s_xml;
	}
}
