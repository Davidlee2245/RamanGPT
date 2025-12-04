using System;
using System.Collections.Generic;
using System.Reflection;
using dnSpy.Contracts.Resources;

namespace dnSpy.MainApp
{
	// Token: 0x020002B6 RID: 694
	internal sealed class ResourceManagerTokenCacheImpl : ResourceManagerTokenCache
	{
		// Token: 0x14000062 RID: 98
		// (add) Token: 0x0600180F RID: 6159 RVA: 0x0005FD1C File Offset: 0x0005DF1C
		// (remove) Token: 0x06001810 RID: 6160 RVA: 0x0005FD54 File Offset: 0x0005DF54
		public event EventHandler TokensUpdated;

		// Token: 0x06001811 RID: 6161 RVA: 0x0005FD89 File Offset: 0x0005DF89
		public ResourceManagerTokenCacheImpl()
		{
			this.lockObj = new object();
			this.tokensDict = new Dictionary<Assembly, int>();
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0005FDA8 File Offset: 0x0005DFA8
		public override bool TryGetResourceManagerGetMethodMetadataToken(Assembly assembly, out int getMethodMetadataToken)
		{
			object obj = this.lockObj;
			bool result;
			lock (obj)
			{
				result = (this.tokensDict.TryGetValue(assembly, out getMethodMetadataToken) && getMethodMetadataToken != 0);
			}
			return result;
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0005FDFC File Offset: 0x0005DFFC
		public override void SetResourceManagerGetMethodMetadataToken(Assembly assembly, int getMethodMetadataToken)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				this.tokensDict[assembly] = getMethodMetadataToken;
			}
			EventHandler tokensUpdated = this.TokensUpdated;
			if (tokensUpdated == null)
			{
				return;
			}
			tokensUpdated(this, EventArgs.Empty);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0005FE5C File Offset: 0x0005E05C
		public void SetTokens(Assembly[] assemblies, int[] tokens)
		{
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = 0; i < assemblies.Length; i++)
				{
					this.tokensDict[assemblies[i]] = tokens[i];
				}
			}
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0005FEB8 File Offset: 0x0005E0B8
		public int[] GetTokens(Assembly[] assemblies)
		{
			int[] tokens = new int[assemblies.Length];
			object obj = this.lockObj;
			lock (obj)
			{
				for (int i = 0; i < assemblies.Length; i++)
				{
					int token;
					if (this.tokensDict.TryGetValue(assemblies[i], out token))
					{
						tokens[i] = token;
					}
				}
			}
			return tokens;
		}

		// Token: 0x04000911 RID: 2321
		private readonly object lockObj;

		// Token: 0x04000912 RID: 2322
		private readonly Dictionary<Assembly, int> tokensDict;
	}
}
