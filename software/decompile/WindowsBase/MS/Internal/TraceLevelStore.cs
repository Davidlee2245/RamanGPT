using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000057 RID: 87
	internal static class TraceLevelStore
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x000316C8 File Offset: 0x0002FCC8
		internal static PresentationTraceLevel GetTraceLevel(object element)
		{
			PresentationTraceLevel result;
			if (element == null || TraceLevelStore._dictionary.Count == 0)
			{
				result = PresentationTraceLevel.None;
			}
			else
			{
				Dictionary<TraceLevelStore.Key, PresentationTraceLevel> dictionary = TraceLevelStore._dictionary;
				lock (dictionary)
				{
					TraceLevelStore.Key key = new TraceLevelStore.Key(element);
					if (!TraceLevelStore._dictionary.TryGetValue(key, out result))
					{
						result = PresentationTraceLevel.None;
					}
				}
			}
			return result;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00031730 File Offset: 0x0002FD30
		internal static void SetTraceLevel(object element, PresentationTraceLevel traceLevel)
		{
			if (element == null)
			{
				return;
			}
			Dictionary<TraceLevelStore.Key, PresentationTraceLevel> dictionary = TraceLevelStore._dictionary;
			lock (dictionary)
			{
				TraceLevelStore.Key key = new TraceLevelStore.Key(element, true);
				if (traceLevel > PresentationTraceLevel.None)
				{
					TraceLevelStore._dictionary[key] = traceLevel;
				}
				else
				{
					TraceLevelStore._dictionary.Remove(key);
				}
			}
		}

		// Token: 0x040008A5 RID: 2213
		private static Dictionary<TraceLevelStore.Key, PresentationTraceLevel> _dictionary = new Dictionary<TraceLevelStore.Key, PresentationTraceLevel>();

		// Token: 0x020002D7 RID: 727
		private struct Key
		{
			// Token: 0x06001548 RID: 5448 RVA: 0x0005FF21 File Offset: 0x0005E521
			internal Key(object element, bool useWeakRef)
			{
				this._element = new WeakReference(element);
				this._hashcode = element.GetHashCode();
			}

			// Token: 0x06001549 RID: 5449 RVA: 0x0005FF3B File Offset: 0x0005E53B
			internal Key(object element)
			{
				this._element = element;
				this._hashcode = element.GetHashCode();
			}

			// Token: 0x0600154A RID: 5450 RVA: 0x0005FF50 File Offset: 0x0005E550
			public override int GetHashCode()
			{
				return this._hashcode;
			}

			// Token: 0x0600154B RID: 5451 RVA: 0x0005FF58 File Offset: 0x0005E558
			public override bool Equals(object o)
			{
				if (!(o is TraceLevelStore.Key))
				{
					return false;
				}
				TraceLevelStore.Key key = (TraceLevelStore.Key)o;
				if (this._hashcode != key._hashcode)
				{
					return false;
				}
				WeakReference weakReference = this._element as WeakReference;
				object obj = (weakReference != null) ? weakReference.Target : this._element;
				weakReference = (key._element as WeakReference);
				object obj2 = (weakReference != null) ? weakReference.Target : key._element;
				if (obj != null && obj2 != null)
				{
					return obj == obj2;
				}
				return this._element == key._element;
			}

			// Token: 0x0600154C RID: 5452 RVA: 0x0005FFDB File Offset: 0x0005E5DB
			public static bool operator ==(TraceLevelStore.Key key1, TraceLevelStore.Key key2)
			{
				return key1.Equals(key2);
			}

			// Token: 0x0600154D RID: 5453 RVA: 0x0005FFF0 File Offset: 0x0005E5F0
			public static bool operator !=(TraceLevelStore.Key key1, TraceLevelStore.Key key2)
			{
				return !key1.Equals(key2);
			}

			// Token: 0x04001968 RID: 6504
			private object _element;

			// Token: 0x04001969 RID: 6505
			private int _hashcode;
		}
	}
}
