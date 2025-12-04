using System;
using System.Collections;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200086D RID: 2157
	internal static class ImagingCache
	{
		// Token: 0x060054DE RID: 21726 RVA: 0x0019DCB1 File Offset: 0x0019C2B1
		internal static void AddToImageCache(Uri uri, object obj)
		{
			ImagingCache.AddToCache(uri, obj, ImagingCache._imageCache);
		}

		// Token: 0x060054DF RID: 21727 RVA: 0x0019DCBF File Offset: 0x0019C2BF
		internal static void RemoveFromImageCache(Uri uri)
		{
			ImagingCache.RemoveFromCache(uri, ImagingCache._imageCache);
		}

		// Token: 0x060054E0 RID: 21728 RVA: 0x0019DCCC File Offset: 0x0019C2CC
		internal static object CheckImageCache(Uri uri)
		{
			return ImagingCache.CheckCache(uri, ImagingCache._imageCache);
		}

		// Token: 0x060054E1 RID: 21729 RVA: 0x0019DCD9 File Offset: 0x0019C2D9
		internal static void AddToDecoderCache(Uri uri, object obj)
		{
			ImagingCache.AddToCache(uri, obj, ImagingCache._decoderCache);
		}

		// Token: 0x060054E2 RID: 21730 RVA: 0x0019DCE7 File Offset: 0x0019C2E7
		internal static void RemoveFromDecoderCache(Uri uri)
		{
			ImagingCache.RemoveFromCache(uri, ImagingCache._decoderCache);
		}

		// Token: 0x060054E3 RID: 21731 RVA: 0x0019DCF4 File Offset: 0x0019C2F4
		internal static object CheckDecoderCache(Uri uri)
		{
			return ImagingCache.CheckCache(uri, ImagingCache._decoderCache);
		}

		// Token: 0x060054E4 RID: 21732 RVA: 0x0019DD04 File Offset: 0x0019C304
		private static void AddToCache(Uri uri, object obj, Hashtable table)
		{
			lock (table)
			{
				if (!table.Contains(uri))
				{
					if (table.Count == ImagingCache.MAX_CACHE_SIZE)
					{
						ArrayList arrayList = new ArrayList();
						foreach (object obj2 in table)
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
							WeakReference weakReference = dictionaryEntry.Value as WeakReference;
							if (weakReference != null && weakReference.Target == null)
							{
								arrayList.Add(dictionaryEntry.Key);
							}
						}
						foreach (object key in arrayList)
						{
							table.Remove(key);
						}
					}
					if (table.Count != ImagingCache.MAX_CACHE_SIZE)
					{
						table[uri] = obj;
					}
				}
			}
		}

		// Token: 0x060054E5 RID: 21733 RVA: 0x0019DE24 File Offset: 0x0019C424
		private static void RemoveFromCache(Uri uri, Hashtable table)
		{
			lock (table)
			{
				if (table.Contains(uri))
				{
					table.Remove(uri);
				}
			}
		}

		// Token: 0x060054E6 RID: 21734 RVA: 0x0019DE6C File Offset: 0x0019C46C
		private static object CheckCache(Uri uri, Hashtable table)
		{
			object result;
			lock (table)
			{
				result = table[uri];
			}
			return result;
		}

		// Token: 0x04002F72 RID: 12146
		private static Hashtable _imageCache = new Hashtable();

		// Token: 0x04002F73 RID: 12147
		private static Hashtable _decoderCache = new Hashtable();

		// Token: 0x04002F74 RID: 12148
		private static int MAX_CACHE_SIZE = 300;
	}
}
