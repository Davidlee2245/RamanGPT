using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Xml.Schema
{
	// Token: 0x020003A1 RID: 929
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlSchemaSet
	{
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x00127D54 File Offset: 0x00126954
		internal object InternalSyncObject
		{
			get
			{
				if (this._internalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange<object>(ref this._internalSyncObject, value, null);
				}
				return this._internalSyncObject;
			}
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x00127D83 File Offset: 0x00126983
		public XmlSchemaSet() : this(new NameTable())
		{
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x00127D90 File Offset: 0x00126990
		public XmlSchemaSet(XmlNameTable nameTable)
		{
			if (nameTable == null)
			{
				throw new ArgumentNullException("nameTable");
			}
			this._nameTable = nameTable;
			this._schemas = new SortedList();
			this._schemaLocations = new Hashtable();
			this._chameleonSchemas = new Hashtable();
			this._targetNamespaces = new Hashtable();
			this._internalEventHandler = new ValidationEventHandler(this.InternalValidationCallback);
			this._eventHandler = this._internalEventHandler;
			this._readerSettings = new XmlReaderSettings();
			if (this._readerSettings.GetXmlResolver() == null)
			{
				this._readerSettings.XmlResolver = new XmlUrlResolver();
				this._readerSettings.IsXmlResolverSet = false;
			}
			this._readerSettings.NameTable = nameTable;
			this._readerSettings.DtdProcessing = DtdProcessing.Prohibit;
			this._compilationSettings = new XmlSchemaCompilationSettings();
			this._cachedCompiledInfo = new SchemaInfo();
			this._compileAll = true;
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x0600251C RID: 9500 RVA: 0x00127E6B File Offset: 0x00126A6B
		public XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600251D RID: 9501 RVA: 0x00127E74 File Offset: 0x00126A74
		// (remove) Token: 0x0600251E RID: 9502 RVA: 0x00127EC8 File Offset: 0x00126AC8
		public event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Remove(this._eventHandler, this._internalEventHandler);
				this._eventHandler = (ValidationEventHandler)Delegate.Combine(this._eventHandler, value);
				if (this._eventHandler == null)
				{
					this._eventHandler = this._internalEventHandler;
				}
			}
			remove
			{
				this._eventHandler = (ValidationEventHandler)Delegate.Remove(this._eventHandler, value);
				if (this._eventHandler == null)
				{
					this._eventHandler = this._internalEventHandler;
				}
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600251F RID: 9503 RVA: 0x00127EF5 File Offset: 0x00126AF5
		public bool IsCompiled
		{
			get
			{
				return this._isCompiled;
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (set) Token: 0x06002520 RID: 9504 RVA: 0x00127EFD File Offset: 0x00126AFD
		[Nullable(2)]
		public XmlResolver XmlResolver
		{
			[NullableContext(2)]
			set
			{
				this._readerSettings.XmlResolver = value;
			}
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002521 RID: 9505 RVA: 0x00127F0B File Offset: 0x00126B0B
		// (set) Token: 0x06002522 RID: 9506 RVA: 0x00127F13 File Offset: 0x00126B13
		public XmlSchemaCompilationSettings CompilationSettings
		{
			get
			{
				return this._compilationSettings;
			}
			set
			{
				this._compilationSettings = value;
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002523 RID: 9507 RVA: 0x00127F1C File Offset: 0x00126B1C
		public int Count
		{
			get
			{
				return this._schemas.Count;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002524 RID: 9508 RVA: 0x00127F29 File Offset: 0x00126B29
		public XmlSchemaObjectTable GlobalElements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new XmlSchemaObjectTable();
				}
				return this.elements;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002525 RID: 9509 RVA: 0x00127F44 File Offset: 0x00126B44
		public XmlSchemaObjectTable GlobalAttributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new XmlSchemaObjectTable();
				}
				return this.attributes;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002526 RID: 9510 RVA: 0x00127F5F File Offset: 0x00126B5F
		public XmlSchemaObjectTable GlobalTypes
		{
			get
			{
				if (this.schemaTypes == null)
				{
					this.schemaTypes = new XmlSchemaObjectTable();
				}
				return this.schemaTypes;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002527 RID: 9511 RVA: 0x00127F7A File Offset: 0x00126B7A
		internal XmlSchemaObjectTable SubstitutionGroups
		{
			get
			{
				if (this.substitutionGroups == null)
				{
					this.substitutionGroups = new XmlSchemaObjectTable();
				}
				return this.substitutionGroups;
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x06002528 RID: 9512 RVA: 0x00127F95 File Offset: 0x00126B95
		internal Hashtable SchemaLocations
		{
			get
			{
				return this._schemaLocations;
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x06002529 RID: 9513 RVA: 0x00127F9D File Offset: 0x00126B9D
		internal XmlSchemaObjectTable TypeExtensions
		{
			get
			{
				if (this._typeExtensions == null)
				{
					this._typeExtensions = new XmlSchemaObjectTable();
				}
				return this._typeExtensions;
			}
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x00127FB8 File Offset: 0x00126BB8
		[NullableContext(2)]
		public XmlSchema Add(string targetNamespace, [Nullable(1)] string schemaUri)
		{
			if (schemaUri == null || schemaUri.Length == 0)
			{
				throw new ArgumentNullException("schemaUri");
			}
			if (targetNamespace != null)
			{
				targetNamespace = XmlComplianceUtil.CDataNormalize(targetNamespace);
			}
			XmlSchema result = null;
			object internalSyncObject = this.InternalSyncObject;
			lock (internalSyncObject)
			{
				XmlResolver xmlResolver = this._readerSettings.GetXmlResolver();
				if (xmlResolver == null)
				{
					xmlResolver = new XmlUrlResolver();
				}
				Uri schemaUri2 = xmlResolver.ResolveUri(null, schemaUri);
				if (this.IsSchemaLoaded(schemaUri2, targetNamespace, out result))
				{
					return result;
				}
				XmlReader xmlReader = XmlReader.Create(schemaUri, this._readerSettings);
				try
				{
					result = this.Add(targetNamespace, this.ParseSchema(targetNamespace, xmlReader));
					while (xmlReader.Read())
					{
					}
				}
				finally
				{
					xmlReader.Close();
				}
			}
			return result;
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x00128088 File Offset: 0x00126C88
		[NullableContext(2)]
		public XmlSchema Add(string targetNamespace, [Nullable(1)] XmlReader schemaDocument)
		{
			if (schemaDocument == null)
			{
				throw new ArgumentNullException("schemaDocument");
			}
			if (targetNamespace != null)
			{
				targetNamespace = XmlComplianceUtil.CDataNormalize(targetNamespace);
			}
			object internalSyncObject = this.InternalSyncObject;
			XmlSchema result;
			lock (internalSyncObject)
			{
				XmlSchema xmlSchema = null;
				Uri schemaUri = new Uri(schemaDocument.BaseURI, UriKind.RelativeOrAbsolute);
				if (this.IsSchemaLoaded(schemaUri, targetNamespace, out xmlSchema))
				{
					result = xmlSchema;
				}
				else
				{
					DtdProcessing dtdProcessing = this._readerSettings.DtdProcessing;
					this.SetDtdProcessing(schemaDocument);
					xmlSchema = this.Add(targetNamespace, this.ParseSchema(targetNamespace, schemaDocument));
					this._readerSettings.DtdProcessing = dtdProcessing;
					result = xmlSchema;
				}
			}
			return result;
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x00128134 File Offset: 0x00126D34
		public void Add(XmlSchemaSet schemas)
		{
			if (schemas == null)
			{
				throw new ArgumentNullException("schemas");
			}
			if (this == schemas)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			try
			{
				SpinWait spinWait = default(SpinWait);
				for (;;)
				{
					Monitor.TryEnter(this.InternalSyncObject, ref flag);
					if (flag)
					{
						Monitor.TryEnter(schemas.InternalSyncObject, ref flag2);
						if (flag2)
						{
							break;
						}
						Monitor.Exit(this.InternalSyncObject);
						flag = false;
						spinWait.SpinOnce();
					}
				}
				if (schemas.IsCompiled)
				{
					this.CopyFromCompiledSet(schemas);
				}
				else
				{
					bool flag3 = false;
					foreach (object obj in schemas.SortedSchemas.Values)
					{
						XmlSchema xmlSchema = (XmlSchema)obj;
						string text = xmlSchema.TargetNamespace;
						if (text == null)
						{
							text = string.Empty;
						}
						if (!this._schemas.ContainsKey(xmlSchema.SchemaId) && this.FindSchemaByNSAndUrl(xmlSchema.BaseUri, text, null) == null && this.Add(xmlSchema.TargetNamespace, xmlSchema) == null)
						{
							flag3 = true;
							break;
						}
					}
					if (flag3)
					{
						foreach (object obj2 in schemas.SortedSchemas.Values)
						{
							XmlSchema xmlSchema2 = (XmlSchema)obj2;
							this._schemas.Remove(xmlSchema2.SchemaId);
							this._schemaLocations.Remove(xmlSchema2.BaseUri);
						}
					}
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(this.InternalSyncObject);
				}
				if (flag2)
				{
					Monitor.Exit(schemas.InternalSyncObject);
				}
			}
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x00128324 File Offset: 0x00126F24
		[return: Nullable(2)]
		public XmlSchema Add(XmlSchema schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			object internalSyncObject = this.InternalSyncObject;
			XmlSchema result;
			lock (internalSyncObject)
			{
				if (this._schemas.ContainsKey(schema.SchemaId))
				{
					result = schema;
				}
				else
				{
					result = this.Add(schema.TargetNamespace, schema);
				}
			}
			return result;
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x00128398 File Offset: 0x00126F98
		[return: Nullable(2)]
		public XmlSchema Remove(XmlSchema schema)
		{
			return this.Remove(schema, true);
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x001283A4 File Offset: 0x00126FA4
		public bool RemoveRecursive(XmlSchema schemaToRemove)
		{
			if (schemaToRemove == null)
			{
				throw new ArgumentNullException("schemaToRemove");
			}
			if (!this._schemas.ContainsKey(schemaToRemove.SchemaId))
			{
				return false;
			}
			object internalSyncObject = this.InternalSyncObject;
			lock (internalSyncObject)
			{
				if (this._schemas.ContainsKey(schemaToRemove.SchemaId))
				{
					Hashtable hashtable = new Hashtable();
					hashtable.Add(this.GetTargetNamespace(schemaToRemove), schemaToRemove);
					for (int i = 0; i < schemaToRemove.ImportedNamespaces.Count; i++)
					{
						string text = (string)schemaToRemove.ImportedNamespaces[i];
						if (hashtable[text] == null)
						{
							hashtable.Add(text, text);
						}
					}
					ArrayList arrayList = new ArrayList();
					for (int j = 0; j < this._schemas.Count; j++)
					{
						XmlSchema xmlSchema = (XmlSchema)this._schemas.GetByIndex(j);
						if (xmlSchema != schemaToRemove && !schemaToRemove.ImportedSchemas.Contains(xmlSchema))
						{
							arrayList.Add(xmlSchema);
						}
					}
					for (int k = 0; k < arrayList.Count; k++)
					{
						XmlSchema xmlSchema = (XmlSchema)arrayList[k];
						if (xmlSchema.ImportedNamespaces.Count > 0)
						{
							foreach (object obj in hashtable.Keys)
							{
								string item = (string)obj;
								if (xmlSchema.ImportedNamespaces.Contains(item))
								{
									this.SendValidationEvent(new XmlSchemaException(SR.Sch_SchemaNotRemoved, string.Empty), XmlSeverityType.Warning);
									return false;
								}
							}
						}
					}
					this.Remove(schemaToRemove, true);
					for (int l = 0; l < schemaToRemove.ImportedSchemas.Count; l++)
					{
						XmlSchema schema = (XmlSchema)schemaToRemove.ImportedSchemas[l];
						this.Remove(schema, true);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x001285E0 File Offset: 0x001271E0
		[NullableContext(2)]
		public bool Contains(string targetNamespace)
		{
			if (targetNamespace == null)
			{
				targetNamespace = string.Empty;
			}
			return this._targetNamespaces[targetNamespace] != null;
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x001285FB File Offset: 0x001271FB
		public bool Contains(XmlSchema schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			return this._schemas.ContainsValue(schema);
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x00128618 File Offset: 0x00127218
		public void Compile()
		{
			if (this._isCompiled)
			{
				return;
			}
			if (this._schemas.Count == 0)
			{
				this.ClearTables();
				this._cachedCompiledInfo = new SchemaInfo();
				this._isCompiled = true;
				this._compileAll = false;
				return;
			}
			object internalSyncObject = this.InternalSyncObject;
			lock (internalSyncObject)
			{
				if (!this._isCompiled)
				{
					Compiler compiler = new Compiler(this._nameTable, this._eventHandler, this._schemaForSchema, this._compilationSettings);
					SchemaInfo schemaInfo = new SchemaInfo();
					int i = 0;
					if (!this._compileAll)
					{
						compiler.ImportAllCompiledSchemas(this);
					}
					try
					{
						XmlSchema buildInSchema = Preprocessor.GetBuildInSchema();
						i = 0;
						while (i < this._schemas.Count)
						{
							XmlSchema xmlSchema = (XmlSchema)this._schemas.GetByIndex(i);
							Monitor.Enter(xmlSchema);
							if (!xmlSchema.IsPreprocessed)
							{
								this.SendValidationEvent(new XmlSchemaException(SR.Sch_SchemaNotPreprocessed, string.Empty), XmlSeverityType.Error);
								this._isCompiled = false;
								return;
							}
							if (!xmlSchema.IsCompiledBySet)
							{
								goto IL_FD;
							}
							if (this._compileAll)
							{
								if (xmlSchema != buildInSchema)
								{
									goto IL_FD;
								}
								compiler.Prepare(xmlSchema, false);
							}
							IL_106:
							i++;
							continue;
							IL_FD:
							compiler.Prepare(xmlSchema, true);
							goto IL_106;
						}
						this._isCompiled = compiler.Execute(this, schemaInfo);
						if (this._isCompiled)
						{
							if (!this._compileAll)
							{
								schemaInfo.Add(this._cachedCompiledInfo, this._eventHandler);
							}
							this._compileAll = false;
							this._cachedCompiledInfo = schemaInfo;
						}
					}
					finally
					{
						if (i == this._schemas.Count)
						{
							i--;
						}
						for (int j = i; j >= 0; j--)
						{
							XmlSchema xmlSchema2 = (XmlSchema)this._schemas.GetByIndex(j);
							if (xmlSchema2 == Preprocessor.GetBuildInSchema())
							{
								Monitor.Exit(xmlSchema2);
							}
							else
							{
								xmlSchema2.IsCompiledBySet = this._isCompiled;
								Monitor.Exit(xmlSchema2);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x00128828 File Offset: 0x00127428
		public XmlSchema Reprocess(XmlSchema schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			if (!this._schemas.ContainsKey(schema.SchemaId))
			{
				throw new ArgumentException(SR.Sch_SchemaDoesNotExist, "schema");
			}
			XmlSchema xmlSchema = schema;
			object internalSyncObject = this.InternalSyncObject;
			XmlSchema result;
			lock (internalSyncObject)
			{
				this.RemoveSchemaFromGlobalTables(schema);
				this.RemoveSchemaFromCaches(schema);
				if (schema.BaseUri != null)
				{
					this._schemaLocations.Remove(schema.BaseUri);
				}
				string targetNamespace = this.GetTargetNamespace(schema);
				if (this.Schemas(targetNamespace).Count == 0)
				{
					this._targetNamespaces.Remove(targetNamespace);
				}
				this._isCompiled = false;
				this._compileAll = true;
				if (schema.ErrorCount != 0)
				{
					result = xmlSchema;
				}
				else if (this.PreprocessSchema(ref schema, schema.TargetNamespace))
				{
					if (this._targetNamespaces[targetNamespace] == null)
					{
						this._targetNamespaces.Add(targetNamespace, targetNamespace);
					}
					if (this._schemaForSchema == null && targetNamespace == "http://www.w3.org/2001/XMLSchema" && schema.SchemaTypes[DatatypeImplementation.QnAnyType] != null)
					{
						this._schemaForSchema = schema;
					}
					for (int i = 0; i < schema.ImportedSchemas.Count; i++)
					{
						XmlSchema xmlSchema2 = (XmlSchema)schema.ImportedSchemas[i];
						if (!this._schemas.ContainsKey(xmlSchema2.SchemaId))
						{
							this._schemas.Add(xmlSchema2.SchemaId, xmlSchema2);
						}
						targetNamespace = this.GetTargetNamespace(xmlSchema2);
						if (this._targetNamespaces[targetNamespace] == null)
						{
							this._targetNamespaces.Add(targetNamespace, targetNamespace);
						}
						if (this._schemaForSchema == null && targetNamespace == "http://www.w3.org/2001/XMLSchema" && schema.SchemaTypes[DatatypeImplementation.QnAnyType] != null)
						{
							this._schemaForSchema = schema;
						}
					}
					result = schema;
				}
				else
				{
					result = xmlSchema;
				}
			}
			return result;
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x00128A34 File Offset: 0x00127634
		public void CopyTo(XmlSchema[] schemas, int index)
		{
			if (schemas == null)
			{
				throw new ArgumentNullException("schemas");
			}
			if (index < 0 || index > schemas.Length - 1)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this._schemas.Values.CopyTo(schemas, index);
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x00128A6D File Offset: 0x0012766D
		public ICollection Schemas()
		{
			return this._schemas.Values;
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x00128A7C File Offset: 0x0012767C
		public ICollection Schemas([Nullable(2)] string targetNamespace)
		{
			ArrayList arrayList = new ArrayList();
			if (targetNamespace == null)
			{
				targetNamespace = string.Empty;
			}
			for (int i = 0; i < this._schemas.Count; i++)
			{
				XmlSchema xmlSchema = (XmlSchema)this._schemas.GetByIndex(i);
				if (this.GetTargetNamespace(xmlSchema) == targetNamespace)
				{
					arrayList.Add(xmlSchema);
				}
			}
			return arrayList;
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x00128AD9 File Offset: 0x001276D9
		private XmlSchema Add(string targetNamespace, XmlSchema schema)
		{
			if (schema == null || schema.ErrorCount != 0)
			{
				return null;
			}
			if (this.PreprocessSchema(ref schema, targetNamespace))
			{
				this.AddSchemaToSet(schema);
				this._isCompiled = false;
				return schema;
			}
			return null;
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x00128B04 File Offset: 0x00127704
		internal void Add(string targetNamespace, XmlReader reader, Hashtable validatedNamespaces)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			if (targetNamespace == null)
			{
				targetNamespace = string.Empty;
			}
			if (validatedNamespaces[targetNamespace] != null)
			{
				if (this.FindSchemaByNSAndUrl(new Uri(reader.BaseURI, UriKind.RelativeOrAbsolute), targetNamespace, null) != null)
				{
					return;
				}
				throw new XmlSchemaException(SR.Sch_ComponentAlreadySeenForNS, targetNamespace);
			}
			else
			{
				XmlSchema xmlSchema;
				if (this.IsSchemaLoaded(new Uri(reader.BaseURI, UriKind.RelativeOrAbsolute), targetNamespace, out xmlSchema))
				{
					return;
				}
				xmlSchema = this.ParseSchema(targetNamespace, reader);
				DictionaryEntry[] array = new DictionaryEntry[this._schemaLocations.Count];
				this._schemaLocations.CopyTo(array, 0);
				this.Add(targetNamespace, xmlSchema);
				if (xmlSchema.ImportedSchemas.Count > 0)
				{
					for (int i = 0; i < xmlSchema.ImportedSchemas.Count; i++)
					{
						XmlSchema xmlSchema2 = (XmlSchema)xmlSchema.ImportedSchemas[i];
						string text = xmlSchema2.TargetNamespace;
						if (text == null)
						{
							text = string.Empty;
						}
						if (validatedNamespaces[text] != null && this.FindSchemaByNSAndUrl(xmlSchema2.BaseUri, text, array) == null)
						{
							this.RemoveRecursive(xmlSchema);
							throw new XmlSchemaException(SR.Sch_ComponentAlreadySeenForNS, text);
						}
					}
				}
				return;
			}
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x00128C14 File Offset: 0x00127814
		internal XmlSchema FindSchemaByNSAndUrl(Uri schemaUri, string ns, DictionaryEntry[] locationsTable)
		{
			if (schemaUri == null || schemaUri.OriginalString.Length == 0)
			{
				return null;
			}
			XmlSchema xmlSchema = null;
			if (locationsTable == null)
			{
				xmlSchema = (XmlSchema)this._schemaLocations[schemaUri];
			}
			else
			{
				for (int i = 0; i < locationsTable.Length; i++)
				{
					if (schemaUri.Equals(locationsTable[i].Key))
					{
						xmlSchema = (XmlSchema)locationsTable[i].Value;
						break;
					}
				}
			}
			if (xmlSchema != null)
			{
				string text = (xmlSchema.TargetNamespace == null) ? string.Empty : xmlSchema.TargetNamespace;
				if (text == ns)
				{
					return xmlSchema;
				}
				if (text.Length == 0)
				{
					ChameleonKey key = new ChameleonKey(ns, xmlSchema);
					xmlSchema = (XmlSchema)this._chameleonSchemas[key];
				}
				else
				{
					xmlSchema = null;
				}
			}
			return xmlSchema;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x00128CD4 File Offset: 0x001278D4
		private void SetDtdProcessing(XmlReader reader)
		{
			if (reader.Settings != null)
			{
				this._readerSettings.DtdProcessing = reader.Settings.DtdProcessing;
				return;
			}
			XmlTextReader xmlTextReader = reader as XmlTextReader;
			if (xmlTextReader != null)
			{
				this._readerSettings.DtdProcessing = xmlTextReader.DtdProcessing;
			}
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x00128D1C File Offset: 0x0012791C
		private void AddSchemaToSet(XmlSchema schema)
		{
			this._schemas.Add(schema.SchemaId, schema);
			string targetNamespace = this.GetTargetNamespace(schema);
			if (this._targetNamespaces[targetNamespace] == null)
			{
				this._targetNamespaces.Add(targetNamespace, targetNamespace);
			}
			if (this._schemaForSchema == null && targetNamespace == "http://www.w3.org/2001/XMLSchema" && schema.SchemaTypes[DatatypeImplementation.QnAnyType] != null)
			{
				this._schemaForSchema = schema;
			}
			for (int i = 0; i < schema.ImportedSchemas.Count; i++)
			{
				XmlSchema xmlSchema = (XmlSchema)schema.ImportedSchemas[i];
				if (!this._schemas.ContainsKey(xmlSchema.SchemaId))
				{
					this._schemas.Add(xmlSchema.SchemaId, xmlSchema);
				}
				targetNamespace = this.GetTargetNamespace(xmlSchema);
				if (this._targetNamespaces[targetNamespace] == null)
				{
					this._targetNamespaces.Add(targetNamespace, targetNamespace);
				}
				if (this._schemaForSchema == null && targetNamespace == "http://www.w3.org/2001/XMLSchema" && schema.SchemaTypes[DatatypeImplementation.QnAnyType] != null)
				{
					this._schemaForSchema = schema;
				}
			}
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00128E40 File Offset: 0x00127A40
		private void ProcessNewSubstitutionGroups(XmlSchemaObjectTable substitutionGroupsTable, bool resolve)
		{
			foreach (object obj in substitutionGroupsTable.Values)
			{
				XmlSchemaSubstitutionGroup xmlSchemaSubstitutionGroup = (XmlSchemaSubstitutionGroup)obj;
				if (resolve)
				{
					this.ResolveSubstitutionGroup(xmlSchemaSubstitutionGroup, substitutionGroupsTable);
				}
				XmlQualifiedName examplar = xmlSchemaSubstitutionGroup.Examplar;
				XmlSchemaSubstitutionGroup xmlSchemaSubstitutionGroup2 = (XmlSchemaSubstitutionGroup)this.substitutionGroups[examplar];
				if (xmlSchemaSubstitutionGroup2 != null)
				{
					for (int i = 0; i < xmlSchemaSubstitutionGroup.Members.Count; i++)
					{
						if (!xmlSchemaSubstitutionGroup2.Members.Contains(xmlSchemaSubstitutionGroup.Members[i]))
						{
							xmlSchemaSubstitutionGroup2.Members.Add(xmlSchemaSubstitutionGroup.Members[i]);
						}
					}
				}
				else
				{
					this.AddToTable(this.substitutionGroups, examplar, xmlSchemaSubstitutionGroup);
				}
			}
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x00128F20 File Offset: 0x00127B20
		private void ResolveSubstitutionGroup(XmlSchemaSubstitutionGroup substitutionGroup, XmlSchemaObjectTable substTable)
		{
			List<XmlSchemaElement> list = null;
			XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)this.elements[substitutionGroup.Examplar];
			if (substitutionGroup.Members.Contains(xmlSchemaElement))
			{
				return;
			}
			for (int i = 0; i < substitutionGroup.Members.Count; i++)
			{
				XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)substitutionGroup.Members[i];
				XmlSchemaSubstitutionGroup xmlSchemaSubstitutionGroup = (XmlSchemaSubstitutionGroup)substTable[xmlSchemaElement2.QualifiedName];
				if (xmlSchemaSubstitutionGroup != null)
				{
					this.ResolveSubstitutionGroup(xmlSchemaSubstitutionGroup, substTable);
					for (int j = 0; j < xmlSchemaSubstitutionGroup.Members.Count; j++)
					{
						XmlSchemaElement xmlSchemaElement3 = (XmlSchemaElement)xmlSchemaSubstitutionGroup.Members[j];
						if (xmlSchemaElement3 != xmlSchemaElement2)
						{
							if (list == null)
							{
								list = new List<XmlSchemaElement>();
							}
							list.Add(xmlSchemaElement3);
						}
					}
				}
			}
			if (list != null)
			{
				for (int k = 0; k < list.Count; k++)
				{
					substitutionGroup.Members.Add(list[k]);
				}
			}
			substitutionGroup.Members.Add(xmlSchemaElement);
		}

		// Token: 0x0600253E RID: 9534 RVA: 0x00129020 File Offset: 0x00127C20
		internal XmlSchema Remove(XmlSchema schema, bool forceCompile)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			object internalSyncObject = this.InternalSyncObject;
			lock (internalSyncObject)
			{
				if (this._schemas.ContainsKey(schema.SchemaId))
				{
					if (forceCompile)
					{
						this.RemoveSchemaFromGlobalTables(schema);
						this.RemoveSchemaFromCaches(schema);
					}
					this._schemas.Remove(schema.SchemaId);
					if (schema.BaseUri != null)
					{
						this._schemaLocations.Remove(schema.BaseUri);
					}
					string targetNamespace = this.GetTargetNamespace(schema);
					if (this.Schemas(targetNamespace).Count == 0)
					{
						this._targetNamespaces.Remove(targetNamespace);
					}
					if (forceCompile)
					{
						this._isCompiled = false;
						this._compileAll = true;
					}
					return schema;
				}
			}
			return null;
		}

		// Token: 0x0600253F RID: 9535 RVA: 0x00129100 File Offset: 0x00127D00
		private void ClearTables()
		{
			this.GlobalElements.Clear();
			this.GlobalAttributes.Clear();
			this.GlobalTypes.Clear();
			this.SubstitutionGroups.Clear();
			this.TypeExtensions.Clear();
		}

		// Token: 0x06002540 RID: 9536 RVA: 0x0012913C File Offset: 0x00127D3C
		internal bool PreprocessSchema(ref XmlSchema schema, string targetNamespace)
		{
			Preprocessor preprocessor = new Preprocessor(this._nameTable, this.GetSchemaNames(this._nameTable), this._eventHandler, this._compilationSettings);
			preprocessor.XmlResolver = this._readerSettings.GetXmlResolver_CheckConfig();
			preprocessor.ReaderSettings = this._readerSettings;
			preprocessor.SchemaLocations = this._schemaLocations;
			preprocessor.ChameleonSchemas = this._chameleonSchemas;
			bool result = preprocessor.Execute(schema, targetNamespace, true);
			schema = preprocessor.RootSchema;
			return result;
		}

		// Token: 0x06002541 RID: 9537 RVA: 0x001291B8 File Offset: 0x00127DB8
		internal XmlSchema ParseSchema(string targetNamespace, XmlReader reader)
		{
			XmlNameTable nameTable = reader.NameTable;
			SchemaNames schemaNames = this.GetSchemaNames(nameTable);
			Parser parser = new Parser(SchemaType.XSD, nameTable, schemaNames, this._eventHandler);
			parser.XmlResolver = this._readerSettings.GetXmlResolver_CheckConfig();
			try
			{
				SchemaType schemaType = parser.Parse(reader, targetNamespace);
			}
			catch (XmlSchemaException e)
			{
				this.SendValidationEvent(e, XmlSeverityType.Error);
				return null;
			}
			return parser.XmlSchema;
		}

		// Token: 0x06002542 RID: 9538 RVA: 0x00129228 File Offset: 0x00127E28
		internal void CopyFromCompiledSet(XmlSchemaSet otherSet)
		{
			SortedList sortedSchemas = otherSet.SortedSchemas;
			bool flag = this._schemas.Count == 0;
			ArrayList arrayList = new ArrayList();
			SchemaInfo schemaInfo = new SchemaInfo();
			for (int i = 0; i < sortedSchemas.Count; i++)
			{
				XmlSchema xmlSchema = (XmlSchema)sortedSchemas.GetByIndex(i);
				Uri baseUri = xmlSchema.BaseUri;
				if (this._schemas.ContainsKey(xmlSchema.SchemaId) || (baseUri != null && baseUri.OriginalString.Length != 0 && this._schemaLocations[baseUri] != null))
				{
					arrayList.Add(xmlSchema);
				}
				else
				{
					this._schemas.Add(xmlSchema.SchemaId, xmlSchema);
					if (baseUri != null && baseUri.OriginalString.Length != 0)
					{
						this._schemaLocations.Add(baseUri, xmlSchema);
					}
					string targetNamespace = this.GetTargetNamespace(xmlSchema);
					if (this._targetNamespaces[targetNamespace] == null)
					{
						this._targetNamespaces.Add(targetNamespace, targetNamespace);
					}
				}
			}
			this.VerifyTables();
			foreach (object obj in otherSet.GlobalElements.Values)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)obj;
				if (!this.AddToTable(this.elements, xmlSchemaElement.QualifiedName, xmlSchemaElement))
				{
					goto IL_26E;
				}
			}
			foreach (object obj2 in otherSet.GlobalAttributes.Values)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)obj2;
				if (!this.AddToTable(this.attributes, xmlSchemaAttribute.QualifiedName, xmlSchemaAttribute))
				{
					goto IL_26E;
				}
			}
			foreach (object obj3 in otherSet.GlobalTypes.Values)
			{
				XmlSchemaType xmlSchemaType = (XmlSchemaType)obj3;
				if (!this.AddToTable(this.schemaTypes, xmlSchemaType.QualifiedName, xmlSchemaType))
				{
					goto IL_26E;
				}
			}
			this.ProcessNewSubstitutionGroups(otherSet.SubstitutionGroups, false);
			schemaInfo.Add(this._cachedCompiledInfo, this._eventHandler);
			schemaInfo.Add(otherSet.CompiledInfo, this._eventHandler);
			this._cachedCompiledInfo = schemaInfo;
			if (flag)
			{
				this._isCompiled = true;
				this._compileAll = false;
			}
			return;
			IL_26E:
			foreach (object obj4 in sortedSchemas.Values)
			{
				XmlSchema xmlSchema2 = (XmlSchema)obj4;
				if (!arrayList.Contains(xmlSchema2))
				{
					this.Remove(xmlSchema2, false);
				}
			}
			foreach (object obj5 in otherSet.GlobalElements.Values)
			{
				XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)obj5;
				if (!arrayList.Contains((XmlSchema)xmlSchemaElement2.Parent))
				{
					this.elements.Remove(xmlSchemaElement2.QualifiedName);
				}
			}
			foreach (object obj6 in otherSet.GlobalAttributes.Values)
			{
				XmlSchemaAttribute xmlSchemaAttribute2 = (XmlSchemaAttribute)obj6;
				if (!arrayList.Contains((XmlSchema)xmlSchemaAttribute2.Parent))
				{
					this.attributes.Remove(xmlSchemaAttribute2.QualifiedName);
				}
			}
			foreach (object obj7 in otherSet.GlobalTypes.Values)
			{
				XmlSchemaType xmlSchemaType2 = (XmlSchemaType)obj7;
				if (!arrayList.Contains((XmlSchema)xmlSchemaType2.Parent))
				{
					this.schemaTypes.Remove(xmlSchemaType2.QualifiedName);
				}
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06002543 RID: 9539 RVA: 0x00129684 File Offset: 0x00128284
		internal SchemaInfo CompiledInfo
		{
			get
			{
				return this._cachedCompiledInfo;
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06002544 RID: 9540 RVA: 0x0012968C File Offset: 0x0012828C
		internal XmlReaderSettings ReaderSettings
		{
			get
			{
				return this._readerSettings;
			}
		}

		// Token: 0x06002545 RID: 9541 RVA: 0x00129694 File Offset: 0x00128294
		internal XmlResolver GetResolver()
		{
			return this._readerSettings.GetXmlResolver_CheckConfig();
		}

		// Token: 0x06002546 RID: 9542 RVA: 0x001296A1 File Offset: 0x001282A1
		internal ValidationEventHandler GetEventHandler()
		{
			return this._eventHandler;
		}

		// Token: 0x06002547 RID: 9543 RVA: 0x001296A9 File Offset: 0x001282A9
		internal SchemaNames GetSchemaNames(XmlNameTable nt)
		{
			if (this._nameTable != nt)
			{
				return new SchemaNames(nt);
			}
			if (this._schemaNames == null)
			{
				this._schemaNames = new SchemaNames(this._nameTable);
			}
			return this._schemaNames;
		}

		// Token: 0x06002548 RID: 9544 RVA: 0x001296DC File Offset: 0x001282DC
		internal bool IsSchemaLoaded(Uri schemaUri, string targetNamespace, out XmlSchema schema)
		{
			schema = null;
			if (targetNamespace == null)
			{
				targetNamespace = string.Empty;
			}
			if (this.GetSchemaByUri(schemaUri, out schema))
			{
				if (!this._schemas.ContainsKey(schema.SchemaId) || (targetNamespace.Length != 0 && !(targetNamespace == schema.TargetNamespace)))
				{
					if (schema.TargetNamespace == null)
					{
						XmlSchema xmlSchema = this.FindSchemaByNSAndUrl(schemaUri, targetNamespace, null);
						if (xmlSchema != null && this._schemas.ContainsKey(xmlSchema.SchemaId))
						{
							schema = xmlSchema;
						}
						else
						{
							schema = this.Add(targetNamespace, schema);
						}
					}
					else if (targetNamespace.Length != 0 && targetNamespace != schema.TargetNamespace)
					{
						this.SendValidationEvent(new XmlSchemaException(SR.Sch_MismatchTargetNamespaceEx, new string[]
						{
							targetNamespace,
							schema.TargetNamespace
						}), XmlSeverityType.Error);
						schema = null;
					}
					else
					{
						this.AddSchemaToSet(schema);
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002549 RID: 9545 RVA: 0x001297C5 File Offset: 0x001283C5
		internal bool GetSchemaByUri(Uri schemaUri, [NotNullWhen(true)] out XmlSchema schema)
		{
			schema = null;
			if (schemaUri == null || schemaUri.OriginalString.Length == 0)
			{
				return false;
			}
			schema = (XmlSchema)this._schemaLocations[schemaUri];
			return schema != null;
		}

		// Token: 0x0600254A RID: 9546 RVA: 0x001297FC File Offset: 0x001283FC
		internal string GetTargetNamespace(XmlSchema schema)
		{
			if (schema.TargetNamespace != null)
			{
				return schema.TargetNamespace;
			}
			return string.Empty;
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x00129812 File Offset: 0x00128412
		internal SortedList SortedSchemas
		{
			get
			{
				return this._schemas;
			}
		}

		// Token: 0x0600254C RID: 9548 RVA: 0x0012981C File Offset: 0x0012841C
		private void RemoveSchemaFromCaches(XmlSchema schema)
		{
			List<XmlSchema> list = new List<XmlSchema>();
			schema.GetExternalSchemasList(list, schema);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].BaseUri != null && list[i].BaseUri.OriginalString.Length != 0)
				{
					this._schemaLocations.Remove(list[i].BaseUri);
				}
				ICollection keys = this._chameleonSchemas.Keys;
				ArrayList arrayList = new ArrayList();
				foreach (object obj in keys)
				{
					ChameleonKey chameleonKey = (ChameleonKey)obj;
					if (chameleonKey.chameleonLocation.Equals(list[i].BaseUri) && (chameleonKey.originalSchema == null || chameleonKey.originalSchema == list[i]))
					{
						arrayList.Add(chameleonKey);
					}
				}
				for (int j = 0; j < arrayList.Count; j++)
				{
					this._chameleonSchemas.Remove(arrayList[j]);
				}
			}
		}

		// Token: 0x0600254D RID: 9549 RVA: 0x00129950 File Offset: 0x00128550
		private void RemoveSchemaFromGlobalTables(XmlSchema schema)
		{
			if (this._schemas.Count == 0)
			{
				return;
			}
			this.VerifyTables();
			foreach (object obj in schema.Elements.Values)
			{
				XmlSchemaElement xmlSchemaElement = (XmlSchemaElement)obj;
				XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)this.elements[xmlSchemaElement.QualifiedName];
				if (xmlSchemaElement2 == xmlSchemaElement)
				{
					this.elements.Remove(xmlSchemaElement.QualifiedName);
				}
			}
			foreach (object obj2 in schema.Attributes.Values)
			{
				XmlSchemaAttribute xmlSchemaAttribute = (XmlSchemaAttribute)obj2;
				XmlSchemaAttribute xmlSchemaAttribute2 = (XmlSchemaAttribute)this.attributes[xmlSchemaAttribute.QualifiedName];
				if (xmlSchemaAttribute2 == xmlSchemaAttribute)
				{
					this.attributes.Remove(xmlSchemaAttribute.QualifiedName);
				}
			}
			foreach (object obj3 in schema.SchemaTypes.Values)
			{
				XmlSchemaType xmlSchemaType = (XmlSchemaType)obj3;
				XmlSchemaType xmlSchemaType2 = (XmlSchemaType)this.schemaTypes[xmlSchemaType.QualifiedName];
				if (xmlSchemaType2 == xmlSchemaType)
				{
					this.schemaTypes.Remove(xmlSchemaType.QualifiedName);
				}
			}
		}

		// Token: 0x0600254E RID: 9550 RVA: 0x00129AE0 File Offset: 0x001286E0
		private bool AddToTable(XmlSchemaObjectTable table, XmlQualifiedName qname, XmlSchemaObject item)
		{
			if (qname.Name.Length == 0)
			{
				return true;
			}
			XmlSchemaObject xmlSchemaObject = table[qname];
			if (xmlSchemaObject == null)
			{
				table.Add(qname, item);
				return true;
			}
			if (xmlSchemaObject == item || xmlSchemaObject.SourceUri == item.SourceUri)
			{
				return true;
			}
			string res = string.Empty;
			if (item is XmlSchemaComplexType)
			{
				res = SR.Sch_DupComplexType;
			}
			else if (item is XmlSchemaSimpleType)
			{
				res = SR.Sch_DupSimpleType;
			}
			else if (item is XmlSchemaElement)
			{
				res = SR.Sch_DupGlobalElement;
			}
			else if (item is XmlSchemaAttribute)
			{
				if (qname.Namespace == "http://www.w3.org/XML/1998/namespace")
				{
					XmlSchema buildInSchema = Preprocessor.GetBuildInSchema();
					XmlSchemaObject xmlSchemaObject2 = buildInSchema.Attributes[qname];
					if (xmlSchemaObject == xmlSchemaObject2)
					{
						table.Insert(qname, item);
						return true;
					}
					if (item == xmlSchemaObject2)
					{
						return true;
					}
				}
				res = SR.Sch_DupGlobalAttribute;
			}
			this.SendValidationEvent(new XmlSchemaException(res, qname.ToString()), XmlSeverityType.Error);
			return false;
		}

		// Token: 0x0600254F RID: 9551 RVA: 0x00129BC0 File Offset: 0x001287C0
		private void VerifyTables()
		{
			if (this.elements == null)
			{
				this.elements = new XmlSchemaObjectTable();
			}
			if (this.attributes == null)
			{
				this.attributes = new XmlSchemaObjectTable();
			}
			if (this.schemaTypes == null)
			{
				this.schemaTypes = new XmlSchemaObjectTable();
			}
			if (this.substitutionGroups == null)
			{
				this.substitutionGroups = new XmlSchemaObjectTable();
			}
		}

		// Token: 0x06002550 RID: 9552 RVA: 0x00129C19 File Offset: 0x00128819
		private void InternalValidationCallback(object sender, ValidationEventArgs e)
		{
			if (e.Severity == XmlSeverityType.Error)
			{
				throw e.Exception;
			}
		}

		// Token: 0x06002551 RID: 9553 RVA: 0x00129C2A File Offset: 0x0012882A
		private void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			if (this._eventHandler != null)
			{
				this._eventHandler(this, new ValidationEventArgs(e, severity));
				return;
			}
			throw e;
		}

		// Token: 0x0400143C RID: 5180
		private readonly XmlNameTable _nameTable;

		// Token: 0x0400143D RID: 5181
		private SchemaNames _schemaNames;

		// Token: 0x0400143E RID: 5182
		private readonly SortedList _schemas;

		// Token: 0x0400143F RID: 5183
		private readonly ValidationEventHandler _internalEventHandler;

		// Token: 0x04001440 RID: 5184
		private ValidationEventHandler _eventHandler;

		// Token: 0x04001441 RID: 5185
		private bool _isCompiled;

		// Token: 0x04001442 RID: 5186
		private readonly Hashtable _schemaLocations;

		// Token: 0x04001443 RID: 5187
		private readonly Hashtable _chameleonSchemas;

		// Token: 0x04001444 RID: 5188
		private readonly Hashtable _targetNamespaces;

		// Token: 0x04001445 RID: 5189
		private bool _compileAll;

		// Token: 0x04001446 RID: 5190
		private SchemaInfo _cachedCompiledInfo;

		// Token: 0x04001447 RID: 5191
		private readonly XmlReaderSettings _readerSettings;

		// Token: 0x04001448 RID: 5192
		private XmlSchema _schemaForSchema;

		// Token: 0x04001449 RID: 5193
		private XmlSchemaCompilationSettings _compilationSettings;

		// Token: 0x0400144A RID: 5194
		internal XmlSchemaObjectTable elements;

		// Token: 0x0400144B RID: 5195
		internal XmlSchemaObjectTable attributes;

		// Token: 0x0400144C RID: 5196
		internal XmlSchemaObjectTable schemaTypes;

		// Token: 0x0400144D RID: 5197
		internal XmlSchemaObjectTable substitutionGroups;

		// Token: 0x0400144E RID: 5198
		private XmlSchemaObjectTable _typeExtensions;

		// Token: 0x0400144F RID: 5199
		private object _internalSyncObject;
	}
}
