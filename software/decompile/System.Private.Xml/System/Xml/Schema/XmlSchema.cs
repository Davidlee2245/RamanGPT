using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200035A RID: 858
	[NullableContext(1)]
	[Nullable(0)]
	[XmlRoot("schema", Namespace = "http://www.w3.org/2001/XMLSchema")]
	public class XmlSchema : XmlSchemaObject
	{
		// Token: 0x06002297 RID: 8855 RVA: 0x00123F17 File Offset: 0x00122B17
		[NullableContext(2)]
		public static XmlSchema Read([Nullable(1)] TextReader reader, ValidationEventHandler validationEventHandler)
		{
			return XmlSchema.Read(new XmlTextReader(reader), validationEventHandler);
		}

		// Token: 0x06002298 RID: 8856 RVA: 0x00123F25 File Offset: 0x00122B25
		[NullableContext(2)]
		public static XmlSchema Read([Nullable(1)] Stream stream, ValidationEventHandler validationEventHandler)
		{
			return XmlSchema.Read(new XmlTextReader(stream), validationEventHandler);
		}

		// Token: 0x06002299 RID: 8857 RVA: 0x00123F34 File Offset: 0x00122B34
		[NullableContext(2)]
		public static XmlSchema Read([Nullable(1)] XmlReader reader, ValidationEventHandler validationEventHandler)
		{
			XmlNameTable nameTable = reader.NameTable;
			Parser parser = new Parser(SchemaType.XSD, nameTable, new SchemaNames(nameTable), validationEventHandler);
			try
			{
				parser.Parse(reader, null);
			}
			catch (XmlSchemaException ex)
			{
				if (validationEventHandler != null)
				{
					validationEventHandler(null, new ValidationEventArgs(ex));
					return null;
				}
				throw;
			}
			return parser.XmlSchema;
		}

		// Token: 0x0600229A RID: 8858 RVA: 0x00123F94 File Offset: 0x00122B94
		public void Write(Stream stream)
		{
			this.Write(stream, null);
		}

		// Token: 0x0600229B RID: 8859 RVA: 0x00123FA0 File Offset: 0x00122BA0
		public void Write(Stream stream, [Nullable(2)] XmlNamespaceManager namespaceManager)
		{
			this.Write(new XmlTextWriter(stream, null)
			{
				Formatting = Formatting.Indented
			}, namespaceManager);
		}

		// Token: 0x0600229C RID: 8860 RVA: 0x00123FC4 File Offset: 0x00122BC4
		public void Write(TextWriter writer)
		{
			this.Write(writer, null);
		}

		// Token: 0x0600229D RID: 8861 RVA: 0x00123FD0 File Offset: 0x00122BD0
		public void Write(TextWriter writer, [Nullable(2)] XmlNamespaceManager namespaceManager)
		{
			this.Write(new XmlTextWriter(writer)
			{
				Formatting = Formatting.Indented
			}, namespaceManager);
		}

		// Token: 0x0600229E RID: 8862 RVA: 0x00123FF3 File Offset: 0x00122BF3
		public void Write(XmlWriter writer)
		{
			this.Write(writer, null);
		}

		// Token: 0x0600229F RID: 8863 RVA: 0x00124000 File Offset: 0x00122C00
		public void Write(XmlWriter writer, [Nullable(2)] XmlNamespaceManager namespaceManager)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(XmlSchema));
			XmlSerializerNamespaces xmlSerializerNamespaces;
			if (namespaceManager != null)
			{
				xmlSerializerNamespaces = new XmlSerializerNamespaces();
				bool flag = false;
				if (base.Namespaces != null)
				{
					flag = (base.Namespaces.Namespaces.ContainsKey("xs") || base.Namespaces.Namespaces.ContainsValue("http://www.w3.org/2001/XMLSchema"));
				}
				if (!flag && namespaceManager.LookupPrefix("http://www.w3.org/2001/XMLSchema") == null && namespaceManager.LookupNamespace("xs") == null)
				{
					xmlSerializerNamespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				}
				using (IEnumerator enumerator = namespaceManager.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						string text = (string)obj;
						if (text != "xml" && text != "xmlns")
						{
							xmlSerializerNamespaces.Add(text, namespaceManager.LookupNamespace(text));
						}
					}
					goto IL_17B;
				}
			}
			if (base.Namespaces != null && base.Namespaces.Count > 0)
			{
				Dictionary<string, string> namespaces = base.Namespaces.Namespaces;
				if (!namespaces.ContainsKey("xs") && !namespaces.ContainsValue("http://www.w3.org/2001/XMLSchema"))
				{
					namespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				}
				xmlSerializerNamespaces = base.Namespaces;
			}
			else
			{
				xmlSerializerNamespaces = new XmlSerializerNamespaces();
				xmlSerializerNamespaces.Add("xs", "http://www.w3.org/2001/XMLSchema");
				if (this._targetNs != null && this._targetNs.Length != 0)
				{
					xmlSerializerNamespaces.Add("tns", this._targetNs);
				}
			}
			IL_17B:
			xmlSerializer.Serialize(writer, this, xmlSerializerNamespaces);
		}

		// Token: 0x060022A0 RID: 8864 RVA: 0x001241A4 File Offset: 0x00122DA4
		[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. https://go.microsoft.com/fwlink/?linkid=14202")]
		[NullableContext(2)]
		public void Compile(ValidationEventHandler validationEventHandler)
		{
			this.CompileSchema(null, null, new SchemaInfo
			{
				SchemaType = SchemaType.XSD
			}, null, validationEventHandler, this.NameTable, false);
		}

		// Token: 0x060022A1 RID: 8865 RVA: 0x001241D4 File Offset: 0x00122DD4
		[NullableContext(2)]
		[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. https://go.microsoft.com/fwlink/?linkid=14202")]
		public void Compile(ValidationEventHandler validationEventHandler, XmlResolver resolver)
		{
			this.CompileSchema(null, resolver, new SchemaInfo
			{
				SchemaType = SchemaType.XSD
			}, null, validationEventHandler, this.NameTable, false);
		}

		// Token: 0x060022A2 RID: 8866 RVA: 0x00124204 File Offset: 0x00122E04
		internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel)
		{
			bool result;
			lock (this)
			{
				if (!new SchemaCollectionPreprocessor(nameTable, null, validationEventHandler)
				{
					XmlResolver = resolver
				}.Execute(this, ns, true, xsc))
				{
					result = false;
				}
				else
				{
					SchemaCollectionCompiler schemaCollectionCompiler = new SchemaCollectionCompiler(nameTable, validationEventHandler);
					this._isCompiled = schemaCollectionCompiler.Execute(this, schemaInfo, CompileContentModel);
					this.SetIsCompiled(this._isCompiled);
					result = this._isCompiled;
				}
			}
			return result;
		}

		// Token: 0x060022A3 RID: 8867 RVA: 0x00124290 File Offset: 0x00122E90
		internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
			Compiler compiler = new Compiler(nameTable, eventHandler, null, compilationSettings);
			compiler.Prepare(this, true);
			this._isCompiledBySet = compiler.Compile();
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x001242BB File Offset: 0x00122EBB
		// (set) Token: 0x060022A5 RID: 8869 RVA: 0x001242C3 File Offset: 0x00122EC3
		[XmlAttribute("attributeFormDefault")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm AttributeFormDefault
		{
			get
			{
				return this._attributeFormDefault;
			}
			set
			{
				this._attributeFormDefault = value;
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x001242CC File Offset: 0x00122ECC
		// (set) Token: 0x060022A7 RID: 8871 RVA: 0x001242D4 File Offset: 0x00122ED4
		[XmlAttribute("blockDefault")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod BlockDefault
		{
			get
			{
				return this._blockDefault;
			}
			set
			{
				this._blockDefault = value;
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x001242DD File Offset: 0x00122EDD
		// (set) Token: 0x060022A9 RID: 8873 RVA: 0x001242E5 File Offset: 0x00122EE5
		[XmlAttribute("finalDefault")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod FinalDefault
		{
			get
			{
				return this._finalDefault;
			}
			set
			{
				this._finalDefault = value;
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x001242EE File Offset: 0x00122EEE
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x001242F6 File Offset: 0x00122EF6
		[XmlAttribute("elementFormDefault")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm ElementFormDefault
		{
			get
			{
				return this._elementFormDefault;
			}
			set
			{
				this._elementFormDefault = value;
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x001242FF File Offset: 0x00122EFF
		// (set) Token: 0x060022AD RID: 8877 RVA: 0x00124307 File Offset: 0x00122F07
		[Nullable(2)]
		[XmlAttribute("targetNamespace", DataType = "anyURI")]
		public string TargetNamespace
		{
			[NullableContext(2)]
			get
			{
				return this._targetNs;
			}
			[NullableContext(2)]
			set
			{
				this._targetNs = value;
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x00124310 File Offset: 0x00122F10
		// (set) Token: 0x060022AF RID: 8879 RVA: 0x00124318 File Offset: 0x00122F18
		[XmlAttribute("version", DataType = "token")]
		[Nullable(2)]
		public string Version
		{
			[NullableContext(2)]
			get
			{
				return this._version;
			}
			[NullableContext(2)]
			set
			{
				this._version = value;
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x00124321 File Offset: 0x00122F21
		[XmlElement("import", typeof(XmlSchemaImport))]
		[XmlElement("include", typeof(XmlSchemaInclude))]
		[XmlElement("redefine", typeof(XmlSchemaRedefine))]
		public XmlSchemaObjectCollection Includes
		{
			get
			{
				return this._includes;
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060022B1 RID: 8881 RVA: 0x00124329 File Offset: 0x00122F29
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		[XmlElement("group", typeof(XmlSchemaGroup))]
		[XmlElement("notation", typeof(XmlSchemaNotation))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this._items;
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060022B2 RID: 8882 RVA: 0x00124331 File Offset: 0x00122F31
		[XmlIgnore]
		public bool IsCompiled
		{
			get
			{
				return this._isCompiled || this._isCompiledBySet;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x00124343 File Offset: 0x00122F43
		// (set) Token: 0x060022B4 RID: 8884 RVA: 0x0012434B File Offset: 0x00122F4B
		[XmlIgnore]
		internal bool IsCompiledBySet
		{
			get
			{
				return this._isCompiledBySet;
			}
			set
			{
				this._isCompiledBySet = value;
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060022B5 RID: 8885 RVA: 0x00124354 File Offset: 0x00122F54
		// (set) Token: 0x060022B6 RID: 8886 RVA: 0x0012435C File Offset: 0x00122F5C
		[XmlIgnore]
		internal bool IsPreprocessed
		{
			get
			{
				return this._isPreprocessed;
			}
			set
			{
				this._isPreprocessed = value;
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060022B7 RID: 8887 RVA: 0x00124365 File Offset: 0x00122F65
		// (set) Token: 0x060022B8 RID: 8888 RVA: 0x0012436D File Offset: 0x00122F6D
		[XmlIgnore]
		internal bool IsRedefined
		{
			get
			{
				return this._isRedefined;
			}
			set
			{
				this._isRedefined = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060022B9 RID: 8889 RVA: 0x00124376 File Offset: 0x00122F76
		[XmlIgnore]
		public XmlSchemaObjectTable Attributes
		{
			get
			{
				if (this._attributes == null)
				{
					this._attributes = new XmlSchemaObjectTable();
				}
				return this._attributes;
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060022BA RID: 8890 RVA: 0x00124391 File Offset: 0x00122F91
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			get
			{
				if (this._attributeGroups == null)
				{
					this._attributeGroups = new XmlSchemaObjectTable();
				}
				return this._attributeGroups;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060022BB RID: 8891 RVA: 0x001243AC File Offset: 0x00122FAC
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			get
			{
				if (this._types == null)
				{
					this._types = new XmlSchemaObjectTable();
				}
				return this._types;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060022BC RID: 8892 RVA: 0x001243C7 File Offset: 0x00122FC7
		[XmlIgnore]
		public XmlSchemaObjectTable Elements
		{
			get
			{
				if (this._elements == null)
				{
					this._elements = new XmlSchemaObjectTable();
				}
				return this._elements;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060022BD RID: 8893 RVA: 0x001243E2 File Offset: 0x00122FE2
		// (set) Token: 0x060022BE RID: 8894 RVA: 0x001243EA File Offset: 0x00122FEA
		[Nullable(2)]
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			[NullableContext(2)]
			get
			{
				return this._id;
			}
			[NullableContext(2)]
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x001243F3 File Offset: 0x00122FF3
		// (set) Token: 0x060022C0 RID: 8896 RVA: 0x001243FB File Offset: 0x00122FFB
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

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060022C1 RID: 8897 RVA: 0x00124404 File Offset: 0x00123004
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			get
			{
				return this._groups;
			}
		}

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060022C2 RID: 8898 RVA: 0x0012440C File Offset: 0x0012300C
		[XmlIgnore]
		public XmlSchemaObjectTable Notations
		{
			get
			{
				return this._notations;
			}
		}

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060022C3 RID: 8899 RVA: 0x00124414 File Offset: 0x00123014
		[XmlIgnore]
		internal XmlSchemaObjectTable IdentityConstraints
		{
			get
			{
				return this._identityConstraints;
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060022C4 RID: 8900 RVA: 0x0012441C File Offset: 0x0012301C
		// (set) Token: 0x060022C5 RID: 8901 RVA: 0x00124424 File Offset: 0x00123024
		[Nullable(2)]
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this._baseUri;
			}
			set
			{
				this._baseUri = value;
			}
		}

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x0012442D File Offset: 0x0012302D
		[XmlIgnore]
		internal int SchemaId
		{
			get
			{
				if (this._schemaId == -1)
				{
					this._schemaId = Interlocked.Increment(ref XmlSchema.s_globalIdCounter);
				}
				return this._schemaId;
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x0012444E File Offset: 0x0012304E
		// (set) Token: 0x060022C8 RID: 8904 RVA: 0x00124456 File Offset: 0x00123056
		[XmlIgnore]
		internal bool IsChameleon
		{
			get
			{
				return this._isChameleon;
			}
			set
			{
				this._isChameleon = value;
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x060022C9 RID: 8905 RVA: 0x0012445F File Offset: 0x0012305F
		[XmlIgnore]
		internal Hashtable Ids
		{
			get
			{
				return this._ids;
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x060022CA RID: 8906 RVA: 0x00124467 File Offset: 0x00123067
		[XmlIgnore]
		internal XmlDocument Document
		{
			get
			{
				if (this._document == null)
				{
					this._document = new XmlDocument();
				}
				return this._document;
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x060022CB RID: 8907 RVA: 0x00124482 File Offset: 0x00123082
		// (set) Token: 0x060022CC RID: 8908 RVA: 0x0012448A File Offset: 0x0012308A
		[XmlIgnore]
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

		// Token: 0x060022CD RID: 8909 RVA: 0x00124494 File Offset: 0x00123094
		internal new XmlSchema Clone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema._attributeFormDefault = this._attributeFormDefault;
			xmlSchema._elementFormDefault = this._elementFormDefault;
			xmlSchema._blockDefault = this._blockDefault;
			xmlSchema._finalDefault = this._finalDefault;
			xmlSchema._targetNs = this._targetNs;
			xmlSchema._version = this._version;
			xmlSchema._includes = this._includes;
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema._items = this._items;
			xmlSchema.BaseUri = this.BaseUri;
			SchemaCollectionCompiler.Cleanup(xmlSchema);
			return xmlSchema;
		}

		// Token: 0x060022CE RID: 8910 RVA: 0x00124528 File Offset: 0x00123128
		internal XmlSchema DeepClone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema._attributeFormDefault = this._attributeFormDefault;
			xmlSchema._elementFormDefault = this._elementFormDefault;
			xmlSchema._blockDefault = this._blockDefault;
			xmlSchema._finalDefault = this._finalDefault;
			xmlSchema._targetNs = this._targetNs;
			xmlSchema._version = this._version;
			xmlSchema._isPreprocessed = this._isPreprocessed;
			for (int i = 0; i < this._items.Count; i++)
			{
				XmlSchemaComplexType xmlSchemaComplexType;
				XmlSchemaObject item;
				XmlSchemaElement xmlSchemaElement;
				XmlSchemaGroup xmlSchemaGroup;
				if ((xmlSchemaComplexType = (this._items[i] as XmlSchemaComplexType)) != null)
				{
					item = xmlSchemaComplexType.Clone(this);
				}
				else if ((xmlSchemaElement = (this._items[i] as XmlSchemaElement)) != null)
				{
					item = xmlSchemaElement.Clone(this);
				}
				else if ((xmlSchemaGroup = (this._items[i] as XmlSchemaGroup)) != null)
				{
					item = xmlSchemaGroup.Clone(this);
				}
				else
				{
					item = this._items[i].Clone();
				}
				xmlSchema.Items.Add(item);
			}
			for (int j = 0; j < this._includes.Count; j++)
			{
				XmlSchemaExternal item2 = (XmlSchemaExternal)this._includes[j].Clone();
				xmlSchema.Includes.Add(item2);
			}
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema.BaseUri = this.BaseUri;
			return xmlSchema;
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x060022CF RID: 8911 RVA: 0x00124685 File Offset: 0x00123285
		// (set) Token: 0x060022D0 RID: 8912 RVA: 0x0012468D File Offset: 0x0012328D
		[XmlIgnore]
		[Nullable(2)]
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

		// Token: 0x060022D1 RID: 8913 RVA: 0x00124696 File Offset: 0x00123296
		internal void SetIsCompiled(bool isCompiled)
		{
			this._isCompiled = isCompiled;
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x001243FB File Offset: 0x00122FFB
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this._moreAttributes = moreAttributes;
		}

		// Token: 0x060022D3 RID: 8915 RVA: 0x0012469F File Offset: 0x0012329F
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this._items.Add(annotation);
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x060022D4 RID: 8916 RVA: 0x001246AE File Offset: 0x001232AE
		internal XmlNameTable NameTable
		{
			get
			{
				if (this._nameTable == null)
				{
					this._nameTable = new NameTable();
				}
				return this._nameTable;
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x001246C9 File Offset: 0x001232C9
		internal ArrayList ImportedSchemas
		{
			get
			{
				if (this._importedSchemas == null)
				{
					this._importedSchemas = new ArrayList();
				}
				return this._importedSchemas;
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x060022D6 RID: 8918 RVA: 0x001246E4 File Offset: 0x001232E4
		internal ArrayList ImportedNamespaces
		{
			get
			{
				if (this._importedNamespaces == null)
				{
					this._importedNamespaces = new ArrayList();
				}
				return this._importedNamespaces;
			}
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x00124700 File Offset: 0x00123300
		internal void GetExternalSchemasList(IList extList, XmlSchema schema)
		{
			if (extList.Contains(schema))
			{
				return;
			}
			extList.Add(schema);
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if (xmlSchemaExternal.Schema != null)
				{
					this.GetExternalSchemasList(extList, xmlSchemaExternal.Schema);
				}
			}
		}

		// Token: 0x0400133F RID: 4927
		public const string Namespace = "http://www.w3.org/2001/XMLSchema";

		// Token: 0x04001340 RID: 4928
		public const string InstanceNamespace = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x04001341 RID: 4929
		private XmlSchemaForm _attributeFormDefault;

		// Token: 0x04001342 RID: 4930
		private XmlSchemaForm _elementFormDefault;

		// Token: 0x04001343 RID: 4931
		private XmlSchemaDerivationMethod _blockDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x04001344 RID: 4932
		private XmlSchemaDerivationMethod _finalDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x04001345 RID: 4933
		private string _targetNs;

		// Token: 0x04001346 RID: 4934
		private string _version;

		// Token: 0x04001347 RID: 4935
		private XmlSchemaObjectCollection _includes = new XmlSchemaObjectCollection();

		// Token: 0x04001348 RID: 4936
		private XmlSchemaObjectCollection _items = new XmlSchemaObjectCollection();

		// Token: 0x04001349 RID: 4937
		private string _id;

		// Token: 0x0400134A RID: 4938
		private XmlAttribute[] _moreAttributes;

		// Token: 0x0400134B RID: 4939
		private bool _isCompiled;

		// Token: 0x0400134C RID: 4940
		private bool _isCompiledBySet;

		// Token: 0x0400134D RID: 4941
		private bool _isPreprocessed;

		// Token: 0x0400134E RID: 4942
		private bool _isRedefined;

		// Token: 0x0400134F RID: 4943
		private int _errorCount;

		// Token: 0x04001350 RID: 4944
		private XmlSchemaObjectTable _attributes;

		// Token: 0x04001351 RID: 4945
		private XmlSchemaObjectTable _attributeGroups = new XmlSchemaObjectTable();

		// Token: 0x04001352 RID: 4946
		private XmlSchemaObjectTable _elements = new XmlSchemaObjectTable();

		// Token: 0x04001353 RID: 4947
		private XmlSchemaObjectTable _types = new XmlSchemaObjectTable();

		// Token: 0x04001354 RID: 4948
		private readonly XmlSchemaObjectTable _groups = new XmlSchemaObjectTable();

		// Token: 0x04001355 RID: 4949
		private readonly XmlSchemaObjectTable _notations = new XmlSchemaObjectTable();

		// Token: 0x04001356 RID: 4950
		private readonly XmlSchemaObjectTable _identityConstraints = new XmlSchemaObjectTable();

		// Token: 0x04001357 RID: 4951
		private static int s_globalIdCounter = -1;

		// Token: 0x04001358 RID: 4952
		private ArrayList _importedSchemas;

		// Token: 0x04001359 RID: 4953
		private ArrayList _importedNamespaces;

		// Token: 0x0400135A RID: 4954
		private int _schemaId = -1;

		// Token: 0x0400135B RID: 4955
		private Uri _baseUri;

		// Token: 0x0400135C RID: 4956
		private bool _isChameleon;

		// Token: 0x0400135D RID: 4957
		private readonly Hashtable _ids = new Hashtable();

		// Token: 0x0400135E RID: 4958
		private XmlDocument _document;

		// Token: 0x0400135F RID: 4959
		private XmlNameTable _nameTable;
	}
}
