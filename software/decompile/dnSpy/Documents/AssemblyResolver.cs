using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using dnlib.DotNet;
using dnlib.PE;
using dnSpy.Contracts.DnSpy.Metadata;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Utilities;

namespace dnSpy.Documents
{
	// Token: 0x020004FE RID: 1278
	internal sealed class AssemblyResolver : IAssemblyResolver
	{
		// Token: 0x06002944 RID: 10564 RVA: 0x000AA9C0 File Offset: 0x000A8BC0
		public AssemblyResolver(DsDocumentService documentService, Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] runtimeAsmResolvers)
		{
			this.documentService = documentService;
			this.runtimeAsmResolvers = runtimeAsmResolvers;
			this.failedAssemblyResolveCache = new AssemblyResolver.FailedAssemblyResolveCache();
			this.dotNetPathProvider = new DotNetPathProvider();
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x000AA9F9 File Offset: 0x000A8BF9
		AssemblyDef IAssemblyResolver.Resolve(IAssembly assembly, ModuleDef sourceModule)
		{
			IDsDocument dsDocument = this.Resolve(assembly, sourceModule);
			if (dsDocument == null)
			{
				return null;
			}
			return dsDocument.AssemblyDef;
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x000AAA10 File Offset: 0x000A8C10
		private IDsDocument Resolve(IAssembly assembly, ModuleDef sourceModule)
		{
			if (assembly.IsContentTypeWindowsRuntime)
			{
				if (this.failedAssemblyResolveCache.IsFailed(assembly))
				{
					return null;
				}
				IDsDocument dsDocument = this.ResolveWinMD(assembly, sourceModule);
				if (dsDocument == null)
				{
					this.failedAssemblyResolveCache.MarkFailed(assembly);
				}
				return dsDocument;
			}
			else
			{
				if (this.failedAssemblyResolveCache.IsFailed(assembly))
				{
					return null;
				}
				IDsDocument dsDocument2 = this.ResolveNormal(assembly, sourceModule);
				if (dsDocument2 == null)
				{
					this.failedAssemblyResolveCache.MarkFailed(assembly);
				}
				return dsDocument2;
			}
		}

		// Token: 0x06002947 RID: 10567 RVA: 0x000AAA74 File Offset: 0x000A8C74
		private IDsDocument TryRuntimeAssemblyResolvers(IAssembly assembly, ModuleDef sourceModule)
		{
			Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] array = this.runtimeAsmResolvers;
			int i = 0;
			while (i < array.Length)
			{
				RuntimeAssemblyResolverResult result = array[i].Value.Resolve(assembly, sourceModule);
				if (!result.IsDefault)
				{
					if (!string2.IsNullOrEmpty(result.Filename))
					{
						IDsDocument file = this.documentService.Find(FilenameKey.CreateFullPath(result.Filename), true);
						if (file != null)
						{
							return file;
						}
					}
					if (result.GetFileData != null)
					{
						return this.documentService.TryGetOrCreateInternal(DsDocumentInfo.CreateInMemory(result.GetFileData, result.Filename), true, true);
					}
					if (!string2.IsNullOrEmpty(result.Filename))
					{
						return this.documentService.TryGetOrCreateInternal(DsDocumentInfo.CreateDocument(result.Filename), true, true);
					}
					return null;
				}
				else
				{
					i++;
				}
			}
			return null;
		}

		// Token: 0x06002948 RID: 10568 RVA: 0x000AAB3C File Offset: 0x000A8D3C
		private AssemblyResolver.FrameworkPathInfo Add(AssemblyResolver.FrameworkPathInfo info)
		{
			AssemblyResolver.FrameworkPathInfo[] current = this.frameworkInfos;
			AssemblyResolver.FrameworkPathInfo[] newInfos = new AssemblyResolver.FrameworkPathInfo[current.Length + 1];
			for (int i = 0; i < current.Length; i++)
			{
				AssemblyResolver.FrameworkPathInfo item = current[i];
				if (item.Directory == info.Directory)
				{
					return item;
				}
				newInfos[i] = item;
			}
			newInfos[newInfos.Length - 1] = info;
			this.frameworkInfos = newInfos;
			return info;
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x000AAB9A File Offset: 0x000A8D9A
		internal void OnAssembliesCleared()
		{
			this.frameworkInfos = Array.Empty<AssemblyResolver.FrameworkPathInfo>();
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x000AABAC File Offset: 0x000A8DAC
		private AssemblyResolver.FrameworkKind GetFrameworkKind(ModuleDef module, out Version netVersion, out string sourceModuleDirectoryHint)
		{
			if (module == null)
			{
				netVersion = null;
				sourceModuleDirectoryHint = null;
				return AssemblyResolver.FrameworkKind.Unknown;
			}
			string sourceFilename = module.Location;
			if (string2.IsNullOrEmpty(sourceFilename))
			{
				netVersion = null;
				sourceModuleDirectoryHint = null;
				return AssemblyResolver.FrameworkKind.Unknown;
			}
			bool isExe = (module.Characteristics & Characteristics.Dll) == ~(Characteristics.RelocsStripped | Characteristics.ExecutableImage | Characteristics.LineNumsStripped | Characteristics.LocalSymsStripped | Characteristics.AggressiveWsTrim | Characteristics.LargeAddressAware | Characteristics.Reserved1 | Characteristics.BytesReversedLo | Characteristics.Bit32Machine | Characteristics.DebugStripped | Characteristics.RemovableRunFromSwap | Characteristics.NetRunFromSwap | Characteristics.System | Characteristics.Dll | Characteristics.UpSystemOnly | Characteristics.BytesReversedHi);
			Version fwkVersion;
			foreach (AssemblyResolver.FrameworkPathInfo info in this.frameworkInfos)
			{
				if (FileUtils.IsFileInDir(info.Directory, sourceFilename))
				{
					if (isExe && !info.Frozen)
					{
						info.Frozen = true;
						string frameworkName;
						AssemblyResolver.FrameworkKind newFwkKind = this.GetFrameworkKind_TargetFrameworkAttribute(module, out frameworkName, out fwkVersion);
						if (newFwkKind == AssemblyResolver.FrameworkKind.Unknown)
						{
							newFwkKind = this.GetFrameworkKind_AssemblyRefs(module, frameworkName, out fwkVersion);
						}
						if (newFwkKind != AssemblyResolver.FrameworkKind.Unknown)
						{
							info.FrameworkKind = AssemblyResolver.Best(info.FrameworkKind, newFwkKind);
							if (info.FrameworkKind == AssemblyResolver.FrameworkKind.DotNet && newFwkKind == AssemblyResolver.FrameworkKind.DotNet)
							{
								info.FrameworkVersion = fwkVersion;
							}
						}
					}
					if (info.FrameworkKind == AssemblyResolver.FrameworkKind.DotNet)
					{
						netVersion = info.FrameworkVersion;
					}
					else
					{
						netVersion = null;
					}
					sourceModuleDirectoryHint = info.Directory;
					return info.FrameworkKind;
				}
			}
			Version frameworkVersion;
			AssemblyResolver.FrameworkKind fwkKind = this.GetRuntimeFrameworkKind(sourceFilename, out frameworkVersion);
			if (fwkKind != AssemblyResolver.FrameworkKind.Unknown)
			{
				if (fwkKind == AssemblyResolver.FrameworkKind.DotNet)
				{
					netVersion = frameworkVersion;
				}
				else
				{
					netVersion = null;
				}
				sourceModuleDirectoryHint = null;
				return fwkKind;
			}
			AssemblyResolver.FrameworkPathInfo fwkInfo = new AssemblyResolver.FrameworkPathInfo(Path.GetDirectoryName(sourceFilename));
			fwkInfo.FrameworkKind = AssemblyResolver.GetFrameworkKind_Directory(fwkInfo.Directory, out fwkVersion);
			fwkInfo.FrameworkVersion = fwkVersion;
			if (fwkInfo.FrameworkKind == AssemblyResolver.FrameworkKind.Unknown)
			{
				string frameworkName2;
				fwkInfo.FrameworkKind = this.GetFrameworkKind_TargetFrameworkAttribute(module, out frameworkName2, out fwkVersion);
				fwkInfo.FrameworkVersion = fwkVersion;
				if (fwkInfo.FrameworkKind == AssemblyResolver.FrameworkKind.Unknown)
				{
					fwkInfo.FrameworkKind = this.GetFrameworkKind_AssemblyRefs(module, frameworkName2, out fwkVersion);
					fwkInfo.FrameworkVersion = fwkVersion;
				}
			}
			if (fwkInfo.FrameworkKind == AssemblyResolver.FrameworkKind.Unknown)
			{
				fwkInfo.FrameworkVersion = null;
			}
			fwkInfo.Frozen = isExe;
			fwkInfo = this.Add(fwkInfo);
			if (fwkInfo.FrameworkKind == AssemblyResolver.FrameworkKind.DotNet)
			{
				netVersion = fwkInfo.FrameworkVersion;
			}
			else
			{
				netVersion = null;
			}
			sourceModuleDirectoryHint = fwkInfo.Directory;
			return fwkInfo.FrameworkKind;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x000AADBD File Offset: 0x000A8FBD
		private static AssemblyResolver.FrameworkKind Best(AssemblyResolver.FrameworkKind a, AssemblyResolver.FrameworkKind b)
		{
			if (a == AssemblyResolver.FrameworkKind.SelfContainedDotNet || b == AssemblyResolver.FrameworkKind.SelfContainedDotNet)
			{
				return AssemblyResolver.FrameworkKind.SelfContainedDotNet;
			}
			if (a == AssemblyResolver.FrameworkKind.DotNet || b == AssemblyResolver.FrameworkKind.DotNet)
			{
				return AssemblyResolver.FrameworkKind.DotNet;
			}
			if (a == AssemblyResolver.FrameworkKind.Unity || b == AssemblyResolver.FrameworkKind.Unity)
			{
				return AssemblyResolver.FrameworkKind.Unity;
			}
			if (a == AssemblyResolver.FrameworkKind.WindowsUniversal || b == AssemblyResolver.FrameworkKind.WindowsUniversal)
			{
				return AssemblyResolver.FrameworkKind.WindowsUniversal;
			}
			if (a == AssemblyResolver.FrameworkKind.DotNetFramework4 || b == AssemblyResolver.FrameworkKind.DotNetFramework4)
			{
				return AssemblyResolver.FrameworkKind.DotNetFramework4;
			}
			if (a == AssemblyResolver.FrameworkKind.DotNetFramework2 || b == AssemblyResolver.FrameworkKind.DotNetFramework2)
			{
				return AssemblyResolver.FrameworkKind.DotNetFramework2;
			}
			return AssemblyResolver.FrameworkKind.Unknown;
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x000AADFC File Offset: 0x000A8FFC
		private AssemblyResolver.FrameworkKind GetRuntimeFrameworkKind(string filename, out Version netVersion)
		{
			GacPathInfo[] gacPaths = GacInfo.GacPaths;
			int i = 0;
			while (i < gacPaths.Length)
			{
				GacPathInfo gacPath = gacPaths[i];
				if (FileUtils.IsFileInDir(gacPath.Path, filename))
				{
					netVersion = null;
					if (gacPath.Version != GacVersion.V2)
					{
						return AssemblyResolver.FrameworkKind.DotNetFramework4;
					}
					return AssemblyResolver.FrameworkKind.DotNetFramework2;
				}
				else
				{
					i++;
				}
			}
			netVersion = this.dotNetPathProvider.TryGetDotNetVersion(filename);
			if (netVersion != null)
			{
				return AssemblyResolver.FrameworkKind.DotNet;
			}
			netVersion = null;
			return AssemblyResolver.FrameworkKind.Unknown;
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x000AAE5C File Offset: 0x000A905C
		private static AssemblyResolver.FrameworkKind GetFrameworkKind_Directory(string directory, out Version version)
		{
			if (File.Exists(Path.Combine(directory, "UnityEngine.dll")))
			{
				version = null;
				return AssemblyResolver.FrameworkKind.Unity;
			}
			if (File.Exists(Path.Combine(directory, "System.Private.CoreLib.dll")))
			{
				version = null;
				return AssemblyResolver.FrameworkKind.SelfContainedDotNet;
			}
			string dirName = Path.GetFileName(directory);
			Version fwkVersion;
			if (AssemblyResolver.TryParseVersion("netcoreapp", dirName, out fwkVersion))
			{
				version = fwkVersion;
				return AssemblyResolver.FrameworkKind.DotNet;
			}
			if (!AssemblyResolver.TryParseNetFrameworkVersion("net", dirName, out fwkVersion))
			{
				version = null;
				return AssemblyResolver.FrameworkKind.Unknown;
			}
			version = fwkVersion;
			if (version.Major >= 4)
			{
				return AssemblyResolver.FrameworkKind.DotNetFramework4;
			}
			return AssemblyResolver.FrameworkKind.DotNetFramework2;
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000AAED8 File Offset: 0x000A90D8
		private static bool TryParseVersion(string prefix, string tfm, [NotNullWhen(true)] out Version version)
		{
			if (!tfm.StartsWith(prefix))
			{
				version = null;
				return false;
			}
			Version v;
			if (Version.TryParse(tfm.Substring(prefix.Length), out v))
			{
				version = new Version(v.Major, v.Minor, (v.Build < 0) ? 0 : v.Build, (v.Revision < 0) ? 0 : v.Revision);
				return true;
			}
			version = null;
			return false;
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x000AAF48 File Offset: 0x000A9148
		private static bool TryParseNetFrameworkVersion(string prefix, string tfm, [NotNullWhen(true)] out Version version)
		{
			if (!tfm.StartsWith(prefix))
			{
				version = null;
				return false;
			}
			uint ver;
			if (uint.TryParse(tfm.Substring(prefix.Length), out ver))
			{
				if (ver <= 9U)
				{
					version = new Version((int)ver, 0, 0, 0);
					return true;
				}
				if (ver <= 99U)
				{
					version = new Version((int)(ver / 10U), (int)(ver % 10U), 0, 0);
					return true;
				}
				if (ver <= 999U)
				{
					version = new Version((int)(ver / 100U), (int)(ver / 10U % 10U), (int)(ver % 10U), 0);
					return true;
				}
			}
			version = null;
			return false;
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x000AAFC8 File Offset: 0x000A91C8
		private AssemblyResolver.FrameworkKind GetFrameworkKind_TargetFrameworkAttribute(ModuleDef module, out string frameworkName, out Version version)
		{
			AssemblyDef asm = module.Assembly;
			string text;
			if (asm == null || !asm.TryGetOriginalTargetFrameworkAttribute(out frameworkName, out version, out text))
			{
				frameworkName = null;
				version = null;
				return AssemblyResolver.FrameworkKind.Unknown;
			}
			if (frameworkName == ".NETFramework")
			{
				if (version.Major >= 4)
				{
					return AssemblyResolver.FrameworkKind.DotNetFramework4;
				}
				return AssemblyResolver.FrameworkKind.DotNetFramework2;
			}
			else
			{
				if (frameworkName == ".NETCoreApp")
				{
					return AssemblyResolver.FrameworkKind.DotNet;
				}
				if (frameworkName == ".NETCore")
				{
					return AssemblyResolver.FrameworkKind.WindowsUniversal;
				}
				if (!this.dotNetPathProvider.HasDotNet && frameworkName == ".NETStandard")
				{
					return AssemblyResolver.FrameworkKind.DotNetFramework4;
				}
				return AssemblyResolver.FrameworkKind.Unknown;
			}
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x000AB050 File Offset: 0x000A9250
		private AssemblyResolver.FrameworkKind GetFrameworkKind_AssemblyRefs(ModuleDef module, string frameworkName, out Version version)
		{
			AssemblyRef mscorlibRef = null;
			AssemblyRef systemRuntimeRef = null;
			AssemblyRef aspNetCoreRef = null;
			foreach (AssemblyRef asmRef in module.GetAssemblyRefs())
			{
				UTF8String name = asmRef.Name;
				if (name == AssemblyResolver.mscorlibName)
				{
					if (AssemblyResolver.IsValidMscorlibVersion(asmRef.Version) && (mscorlibRef == null || asmRef.Version > mscorlibRef.Version))
					{
						mscorlibRef = asmRef;
					}
				}
				else if (name == AssemblyResolver.systemRuntimeName)
				{
					if (systemRuntimeRef == null || asmRef.Version > systemRuntimeRef.Version)
					{
						systemRuntimeRef = asmRef;
					}
				}
				else if (name == AssemblyResolver.netstandardName)
				{
					if (!this.dotNetPathProvider.HasDotNet)
					{
						version = null;
						return AssemblyResolver.FrameworkKind.DotNetFramework4;
					}
					version = null;
					return AssemblyResolver.FrameworkKind.Unknown;
				}
				else if (AssemblyResolver.StartsWith(name, AssemblyResolver.aspNetCoreName) && (aspNetCoreRef == null || asmRef.Version > aspNetCoreRef.Version))
				{
					aspNetCoreRef = asmRef;
				}
			}
			if (systemRuntimeRef != null && frameworkName != ".NETStandard" && module.IsClr40Exactly && systemRuntimeRef.Version >= AssemblyResolver.minSystemRuntimeNetCoreVersion)
			{
				version = ((aspNetCoreRef != null) ? aspNetCoreRef.Version : null);
				if (version == null)
				{
					if (systemRuntimeRef.Version == AssemblyResolver.version_4_1_0_0)
					{
						version = new Version(1, 0, 0, 0);
					}
					else if (systemRuntimeRef.Version == AssemblyResolver.version_4_2_0_0)
					{
						version = new Version(2, 0, 0, 0);
					}
					else if (systemRuntimeRef.Version == AssemblyResolver.version_4_2_1_0)
					{
						version = new Version(2, 1, 0, 0);
					}
				}
				return AssemblyResolver.FrameworkKind.DotNet;
			}
			version = null;
			if (mscorlibRef != null)
			{
				if (mscorlibRef.Version.Major >= 4)
				{
					return AssemblyResolver.FrameworkKind.DotNetFramework4;
				}
				if ((module.Characteristics & Characteristics.Dll) == ~(Characteristics.RelocsStripped | Characteristics.ExecutableImage | Characteristics.LineNumsStripped | Characteristics.LocalSymsStripped | Characteristics.AggressiveWsTrim | Characteristics.LargeAddressAware | Characteristics.Reserved1 | Characteristics.BytesReversedLo | Characteristics.Bit32Machine | Characteristics.DebugStripped | Characteristics.RemovableRunFromSwap | Characteristics.NetRunFromSwap | Characteristics.System | Characteristics.Dll | Characteristics.UpSystemOnly | Characteristics.BytesReversedHi))
				{
					return AssemblyResolver.FrameworkKind.DotNetFramework2;
				}
			}
			return AssemblyResolver.FrameworkKind.Unknown;
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x000AB23C File Offset: 0x000A943C
		private static bool IsValidMscorlibVersion(Version version)
		{
			return version != null && version.Major <= 5;
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x000AB250 File Offset: 0x000A9450
		private static bool StartsWith(UTF8String s, UTF8String value)
		{
			byte[] d = (s != null) ? s.Data : null;
			byte[] vd = (value != null) ? value.Data : null;
			if (d == null || vd == null)
			{
				return false;
			}
			if (d.Length < vd.Length)
			{
				return false;
			}
			for (int i = 0; i < vd.Length; i++)
			{
				if (d[i] != vd[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x000AB2A4 File Offset: 0x000A94A4
		private IDsDocument ResolveNormal(IAssembly assembly, ModuleDef sourceModule)
		{
			Version netVersion;
			string sourceModuleDirectoryHint;
			AssemblyResolver.FrameworkKind fwkKind = this.GetFrameworkKind(sourceModule, out netVersion, out sourceModuleDirectoryHint);
			if (fwkKind == AssemblyResolver.FrameworkKind.DotNet && !this.dotNetPathProvider.HasDotNet)
			{
				fwkKind = AssemblyResolver.FrameworkKind.DotNetFramework4;
			}
			if (fwkKind > AssemblyResolver.FrameworkKind.DotNetFramework4)
			{
				if (fwkKind - AssemblyResolver.FrameworkKind.DotNet > 3)
				{
					throw new InvalidOperationException();
				}
				IDsDocument document = this.TryRuntimeAssemblyResolvers(assembly, sourceModule);
				if (document != null)
				{
					return document;
				}
				ValueTuple<IDsDocument, bool> valueTuple = this.LookupFromSearchPaths(assembly, sourceModule, sourceModuleDirectoryHint, netVersion);
				document = valueTuple.Item1;
				bool loaded = valueTuple.Item2;
				if (document != null)
				{
					return this.documentService.GetOrAddCanDispose(document, assembly, loaded);
				}
				FindAssemblyOptions options = (FindAssemblyOptions)29;
				if (AssemblyResolver.IgnorePublicKey(fwkKind))
				{
					options &= (FindAssemblyOptions)(-5);
				}
				IDsDocument existingDocument = this.documentService.FindAssembly(assembly, options);
				if (existingDocument != null)
				{
					return existingDocument;
				}
			}
			else
			{
				if (!GacInfo.HasGAC2)
				{
					fwkKind = AssemblyResolver.FrameworkKind.DotNetFramework4;
				}
				bool redirected;
				int gacVersion;
				if (fwkKind == AssemblyResolver.FrameworkKind.DotNetFramework4)
				{
					IAssembly tempAsm;
					redirected = FrameworkRedirect.TryApplyFrameworkRedirectV4(assembly, out tempAsm);
					if (redirected)
					{
						assembly = tempAsm;
					}
					gacVersion = 4;
				}
				else if (fwkKind == AssemblyResolver.FrameworkKind.DotNetFramework2)
				{
					IAssembly tempAsm;
					redirected = FrameworkRedirect.TryApplyFrameworkRedirectV2(assembly, out tempAsm);
					if (redirected)
					{
						assembly = tempAsm;
					}
					gacVersion = 2;
				}
				else
				{
					IAssembly tempAsm;
					redirected = FrameworkRedirect.TryApplyFrameworkRedirect(assembly, sourceModule, out tempAsm);
					if (redirected && tempAsm.Version.Major >= assembly.Version.Major)
					{
						assembly = tempAsm;
					}
					else
					{
						redirected = false;
					}
					gacVersion = -1;
				}
				IDsDocument document = this.TryRuntimeAssemblyResolvers(assembly, sourceModule);
				if (document != null)
				{
					return document;
				}
				FindAssemblyOptions options = (FindAssemblyOptions)29;
				if (redirected)
				{
					options |= FindAssemblyOptions.Version;
				}
				IDsDocument existingDocument = this.documentService.FindAssembly(assembly, options);
				if (existingDocument != null)
				{
					return existingDocument;
				}
				ValueTuple<IDsDocument, bool> valueTuple2 = this.LookupFromSearchPaths(assembly, sourceModule, sourceModuleDirectoryHint, netVersion);
				document = valueTuple2.Item1;
				bool loaded = valueTuple2.Item2;
				if (document != null)
				{
					return this.documentService.GetOrAddCanDispose(document, assembly, loaded);
				}
				string gacFile = GacInfo.FindInGac(assembly, gacVersion);
				if (gacFile != null)
				{
					return this.documentService.TryGetOrCreateInternal(DsDocumentInfo.CreateDocument(gacFile), true, true);
				}
				GacPathInfo[] otherGacPaths = GacInfo.OtherGacPaths;
				int i = 0;
				while (i < otherGacPaths.Length)
				{
					GacPathInfo gacPath = otherGacPaths[i];
					if (gacVersion == 4)
					{
						if (gacPath.Version == GacVersion.V4)
						{
							goto IL_15F;
						}
					}
					else if (gacVersion != 2 || gacPath.Version == GacVersion.V2)
					{
						goto IL_15F;
					}
					IL_185:
					i++;
					continue;
					IL_15F:
					document = this.TryLoadFromDir(assembly, true, true, gacPath.Path);
					if (document != null)
					{
						return this.documentService.GetOrAddCanDispose(document, assembly, true);
					}
					goto IL_185;
				}
			}
			return null;
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x000AB4B4 File Offset: 0x000A96B4
		private static bool IgnorePublicKey(AssemblyResolver.FrameworkKind fwkKind)
		{
			if (fwkKind <= AssemblyResolver.FrameworkKind.DotNetFramework4)
			{
				return false;
			}
			if (fwkKind - AssemblyResolver.FrameworkKind.DotNet > 3)
			{
				throw new InvalidOperationException();
			}
			return true;
		}

		// Token: 0x06002956 RID: 10582 RVA: 0x000AB4CC File Offset: 0x000A96CC
		[return: TupleElementNames(new string[]
		{
			"document",
			"loaded"
		})]
		private ValueTuple<IDsDocument, bool> LookupFromSearchPaths(IAssembly asmName, ModuleDef sourceModule, string sourceModuleDir, Version dotNetCoreAppVersion)
		{
			if (sourceModuleDir == null && sourceModule != null && !string2.IsNullOrEmpty(sourceModule.Location))
			{
				try
				{
					sourceModuleDir = Path.GetDirectoryName(sourceModule.Location);
				}
				catch (ArgumentException)
				{
				}
				catch (PathTooLongException)
				{
				}
			}
			if (sourceModuleDir != null)
			{
				IDsDocument document = this.TryFindFromDir(asmName, sourceModuleDir);
				if (document != null)
				{
					return new ValueTuple<IDsDocument, bool>(document, false);
				}
			}
			string[] dotNetPaths;
			if (dotNetCoreAppVersion != null)
			{
				int bitness = ((sourceModule != null) ? sourceModule.GetPointerSize(IntPtr.Size) : IntPtr.Size) * 8;
				dotNetPaths = this.dotNetPathProvider.TryGetDotNetPaths(dotNetCoreAppVersion, bitness);
			}
			else
			{
				dotNetPaths = null;
			}
			if (dotNetPaths != null)
			{
				foreach (string path in dotNetPaths)
				{
					IDsDocument document = this.TryFindFromDir(asmName, path);
					if (document != null)
					{
						return new ValueTuple<IDsDocument, bool>(document, false);
					}
				}
			}
			if (sourceModuleDir != null)
			{
				IDsDocument document = this.TryLoadFromDir(asmName, false, false, sourceModuleDir);
				if (document != null)
				{
					return new ValueTuple<IDsDocument, bool>(document, true);
				}
			}
			if (dotNetPaths != null)
			{
				foreach (string path2 in dotNetPaths)
				{
					IDsDocument document = this.TryLoadFromDir(asmName, false, false, path2);
					if (document != null)
					{
						return new ValueTuple<IDsDocument, bool>(document, true);
					}
				}
			}
			return default(ValueTuple<IDsDocument, bool>);
		}

		// Token: 0x06002957 RID: 10583 RVA: 0x000AB5EC File Offset: 0x000A97EC
		private IDsDocument TryFindFromDir(IAssembly asmName, string dirPath)
		{
			string baseName;
			try
			{
				baseName = Path.Combine(dirPath, asmName.Name);
			}
			catch (ArgumentException)
			{
				return null;
			}
			return this.TryFindFromDir2(baseName + ".dll") ?? this.TryFindFromDir2(baseName + ".exe");
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x000AB64C File Offset: 0x000A984C
		private IDsDocument TryFindFromDir2(string filename)
		{
			return this.documentService.Find(FilenameKey.CreateFullPath(filename), true);
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x000AB660 File Offset: 0x000A9860
		private IDsDocument TryLoadFromDir(IAssembly asmName, bool checkVersion, bool checkPublicKeyToken, string dirPath)
		{
			string baseName;
			try
			{
				baseName = Path.Combine(dirPath, asmName.Name);
			}
			catch (ArgumentException)
			{
				return null;
			}
			return this.TryLoadFromDir2(asmName, checkVersion, checkPublicKeyToken, baseName + ".dll") ?? this.TryLoadFromDir2(asmName, checkVersion, checkPublicKeyToken, baseName + ".exe");
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x000AB6C8 File Offset: 0x000A98C8
		private IDsDocument TryLoadFromDir2(IAssembly asmName, bool checkVersion, bool checkPublicKeyToken, string filename)
		{
			if (!File.Exists(filename))
			{
				return null;
			}
			IDsDocument document = null;
			bool error = true;
			IDsDocument result;
			try
			{
				document = this.documentService.TryCreateDocument(DsDocumentInfo.CreateDocument(filename));
				if (document == null)
				{
					result = null;
				}
				else
				{
					document.IsAutoLoaded = true;
					AssemblyDef asm = document.AssemblyDef;
					if (asm == null)
					{
						result = null;
					}
					else
					{
						AssemblyNameComparerFlags flags = AssemblyNameComparerFlags.Name | AssemblyNameComparerFlags.Culture | AssemblyNameComparerFlags.ContentType;
						if (checkVersion)
						{
							flags |= AssemblyNameComparerFlags.Version;
						}
						if (checkPublicKeyToken)
						{
							flags |= AssemblyNameComparerFlags.PublicKeyToken;
						}
						if (!new AssemblyNameComparer(flags).Equals(asmName, asm))
						{
							result = null;
						}
						else
						{
							error = false;
							result = document;
						}
					}
				}
			}
			finally
			{
				if (error && document is IDisposable)
				{
					((IDisposable)document).Dispose();
				}
			}
			return result;
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x000AB770 File Offset: 0x000A9970
		private IDsDocument ResolveWinMD(IAssembly assembly, ModuleDef sourceModule)
		{
			IDsDocument document = this.TryRuntimeAssemblyResolvers(assembly, sourceModule);
			if (document != null)
			{
				return document;
			}
			document = this.documentService.FindAssembly(assembly, (FindAssemblyOptions)29);
			if (document != null)
			{
				return document;
			}
			string[] winmdPaths = GacInfo.WinmdPaths;
			int i = 0;
			while (i < winmdPaths.Length)
			{
				string winmdPath = winmdPaths[i];
				string file;
				try
				{
					file = Path.Combine(winmdPath, assembly.Name + ".winmd");
				}
				catch (ArgumentException)
				{
					goto IL_70;
				}
				goto IL_52;
				IL_70:
				i++;
				continue;
				IL_52:
				if (File.Exists(file))
				{
					return this.documentService.TryGetOrCreateInternal(DsDocumentInfo.CreateDocument(file), true, true);
				}
				goto IL_70;
			}
			return null;
		}

		// Token: 0x04000FE4 RID: 4068
		private readonly DsDocumentService documentService;

		// Token: 0x04000FE5 RID: 4069
		private readonly Lazy<IRuntimeAssemblyResolver, IRuntimeAssemblyResolverMetadata>[] runtimeAsmResolvers;

		// Token: 0x04000FE6 RID: 4070
		private readonly AssemblyResolver.FailedAssemblyResolveCache failedAssemblyResolveCache;

		// Token: 0x04000FE7 RID: 4071
		private readonly DotNetPathProvider dotNetPathProvider;

		// Token: 0x04000FE8 RID: 4072
		private static readonly UTF8String mscorlibName = new UTF8String("mscorlib");

		// Token: 0x04000FE9 RID: 4073
		private static readonly UTF8String systemRuntimeName = new UTF8String("System.Runtime");

		// Token: 0x04000FEA RID: 4074
		private static readonly UTF8String netstandardName = new UTF8String("netstandard");

		// Token: 0x04000FEB RID: 4075
		private static readonly UTF8String aspNetCoreName = new UTF8String("Microsoft.AspNetCore");

		// Token: 0x04000FEC RID: 4076
		private static readonly Version minSystemRuntimeNetCoreVersion = new Version(4, 1, 0, 0);

		// Token: 0x04000FED RID: 4077
		private const string TFM_netframework = ".NETFramework";

		// Token: 0x04000FEE RID: 4078
		private const string TFM_uwp = ".NETCore";

		// Token: 0x04000FEF RID: 4079
		private const string TFM_netcoreapp = ".NETCoreApp";

		// Token: 0x04000FF0 RID: 4080
		private const string TFM_netstandard = ".NETStandard";

		// Token: 0x04000FF1 RID: 4081
		private const string UnityEngineFilename = "UnityEngine.dll";

		// Token: 0x04000FF2 RID: 4082
		private const string SelfContainedDotNetFilename = "System.Private.CoreLib.dll";

		// Token: 0x04000FF3 RID: 4083
		private volatile AssemblyResolver.FrameworkPathInfo[] frameworkInfos = Array.Empty<AssemblyResolver.FrameworkPathInfo>();

		// Token: 0x04000FF4 RID: 4084
		private static readonly Version version_4_1_0_0 = new Version(4, 1, 0, 0);

		// Token: 0x04000FF5 RID: 4085
		private static readonly Version version_4_2_0_0 = new Version(4, 2, 0, 0);

		// Token: 0x04000FF6 RID: 4086
		private static readonly Version version_4_2_1_0 = new Version(4, 2, 1, 0);

		// Token: 0x02000AE8 RID: 2792
		private sealed class FailedAssemblyResolveCache
		{
			// Token: 0x06004563 RID: 17763 RVA: 0x00101938 File Offset: 0x000FFB38
			public bool IsFailed(IAssembly asm)
			{
				if (this.isEmpty)
				{
					return false;
				}
				object obj = this.lockObj;
				bool result;
				lock (obj)
				{
					if (this.failedAsms.Count == 0)
					{
						result = false;
					}
					else if ((DateTime.UtcNow - this.lastTime).TotalSeconds > 10.0)
					{
						this.isEmpty = true;
						this.failedAsms.Clear();
						result = false;
					}
					else
					{
						result = this.failedAsms.Contains(asm);
					}
				}
				return result;
			}

			// Token: 0x06004564 RID: 17764 RVA: 0x001019DC File Offset: 0x000FFBDC
			public void MarkFailed(IAssembly asm)
			{
				AssemblyRef asmKey = asm.ToAssemblyRef();
				object obj = this.lockObj;
				lock (obj)
				{
					if (this.failedAsms.Count == 0)
					{
						this.lastTime = DateTime.UtcNow;
					}
					this.isEmpty = false;
					this.failedAsms.Add(asmKey);
				}
			}

			// Token: 0x04001F0F RID: 7951
			private const int MAX_CACHE_TIME_SECONDS = 10;

			// Token: 0x04001F10 RID: 7952
			private readonly HashSet<IAssembly> failedAsms = new HashSet<IAssembly>(AssemblyNameComparer.CompareAll);

			// Token: 0x04001F11 RID: 7953
			private readonly object lockObj = new object();

			// Token: 0x04001F12 RID: 7954
			private volatile bool isEmpty = true;

			// Token: 0x04001F13 RID: 7955
			private DateTime lastTime = DateTime.UtcNow;
		}

		// Token: 0x02000AE9 RID: 2793
		private enum FrameworkKind
		{
			// Token: 0x04001F15 RID: 7957
			Unknown,
			// Token: 0x04001F16 RID: 7958
			DotNetFramework2,
			// Token: 0x04001F17 RID: 7959
			DotNetFramework4,
			// Token: 0x04001F18 RID: 7960
			DotNet,
			// Token: 0x04001F19 RID: 7961
			SelfContainedDotNet,
			// Token: 0x04001F1A RID: 7962
			Unity,
			// Token: 0x04001F1B RID: 7963
			WindowsUniversal
		}

		// Token: 0x02000AEA RID: 2794
		private sealed class FrameworkPathInfo
		{
			// Token: 0x06004566 RID: 17766 RVA: 0x00101A88 File Offset: 0x000FFC88
			public FrameworkPathInfo(string directory)
			{
				if (directory == null)
				{
					throw new ArgumentNullException("directory");
				}
				this.Directory = directory;
				this.FrameworkKind = AssemblyResolver.FrameworkKind.Unknown;
			}

			// Token: 0x04001F1C RID: 7964
			public readonly string Directory;

			// Token: 0x04001F1D RID: 7965
			public volatile AssemblyResolver.FrameworkKind FrameworkKind;

			// Token: 0x04001F1E RID: 7966
			public volatile Version FrameworkVersion;

			// Token: 0x04001F1F RID: 7967
			public volatile bool Frozen;
		}
	}
}
