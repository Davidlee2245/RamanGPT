using System;
using System.Collections.Generic;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001BD RID: 445
	public sealed class ResourceElementSet
	{
		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06001844 RID: 6212 RVA: 0x0004C922 File Offset: 0x0004AB22
		public int Count
		{
			get
			{
				return this.dict.Count;
			}
		}

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06001845 RID: 6213 RVA: 0x0004C92F File Offset: 0x0004AB2F
		public IEnumerable<ResourceElement> ResourceElements
		{
			get
			{
				return this.dict.Values;
			}
		}

		// Token: 0x06001846 RID: 6214 RVA: 0x0004C93C File Offset: 0x0004AB3C
		public void Add(ResourceElement elem)
		{
			this.dict[elem.Name] = elem;
		}

		// Token: 0x04000883 RID: 2179
		private readonly Dictionary<string, ResourceElement> dict = new Dictionary<string, ResourceElement>(StringComparer.Ordinal);
	}
}
