using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows.Markup;
using System.Xaml.MS.Impl;

namespace System.Xaml
{
	// Token: 0x02000028 RID: 40
	internal class NameScopeDictionary : INameScopeDictionary, INameScope, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x0600014C RID: 332 RVA: 0x0001A070 File Offset: 0x00018E70
		public NameScopeDictionary()
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0001EFED File Offset: 0x0001DDED
		public NameScopeDictionary(INameScope underlyingNameScope)
		{
			this._names = new FrugalObjectList<string>();
			if (underlyingNameScope == null)
			{
				throw new ArgumentNullException("underlyingNameScope");
			}
			this._underlyingNameScope = underlyingNameScope;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001F018 File Offset: 0x0001DE18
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
			if (this._underlyingNameScope != null)
			{
				this._names.Add(name);
				this._underlyingNameScope.RegisterName(name, scopedElement);
				return;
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

		// Token: 0x0600014F RID: 335 RVA: 0x0001F0FC File Offset: 0x0001DEFC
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
			if (this._underlyingNameScope != null)
			{
				this._underlyingNameScope.UnregisterName(name);
				this._names.Remove(name);
				return;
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

		// Token: 0x06000150 RID: 336 RVA: 0x0001F190 File Offset: 0x0001DF90
		public object FindName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Get("NameScopeNameNotEmptyString"));
			}
			if (this._underlyingNameScope != null)
			{
				return this._underlyingNameScope.FindName(name);
			}
			if (this._nameMap == null)
			{
				return null;
			}
			return this._nameMap[name];
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0001F1EE File Offset: 0x0001DFEE
		internal INameScope UnderlyingNameScope
		{
			get
			{
				return this._underlyingNameScope;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001F1F6 File Offset: 0x0001DFF6
		private IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return new NameScopeDictionary.Enumerator(this);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001F1FE File Offset: 0x0001DFFE
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001F1F6 File Offset: 0x0001DFF6
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return new NameScopeDictionary.Enumerator(this);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0001F206 File Offset: 0x0001E006
		int ICollection<KeyValuePair<string, object>>.Count
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0001F206 File Offset: 0x0001E006
		bool ICollection<KeyValuePair<string, object>>.IsReadOnly
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001F206 File Offset: 0x0001E006
		void ICollection<KeyValuePair<string, object>>.Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001F206 File Offset: 0x0001E006
		void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001F206 File Offset: 0x0001E006
		bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001F206 File Offset: 0x0001E006
		void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0001F206 File Offset: 0x0001E006
		bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000057 RID: 87
		object IDictionary<string, object>.this[string key]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0001F206 File Offset: 0x0001E006
		void IDictionary<string, object>.Add(string key, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0001F206 File Offset: 0x0001E006
		bool IDictionary<string, object>.ContainsKey(string key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0001F206 File Offset: 0x0001E006
		bool IDictionary<string, object>.Remove(string key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0001F206 File Offset: 0x0001E006
		bool IDictionary<string, object>.TryGetValue(string key, out object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0001F206 File Offset: 0x0001E006
		ICollection<string> IDictionary<string, object>.Keys
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0001F206 File Offset: 0x0001E006
		ICollection<object> IDictionary<string, object>.Values
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x040001AA RID: 426
		private HybridDictionary _nameMap;

		// Token: 0x040001AB RID: 427
		private INameScope _underlyingNameScope;

		// Token: 0x040001AC RID: 428
		private FrugalObjectList<string> _names;

		// Token: 0x020000EE RID: 238
		private class Enumerator : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			// Token: 0x06000B09 RID: 2825 RVA: 0x0003D6FC File Offset: 0x0003C4FC
			public Enumerator(NameScopeDictionary nameScopeDictionary)
			{
				this._nameMap = nameScopeDictionary._nameMap;
				this._underlyingNameScope = nameScopeDictionary._underlyingNameScope;
				this._names = nameScopeDictionary._names;
				if (this._underlyingNameScope != null)
				{
					this.index = -1;
					return;
				}
				if (this._nameMap != null)
				{
					this.dictionaryEnumerator = this._nameMap.GetEnumerator();
				}
			}

			// Token: 0x06000B0A RID: 2826 RVA: 0x000342D1 File Offset: 0x000330D1
			public void Dispose()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x17000339 RID: 825
			// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0003D75C File Offset: 0x0003C55C
			public KeyValuePair<string, object> Current
			{
				get
				{
					if (this._underlyingNameScope != null)
					{
						string text = this._names[this.index];
						return new KeyValuePair<string, object>(text, this._underlyingNameScope.FindName(text));
					}
					if (this._nameMap != null)
					{
						return new KeyValuePair<string, object>((string)this.dictionaryEnumerator.Key, this.dictionaryEnumerator.Value);
					}
					return default(KeyValuePair<string, object>);
				}
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x0003D7C8 File Offset: 0x0003C5C8
			public bool MoveNext()
			{
				if (this._underlyingNameScope == null)
				{
					return this._nameMap != null && this.dictionaryEnumerator.MoveNext();
				}
				if (this.index == this._names.Count - 1)
				{
					return false;
				}
				this.index++;
				return true;
			}

			// Token: 0x1700033A RID: 826
			// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0003D819 File Offset: 0x0003C619
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06000B0E RID: 2830 RVA: 0x0003D826 File Offset: 0x0003C626
			void IEnumerator.Reset()
			{
				if (this._underlyingNameScope != null)
				{
					this.index = -1;
					return;
				}
				this.dictionaryEnumerator.Reset();
			}

			// Token: 0x04000508 RID: 1288
			private int index;

			// Token: 0x04000509 RID: 1289
			private IDictionaryEnumerator dictionaryEnumerator;

			// Token: 0x0400050A RID: 1290
			private HybridDictionary _nameMap;

			// Token: 0x0400050B RID: 1291
			private INameScope _underlyingNameScope;

			// Token: 0x0400050C RID: 1292
			private FrugalObjectList<string> _names;
		}
	}
}
