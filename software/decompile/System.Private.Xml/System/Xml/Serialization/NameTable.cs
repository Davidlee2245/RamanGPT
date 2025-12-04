using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Serialization
{
	// Token: 0x020005C9 RID: 1481
	internal class NameTable : INameScope
	{
		// Token: 0x06003CCD RID: 15565 RVA: 0x001992A8 File Offset: 0x00197EA8
		internal void Add(XmlQualifiedName qname, object value)
		{
			this.Add(qname.Name, qname.Namespace, value);
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x001992C0 File Offset: 0x00197EC0
		internal void Add(string name, string ns, object value)
		{
			NameKey key = new NameKey(name, ns);
			this._table.Add(key, value);
		}

		// Token: 0x17000F38 RID: 3896
		internal object this[XmlQualifiedName qname]
		{
			get
			{
				object result;
				if (!this._table.TryGetValue(new NameKey(qname.Name, qname.Namespace), out result))
				{
					return null;
				}
				return result;
			}
			set
			{
				this._table[new NameKey(qname.Name, qname.Namespace)] = value;
			}
		}

		// Token: 0x17000F39 RID: 3897
		internal object this[string name, string ns]
		{
			get
			{
				object result;
				if (!this._table.TryGetValue(new NameKey(name, ns), out result))
				{
					return null;
				}
				return result;
			}
			set
			{
				this._table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		object INameScope.this[string name, string ns]
		{
			get
			{
				object result;
				this._table.TryGetValue(new NameKey(name, ns), out result);
				return result;
			}
			set
			{
				this._table[new NameKey(name, ns)] = value;
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x00199393 File Offset: 0x00197F93
		internal ICollection Values
		{
			get
			{
				return this._table.Values;
			}
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x001993A0 File Offset: 0x00197FA0
		internal Array ToArray(Type type)
		{
			Array array = Array.CreateInstance(type, this._table.Count);
			((ICollection)this._table.Values).CopyTo(array, 0);
			return array;
		}

		// Token: 0x0400216A RID: 8554
		private readonly Dictionary<NameKey, object> _table = new Dictionary<NameKey, object>();
	}
}
