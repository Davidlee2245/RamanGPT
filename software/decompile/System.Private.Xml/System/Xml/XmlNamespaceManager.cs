using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x02000101 RID: 257
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlNamespaceManager : IXmlNamespaceResolver, IEnumerable
	{
		// Token: 0x06000C5B RID: 3163 RVA: 0x000700C8 File Offset: 0x0006ECC8
		internal XmlNamespaceManager()
		{
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x0009E990 File Offset: 0x0009D590
		public XmlNamespaceManager(XmlNameTable nameTable)
		{
			this._nameTable = nameTable;
			this._xml = nameTable.Add("xml");
			this._xmlNs = nameTable.Add("xmlns");
			this._nsdecls = new XmlNamespaceManager.NamespaceDeclaration[8];
			string text = nameTable.Add(string.Empty);
			this._nsdecls[0].Set(text, text, -1, -1);
			this._nsdecls[1].Set(this._xmlNs, nameTable.Add("http://www.w3.org/2000/xmlns/"), -1, -1);
			this._nsdecls[2].Set(this._xml, nameTable.Add("http://www.w3.org/XML/1998/namespace"), 0, -1);
			this._lastDecl = 2;
			this._scopeId = 1;
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x0009EA4F File Offset: 0x0009D64F
		[Nullable(2)]
		public virtual XmlNameTable NameTable
		{
			[NullableContext(2)]
			get
			{
				return this._nameTable;
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0009EA58 File Offset: 0x0009D658
		public virtual string DefaultNamespace
		{
			get
			{
				string text = this.LookupNamespace(string.Empty);
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x0009EA7B File Offset: 0x0009D67B
		public virtual void PushScope()
		{
			this._scopeId++;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0009EA8C File Offset: 0x0009D68C
		public virtual bool PopScope()
		{
			int num = this._lastDecl;
			if (this._scopeId == 1)
			{
				return false;
			}
			while (this._nsdecls[num].scopeId == this._scopeId)
			{
				if (this._useHashtable)
				{
					this._hashTable[this._nsdecls[num].prefix] = this._nsdecls[num].previousNsIndex;
				}
				num--;
			}
			this._lastDecl = num;
			this._scopeId--;
			return true;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x0009EB14 File Offset: 0x0009D714
		public virtual void AddNamespace(string prefix, string uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			prefix = this._nameTable.Add(prefix);
			uri = this._nameTable.Add(uri);
			if (Ref.Equal(this._xml, prefix) && !uri.Equals("http://www.w3.org/XML/1998/namespace"))
			{
				throw new ArgumentException(SR.Xml_XmlPrefix);
			}
			if (Ref.Equal(this._xmlNs, prefix))
			{
				throw new ArgumentException(SR.Xml_XmlnsPrefix);
			}
			int num = this.LookupNamespaceDecl(prefix);
			int previousNsIndex = -1;
			if (num != -1)
			{
				if (this._nsdecls[num].scopeId == this._scopeId)
				{
					this._nsdecls[num].uri = uri;
					return;
				}
				previousNsIndex = num;
			}
			if (this._lastDecl == this._nsdecls.Length - 1)
			{
				XmlNamespaceManager.NamespaceDeclaration[] array = new XmlNamespaceManager.NamespaceDeclaration[this._nsdecls.Length * 2];
				Array.Copy(this._nsdecls, array, this._nsdecls.Length);
				this._nsdecls = array;
			}
			XmlNamespaceManager.NamespaceDeclaration[] nsdecls = this._nsdecls;
			int num2 = this._lastDecl + 1;
			this._lastDecl = num2;
			nsdecls[num2].Set(prefix, uri, this._scopeId, previousNsIndex);
			if (this._useHashtable)
			{
				this._hashTable[prefix] = this._lastDecl;
				return;
			}
			if (this._lastDecl >= 16)
			{
				this._hashTable = new Dictionary<string, int>(this._lastDecl);
				for (int i = 0; i <= this._lastDecl; i++)
				{
					this._hashTable[this._nsdecls[i].prefix] = i;
				}
				this._useHashtable = true;
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0009ECAC File Offset: 0x0009D8AC
		public virtual void RemoveNamespace(string prefix, string uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			for (int num = this.LookupNamespaceDecl(prefix); num != -1; num = this._nsdecls[num].previousNsIndex)
			{
				if (string.Equals(this._nsdecls[num].uri, uri) && this._nsdecls[num].scopeId == this._scopeId)
				{
					this._nsdecls[num].uri = null;
				}
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x0009ED3C File Offset: 0x0009D93C
		public virtual IEnumerator GetEnumerator()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>(this._lastDecl + 1);
			for (int i = 0; i <= this._lastDecl; i++)
			{
				if (this._nsdecls[i].uri != null)
				{
					dictionary[this._nsdecls[i].prefix] = this._nsdecls[i].prefix;
				}
			}
			return dictionary.Keys.GetEnumerator();
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x0009EDB4 File Offset: 0x0009D9B4
		public virtual IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			int i = 0;
			switch (scope)
			{
			case XmlNamespaceScope.All:
				i = 2;
				break;
			case XmlNamespaceScope.ExcludeXml:
				i = 3;
				break;
			case XmlNamespaceScope.Local:
				i = this._lastDecl;
				while (this._nsdecls[i].scopeId == this._scopeId)
				{
					i--;
				}
				i++;
				break;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(this._lastDecl - i + 1);
			while (i <= this._lastDecl)
			{
				string prefix = this._nsdecls[i].prefix;
				string uri = this._nsdecls[i].uri;
				if (uri != null)
				{
					if (uri.Length > 0 || prefix.Length > 0 || scope == XmlNamespaceScope.Local)
					{
						dictionary[prefix] = uri;
					}
					else
					{
						dictionary.Remove(prefix);
					}
				}
				i++;
			}
			return dictionary;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x0009EE78 File Offset: 0x0009DA78
		[return: Nullable(2)]
		public virtual string LookupNamespace(string prefix)
		{
			int num = this.LookupNamespaceDecl(prefix);
			if (num != -1)
			{
				return this._nsdecls[num].uri;
			}
			return null;
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0009EEA4 File Offset: 0x0009DAA4
		private int LookupNamespaceDecl(string prefix)
		{
			if (!this._useHashtable)
			{
				for (int i = this._lastDecl; i >= 0; i--)
				{
					if (this._nsdecls[i].prefix == prefix && this._nsdecls[i].uri != null)
					{
						return i;
					}
				}
				for (int j = this._lastDecl; j >= 0; j--)
				{
					if (string.Equals(this._nsdecls[j].prefix, prefix) && this._nsdecls[j].uri != null)
					{
						return j;
					}
				}
				return -1;
			}
			int previousNsIndex;
			if (this._hashTable.TryGetValue(prefix, out previousNsIndex))
			{
				while (previousNsIndex != -1 && this._nsdecls[previousNsIndex].uri == null)
				{
					previousNsIndex = this._nsdecls[previousNsIndex].previousNsIndex;
				}
				return previousNsIndex;
			}
			return -1;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0009EF74 File Offset: 0x0009DB74
		[return: Nullable(2)]
		public virtual string LookupPrefix(string uri)
		{
			for (int i = this._lastDecl; i >= 0; i--)
			{
				if (string.Equals(this._nsdecls[i].uri, uri))
				{
					string prefix = this._nsdecls[i].prefix;
					if (string.Equals(this.LookupNamespace(prefix), uri))
					{
						return prefix;
					}
				}
			}
			return null;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0009EFD0 File Offset: 0x0009DBD0
		public virtual bool HasNamespace(string prefix)
		{
			int num = this._lastDecl;
			while (this._nsdecls[num].scopeId == this._scopeId)
			{
				if (string.Equals(this._nsdecls[num].prefix, prefix) && this._nsdecls[num].uri != null)
				{
					return prefix.Length > 0 || this._nsdecls[num].uri.Length > 0;
				}
				num--;
			}
			return false;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0009F058 File Offset: 0x0009DC58
		internal bool GetNamespaceDeclaration(int idx, [NotNullWhen(true)] out string prefix, out string uri)
		{
			idx = this._lastDecl - idx;
			if (idx < 0)
			{
				string text;
				uri = (text = null);
				prefix = text;
				return false;
			}
			prefix = this._nsdecls[idx].prefix;
			uri = this._nsdecls[idx].uri;
			return true;
		}

		// Token: 0x040004E3 RID: 1251
		private XmlNamespaceManager.NamespaceDeclaration[] _nsdecls;

		// Token: 0x040004E4 RID: 1252
		private int _lastDecl;

		// Token: 0x040004E5 RID: 1253
		private readonly XmlNameTable _nameTable;

		// Token: 0x040004E6 RID: 1254
		private int _scopeId;

		// Token: 0x040004E7 RID: 1255
		private Dictionary<string, int> _hashTable;

		// Token: 0x040004E8 RID: 1256
		private bool _useHashtable;

		// Token: 0x040004E9 RID: 1257
		private readonly string _xml;

		// Token: 0x040004EA RID: 1258
		private readonly string _xmlNs;

		// Token: 0x02000102 RID: 258
		private struct NamespaceDeclaration
		{
			// Token: 0x06000C6A RID: 3178 RVA: 0x0009F0A4 File Offset: 0x0009DCA4
			public void Set(string prefix, string uri, int scopeId, int previousNsIndex)
			{
				this.prefix = prefix;
				this.uri = uri;
				this.scopeId = scopeId;
				this.previousNsIndex = previousNsIndex;
			}

			// Token: 0x040004EB RID: 1259
			public string prefix;

			// Token: 0x040004EC RID: 1260
			public string uri;

			// Token: 0x040004ED RID: 1261
			public int scopeId;

			// Token: 0x040004EE RID: 1262
			public int previousNsIndex;
		}
	}
}
