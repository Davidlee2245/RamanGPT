using System;
using System.Collections;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Utility
{
	// Token: 0x02000021 RID: 33
	internal sealed class HashObjectMap : FrugalMapBase
	{
		// Token: 0x06000281 RID: 641 RVA: 0x00029596 File Offset: 0x00027B96
		public override FrugalMapStoreState InsertEntry(int key, object value)
		{
			if (this._entries == null)
			{
				this._entries = new Hashtable(163);
			}
			this._entries[key] = ((value != HashObjectMap.NullValue && value != null) ? value : HashObjectMap.NullValue);
			return FrugalMapStoreState.Success;
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000295D5 File Offset: 0x00027BD5
		public override void RemoveEntry(int key)
		{
			this._entries.Remove(key);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x000295E8 File Offset: 0x00027BE8
		public override object Search(int key)
		{
			object obj = this._entries[key];
			if (obj == HashObjectMap.NullValue || obj == null)
			{
				return DependencyProperty.UnsetValue;
			}
			return obj;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0002771B File Offset: 0x00025D1B
		public override void Sort()
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0002961C File Offset: 0x00027C1C
		public override void GetKeyValuePair(int index, out int key, out object value)
		{
			if (index >= this._entries.Count)
			{
				value = DependencyProperty.UnsetValue;
				key = int.MaxValue;
				throw new ArgumentOutOfRangeException("index");
			}
			IDictionaryEnumerator enumerator = this._entries.GetEnumerator();
			enumerator.MoveNext();
			for (int i = 0; i < index; i++)
			{
				enumerator.MoveNext();
			}
			key = (int)enumerator.Key;
			if (enumerator.Value != HashObjectMap.NullValue && enumerator.Value != null)
			{
				value = enumerator.Value;
				return;
			}
			value = DependencyProperty.UnsetValue;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000296A8 File Offset: 0x00027CA8
		public override void Iterate(ArrayList list, FrugalMapIterationCallback callback)
		{
			IDictionaryEnumerator enumerator = this._entries.GetEnumerator();
			while (enumerator.MoveNext())
			{
				int key = (int)enumerator.Key;
				object value;
				if (enumerator.Value != HashObjectMap.NullValue && enumerator.Value != null)
				{
					value = enumerator.Value;
				}
				else
				{
					value = DependencyProperty.UnsetValue;
				}
				callback(list, key, value);
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00029704 File Offset: 0x00027D04
		public override void Promote(FrugalMapBase newMap)
		{
			throw new InvalidOperationException(SR.Get("FrugalMap_CannotPromoteBeyondHashtable"));
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00029715 File Offset: 0x00027D15
		public override int Count
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x040007FC RID: 2044
		internal const int MINSIZE = 163;

		// Token: 0x040007FD RID: 2045
		private static object NullValue = new object();

		// Token: 0x040007FE RID: 2046
		internal Hashtable _entries;
	}
}
