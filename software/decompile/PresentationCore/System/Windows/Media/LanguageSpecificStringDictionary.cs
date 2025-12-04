using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200013A RID: 314
	public sealed class LanguageSpecificStringDictionary : IDictionary<XmlLanguage, string>, ICollection<KeyValuePair<XmlLanguage, string>>, IEnumerable<KeyValuePair<XmlLanguage, string>>, IEnumerable, IDictionary, ICollection
	{
		// Token: 0x06001035 RID: 4149 RVA: 0x000AFEB3 File Offset: 0x000AE4B3
		internal LanguageSpecificStringDictionary(IDictionary<XmlLanguage, string> innerDictionary)
		{
			this._innerDictionary = innerDictionary;
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x000AFEC2 File Offset: 0x000AE4C2
		[CLSCompliant(false)]
		public IEnumerator<KeyValuePair<XmlLanguage, string>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x000AFECF File Offset: 0x000AE4CF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new LanguageSpecificStringDictionary.EntryEnumerator(this._innerDictionary);
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x000AFECF File Offset: 0x000AE4CF
		IDictionaryEnumerator IDictionary.GetEnumerator()
		{
			return new LanguageSpecificStringDictionary.EntryEnumerator(this._innerDictionary);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x000AFEDC File Offset: 0x000AE4DC
		public bool TryGetValue(XmlLanguage key, out string value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x000AFEEB File Offset: 0x000AE4EB
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x000AFEF8 File Offset: 0x000AE4F8
		public bool IsReadOnly
		{
			get
			{
				return this._innerDictionary.IsReadOnly;
			}
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x000AFF05 File Offset: 0x000AE505
		[CLSCompliant(false)]
		public void Add(KeyValuePair<XmlLanguage, string> item)
		{
			this.Add(item.Key, item.Value);
		}

		// Token: 0x0600103D RID: 4157 RVA: 0x000AFF1B File Offset: 0x000AE51B
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x000AFF28 File Offset: 0x000AE528
		[CLSCompliant(false)]
		public bool Contains(KeyValuePair<XmlLanguage, string> item)
		{
			return this._innerDictionary.Contains(item);
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x000AFF38 File Offset: 0x000AE538
		[CLSCompliant(false)]
		public void CopyTo(KeyValuePair<XmlLanguage, string>[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this._innerDictionary.Count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			this._innerDictionary.CopyTo(array, index);
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x000AFFD4 File Offset: 0x000AE5D4
		[CLSCompliant(false)]
		public bool Remove(KeyValuePair<XmlLanguage, string> item)
		{
			return this._innerDictionary.Remove(item);
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x000AFFE2 File Offset: 0x000AE5E2
		object ICollection.SyncRoot
		{
			get
			{
				return this._innerDictionary;
			}
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x000AFFEC File Offset: 0x000AE5EC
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
			if (index >= array.Length)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_IndexGreaterThanOrEqualToArrayLength", new object[]
				{
					"index",
					"array"
				}));
			}
			if (this._innerDictionary.Count > array.Length - index)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_NumberOfElementsExceedsArrayLength", new object[]
				{
					index,
					"array"
				}));
			}
			DictionaryEntry[] array2 = array as DictionaryEntry[];
			if (array2 != null)
			{
				using (IEnumerator<KeyValuePair<XmlLanguage, string>> enumerator = this._innerDictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<XmlLanguage, string> keyValuePair = enumerator.Current;
						array2[index++] = new DictionaryEntry(keyValuePair.Key, keyValuePair.Value);
					}
					return;
				}
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(SR.Get("Collection_CopyTo_ArrayCannotBeMultidimensional"));
			}
			Type elementType = array.GetType().GetElementType();
			if (!elementType.IsAssignableFrom(typeof(DictionaryEntry)))
			{
				throw new ArgumentException(SR.Get("CannotConvertType", new object[]
				{
					typeof(DictionaryEntry),
					elementType
				}));
			}
			foreach (KeyValuePair<XmlLanguage, string> keyValuePair2 in this._innerDictionary)
			{
				array.SetValue(new DictionaryEntry(keyValuePair2.Key, keyValuePair2.Value), index++);
			}
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x000B01A0 File Offset: 0x000AE7A0
		public void Add(XmlLanguage key, string value)
		{
			this._innerDictionary.Add(key, this.ValidateValue(value));
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x000B01B5 File Offset: 0x000AE7B5
		public bool ContainsKey(XmlLanguage key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x000B01C3 File Offset: 0x000AE7C3
		public bool Remove(XmlLanguage key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x1700022F RID: 559
		public string this[XmlLanguage key]
		{
			get
			{
				return this._innerDictionary[key];
			}
			set
			{
				this._innerDictionary[key] = this.ValidateValue(value);
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x000B01F4 File Offset: 0x000AE7F4
		[CLSCompliant(false)]
		public ICollection<XmlLanguage> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x000B0201 File Offset: 0x000AE801
		[CLSCompliant(false)]
		public ICollection<string> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x000864F4 File Offset: 0x00084AF4
		bool IDictionary.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000233 RID: 563
		object IDictionary.this[object key]
		{
			get
			{
				XmlLanguage xmlLanguage = this.TryConvertKey(key);
				if (xmlLanguage == null)
				{
					return null;
				}
				return this._innerDictionary[xmlLanguage];
			}
			set
			{
				this._innerDictionary[this.ConvertKey(key)] = this.ConvertValue(value);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x000B0251 File Offset: 0x000AE851
		ICollection IDictionary.Keys
		{
			get
			{
				return new LanguageSpecificStringDictionary.KeyCollection(this._innerDictionary);
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x000B025E File Offset: 0x000AE85E
		ICollection IDictionary.Values
		{
			get
			{
				return new LanguageSpecificStringDictionary.ValueCollection(this._innerDictionary);
			}
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x000B026B File Offset: 0x000AE86B
		void IDictionary.Add(object key, object value)
		{
			this._innerDictionary.Add(this.ConvertKey(key), this.ConvertValue(value));
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x000B0288 File Offset: 0x000AE888
		bool IDictionary.Contains(object key)
		{
			XmlLanguage xmlLanguage = this.TryConvertKey(key);
			return xmlLanguage != null && this._innerDictionary.ContainsKey(xmlLanguage);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x000B02B0 File Offset: 0x000AE8B0
		void IDictionary.Remove(object key)
		{
			XmlLanguage xmlLanguage = this.TryConvertKey(key);
			if (xmlLanguage != null)
			{
				this._innerDictionary.Remove(xmlLanguage);
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x000B02D5 File Offset: 0x000AE8D5
		private string ValidateValue(string value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			return value;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x000B02E8 File Offset: 0x000AE8E8
		private string ConvertValue(object value)
		{
			string text = value as string;
			if (text != null)
			{
				return text;
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			throw new ArgumentException(SR.Get("UnexpectedParameterType", new object[]
			{
				value.GetType(),
				typeof(string)
			}), "value");
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000B0340 File Offset: 0x000AE940
		private XmlLanguage ConvertKey(object key)
		{
			XmlLanguage xmlLanguage = this.TryConvertKey(key);
			if (xmlLanguage != null)
			{
				return xmlLanguage;
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			throw new ArgumentException(SR.Get("CannotConvertType", new object[]
			{
				key.GetType(),
				typeof(XmlLanguage)
			}), "key");
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x000B0398 File Offset: 0x000AE998
		private XmlLanguage TryConvertKey(object key)
		{
			XmlLanguage xmlLanguage = key as XmlLanguage;
			if (xmlLanguage != null)
			{
				return xmlLanguage;
			}
			string text = key as string;
			if (text != null)
			{
				return XmlLanguage.GetLanguage(text);
			}
			return null;
		}

		// Token: 0x04000B83 RID: 2947
		private IDictionary<XmlLanguage, string> _innerDictionary;

		// Token: 0x02000613 RID: 1555
		private class EntryEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06003D75 RID: 15733 RVA: 0x00158FF0 File Offset: 0x001575F0
			internal EntryEnumerator(IDictionary<XmlLanguage, string> names)
			{
				this._innerDictionary = names;
				this._enumerator = names.GetEnumerator();
			}

			// Token: 0x06003D76 RID: 15734 RVA: 0x0015900B File Offset: 0x0015760B
			public bool MoveNext()
			{
				return this._enumerator.MoveNext();
			}

			// Token: 0x06003D77 RID: 15735 RVA: 0x00159018 File Offset: 0x00157618
			public void Reset()
			{
				this._enumerator = this._innerDictionary.GetEnumerator();
			}

			// Token: 0x17000D82 RID: 3458
			// (get) Token: 0x06003D78 RID: 15736 RVA: 0x0015902B File Offset: 0x0015762B
			public virtual object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x06003D79 RID: 15737 RVA: 0x00159038 File Offset: 0x00157638
			private KeyValuePair<XmlLanguage, string> GetCurrentEntry()
			{
				KeyValuePair<XmlLanguage, string> result = this._enumerator.Current;
				if (result.Key == null)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_VerifyContext"));
				}
				return result;
			}

			// Token: 0x17000D83 RID: 3459
			// (get) Token: 0x06003D7A RID: 15738 RVA: 0x0015906C File Offset: 0x0015766C
			public DictionaryEntry Entry
			{
				get
				{
					KeyValuePair<XmlLanguage, string> currentEntry = this.GetCurrentEntry();
					return new DictionaryEntry(currentEntry.Key, currentEntry.Value);
				}
			}

			// Token: 0x17000D84 RID: 3460
			// (get) Token: 0x06003D7B RID: 15739 RVA: 0x00159094 File Offset: 0x00157694
			public object Key
			{
				get
				{
					return this.GetCurrentEntry().Key;
				}
			}

			// Token: 0x17000D85 RID: 3461
			// (get) Token: 0x06003D7C RID: 15740 RVA: 0x001590B0 File Offset: 0x001576B0
			public object Value
			{
				get
				{
					return this.GetCurrentEntry().Value;
				}
			}

			// Token: 0x04002809 RID: 10249
			protected IDictionary<XmlLanguage, string> _innerDictionary;

			// Token: 0x0400280A RID: 10250
			protected IEnumerator<KeyValuePair<XmlLanguage, string>> _enumerator;
		}

		// Token: 0x02000614 RID: 1556
		private abstract class BaseCollection : ICollection, IEnumerable
		{
			// Token: 0x06003D7D RID: 15741 RVA: 0x001590CB File Offset: 0x001576CB
			internal BaseCollection(IDictionary<XmlLanguage, string> names)
			{
				this._innerDictionary = names;
			}

			// Token: 0x17000D86 RID: 3462
			// (get) Token: 0x06003D7E RID: 15742 RVA: 0x001590DA File Offset: 0x001576DA
			public int Count
			{
				get
				{
					return this._innerDictionary.Count;
				}
			}

			// Token: 0x06003D7F RID: 15743 RVA: 0x001590E8 File Offset: 0x001576E8
			public void CopyTo(Array array, int index)
			{
				foreach (object value in this)
				{
					array.SetValue(value, index++);
				}
			}

			// Token: 0x17000D87 RID: 3463
			// (get) Token: 0x06003D80 RID: 15744 RVA: 0x000864F4 File Offset: 0x00084AF4
			public bool IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000D88 RID: 3464
			// (get) Token: 0x06003D81 RID: 15745 RVA: 0x00159140 File Offset: 0x00157740
			public object SyncRoot
			{
				get
				{
					return this._innerDictionary;
				}
			}

			// Token: 0x06003D82 RID: 15746
			public abstract IEnumerator GetEnumerator();

			// Token: 0x0400280B RID: 10251
			protected IDictionary<XmlLanguage, string> _innerDictionary;
		}

		// Token: 0x02000615 RID: 1557
		private class KeyCollection : LanguageSpecificStringDictionary.BaseCollection
		{
			// Token: 0x06003D83 RID: 15747 RVA: 0x00159148 File Offset: 0x00157748
			internal KeyCollection(IDictionary<XmlLanguage, string> names) : base(names)
			{
			}

			// Token: 0x06003D84 RID: 15748 RVA: 0x00159151 File Offset: 0x00157751
			public override IEnumerator GetEnumerator()
			{
				return new LanguageSpecificStringDictionary.KeyCollection.KeyEnumerator(this._innerDictionary);
			}

			// Token: 0x02000616 RID: 1558
			private class KeyEnumerator : LanguageSpecificStringDictionary.EntryEnumerator
			{
				// Token: 0x06003D85 RID: 15749 RVA: 0x0015915E File Offset: 0x0015775E
				internal KeyEnumerator(IDictionary<XmlLanguage, string> names) : base(names)
				{
				}

				// Token: 0x17000D89 RID: 3465
				// (get) Token: 0x06003D86 RID: 15750 RVA: 0x00159167 File Offset: 0x00157767
				public override object Current
				{
					get
					{
						return base.Key;
					}
				}
			}
		}

		// Token: 0x02000617 RID: 1559
		private class ValueCollection : LanguageSpecificStringDictionary.BaseCollection
		{
			// Token: 0x06003D87 RID: 15751 RVA: 0x00159148 File Offset: 0x00157748
			internal ValueCollection(IDictionary<XmlLanguage, string> names) : base(names)
			{
			}

			// Token: 0x06003D88 RID: 15752 RVA: 0x0015916F File Offset: 0x0015776F
			public override IEnumerator GetEnumerator()
			{
				return new LanguageSpecificStringDictionary.ValueCollection.ValueEnumerator(this._innerDictionary);
			}

			// Token: 0x02000618 RID: 1560
			private class ValueEnumerator : LanguageSpecificStringDictionary.EntryEnumerator
			{
				// Token: 0x06003D89 RID: 15753 RVA: 0x0015915E File Offset: 0x0015775E
				internal ValueEnumerator(IDictionary<XmlLanguage, string> names) : base(names)
				{
				}

				// Token: 0x17000D8A RID: 3466
				// (get) Token: 0x06003D8A RID: 15754 RVA: 0x0015917C File Offset: 0x0015777C
				public override object Current
				{
					get
					{
						return base.Value;
					}
				}
			}
		}
	}
}
