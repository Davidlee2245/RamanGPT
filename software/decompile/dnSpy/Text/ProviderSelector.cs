using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x0200003B RID: 59
	internal sealed class ProviderSelector<TProvider, TProviderMetadata> where TProviderMetadata : IContentTypeMetadata
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0000DB94 File Offset: 0x0000BD94
		public ProviderSelector(IContentTypeRegistryService contentTypeRegistryService, IEnumerable<Lazy<TProvider, TProviderMetadata>> providers)
		{
			if (contentTypeRegistryService == null)
			{
				throw new ArgumentNullException("contentTypeRegistryService");
			}
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.dict = new Dictionary<IContentType, Lazy<TProvider, TProviderMetadata>[]>();
			this.providers = providers.ToArray<Lazy<TProvider, TProviderMetadata>>();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		public IEnumerable<Lazy<TProvider, TProviderMetadata>> GetProviders(IContentType contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			Lazy<TProvider, TProviderMetadata>[] result;
			if (!this.dict.TryGetValue(contentType, out result))
			{
				result = (this.dict[contentType] = this.CreateProviderList(contentType));
			}
			return result;
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000DC10 File Offset: 0x0000BE10
		private Lazy<TProvider, TProviderMetadata>[] CreateProviderList(IContentType contentType)
		{
			List<ValueTuple<Lazy<TProvider, TProviderMetadata>, int>> list = null;
			foreach (Lazy<TProvider, TProviderMetadata> provider in this.providers)
			{
				TProviderMetadata metadata = provider.Metadata;
				foreach (string ctString in metadata.ContentTypes)
				{
					IContentType ct = this.contentTypeRegistryService.GetContentType(ctString);
					if (ct != null)
					{
						int dist = this.GetDistance(ct, contentType);
						if (dist >= 0)
						{
							if (list == null)
							{
								list = new List<ValueTuple<Lazy<TProvider, TProviderMetadata>, int>>();
							}
							list.Add(new ValueTuple<Lazy<TProvider, TProviderMetadata>, int>(provider, dist));
						}
					}
				}
			}
			if (list == null)
			{
				return Array.Empty<Lazy<TProvider, TProviderMetadata>>();
			}
			list.Sort(([TupleElementNames(new string[]
			{
				"lz",
				"dist"
			})] ValueTuple<Lazy<TProvider, TProviderMetadata>, int> a, [TupleElementNames(new string[]
			{
				"lz",
				"dist"
			})] ValueTuple<Lazy<TProvider, TProviderMetadata>, int> b) => a.Item2 - b.Item2);
			return (from a in list
			select a.Item1).ToArray<Lazy<TProvider, TProviderMetadata>>();
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x0000DD20 File Offset: 0x0000BF20
		private int GetDistance(IContentType baseType, IContentType other)
		{
			if (baseType == other)
			{
				return 0;
			}
			foreach (IContentType bt in other.BaseTypes)
			{
				int dist = this.GetDistance(baseType, bt);
				if (dist >= 0)
				{
					return dist + 1;
				}
			}
			return -1;
		}

		// Token: 0x040000A9 RID: 169
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040000AA RID: 170
		private readonly Dictionary<IContentType, Lazy<TProvider, TProviderMetadata>[]> dict;

		// Token: 0x040000AB RID: 171
		private readonly Lazy<TProvider, TProviderMetadata>[] providers;
	}
}
