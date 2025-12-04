using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200004D RID: 77
	internal sealed class AssemblyDefMD : AssemblyDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00007612 File Offset: 0x00005812
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000761C File Offset: 0x0000581C
		protected override void InitializeDeclSecurities()
		{
			RidList declSecurityRidList = this.readerModule.Metadata.GetDeclSecurityRidList(Table.Assembly, this.origRid);
			LazyList<DeclSecurity, RidList> value = new LazyList<DeclSecurity, RidList>(declSecurityRidList.Count, declSecurityRidList, (RidList list2, int index) => this.readerModule.ResolveDeclSecurity(list2[index]));
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, value, null);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000766C File Offset: 0x0000586C
		protected override void InitializeModules()
		{
			RidList moduleRidList = this.readerModule.GetModuleRidList();
			LazyList<ModuleDef, RidList> value = new LazyList<ModuleDef, RidList>(moduleRidList.Count + 1, this, moduleRidList, delegate(RidList list2, int index)
			{
				ModuleDef moduleDef;
				if (index == 0)
				{
					moduleDef = this.readerModule;
				}
				else
				{
					moduleDef = this.readerModule.ReadModule(list2[index - 1], this);
				}
				if (moduleDef == null)
				{
					moduleDef = new ModuleDefUser("INVALID", new Guid?(Guid.NewGuid()));
				}
				moduleDef.Assembly = this;
				return moduleDef;
			});
			Interlocked.CompareExchange<LazyList<ModuleDef>>(ref this.modules, value, null);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x000076B0 File Offset: 0x000058B0
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Assembly, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00007720 File Offset: 0x00005920
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000776F File Offset: 0x0000596F
		public override bool TryGetOriginalTargetFrameworkAttribute(out string framework, out Version version, out string profile)
		{
			if (!this.hasInitdTFA)
			{
				this.InitializeTargetFrameworkAttribute();
			}
			framework = this.tfaFramework;
			version = this.tfaVersion;
			profile = this.tfaProfile;
			return this.tfaReturnValue;
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x000077A0 File Offset: 0x000059A0
		private void InitializeTargetFrameworkAttribute()
		{
			if (this.hasInitdTFA)
			{
				return;
			}
			RidList customAttributeRidList = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Assembly, this.origRid);
			GenericParamContext gpContext = default(GenericParamContext);
			for (int i = 0; i < customAttributeRidList.Count; i++)
			{
				uint rid = customAttributeRidList[i];
				RawCustomAttributeRow rawCustomAttributeRow;
				if (this.readerModule.TablesStream.TryReadCustomAttributeRow(rid, out rawCustomAttributeRow))
				{
					ICustomAttributeType customAttributeType = this.readerModule.ResolveCustomAttributeType(rawCustomAttributeRow.Type, gpContext);
					UTF8String left;
					UTF8String left2;
					if (AssemblyDefMD.TryGetName(customAttributeType, out left, out left2) && !(left != AssemblyDefMD.nameSystemRuntimeVersioning) && !(left2 != AssemblyDefMD.nameTargetFrameworkAttribute))
					{
						CustomAttribute customAttribute = CustomAttributeReader.Read(this.readerModule, customAttributeType, rawCustomAttributeRow.Value, gpContext);
						if (customAttribute != null && customAttribute.ConstructorArguments.Count == 1)
						{
							UTF8String utf8String = customAttribute.ConstructorArguments[0].Value as UTF8String;
							string text;
							Version version;
							string text2;
							if (utf8String != null && AssemblyDefMD.TryCreateTargetFrameworkInfo(utf8String, out text, out version, out text2))
							{
								this.tfaFramework = text;
								this.tfaVersion = version;
								this.tfaProfile = text2;
								this.tfaReturnValue = true;
								break;
							}
						}
					}
				}
			}
			this.hasInitdTFA = true;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000078E4 File Offset: 0x00005AE4
		private static bool TryGetName(ICustomAttributeType caType, out UTF8String ns, out UTF8String name)
		{
			MemberRef memberRef = caType as MemberRef;
			ITypeDefOrRef typeDefOrRef;
			if (memberRef != null)
			{
				typeDefOrRef = memberRef.DeclaringType;
			}
			else
			{
				MethodDef methodDef = caType as MethodDef;
				typeDefOrRef = ((methodDef != null) ? methodDef.DeclaringType : null);
			}
			TypeRef typeRef = typeDefOrRef as TypeRef;
			if (typeRef != null)
			{
				ns = typeRef.Namespace;
				name = typeRef.Name;
				return true;
			}
			TypeDef typeDef = typeDefOrRef as TypeDef;
			if (typeDef != null)
			{
				ns = typeDef.Namespace;
				name = typeDef.Name;
				return true;
			}
			ns = null;
			name = null;
			return false;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00007958 File Offset: 0x00005B58
		private static bool TryCreateTargetFrameworkInfo(string attrString, out string framework, out Version version, out string profile)
		{
			framework = null;
			version = null;
			profile = null;
			string[] array = attrString.Split(new char[]
			{
				','
			});
			if (array.Length < 2 || array.Length > 3)
			{
				return false;
			}
			string text = array[0].Trim();
			if (text.Length == 0)
			{
				return false;
			}
			Version version2 = null;
			string text2 = null;
			for (int i = 1; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(new char[]
				{
					'='
				});
				if (array2.Length != 2)
				{
					return false;
				}
				string text3 = array2[0].Trim();
				string text4 = array2[1].Trim();
				if (text3.Equals("Version", StringComparison.OrdinalIgnoreCase))
				{
					if (text4.StartsWith("v", StringComparison.OrdinalIgnoreCase))
					{
						text4 = text4.Substring(1);
					}
					if (!AssemblyDefMD.TryParse(text4, out version2))
					{
						return false;
					}
					version2 = new Version(version2.Major, version2.Minor, (version2.Build == -1) ? 0 : version2.Build, 0);
				}
				else if (text3.Equals("Profile", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(text4))
				{
					text2 = text4;
				}
			}
			if (version2 == null)
			{
				return false;
			}
			framework = text;
			version = version2;
			profile = text2;
			return true;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00007A78 File Offset: 0x00005C78
		private static int ParseInt32(string s)
		{
			int result;
			if (!int.TryParse(s, out result))
			{
				return 0;
			}
			return result;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x00007A94 File Offset: 0x00005C94
		private static bool TryParse(string s, out Version version)
		{
			Match match = Regex.Match(s, "^(\\d+)\\.(\\d+)$");
			if (match.Groups.Count == 3)
			{
				version = new Version(AssemblyDefMD.ParseInt32(match.Groups[1].Value), AssemblyDefMD.ParseInt32(match.Groups[2].Value));
				return true;
			}
			match = Regex.Match(s, "^(\\d+)\\.(\\d+)\\.(\\d+)$");
			if (match.Groups.Count == 4)
			{
				version = new Version(AssemblyDefMD.ParseInt32(match.Groups[1].Value), AssemblyDefMD.ParseInt32(match.Groups[2].Value), AssemblyDefMD.ParseInt32(match.Groups[3].Value));
				return true;
			}
			match = Regex.Match(s, "^(\\d+)\\.(\\d+)\\.(\\d+)\\.(\\d+)$");
			if (match.Groups.Count == 5)
			{
				version = new Version(AssemblyDefMD.ParseInt32(match.Groups[1].Value), AssemblyDefMD.ParseInt32(match.Groups[2].Value), AssemblyDefMD.ParseInt32(match.Groups[3].Value), AssemblyDefMD.ParseInt32(match.Groups[4].Value));
				return true;
			}
			version = null;
			return false;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00007BD4 File Offset: 0x00005DD4
		public AssemblyDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			if (rid != 1U)
			{
				this.modules = new LazyList<ModuleDef>(this);
			}
			RawAssemblyRow rawAssemblyRow;
			readerModule.TablesStream.TryReadAssemblyRow(this.origRid, out rawAssemblyRow);
			this.hashAlgorithm = (AssemblyHashAlgorithm)rawAssemblyRow.HashAlgId;
			this.version = new Version((int)rawAssemblyRow.MajorVersion, (int)rawAssemblyRow.MinorVersion, (int)rawAssemblyRow.BuildNumber, (int)rawAssemblyRow.RevisionNumber);
			this.attributes = (int)rawAssemblyRow.Flags;
			this.name = readerModule.StringsStream.ReadNoNull(rawAssemblyRow.Name);
			this.culture = readerModule.StringsStream.ReadNoNull(rawAssemblyRow.Locale);
			this.publicKey = new PublicKey(readerModule.BlobStream.Read(rawAssemblyRow.PublicKey));
		}

		// Token: 0x04000157 RID: 343
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000158 RID: 344
		private readonly uint origRid;

		// Token: 0x04000159 RID: 345
		private volatile bool hasInitdTFA;

		// Token: 0x0400015A RID: 346
		private string tfaFramework;

		// Token: 0x0400015B RID: 347
		private Version tfaVersion;

		// Token: 0x0400015C RID: 348
		private string tfaProfile;

		// Token: 0x0400015D RID: 349
		private bool tfaReturnValue;

		// Token: 0x0400015E RID: 350
		private static readonly UTF8String nameSystemRuntimeVersioning = new UTF8String("System.Runtime.Versioning");

		// Token: 0x0400015F RID: 351
		private static readonly UTF8String nameTargetFrameworkAttribute = new UTF8String("TargetFrameworkAttribute");
	}
}
