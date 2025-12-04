using System;
using System.Collections;
using System.Collections.Specialized;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x020005A3 RID: 1443
	internal class SchemaObjectCache
	{
		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06003BB3 RID: 15283 RVA: 0x001964FC File Offset: 0x001950FC
		private Hashtable Graph
		{
			get
			{
				if (this._graph == null)
				{
					this._graph = new Hashtable();
				}
				return this._graph;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06003BB4 RID: 15284 RVA: 0x00196517 File Offset: 0x00195117
		private Hashtable Hash
		{
			get
			{
				if (this._hash == null)
				{
					this._hash = new Hashtable();
				}
				return this._hash;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x00196532 File Offset: 0x00195132
		private Hashtable ObjectCache
		{
			get
			{
				if (this._objectCache == null)
				{
					this._objectCache = new Hashtable();
				}
				return this._objectCache;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x0019654D File Offset: 0x0019514D
		internal StringCollection Warnings
		{
			get
			{
				if (this._warnings == null)
				{
					this._warnings = new StringCollection();
				}
				return this._warnings;
			}
		}

		// Token: 0x06003BB7 RID: 15287 RVA: 0x00196568 File Offset: 0x00195168
		internal XmlSchemaObject AddItem(XmlSchemaObject item, XmlQualifiedName qname, XmlSchemas schemas)
		{
			if (item == null)
			{
				return null;
			}
			if (qname == null || qname.IsEmpty)
			{
				return null;
			}
			string key = item.GetType().Name + ":" + qname.ToString();
			ArrayList arrayList = (ArrayList)this.ObjectCache[key];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this.ObjectCache[key] = arrayList;
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				XmlSchemaObject xmlSchemaObject = (XmlSchemaObject)arrayList[i];
				if (xmlSchemaObject == item)
				{
					return xmlSchemaObject;
				}
				if (this.Match(xmlSchemaObject, item, true))
				{
					return xmlSchemaObject;
				}
				this.Warnings.Add(SR.Format(SR.XmlMismatchSchemaObjects, item.GetType().Name, qname.Name, qname.Namespace));
				this.Warnings.Add("DEBUG:Cached item key:\r\n" + (string)this.looks[xmlSchemaObject] + "\r\nnew item key:\r\n" + (string)this.looks[item]);
			}
			arrayList.Add(item);
			return item;
		}

		// Token: 0x06003BB8 RID: 15288 RVA: 0x0019667C File Offset: 0x0019527C
		internal bool Match(XmlSchemaObject o1, XmlSchemaObject o2, bool shareTypes)
		{
			if (o1 == o2)
			{
				return true;
			}
			if (o1.GetType() != o2.GetType())
			{
				return false;
			}
			if (this.Hash[o1] == null)
			{
				this.Hash[o1] = this.GetHash(o1);
			}
			int num = (int)this.Hash[o1];
			int hash = this.GetHash(o2);
			return num == hash && (!shareTypes || this.CompositeHash(o1, num) == this.CompositeHash(o2, hash));
		}

		// Token: 0x06003BB9 RID: 15289 RVA: 0x00196704 File Offset: 0x00195304
		private ArrayList GetDependencies(XmlSchemaObject o, ArrayList deps, Hashtable refs)
		{
			if (refs[o] == null)
			{
				refs[o] = o;
				deps.Add(o);
				ArrayList arrayList = this.Graph[o] as ArrayList;
				if (arrayList != null)
				{
					for (int i = 0; i < arrayList.Count; i++)
					{
						this.GetDependencies((XmlSchemaObject)arrayList[i], deps, refs);
					}
				}
			}
			return deps;
		}

		// Token: 0x06003BBA RID: 15290 RVA: 0x00196768 File Offset: 0x00195368
		private int CompositeHash(XmlSchemaObject o, int hash)
		{
			ArrayList dependencies = this.GetDependencies(o, new ArrayList(), new Hashtable());
			double num = 0.0;
			for (int i = 0; i < dependencies.Count; i++)
			{
				object obj = this.Hash[dependencies[i]];
				if (obj is int)
				{
					num += (double)((int)obj / dependencies.Count);
				}
			}
			return (int)num;
		}

		// Token: 0x06003BBB RID: 15291 RVA: 0x001967D0 File Offset: 0x001953D0
		internal void GenerateSchemaGraph(XmlSchemas schemas)
		{
			SchemaGraph schemaGraph = new SchemaGraph(this.Graph, schemas);
			ArrayList items = schemaGraph.GetItems();
			for (int i = 0; i < items.Count; i++)
			{
				this.GetHash((XmlSchemaObject)items[i]);
			}
		}

		// Token: 0x06003BBC RID: 15292 RVA: 0x00196818 File Offset: 0x00195418
		private int GetHash(XmlSchemaObject o)
		{
			object obj = this.Hash[o];
			if (obj != null && !(obj is XmlSchemaObject))
			{
				return (int)obj;
			}
			string text = this.ToString(o, new SchemaObjectWriter());
			this.looks[o] = text;
			int hashCode = text.GetHashCode();
			this.Hash[o] = hashCode;
			return hashCode;
		}

		// Token: 0x06003BBD RID: 15293 RVA: 0x00196878 File Offset: 0x00195478
		private string ToString(XmlSchemaObject o, SchemaObjectWriter writer)
		{
			return writer.WriteXmlSchemaObject(o);
		}

		// Token: 0x040020F0 RID: 8432
		private Hashtable _graph;

		// Token: 0x040020F1 RID: 8433
		private Hashtable _hash;

		// Token: 0x040020F2 RID: 8434
		private Hashtable _objectCache;

		// Token: 0x040020F3 RID: 8435
		private StringCollection _warnings;

		// Token: 0x040020F4 RID: 8436
		internal Hashtable looks = new Hashtable();
	}
}
