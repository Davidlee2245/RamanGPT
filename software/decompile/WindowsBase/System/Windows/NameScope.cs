using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000150 RID: 336
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class NameScope : INameScopeDictionary, INameScope, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x06000C35 RID: 3125 RVA: 0x0004EB24 File Offset: 0x0004D124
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
			if (name == string.Empty)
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
			}
			else
			{
				object obj = this._nameMap[name];
				if (obj == null)
				{
					this._nameMap[name] = scopedElement;
				}
				else if (scopedElement != obj)
				{
					throw new ArgumentException(SR.Get("NameScopeDuplicateNamesNotAllowed", new object[]
					{
						name
					}));
				}
			}
			if (TraceNameScope.IsEnabled)
			{
				TraceNameScope.TraceActivityItem(TraceNameScope.RegisterName, this, name, scopedElement);
			}
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0004EC00 File Offset: 0x0004D200
		public void UnregisterName(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name == string.Empty)
			{
				throw new ArgumentException(SR.Get("NameScopeNameNotEmptyString"));
			}
			if (this._nameMap != null && this._nameMap[name] != null)
			{
				this._nameMap.Remove(name);
				if (TraceNameScope.IsEnabled)
				{
					TraceNameScope.TraceActivityItem(TraceNameScope.UnregisterName, this, name);
				}
				return;
			}
			throw new ArgumentException(SR.Get("NameScopeNameNotFound", new object[]
			{
				name
			}));
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0004EC89 File Offset: 0x0004D289
		public object FindName(string name)
		{
			if (this._nameMap == null || name == null || name == string.Empty)
			{
				return null;
			}
			return this._nameMap[name];
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0004ECB4 File Offset: 0x0004D2B4
		internal static INameScope NameScopeFromObject(object obj)
		{
			INameScope nameScope = obj as INameScope;
			if (nameScope == null)
			{
				DependencyObject dependencyObject = obj as DependencyObject;
				if (dependencyObject != null)
				{
					nameScope = NameScope.GetNameScope(dependencyObject);
				}
			}
			return nameScope;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0004ECDD File Offset: 0x0004D2DD
		public static void SetNameScope(DependencyObject dependencyObject, INameScope value)
		{
			if (dependencyObject == null)
			{
				throw new ArgumentNullException("dependencyObject");
			}
			dependencyObject.SetValue(NameScope.NameScopeProperty, value);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0004ECF9 File Offset: 0x0004D2F9
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public static INameScope GetNameScope(DependencyObject dependencyObject)
		{
			if (dependencyObject == null)
			{
				throw new ArgumentNullException("dependencyObject");
			}
			return (INameScope)dependencyObject.GetValue(NameScope.NameScopeProperty);
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0004ED19 File Offset: 0x0004D319
		private IEnumerator<KeyValuePair<string, object>> GetEnumerator()
		{
			return new NameScope.Enumerator(this._nameMap);
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0004ED26 File Offset: 0x0004D326
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x0004ED26 File Offset: 0x0004D326
		IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x0004ED2E File Offset: 0x0004D32E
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

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x000312DA File Offset: 0x0002F8DA
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C40 RID: 3136 RVA: 0x0004ED45 File Offset: 0x0004D345
		public void Clear()
		{
			this._nameMap = null;
		}

		// Token: 0x06000C41 RID: 3137 RVA: 0x0004ED50 File Offset: 0x0004D350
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

		// Token: 0x06000C42 RID: 3138 RVA: 0x0004EDD4 File Offset: 0x0004D3D4
		public bool Remove(KeyValuePair<string, object> item)
		{
			return this.Contains(item) && item.Value == this[item.Key] && this.Remove(item.Key);
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x0004EE08 File Offset: 0x0004D408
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

		// Token: 0x06000C44 RID: 3140 RVA: 0x0004EE81 File Offset: 0x0004D481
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

		// Token: 0x1700023E RID: 574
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

		// Token: 0x06000C47 RID: 3143 RVA: 0x0004EEF9 File Offset: 0x0004D4F9
		public void Add(string key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.RegisterName(key, value);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0004EF11 File Offset: 0x0004D511
		public bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.FindName(key) != null;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0004EF2B File Offset: 0x0004D52B
		public bool Remove(string key)
		{
			if (!this.ContainsKey(key))
			{
				return false;
			}
			this.UnregisterName(key);
			return true;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0004EF40 File Offset: 0x0004D540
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

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x0004EF5C File Offset: 0x0004D55C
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

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x0004EFCC File Offset: 0x0004D5CC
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

		// Token: 0x040011BB RID: 4539
		public static readonly DependencyProperty NameScopeProperty = DependencyProperty.RegisterAttached("NameScope", typeof(INameScope), typeof(NameScope));

		// Token: 0x040011BC RID: 4540
		private HybridDictionary _nameMap;

		// Token: 0x02000316 RID: 790
		private class Enumerator : IEnumerator<KeyValuePair<string, object>>, IEnumerator, IDisposable
		{
			// Token: 0x060016B9 RID: 5817 RVA: 0x00061943 File Offset: 0x0005FF43
			public Enumerator(HybridDictionary nameMap)
			{
				this._enumerator = null;
				if (nameMap != null)
				{
					this._enumerator = nameMap.GetEnumerator();
				}
			}

			// Token: 0x060016BA RID: 5818 RVA: 0x0005E970 File Offset: 0x0005CF70
			public void Dispose()
			{
				GC.SuppressFinalize(this);
			}

			// Token: 0x1700039E RID: 926
			// (get) Token: 0x060016BB RID: 5819 RVA: 0x00061964 File Offset: 0x0005FF64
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

			// Token: 0x060016BC RID: 5820 RVA: 0x000619A3 File Offset: 0x0005FFA3
			public bool MoveNext()
			{
				return this._enumerator != null && this._enumerator.MoveNext();
			}

			// Token: 0x1700039F RID: 927
			// (get) Token: 0x060016BD RID: 5821 RVA: 0x000619BA File Offset: 0x0005FFBA
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060016BE RID: 5822 RVA: 0x000619C7 File Offset: 0x0005FFC7
			void IEnumerator.Reset()
			{
				if (this._enumerator != null)
				{
					this._enumerator.Reset();
				}
			}

			// Token: 0x04001A18 RID: 6680
			private IDictionaryEnumerator _enumerator;
		}
	}
}
