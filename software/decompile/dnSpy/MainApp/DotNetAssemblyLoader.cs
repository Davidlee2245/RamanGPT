using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace dnSpy.MainApp
{
	// Token: 0x0200028A RID: 650
	internal sealed class DotNetAssemblyLoader
	{
		// Token: 0x0600173F RID: 5951 RVA: 0x0005D59F File Offset: 0x0005B79F
		public DotNetAssemblyLoader(AssemblyLoadContext loadContext)
		{
			loadContext.Resolving += this.AssemblyLoadContext_Resolving;
			this.searchPaths = Array.Empty<string>();
			this.searchPathsHash = new HashSet<string>(StringComparer.Ordinal);
		}

		// Token: 0x06001740 RID: 5952 RVA: 0x0005D5D4 File Offset: 0x0005B7D4
		public void AddSearchPath(string path)
		{
			if (!Directory.Exists(path))
			{
				return;
			}
			if (!this.searchPathsHash.Add(path))
			{
				return;
			}
			string[] searchPaths = new string[this.searchPaths.Length + 1];
			Array.Copy(this.searchPaths, 0, searchPaths, 0, this.searchPaths.Length);
			searchPaths[searchPaths.Length - 1] = path;
			this.searchPaths = searchPaths;
		}

		// Token: 0x06001741 RID: 5953 RVA: 0x0005D630 File Offset: 0x0005B830
		private Assembly AssemblyLoadContext_Resolving(AssemblyLoadContext context, AssemblyName name)
		{
			foreach (string path in this.searchPaths)
			{
				foreach (string asmExt in DotNetAssemblyLoader.assemblyExtensions)
				{
					string filename = Path.Combine(path, name.Name + asmExt);
					if (File.Exists(filename))
					{
						return context.LoadFromAssemblyPath(filename);
					}
				}
			}
			return null;
		}

		// Token: 0x040008C0 RID: 2240
		private string[] searchPaths;

		// Token: 0x040008C1 RID: 2241
		private readonly HashSet<string> searchPathsHash;

		// Token: 0x040008C2 RID: 2242
		private static readonly string[] assemblyExtensions = new string[]
		{
			".dll"
		};
	}
}
