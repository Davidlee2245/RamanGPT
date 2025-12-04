using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002C3 RID: 707
	internal class SymbolsDictionary
	{
		// Token: 0x06001DD3 RID: 7635 RVA: 0x00108F6F File Offset: 0x00107B6F
		public SymbolsDictionary()
		{
			this._names = new Hashtable();
			this._particles = new ArrayList();
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06001DD4 RID: 7636 RVA: 0x00108F94 File Offset: 0x00107B94
		public int Count
		{
			get
			{
				return this._last + 1;
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x00108F9E File Offset: 0x00107B9E
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x00108FA6 File Offset: 0x00107BA6
		public bool IsUpaEnforced
		{
			get
			{
				return this._isUpaEnforced;
			}
			set
			{
				this._isUpaEnforced = value;
			}
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x00108FB0 File Offset: 0x00107BB0
		public int AddName(XmlQualifiedName name, object particle)
		{
			object obj = this._names[name];
			if (obj != null)
			{
				int num = (int)obj;
				if (this._particles[num] != particle)
				{
					this._isUpaEnforced = false;
				}
				return num;
			}
			this._names.Add(name, this._last);
			this._particles.Add(particle);
			int last = this._last;
			this._last = last + 1;
			return last;
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x00109024 File Offset: 0x00107C24
		public void AddNamespaceList(NamespaceList list, object particle, bool allowLocal)
		{
			switch (list.Type)
			{
			case NamespaceList.ListType.Any:
				this._particleLast = particle;
				return;
			case NamespaceList.ListType.Other:
				this.AddWildcard(list.Excluded, null);
				if (!allowLocal)
				{
					this.AddWildcard(string.Empty, null);
					return;
				}
				break;
			case NamespaceList.ListType.Set:
				foreach (object obj in list.Enumerate)
				{
					string wildcard = (string)obj;
					this.AddWildcard(wildcard, particle);
				}
				break;
			default:
				return;
			}
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x001090C0 File Offset: 0x00107CC0
		private void AddWildcard(string wildcard, object particle)
		{
			if (this._wildcards == null)
			{
				this._wildcards = new Hashtable();
			}
			object obj = this._wildcards[wildcard];
			if (obj == null)
			{
				this._wildcards.Add(wildcard, this._last);
				this._particles.Add(particle);
				this._last++;
				return;
			}
			if (particle != null)
			{
				this._particles[(int)obj] = particle;
			}
		}

		// Token: 0x06001DDA RID: 7642 RVA: 0x00109138 File Offset: 0x00107D38
		public ICollection GetNamespaceListSymbols(NamespaceList list)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this._names.Keys)
			{
				XmlQualifiedName xmlQualifiedName = (XmlQualifiedName)obj;
				if (xmlQualifiedName != XmlQualifiedName.Empty && list.Allows(xmlQualifiedName))
				{
					arrayList.Add(this._names[xmlQualifiedName]);
				}
			}
			if (this._wildcards != null)
			{
				foreach (object obj2 in this._wildcards.Keys)
				{
					string text = (string)obj2;
					if (list.Allows(text))
					{
						arrayList.Add(this._wildcards[text]);
					}
				}
			}
			if (list.Type == NamespaceList.ListType.Any || list.Type == NamespaceList.ListType.Other)
			{
				arrayList.Add(this._last);
			}
			return arrayList;
		}

		// Token: 0x1700090D RID: 2317
		public int this[XmlQualifiedName name]
		{
			get
			{
				object obj = this._names[name];
				if (obj != null)
				{
					return (int)obj;
				}
				if (this._wildcards != null)
				{
					obj = this._wildcards[name.Namespace];
					if (obj != null)
					{
						return (int)obj;
					}
				}
				return this._last;
			}
		}

		// Token: 0x06001DDC RID: 7644 RVA: 0x001092A4 File Offset: 0x00107EA4
		public bool Exists(XmlQualifiedName name)
		{
			return this._names[name] != null;
		}

		// Token: 0x06001DDD RID: 7645 RVA: 0x001092C4 File Offset: 0x00107EC4
		public object GetParticle(int symbol)
		{
			if (symbol != this._last)
			{
				return this._particles[symbol];
			}
			return this._particleLast;
		}

		// Token: 0x06001DDE RID: 7646 RVA: 0x001092E4 File Offset: 0x00107EE4
		public string NameOf(int symbol)
		{
			foreach (object obj in this._names)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if ((int)dictionaryEntry.Value == symbol)
				{
					return ((XmlQualifiedName)dictionaryEntry.Key).ToString();
				}
			}
			if (this._wildcards != null)
			{
				foreach (object obj2 in this._wildcards)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
					if ((int)dictionaryEntry2.Value == symbol)
					{
						return (string)dictionaryEntry2.Key + ":*";
					}
				}
			}
			return "##other:*";
		}

		// Token: 0x04000FED RID: 4077
		private int _last;

		// Token: 0x04000FEE RID: 4078
		private readonly Hashtable _names;

		// Token: 0x04000FEF RID: 4079
		private Hashtable _wildcards;

		// Token: 0x04000FF0 RID: 4080
		private readonly ArrayList _particles;

		// Token: 0x04000FF1 RID: 4081
		private object _particleLast;

		// Token: 0x04000FF2 RID: 4082
		private bool _isUpaEnforced = true;
	}
}
