using System;
using System.Collections.Specialized;
using System.Reflection;
using MS.Internal.Hashing.WindowsBase;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000040 RID: 64
	[FriendAccessAllowed]
	internal static class BaseHashHelper
	{
		// Token: 0x06000361 RID: 865 RVA: 0x0002FF25 File Offset: 0x0002E525
		static BaseHashHelper()
		{
			HashHelper.Initialize();
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0002FF38 File Offset: 0x0002E538
		[FriendAccessAllowed]
		internal static void RegisterTypes(Assembly assembly, Type[] types)
		{
			HybridDictionary value = BaseHashHelper.DictionaryFromList(types);
			HybridDictionary table = BaseHashHelper._table;
			lock (table)
			{
				BaseHashHelper._table[assembly] = value;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0002FF84 File Offset: 0x0002E584
		[FriendAccessAllowed]
		internal static bool HasReliableHashCode(object item)
		{
			if (item == null)
			{
				return false;
			}
			Type type = item.GetType();
			Assembly assembly = type.Assembly;
			HybridDictionary table = BaseHashHelper._table;
			HybridDictionary hybridDictionary;
			lock (table)
			{
				hybridDictionary = (HybridDictionary)BaseHashHelper._table[assembly];
			}
			if (hybridDictionary == null)
			{
				hybridDictionary = new HybridDictionary();
				table = BaseHashHelper._table;
				lock (table)
				{
					BaseHashHelper._table[assembly] = hybridDictionary;
				}
			}
			return !hybridDictionary.Contains(type);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0003002C File Offset: 0x0002E62C
		private static HybridDictionary DictionaryFromList(Type[] types)
		{
			HybridDictionary hybridDictionary = new HybridDictionary(types.Length);
			for (int i = 0; i < types.Length; i++)
			{
				hybridDictionary.Add(types[i], null);
			}
			return hybridDictionary;
		}

		// Token: 0x04000868 RID: 2152
		private static HybridDictionary _table = new HybridDictionary(3);
	}
}
