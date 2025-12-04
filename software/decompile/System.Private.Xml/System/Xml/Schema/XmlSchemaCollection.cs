using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Schema
{
	// Token: 0x02000365 RID: 869
	[Nullable(0)]
	[NullableContext(1)]
	[Obsolete("Use System.Xml.Schema.XmlSchemaSet for schema compilation and validation. https://go.microsoft.com/fwlink/?linkid=14202")]
	public sealed class XmlSchemaCollection : ICollection, IEnumerable
	{
		// Token: 0x06002347 RID: 9031 RVA: 0x00124EB5 File Offset: 0x00123AB5
		public XmlSchemaCollection() : this(new NameTable())
		{
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00124EC4 File Offset: 0x00123AC4
		public XmlSchemaCollection(XmlNameTable nametable)
		{
			if (nametable == null)
			{
				throw new ArgumentNullException("nametable");
			}
			this._nameTable = nametable;
			this._collection = Hashtable.Synchronized(new Hashtable());
			this._xmlResolver = null;
			this._isThreadSafe = true;
			if (this._isThreadSafe)
			{
				this._wLock = new object();
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x00124F24 File Offset: 0x00123B24
		public int Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x0600234A RID: 9034 RVA: 0x00124F31 File Offset: 0x00123B31
		public XmlNameTable NameTable
		{
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600234B RID: 9035 RVA: 0x00124F39 File Offset: 0x00123B39
		// (remove) Token: 0x0600234C RID: 9036 RVA: 0x00124F52 File Offset: 0x00123B52
		public event ValidationEventHandler ValidationEventHandler
		{
			add
			{
				this._validationEventHandler = (ValidationEventHandler)Delegate.Combine(this._validationEventHandler, value);
			}
			remove
			{
				this._validationEventHandler = (ValidationEventHandler)Delegate.Remove(this._validationEventHandler, value);
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (set) Token: 0x0600234D RID: 9037 RVA: 0x00124F6B File Offset: 0x00123B6B
		[Nullable(2)]
		internal XmlResolver XmlResolver
		{
			set
			{
				this._xmlResolver = value;
			}
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x00124F74 File Offset: 0x00123B74
		[NullableContext(2)]
		public XmlSchema Add(string ns, [Nullable(1)] string uri)
		{
			if (uri == null || uri.Length == 0)
			{
				throw new ArgumentNullException("uri");
			}
			XmlTextReader xmlTextReader = new XmlTextReader(uri, this._nameTable);
			xmlTextReader.XmlResolver = this._xmlResolver;
			XmlSchema result = null;
			try
			{
				result = this.Add(ns, xmlTextReader, this._xmlResolver);
				while (xmlTextReader.Read())
				{
				}
			}
			finally
			{
				xmlTextReader.Close();
			}
			return result;
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x00124FE4 File Offset: 0x00123BE4
		[NullableContext(2)]
		public XmlSchema Add(string ns, [Nullable(1)] XmlReader reader)
		{
			return this.Add(ns, reader, this._xmlResolver);
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x00124FF4 File Offset: 0x00123BF4
		[NullableContext(2)]
		public XmlSchema Add(string ns, [Nullable(1)] XmlReader reader, XmlResolver resolver)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			XmlNameTable nameTable = reader.NameTable;
			SchemaInfo schemaInfo = new SchemaInfo();
			Parser parser = new Parser(SchemaType.None, nameTable, this.GetSchemaNames(nameTable), this._validationEventHandler);
			parser.XmlResolver = resolver;
			SchemaType schemaType;
			try
			{
				schemaType = parser.Parse(reader, ns);
			}
			catch (XmlSchemaException e)
			{
				this.SendValidationEvent(e);
				return null;
			}
			if (schemaType == SchemaType.XSD)
			{
				schemaInfo.SchemaType = SchemaType.XSD;
				return this.Add(ns, schemaInfo, parser.XmlSchema, true, resolver);
			}
			return this.Add(ns, parser.XdrSchema, null, true, resolver);
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x00125094 File Offset: 0x00123C94
		[return: Nullable(2)]
		public XmlSchema Add(XmlSchema schema)
		{
			return this.Add(schema, this._xmlResolver);
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x001250A4 File Offset: 0x00123CA4
		[NullableContext(2)]
		public XmlSchema Add([Nullable(1)] XmlSchema schema, XmlResolver resolver)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			SchemaInfo schemaInfo = new SchemaInfo();
			schemaInfo.SchemaType = SchemaType.XSD;
			return this.Add(schema.TargetNamespace, schemaInfo, schema, true, resolver);
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x001250DC File Offset: 0x00123CDC
		public void Add(XmlSchemaCollection schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			if (this == schema)
			{
				return;
			}
			IDictionaryEnumerator enumerator = schema._collection.GetEnumerator();
			while (enumerator.MoveNext())
			{
				XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)enumerator.Value;
				this.Add(xmlSchemaCollectionNode.NamespaceURI, xmlSchemaCollectionNode);
			}
		}

		// Token: 0x17000AC4 RID: 2756
		[Nullable(2)]
		public XmlSchema this[string ns]
		{
			[NullableContext(2)]
			get
			{
				XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)this._collection[(ns != null) ? ns : string.Empty];
				if (xmlSchemaCollectionNode == null)
				{
					return null;
				}
				return xmlSchemaCollectionNode.Schema;
			}
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x00125160 File Offset: 0x00123D60
		public bool Contains(XmlSchema schema)
		{
			if (schema == null)
			{
				throw new ArgumentNullException("schema");
			}
			return this[schema.TargetNamespace] != null;
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x0012517F File Offset: 0x00123D7F
		[NullableContext(2)]
		public bool Contains(string ns)
		{
			return this._collection[(ns != null) ? ns : string.Empty] != null;
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x0012519A File Offset: 0x00123D9A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new XmlSchemaCollectionEnumerator(this._collection);
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x0012519A File Offset: 0x00123D9A
		public XmlSchemaCollectionEnumerator GetEnumerator()
		{
			return new XmlSchemaCollectionEnumerator(this._collection);
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x001251A8 File Offset: 0x00123DA8
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			XmlSchemaCollectionEnumerator enumerator = this.GetEnumerator();
			while (enumerator.MoveNext())
			{
				if (index == array.Length)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				array.SetValue(enumerator.Current, index++);
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x0012520C File Offset: 0x00123E0C
		public void CopyTo(XmlSchema[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			foreach (XmlSchema xmlSchema in this)
			{
				if (xmlSchema != null)
				{
					if (index == array.Length)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					XmlSchemaCollectionEnumerator enumerator;
					array[index++] = enumerator.Current;
				}
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x0007108E File Offset: 0x0006FC8E
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x0007140D File Offset: 0x0007000D
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x0600235D RID: 9053 RVA: 0x00124F24 File Offset: 0x00123B24
		int ICollection.Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x00125270 File Offset: 0x00123E70
		internal SchemaInfo GetSchemaInfo(string ns)
		{
			XmlSchemaCollectionNode xmlSchemaCollectionNode = (XmlSchemaCollectionNode)this._collection[(ns != null) ? ns : string.Empty];
			if (xmlSchemaCollectionNode == null)
			{
				return null;
			}
			return xmlSchemaCollectionNode.SchemaInfo;
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x001252A4 File Offset: 0x00123EA4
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

		// Token: 0x06002360 RID: 9056 RVA: 0x001252D5 File Offset: 0x00123ED5
		internal XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile)
		{
			return this.Add(ns, schemaInfo, schema, compile, this._xmlResolver);
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x001252E8 File Offset: 0x00123EE8
		private XmlSchema Add(string ns, SchemaInfo schemaInfo, XmlSchema schema, bool compile, XmlResolver resolver)
		{
			int num = 0;
			if (schema != null)
			{
				if (schema.ErrorCount == 0 && compile)
				{
					if (!schema.CompileSchema(this, resolver, schemaInfo, ns, this._validationEventHandler, this._nameTable, true))
					{
						num = 1;
					}
					ns = ((schema.TargetNamespace == null) ? string.Empty : schema.TargetNamespace);
				}
				num += schema.ErrorCount;
			}
			else
			{
				num += schemaInfo.ErrorCount;
				ns = this.NameTable.Add(ns);
			}
			if (num == 0)
			{
				this.Add(ns, new XmlSchemaCollectionNode
				{
					NamespaceURI = ns,
					SchemaInfo = schemaInfo,
					Schema = schema
				});
				return schema;
			}
			return null;
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x00125386 File Offset: 0x00123F86
		private void AddNonThreadSafe(string ns, XmlSchemaCollectionNode node)
		{
			if (this._collection[ns] != null)
			{
				this._collection.Remove(ns);
			}
			this._collection.Add(ns, node);
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x001253B0 File Offset: 0x00123FB0
		private void Add(string ns, XmlSchemaCollectionNode node)
		{
			if (this._isThreadSafe)
			{
				object wLock = this._wLock;
				lock (wLock)
				{
					this.AddNonThreadSafe(ns, node);
					return;
				}
			}
			this.AddNonThreadSafe(ns, node);
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x00125404 File Offset: 0x00124004
		private void SendValidationEvent(XmlSchemaException e)
		{
			if (this._validationEventHandler != null)
			{
				this._validationEventHandler(this, new ValidationEventArgs(e));
				return;
			}
			throw e;
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06002365 RID: 9061 RVA: 0x00125422 File Offset: 0x00124022
		// (set) Token: 0x06002366 RID: 9062 RVA: 0x0012542A File Offset: 0x0012402A
		[Nullable(2)]
		internal ValidationEventHandler EventHandler
		{
			get
			{
				return this._validationEventHandler;
			}
			set
			{
				this._validationEventHandler = value;
			}
		}

		// Token: 0x04001384 RID: 4996
		private readonly Hashtable _collection;

		// Token: 0x04001385 RID: 4997
		private readonly XmlNameTable _nameTable;

		// Token: 0x04001386 RID: 4998
		private SchemaNames _schemaNames;

		// Token: 0x04001387 RID: 4999
		private readonly object _wLock;

		// Token: 0x04001388 RID: 5000
		private readonly bool _isThreadSafe = true;

		// Token: 0x04001389 RID: 5001
		private ValidationEventHandler _validationEventHandler;

		// Token: 0x0400138A RID: 5002
		private XmlResolver _xmlResolver;
	}
}
