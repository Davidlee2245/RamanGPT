using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000057 RID: 87
	public class AssemblyResolver : IAssemblyResolver
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0000A62C File Offset: 0x0000882C
		static AssemblyResolver()
		{
			AssemblyResolver.gacInfos = new List<AssemblyResolver.GacInfo>();
			if (Type.GetType("Mono.Runtime") != null)
			{
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
				List<string> list = new List<string>();
				foreach (string path in AssemblyResolver.FindMonoPrefixes())
				{
					string text = Path.Combine(Path.Combine(Path.Combine(path, "lib"), "mono"), "gac");
					if (!dictionary.ContainsKey(text))
					{
						dictionary[text] = true;
						if (Directory.Exists(text))
						{
							AssemblyResolver.gacInfos.Add(new AssemblyResolver.GacInfo(-1, "", Path.GetDirectoryName(text), new string[]
							{
								Path.GetFileName(text)
							}));
						}
						text = Path.GetDirectoryName(text);
						foreach (string text2 in AssemblyResolver.monoVerDirs)
						{
							string text3 = text;
							foreach (string path2 in text2.Split(new char[]
							{
								'\\'
							}))
							{
								text3 = Path.Combine(text3, path2);
							}
							if (Directory.Exists(text3))
							{
								list.Add(text3);
							}
						}
					}
				}
				string environmentVariable = Environment.GetEnvironmentVariable("MONO_PATH");
				if (environmentVariable != null)
				{
					string[] array = environmentVariable.Split(new char[]
					{
						Path.PathSeparator
					});
					for (int i = 0; i < array.Length; i++)
					{
						string text4 = array[i].Trim();
						if (text4 != string.Empty && Directory.Exists(text4))
						{
							list.Add(text4);
						}
					}
				}
				AssemblyResolver.extraMonoPaths = list.ToArray();
				return;
			}
			string environmentVariable2 = Environment.GetEnvironmentVariable("WINDIR");
			if (!string.IsNullOrEmpty(environmentVariable2))
			{
				string path3 = Path.Combine(environmentVariable2, "assembly");
				if (Directory.Exists(path3))
				{
					AssemblyResolver.gacInfos.Add(new AssemblyResolver.GacInfo(2, "", path3, new string[]
					{
						"GAC_32",
						"GAC_64",
						"GAC_MSIL",
						"GAC"
					}));
				}
				path3 = Path.Combine(Path.Combine(environmentVariable2, "Microsoft.NET"), "assembly");
				if (Directory.Exists(path3))
				{
					AssemblyResolver.gacInfos.Add(new AssemblyResolver.GacInfo(4, "v4.0_", path3, new string[]
					{
						"GAC_32",
						"GAC_64",
						"GAC_MSIL"
					}));
				}
			}
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000A968 File Offset: 0x00008B68
		private static string GetCurrentMonoPrefix()
		{
			string text = typeof(object).Module.FullyQualifiedName;
			for (int i = 0; i < 4; i++)
			{
				text = Path.GetDirectoryName(text);
			}
			return text;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000A99E File Offset: 0x00008B9E
		private static IEnumerable<string> FindMonoPrefixes()
		{
			yield return AssemblyResolver.GetCurrentMonoPrefix();
			string environmentVariable = Environment.GetEnvironmentVariable("MONO_GAC_PREFIX");
			if (!string.IsNullOrEmpty(environmentVariable))
			{
				string[] array = environmentVariable.Split(new char[]
				{
					Path.PathSeparator
				});
				for (int i = 0; i < array.Length; i++)
				{
					string text = array[i].Trim();
					if (text != string.Empty)
					{
						yield return text;
					}
				}
				array = null;
			}
			yield break;
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x0000A9A7 File Offset: 0x00008BA7
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x0000A9AF File Offset: 0x00008BAF
		public ModuleContext DefaultModuleContext
		{
			get
			{
				return this.defaultModuleContext;
			}
			set
			{
				this.defaultModuleContext = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x0000A9B8 File Offset: 0x00008BB8
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x0000A9C0 File Offset: 0x00008BC0
		public bool FindExactMatch
		{
			get
			{
				return this.findExactMatch;
			}
			set
			{
				this.findExactMatch = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x0000A9C9 File Offset: 0x00008BC9
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x0000A9D1 File Offset: 0x00008BD1
		public bool EnableFrameworkRedirect
		{
			get
			{
				return this.enableFrameworkRedirect;
			}
			set
			{
				this.enableFrameworkRedirect = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x0000A9DA File Offset: 0x00008BDA
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x0000A9E2 File Offset: 0x00008BE2
		public bool EnableTypeDefCache
		{
			get
			{
				return this.enableTypeDefCache;
			}
			set
			{
				this.enableTypeDefCache = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x0000A9EB File Offset: 0x00008BEB
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000A9F3 File Offset: 0x00008BF3
		public bool UseGAC
		{
			get
			{
				return this.useGac;
			}
			set
			{
				this.useGac = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003DA RID: 986 RVA: 0x0000A9FC File Offset: 0x00008BFC
		public IList<string> PreSearchPaths
		{
			get
			{
				return this.preSearchPaths;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000AA04 File Offset: 0x00008C04
		public IList<string> PostSearchPaths
		{
			get
			{
				return this.postSearchPaths;
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000AA0C File Offset: 0x00008C0C
		public AssemblyResolver() : this(null)
		{
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000AA18 File Offset: 0x00008C18
		public AssemblyResolver(ModuleContext defaultModuleContext)
		{
			this.defaultModuleContext = defaultModuleContext;
			this.enableFrameworkRedirect = true;
		}

		// Token: 0x060003DE RID: 990 RVA: 0x0000AA84 File Offset: 0x00008C84
		public AssemblyDef Resolve(IAssembly assembly, ModuleDef sourceModule)
		{
			if (assembly == null)
			{
				return null;
			}
			if (this.EnableFrameworkRedirect && !this.FindExactMatch)
			{
				FrameworkRedirect.ApplyFrameworkRedirect(ref assembly, sourceModule);
			}
			this.theLock.EnterWriteLock();
			AssemblyDef result;
			try
			{
				AssemblyDef assemblyDef = this.Resolve2(assembly, sourceModule);
				if (assemblyDef == null)
				{
					string text = UTF8String.ToSystemStringOrEmpty(assembly.Name);
					string text2 = text.Trim();
					if (text != text2)
					{
						assembly = new AssemblyNameInfo
						{
							Name = text2,
							Version = assembly.Version,
							PublicKeyOrToken = assembly.PublicKeyOrToken,
							Culture = assembly.Culture
						};
						assemblyDef = this.Resolve2(assembly, sourceModule);
					}
				}
				if (assemblyDef == null)
				{
					this.cachedAssemblies[AssemblyResolver.GetAssemblyNameKey(assembly)] = null;
					result = null;
				}
				else
				{
					string assemblyNameKey = AssemblyResolver.GetAssemblyNameKey(assemblyDef);
					string assemblyNameKey2 = AssemblyResolver.GetAssemblyNameKey(assembly);
					AssemblyDef assemblyDef2;
					this.cachedAssemblies.TryGetValue(assemblyNameKey, out assemblyDef2);
					AssemblyDef assemblyDef3;
					this.cachedAssemblies.TryGetValue(assemblyNameKey2, out assemblyDef3);
					if (assemblyDef2 != assemblyDef && assemblyDef3 != assemblyDef && this.enableTypeDefCache)
					{
						IList<ModuleDef> modules = assemblyDef.Modules;
						int count = modules.Count;
						for (int i = 0; i < count; i++)
						{
							ModuleDef moduleDef = modules[i];
							if (moduleDef != null)
							{
								moduleDef.EnableTypeDefFindCache = true;
							}
						}
					}
					bool flag = false;
					if (!this.cachedAssemblies.ContainsKey(assemblyNameKey))
					{
						this.cachedAssemblies.Add(assemblyNameKey, assemblyDef);
						flag = true;
					}
					if (!this.cachedAssemblies.ContainsKey(assemblyNameKey2))
					{
						this.cachedAssemblies.Add(assemblyNameKey2, assemblyDef);
						flag = true;
					}
					if (flag || assemblyDef2 == assemblyDef || assemblyDef3 == assemblyDef)
					{
						result = assemblyDef;
					}
					else
					{
						ModuleDef manifestModule = assemblyDef.ManifestModule;
						if (manifestModule != null)
						{
							manifestModule.Dispose();
						}
						result = (assemblyDef2 ?? assemblyDef3);
					}
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000AC50 File Offset: 0x00008E50
		public bool AddToCache(ModuleDef module)
		{
			return module != null && this.AddToCache(module.Assembly);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000AC64 File Offset: 0x00008E64
		public bool AddToCache(AssemblyDef asm)
		{
			if (asm == null)
			{
				return false;
			}
			string assemblyNameKey = AssemblyResolver.GetAssemblyNameKey(asm);
			this.theLock.EnterWriteLock();
			bool result;
			try
			{
				AssemblyDef assemblyDef;
				if (this.cachedAssemblies.TryGetValue(assemblyNameKey, out assemblyDef) && assemblyDef != null)
				{
					result = (asm == assemblyDef);
				}
				else
				{
					this.cachedAssemblies[assemblyNameKey] = asm;
					result = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x0000ACD0 File Offset: 0x00008ED0
		public bool Remove(ModuleDef module)
		{
			return module != null && this.Remove(module.Assembly);
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x0000ACE4 File Offset: 0x00008EE4
		public bool Remove(AssemblyDef asm)
		{
			if (asm == null)
			{
				return false;
			}
			string assemblyNameKey = AssemblyResolver.GetAssemblyNameKey(asm);
			this.theLock.EnterWriteLock();
			bool result;
			try
			{
				result = this.cachedAssemblies.Remove(assemblyNameKey);
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			return result;
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000AD34 File Offset: 0x00008F34
		public void Clear()
		{
			this.theLock.EnterWriteLock();
			List<AssemblyDef> list;
			try
			{
				list = new List<AssemblyDef>(this.cachedAssemblies.Values);
				this.cachedAssemblies.Clear();
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
			foreach (AssemblyDef assemblyDef in list)
			{
				if (assemblyDef != null)
				{
					foreach (ModuleDef moduleDef in assemblyDef.Modules)
					{
						moduleDef.Dispose();
					}
				}
			}
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000ADF8 File Offset: 0x00008FF8
		public IEnumerable<AssemblyDef> GetCachedAssemblies()
		{
			this.theLock.EnterReadLock();
			AssemblyDef[] result;
			try
			{
				result = this.cachedAssemblies.Values.ToArray<AssemblyDef>();
			}
			finally
			{
				this.theLock.ExitReadLock();
			}
			return result;
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x0000AE40 File Offset: 0x00009040
		private static string GetAssemblyNameKey(IAssembly asmName)
		{
			return asmName.FullNameToken;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000AE48 File Offset: 0x00009048
		private AssemblyDef Resolve2(IAssembly assembly, ModuleDef sourceModule)
		{
			AssemblyDef assemblyDef;
			if (this.cachedAssemblies.TryGetValue(AssemblyResolver.GetAssemblyNameKey(assembly), out assemblyDef))
			{
				return assemblyDef;
			}
			ModuleContext context = this.defaultModuleContext;
			if (context == null && sourceModule != null)
			{
				context = sourceModule.Context;
			}
			AssemblyDef assemblyDef2;
			if ((assemblyDef2 = this.FindExactAssembly(assembly, this.PreFindAssemblies(assembly, sourceModule, true), context)) == null)
			{
				assemblyDef2 = (this.FindExactAssembly(assembly, this.FindAssemblies(assembly, sourceModule, true), context) ?? this.FindExactAssembly(assembly, this.PostFindAssemblies(assembly, sourceModule, true), context));
			}
			assemblyDef = assemblyDef2;
			if (assemblyDef != null)
			{
				return assemblyDef;
			}
			if (!this.findExactMatch)
			{
				assemblyDef = this.FindClosestAssembly(assembly);
				assemblyDef = this.FindClosestAssembly(assembly, assemblyDef, this.PreFindAssemblies(assembly, sourceModule, false), context);
				assemblyDef = this.FindClosestAssembly(assembly, assemblyDef, this.FindAssemblies(assembly, sourceModule, false), context);
				assemblyDef = this.FindClosestAssembly(assembly, assemblyDef, this.PostFindAssemblies(assembly, sourceModule, false), context);
			}
			return assemblyDef;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000AF0C File Offset: 0x0000910C
		private AssemblyDef FindExactAssembly(IAssembly assembly, IEnumerable<string> paths, ModuleContext moduleContext)
		{
			if (paths == null)
			{
				return null;
			}
			AssemblyNameComparer compareAll = AssemblyNameComparer.CompareAll;
			foreach (string fileName in paths)
			{
				ModuleDefMD moduleDefMD = null;
				try
				{
					moduleDefMD = ModuleDefMD.Load(fileName, moduleContext);
					AssemblyDef assembly2 = moduleDefMD.Assembly;
					if (assembly2 != null && compareAll.Equals(assembly, assembly2))
					{
						moduleDefMD = null;
						return assembly2;
					}
				}
				catch
				{
				}
				finally
				{
					if (moduleDefMD != null)
					{
						moduleDefMD.Dispose();
					}
				}
			}
			return null;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000AFB0 File Offset: 0x000091B0
		private AssemblyDef FindClosestAssembly(IAssembly assembly)
		{
			AssemblyDef assemblyDef = null;
			AssemblyNameComparer compareAll = AssemblyNameComparer.CompareAll;
			foreach (KeyValuePair<string, AssemblyDef> keyValuePair in this.cachedAssemblies)
			{
				AssemblyDef value = keyValuePair.Value;
				if (value != null && compareAll.CompareClosest(assembly, assemblyDef, value) == 1)
				{
					assemblyDef = value;
				}
			}
			return assemblyDef;
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000B024 File Offset: 0x00009224
		private AssemblyDef FindClosestAssembly(IAssembly assembly, AssemblyDef closest, IEnumerable<string> paths, ModuleContext moduleContext)
		{
			if (paths == null)
			{
				return closest;
			}
			AssemblyNameComparer compareAll = AssemblyNameComparer.CompareAll;
			foreach (string fileName in paths)
			{
				ModuleDefMD moduleDefMD = null;
				try
				{
					moduleDefMD = ModuleDefMD.Load(fileName, moduleContext);
					AssemblyDef assembly2 = moduleDefMD.Assembly;
					if (assembly2 != null && compareAll.CompareClosest(assembly, closest, assembly2) == 1)
					{
						if (!this.IsCached(closest) && closest != null)
						{
							ModuleDef manifestModule = closest.ManifestModule;
							if (manifestModule != null)
							{
								manifestModule.Dispose();
							}
						}
						closest = assembly2;
						moduleDefMD = null;
					}
				}
				catch
				{
				}
				finally
				{
					if (moduleDefMD != null)
					{
						moduleDefMD.Dispose();
					}
				}
			}
			return closest;
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000B0E4 File Offset: 0x000092E4
		private bool IsCached(AssemblyDef asm)
		{
			AssemblyDef assemblyDef;
			return asm != null && this.cachedAssemblies.TryGetValue(AssemblyResolver.GetAssemblyNameKey(asm), out assemblyDef) && assemblyDef == asm;
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000B111 File Offset: 0x00009311
		private IEnumerable<string> FindAssemblies2(IAssembly assembly, IEnumerable<string> paths)
		{
			if (paths != null)
			{
				string asmSimpleName = UTF8String.ToSystemStringOrEmpty(assembly.Name);
				string[] array = assembly.IsContentTypeWindowsRuntime ? AssemblyResolver.winMDAssemblyExtensions : AssemblyResolver.assemblyExtensions;
				foreach (string ext in array)
				{
					foreach (string path in paths)
					{
						string text;
						try
						{
							text = Path.Combine(path, asmSimpleName + ext);
						}
						catch (ArgumentException)
						{
							yield break;
						}
						if (File.Exists(text))
						{
							yield return text;
						}
					}
					IEnumerator<string> enumerator = null;
					ext = null;
				}
				string[] array2 = null;
				asmSimpleName = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000B128 File Offset: 0x00009328
		protected virtual IEnumerable<string> PreFindAssemblies(IAssembly assembly, ModuleDef sourceModule, bool matchExactly)
		{
			foreach (string text in this.FindAssemblies2(assembly, this.preSearchPaths))
			{
				yield return text;
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000B13F File Offset: 0x0000933F
		protected virtual IEnumerable<string> PostFindAssemblies(IAssembly assembly, ModuleDef sourceModule, bool matchExactly)
		{
			foreach (string text in this.FindAssemblies2(assembly, this.postSearchPaths))
			{
				yield return text;
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000B156 File Offset: 0x00009356
		protected virtual IEnumerable<string> FindAssemblies(IAssembly assembly, ModuleDef sourceModule, bool matchExactly)
		{
			IEnumerator<string> enumerator;
			if (assembly.IsContentTypeWindowsRuntime)
			{
				string text;
				try
				{
					text = Path.Combine(Path.Combine(Environment.SystemDirectory, "WinMetadata"), assembly.Name + ".winmd");
				}
				catch (ArgumentException)
				{
					text = null;
				}
				if (File.Exists(text))
				{
					yield return text;
				}
			}
			else if (this.UseGAC)
			{
				foreach (string text2 in this.FindAssembliesGac(assembly, sourceModule, matchExactly))
				{
					yield return text2;
				}
				enumerator = null;
			}
			foreach (string text3 in this.FindAssembliesModuleSearchPaths(assembly, sourceModule, matchExactly))
			{
				yield return text3;
			}
			enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000B17B File Offset: 0x0000937B
		private IEnumerable<string> FindAssembliesGac(IAssembly assembly, ModuleDef sourceModule, bool matchExactly)
		{
			if (matchExactly)
			{
				return this.FindAssembliesGacExactly(assembly, sourceModule);
			}
			return this.FindAssembliesGacAny(assembly, sourceModule);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000B191 File Offset: 0x00009391
		private IEnumerable<AssemblyResolver.GacInfo> GetGacInfos(ModuleDef sourceModule)
		{
			int version = (sourceModule == null) ? int.MinValue : (sourceModule.IsClr40 ? 4 : 2);
			foreach (AssemblyResolver.GacInfo gacInfo in AssemblyResolver.gacInfos)
			{
				if (gacInfo.Version == version)
				{
					yield return gacInfo;
				}
			}
			List<AssemblyResolver.GacInfo>.Enumerator enumerator = default(List<AssemblyResolver.GacInfo>.Enumerator);
			foreach (AssemblyResolver.GacInfo gacInfo2 in AssemblyResolver.gacInfos)
			{
				if (gacInfo2.Version != version)
				{
					yield return gacInfo2;
				}
			}
			enumerator = default(List<AssemblyResolver.GacInfo>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000B1A1 File Offset: 0x000093A1
		private IEnumerable<string> FindAssembliesGacExactly(IAssembly assembly, ModuleDef sourceModule)
		{
			foreach (AssemblyResolver.GacInfo gacInfo in this.GetGacInfos(sourceModule))
			{
				foreach (string text in this.FindAssembliesGacExactly(gacInfo, assembly, sourceModule))
				{
					yield return text;
				}
				IEnumerator<string> enumerator2 = null;
			}
			IEnumerator<AssemblyResolver.GacInfo> enumerator = null;
			if (AssemblyResolver.extraMonoPaths != null)
			{
				foreach (string text2 in AssemblyResolver.GetExtraMonoPaths(assembly, sourceModule))
				{
					yield return text2;
				}
				IEnumerator<string> enumerator2 = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000B1BF File Offset: 0x000093BF
		private static IEnumerable<string> GetExtraMonoPaths(IAssembly assembly, ModuleDef sourceModule)
		{
			if (AssemblyResolver.extraMonoPaths != null)
			{
				foreach (string path in AssemblyResolver.extraMonoPaths)
				{
					string text;
					try
					{
						text = Path.Combine(path, assembly.Name + ".dll");
					}
					catch (ArgumentException)
					{
						break;
					}
					if (File.Exists(text))
					{
						yield return text;
					}
				}
				string[] array = null;
			}
			yield break;
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000B1CF File Offset: 0x000093CF
		private IEnumerable<string> FindAssembliesGacExactly(AssemblyResolver.GacInfo gacInfo, IAssembly assembly, ModuleDef sourceModule)
		{
			PublicKeyToken publicKeyToken = PublicKeyBase.ToPublicKeyToken(assembly.PublicKeyOrToken);
			if (gacInfo != null && publicKeyToken != null)
			{
				string pktString = publicKeyToken.ToString();
				string verString = Utils.CreateVersionWithNoUndefinedValues(assembly.Version).ToString();
				string cultureString = UTF8String.ToSystemStringOrEmpty(assembly.Culture);
				if (cultureString.Equals("neutral", StringComparison.OrdinalIgnoreCase))
				{
					cultureString = string.Empty;
				}
				string asmSimpleName = UTF8String.ToSystemStringOrEmpty(assembly.Name);
				foreach (string path in gacInfo.SubDirs)
				{
					string path2 = Path.Combine(gacInfo.Path, path);
					try
					{
						path2 = Path.Combine(path2, asmSimpleName);
					}
					catch (ArgumentException)
					{
						break;
					}
					path2 = Path.Combine(path2, string.Concat(new string[]
					{
						gacInfo.Prefix,
						verString,
						"_",
						cultureString,
						"_",
						pktString
					}));
					string text = Path.Combine(path2, asmSimpleName + ".dll");
					if (File.Exists(text))
					{
						yield return text;
					}
				}
				string[] array = null;
				pktString = null;
				verString = null;
				cultureString = null;
				asmSimpleName = null;
			}
			yield break;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000B1E6 File Offset: 0x000093E6
		private IEnumerable<string> FindAssembliesGacAny(IAssembly assembly, ModuleDef sourceModule)
		{
			foreach (AssemblyResolver.GacInfo gacInfo in this.GetGacInfos(sourceModule))
			{
				foreach (string text in this.FindAssembliesGacAny(gacInfo, assembly, sourceModule))
				{
					yield return text;
				}
				IEnumerator<string> enumerator2 = null;
			}
			IEnumerator<AssemblyResolver.GacInfo> enumerator = null;
			if (AssemblyResolver.extraMonoPaths != null)
			{
				foreach (string text2 in AssemblyResolver.GetExtraMonoPaths(assembly, sourceModule))
				{
					yield return text2;
				}
				IEnumerator<string> enumerator2 = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000B204 File Offset: 0x00009404
		private IEnumerable<string> FindAssembliesGacAny(AssemblyResolver.GacInfo gacInfo, IAssembly assembly, ModuleDef sourceModule)
		{
			if (gacInfo != null)
			{
				string asmSimpleName = UTF8String.ToSystemStringOrEmpty(assembly.Name);
				foreach (string path in gacInfo.SubDirs)
				{
					string text = Path.Combine(gacInfo.Path, path);
					try
					{
						text = Path.Combine(text, asmSimpleName);
					}
					catch (ArgumentException)
					{
						break;
					}
					foreach (string path2 in this.GetDirs(text))
					{
						string text2 = Path.Combine(path2, asmSimpleName + ".dll");
						if (File.Exists(text2))
						{
							yield return text2;
						}
					}
					IEnumerator<string> enumerator = null;
				}
				string[] array = null;
				asmSimpleName = null;
			}
			yield break;
			yield break;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000B224 File Offset: 0x00009424
		private IEnumerable<string> GetDirs(string baseDir)
		{
			if (!Directory.Exists(baseDir))
			{
				return Array2.Empty<string>();
			}
			List<string> list = new List<string>();
			try
			{
				foreach (DirectoryInfo directoryInfo in new DirectoryInfo(baseDir).GetDirectories())
				{
					list.Add(directoryInfo.FullName);
				}
			}
			catch
			{
			}
			return list;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000B288 File Offset: 0x00009488
		private IEnumerable<string> FindAssembliesModuleSearchPaths(IAssembly assembly, ModuleDef sourceModule, bool matchExactly)
		{
			string asmSimpleName = UTF8String.ToSystemStringOrEmpty(assembly.Name);
			IEnumerable<string> searchPaths = this.GetSearchPaths(sourceModule);
			string[] array = assembly.IsContentTypeWindowsRuntime ? AssemblyResolver.winMDAssemblyExtensions : AssemblyResolver.assemblyExtensions;
			foreach (string ext in array)
			{
				foreach (string path in searchPaths)
				{
					int num;
					for (int i = 0; i < 2; i = num + 1)
					{
						string text;
						try
						{
							if (i == 0)
							{
								text = Path.Combine(path, asmSimpleName + ext);
							}
							else
							{
								text = Path.Combine(Path.Combine(path, asmSimpleName), asmSimpleName + ext);
							}
						}
						catch (ArgumentException)
						{
							yield break;
						}
						if (File.Exists(text))
						{
							yield return text;
						}
						num = i;
					}
					path = null;
				}
				IEnumerator<string> enumerator = null;
				ext = null;
			}
			string[] array2 = null;
			yield break;
			yield break;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000B2A8 File Offset: 0x000094A8
		private IEnumerable<string> GetSearchPaths(ModuleDef module)
		{
			ModuleDef moduleDef = module;
			if (moduleDef == null)
			{
				moduleDef = AssemblyResolver.nullModule;
			}
			List<string> result;
			if (this.moduleSearchPaths.TryGetValue(moduleDef, out result))
			{
				return result;
			}
			result = (this.moduleSearchPaths[moduleDef] = new List<string>(this.GetModuleSearchPaths(module)));
			return result;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000B2ED File Offset: 0x000094ED
		protected virtual IEnumerable<string> GetModuleSearchPaths(ModuleDef module)
		{
			return this.GetModulePrivateSearchPaths(module);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000B2F8 File Offset: 0x000094F8
		protected IEnumerable<string> GetModulePrivateSearchPaths(ModuleDef module)
		{
			if (module == null)
			{
				return Array2.Empty<string>();
			}
			AssemblyDef assembly = module.Assembly;
			if (assembly == null)
			{
				return Array2.Empty<string>();
			}
			module = assembly.ManifestModule;
			if (module == null)
			{
				return Array2.Empty<string>();
			}
			string text = null;
			try
			{
				string location = module.Location;
				if (location != string.Empty)
				{
					text = Directory.GetParent(location).FullName;
					string text2 = location + ".config";
					if (File.Exists(text2))
					{
						return this.GetPrivatePaths(text, text2);
					}
				}
			}
			catch
			{
			}
			if (text != null)
			{
				return new List<string>
				{
					text
				};
			}
			return Array2.Empty<string>();
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000B3A0 File Offset: 0x000095A0
		private IEnumerable<string> GetPrivatePaths(string baseDir, string configFileName)
		{
			List<string> list = new List<string>();
			try
			{
				string directoryName = Path.GetDirectoryName(Path.GetFullPath(configFileName));
				list.Add(directoryName);
				using (FileStream fileStream = new FileStream(configFileName, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(XmlReader.Create(fileStream));
					foreach (object obj in xmlDocument.GetElementsByTagName("probing"))
					{
						XmlElement xmlElement = obj as XmlElement;
						if (xmlElement != null)
						{
							string attribute = xmlElement.GetAttribute("privatePath");
							if (!string.IsNullOrEmpty(attribute))
							{
								string[] array = attribute.Split(new char[]
								{
									';'
								});
								for (int i = 0; i < array.Length; i++)
								{
									string text = array[i].Trim();
									if (!(text == ""))
									{
										string fullPath = Path.GetFullPath(Path.Combine(directoryName, text.Replace('\\', Path.DirectorySeparatorChar)));
										if (Directory.Exists(fullPath) && fullPath.StartsWith(baseDir + Path.DirectorySeparatorChar.ToString()))
										{
											list.Add(fullPath);
										}
									}
								}
							}
						}
					}
				}
			}
			catch (ArgumentException)
			{
			}
			catch (IOException)
			{
			}
			catch (XmlException)
			{
			}
			return list;
		}

		// Token: 0x0400018C RID: 396
		private static readonly ModuleDef nullModule = new ModuleDefUser();

		// Token: 0x0400018D RID: 397
		private static readonly string[] assemblyExtensions = new string[]
		{
			".dll",
			".exe"
		};

		// Token: 0x0400018E RID: 398
		private static readonly string[] winMDAssemblyExtensions = new string[]
		{
			".winmd"
		};

		// Token: 0x0400018F RID: 399
		private static readonly List<AssemblyResolver.GacInfo> gacInfos;

		// Token: 0x04000190 RID: 400
		private static readonly string[] extraMonoPaths;

		// Token: 0x04000191 RID: 401
		private static readonly string[] monoVerDirs = new string[]
		{
			"4.5",
			"4.5\\Facades",
			"4.5-api",
			"4.5-api\\Facades",
			"4.0",
			"4.0-api",
			"3.5",
			"3.5-api",
			"3.0",
			"3.0-api",
			"2.0",
			"2.0-api",
			"1.1",
			"1.0"
		};

		// Token: 0x04000192 RID: 402
		private ModuleContext defaultModuleContext;

		// Token: 0x04000193 RID: 403
		private readonly Dictionary<ModuleDef, List<string>> moduleSearchPaths = new Dictionary<ModuleDef, List<string>>();

		// Token: 0x04000194 RID: 404
		private readonly Dictionary<string, AssemblyDef> cachedAssemblies = new Dictionary<string, AssemblyDef>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x04000195 RID: 405
		private readonly List<string> preSearchPaths = new List<string>();

		// Token: 0x04000196 RID: 406
		private readonly List<string> postSearchPaths = new List<string>();

		// Token: 0x04000197 RID: 407
		private bool findExactMatch;

		// Token: 0x04000198 RID: 408
		private bool enableFrameworkRedirect;

		// Token: 0x04000199 RID: 409
		private bool enableTypeDefCache = true;

		// Token: 0x0400019A RID: 410
		private bool useGac = true;

		// Token: 0x0400019B RID: 411
		private readonly Lock theLock = Lock.Create();

		// Token: 0x020002DA RID: 730
		private sealed class GacInfo
		{
			// Token: 0x0600216A RID: 8554 RVA: 0x00068BE3 File Offset: 0x00066DE3
			public GacInfo(int version, string prefix, string path, string[] subDirs)
			{
				this.Version = version;
				this.Prefix = prefix;
				this.Path = path;
				this.SubDirs = subDirs;
			}

			// Token: 0x04000FCE RID: 4046
			public readonly int Version;

			// Token: 0x04000FCF RID: 4047
			public readonly string Path;

			// Token: 0x04000FD0 RID: 4048
			public readonly string Prefix;

			// Token: 0x04000FD1 RID: 4049
			public readonly string[] SubDirs;
		}
	}
}
