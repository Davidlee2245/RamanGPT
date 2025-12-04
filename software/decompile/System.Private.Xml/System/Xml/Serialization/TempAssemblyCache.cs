using System;
using System.Collections.Generic;

namespace System.Xml.Serialization
{
	// Token: 0x020005A0 RID: 1440
	internal class TempAssemblyCache
	{
		// Token: 0x17000EB7 RID: 3767
		internal TempAssembly this[string ns, object o]
		{
			get
			{
				TempAssembly result;
				this._cache.TryGetValue(new TempAssemblyCacheKey(ns, o), out result);
				return result;
			}
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x00196210 File Offset: 0x00194E10
		internal void Add(string ns, object o, TempAssembly assembly)
		{
			TempAssemblyCacheKey key = new TempAssemblyCacheKey(ns, o);
			lock (this)
			{
				TempAssembly tempAssembly;
				if (!this._cache.TryGetValue(key, out tempAssembly) || tempAssembly != assembly)
				{
					Dictionary<TempAssemblyCacheKey, TempAssembly> dictionary = new Dictionary<TempAssemblyCacheKey, TempAssembly>(this._cache);
					dictionary[key] = assembly;
					this._cache = dictionary;
				}
			}
		}

		// Token: 0x040020E9 RID: 8425
		private Dictionary<TempAssemblyCacheKey, TempAssembly> _cache = new Dictionary<TempAssemblyCacheKey, TempAssembly>();
	}
}
