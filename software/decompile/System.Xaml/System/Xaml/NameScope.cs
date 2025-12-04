using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows.Markup;

namespace System.Xaml
{
	// Token: 0x02000005 RID: 5
	internal class NameScope : INameScopeDictionary, INameScope, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x0600000E RID: 14 RVA: 0x00019C04 File Offset: 0x00018A04
		public void RegisterName(string name, object scopedElement)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (scopedElement == null)
			{
				throw new ArgumentNullException("scopedElement");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Get("NameScopeNameNotEmptyString"));
			}
			if (!NameValidationHelper.IsValidIdentifierName(name))
			{
				throw new ArgumentException(SR.Get("NameScopeInvalidIdentifierName", new object[]
				{
					name
				}));
			}
			if (this._nameMap == null)
			{
				this._nameMap = new HybridDictionary();
				this._nameMap[name] = scopedElement;
				return;
			}
			object obj = this._nameMap[name];
			if (obj == null)
			{
				this._nameMap[name] = scopedElement;
				return;
			}
			if (scopedElement != obj)
			{
				throw new ArgumentException(SR.Get("NameScopeDuplicateNamesNotAllowed", new object[]
				{
					name
				}));
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00019CC4 File Offset: 0x00018AC4
		public void UnregisterName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Get("NameScopeNameNotEmptyString"));
			}
			if (this._nameMap != null && this._nameMap[name] != null)
			{
				this._nameMap.Remove(name);
				return;
			}
			throw new ArgumentException(SR.Get("NameScopeNameNotFound", new object[]
			{
				name
			}));
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00019D33 File Offset: 0x00018B33
		public object FindName(string name)
		{
			if (this._nameMap == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			return this._nameMap[name];
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00019D53 File Offset: 0x00018B53
		private IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return new NameScope.Enumerator(this._nameMap);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00019D60 File Offset: 0x00018B60
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00019D60 File Offset: 0x00018B60
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00019D68 File Offset: 0x00018B68
		public int Count
		{
			get
			{
				if (this._nameMap == null)
				{
					return 0;
				}
				return this._nameMap.Count;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00019ACB File Offset: 0x000188CB
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00019D7F File Offset: 0x00018B7F
		public void Clear()
		{
			this._nameMap = null;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00019D88 File Offset: 0x00018B88
		public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			if (this._nameMap == null)
			{
				array = null;
				return;
			}
			foreach (object obj in this._nameMap)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				array[arrayIndex++] = new KeyValuePair<string, object>((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00019E0C File Offset: 0x00018C0C
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this.Contains(item) && item.Value == this[item.Key] && this.Remove(item.Key);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00019E40 File Offset: 0x00018C40
		public void Add(KeyValuePair<string, object> item)
		{
			if (item.Key == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"item.Key"
				}), "item");
			}
			if (item.Value == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"item.Value"
				}), "item");
			}
			this.Add(item.Key, item.Value);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00019EB9 File Offset: 0x00018CB9
		public bool Contains(KeyValuePair<string, object> item)
		{
			if (item.Key == null)
			{
				throw new ArgumentException(SR.Get("ReferenceIsNull", new object[]
				{
					"item.Key"
				}), "item");
			}
			return this.ContainsKey(item.Key);
		}

		// Token: 0x17000006 RID: 6
		public object this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return this.FindName(key);
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.RegisterName(key, value);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00019F31 File Offset: 0x00018D31
		public void Add(string key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.RegisterName(key, value);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00019F49 File Offset: 0x00018D49
		public bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.FindName(key) != null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00019F63 File Offset: 0x00018D63
		public bool Remove(string key)
		{
			if (!this.ContainsKey(key))
			{
				return false;
			}
			this.UnregisterName(key);
			return true;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00019F78 File Offset: 0x00018D78
		public bool TryGetValue(string key, out object value)
		{
			if (!this.ContainsKey(key))
			{
				value = null;
				return false;
			}
			value = this.FindName(key);
			return true;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00019F94 File Offset: 0x00018D94
		public ICollection<string> Keys
		{
			get
			{
				if (this._nameMap == null)
				{
					return null;
				}
				List<string> list = new List<string>();
				foreach (object obj in this._nameMap.Keys)
				{
					string item = (string)obj;
					list.Add(item);
				}
				return list;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000022 RID: 34 RVA: 0x0001A004 File Offset: 0x00018E04
		public ICollection<object> Values
		{
			get
			{
				if (this._nameMap == null)
				{
					return null;
				}
				List<object> list = new List<object>();
				foreach (object item in this._nameMap.Values)
				{
					list.Add(item);
				}
				return list;
			}
		}

		// Token: 0x0400014F RID: 335
		private HybridDictionary _nameMap;

		// Token: 0x020000EA RID: 234
		private class Enumerator : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			// Token: 0x06000AED RID: 2797 RVA: 0x0003D364 File Offset: 0x0003C164
			public Enumerator(HybridDictionary nameMap)
			{
				this._enumerator = null;
				if (nameMap != null)
				{
					this._enumerator = nameMap.GetEnumerator();
				}
			}

			// Token: 0x06000AEE RID: 2798 RVA: 0x000342D1 File Offset: 0x000330D1
			public void Dispose()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0003D384 File Offset: 0x0003C184
			public KeyValuePair<string, object> Current
			{
				get
				{
					if (this._enumerator == null)
					{
						return default(KeyValuePair<string, object>);
					}
					return new KeyValuePair<string, object>((string)this._enumerator.Key, this._enumerator.Value);
				}
			}

			// Token: 0x06000AF0 RID: 2800 RVA: 0x0003D3C3 File Offset: 0x0003C1C3
			public bool MoveNext()
			{
				return this._enumerator != null && this._enumerator.MoveNext();
			}

			// Token: 0x17000331 RID: 817
			// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0003D3DA File Offset: 0x0003C1DA
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000AF2 RID: 2802 RVA: 0x0003D3E7 File Offset: 0x0003C1E7
			void IEnumerator.Reset()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Reset();
				}
			}

			// Token: 0x040004F9 RID: 1273
			private IDictionaryEnumerator _enumerator;
		}
	}
}
