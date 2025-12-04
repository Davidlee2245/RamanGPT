using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.DotNet.Writer;
using dnlib.PE;
using dnlib.Threading;
using dnlib.Utils;
using dnlib.W32Resources;

namespace dnlib.DotNet
{
	// Token: 0x020000F2 RID: 242
	public abstract class ModuleDef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation, IResolutionScope, IFullName, IDisposable, IListListener<TypeDef>, IModule, IScope, ITypeDefFinder, IDnlibDef, ITokenResolver, ISignatureReaderHelper
	{
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0001C456 File Offset: 0x0001A656
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Module, this.rid);
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0001C464 File Offset: 0x0001A664
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x0001C46C File Offset: 0x0001A66C
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x0001C475 File Offset: 0x0001A675
		public int HasCustomAttributeTag
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0001C478 File Offset: 0x0001A678
		public int ResolutionScopeTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0001C47B File Offset: 0x0001A67B
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0001C483 File Offset: 0x0001A683
		public object Tag
		{
			get
			{
				return this.tag;
			}
			set
			{
				this.tag = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0001C48C File Offset: 0x0001A68C
		public ScopeType ScopeType
		{
			get
			{
				return ScopeType.ModuleDef;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0001C48F File Offset: 0x0001A68F
		public string ScopeName
		{
			get
			{
				return this.FullName;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x0001C497 File Offset: 0x0001A697
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x0001C49F File Offset: 0x0001A69F
		public ushort Generation
		{
			get
			{
				return this.generation;
			}
			set
			{
				this.generation = value;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0001C4A8 File Offset: 0x0001A6A8
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x0001C4B0 File Offset: 0x0001A6B0
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x0001C4B9 File Offset: 0x0001A6B9
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x0001C4C1 File Offset: 0x0001A6C1
		public Guid? Mvid
		{
			get
			{
				return this.mvid;
			}
			set
			{
				this.mvid = value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0001C4CA File Offset: 0x0001A6CA
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x0001C4D2 File Offset: 0x0001A6D2
		public Guid? EncId
		{
			get
			{
				return this.encId;
			}
			set
			{
				this.encId = value;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x0001C4DB File Offset: 0x0001A6DB
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x0001C4E3 File Offset: 0x0001A6E3
		public Guid? EncBaseId
		{
			get
			{
				return this.encBaseId;
			}
			set
			{
				this.encBaseId = value;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0001C4EC File Offset: 0x0001A6EC
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0001C502 File Offset: 0x0001A702
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x0001C516 File Offset: 0x0001A716
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0001C519 File Offset: 0x0001A719
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x0001C529 File Offset: 0x0001A729
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0001C53F File Offset: 0x0001A73F
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0001C553 File Offset: 0x0001A753
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x0001C55B File Offset: 0x0001A75B
		public AssemblyDef Assembly
		{
			get
			{
				return this.assembly;
			}
			internal set
			{
				this.assembly = value;
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0001C564 File Offset: 0x0001A764
		public IList<TypeDef> Types
		{
			get
			{
				if (this.types == null)
				{
					this.InitializeTypes();
				}
				return this.types;
			}
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0001C57A File Offset: 0x0001A77A
		protected virtual void InitializeTypes()
		{
			Interlocked.CompareExchange<LazyList<TypeDef>>(ref this.types, new LazyList<TypeDef>(this), null);
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0001C58F File Offset: 0x0001A78F
		public IList<ExportedType> ExportedTypes
		{
			get
			{
				if (this.exportedTypes == null)
				{
					this.InitializeExportedTypes();
				}
				return this.exportedTypes;
			}
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0001C5A5 File Offset: 0x0001A7A5
		protected virtual void InitializeExportedTypes()
		{
			Interlocked.CompareExchange<IList<ExportedType>>(ref this.exportedTypes, new List<ExportedType>(), null);
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0001C5B9 File Offset: 0x0001A7B9
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x0001C5D0 File Offset: 0x0001A7D0
		public RVA NativeEntryPoint
		{
			get
			{
				if (!this.nativeAndManagedEntryPoint_initialized)
				{
					this.InitializeNativeAndManagedEntryPoint();
				}
				return this.nativeEntryPoint;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.nativeEntryPoint = value;
					this.managedEntryPoint = null;
					this.Cor20HeaderFlags |= ComImageFlags.NativeEntryPoint;
					this.nativeAndManagedEntryPoint_initialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0001C62C File Offset: 0x0001A82C
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x0001C644 File Offset: 0x0001A844
		public IManagedEntryPoint ManagedEntryPoint
		{
			get
			{
				if (!this.nativeAndManagedEntryPoint_initialized)
				{
					this.InitializeNativeAndManagedEntryPoint();
				}
				return this.managedEntryPoint;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.nativeEntryPoint = (RVA)0U;
					this.managedEntryPoint = value;
					this.Cor20HeaderFlags &= ~ComImageFlags.NativeEntryPoint;
					this.nativeAndManagedEntryPoint_initialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0001C6A0 File Offset: 0x0001A8A0
		private void InitializeNativeAndManagedEntryPoint()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.nativeAndManagedEntryPoint_initialized)
				{
					this.nativeEntryPoint = this.GetNativeEntryPoint_NoLock();
					this.managedEntryPoint = this.GetManagedEntryPoint_NoLock();
					this.nativeAndManagedEntryPoint_initialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0001C700 File Offset: 0x0001A900
		protected virtual RVA GetNativeEntryPoint_NoLock()
		{
			return (RVA)0U;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0001C703 File Offset: 0x0001A903
		protected virtual IManagedEntryPoint GetManagedEntryPoint_NoLock()
		{
			return null;
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0001C706 File Offset: 0x0001A906
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0001C716 File Offset: 0x0001A916
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x0001C723 File Offset: 0x0001A923
		public MethodDef EntryPoint
		{
			get
			{
				return this.ManagedEntryPoint as MethodDef;
			}
			set
			{
				this.ManagedEntryPoint = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0001C72C File Offset: 0x0001A92C
		public bool IsNativeEntryPointValid
		{
			get
			{
				return this.NativeEntryPoint > (RVA)0U;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0001C737 File Offset: 0x0001A937
		public bool IsManagedEntryPointValid
		{
			get
			{
				return this.ManagedEntryPoint != null;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0001C745 File Offset: 0x0001A945
		public bool IsEntryPointValid
		{
			get
			{
				return this.EntryPoint != null;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0001C753 File Offset: 0x0001A953
		public ResourceCollection Resources
		{
			get
			{
				if (this.resources == null)
				{
					this.InitializeResources();
				}
				return this.resources;
			}
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x0001C769 File Offset: 0x0001A969
		protected virtual void InitializeResources()
		{
			Interlocked.CompareExchange<ResourceCollection>(ref this.resources, new ResourceCollection(), null);
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0001C77D File Offset: 0x0001A97D
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x0001C794 File Offset: 0x0001A994
		public VTableFixups VTableFixups
		{
			get
			{
				if (!this.vtableFixups_isInitialized)
				{
					this.InitializeVTableFixups();
				}
				return this.vtableFixups;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.vtableFixups = value;
					this.vtableFixups_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
		private void InitializeVTableFixups()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.vtableFixups_isInitialized)
				{
					this.vtableFixups = this.GetVTableFixups_NoLock();
					this.vtableFixups_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x0001C82C File Offset: 0x0001AA2C
		protected virtual VTableFixups GetVTableFixups_NoLock()
		{
			return null;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0001C82F File Offset: 0x0001AA2F
		public bool HasTypes
		{
			get
			{
				return this.Types.Count > 0;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x0001C83F File Offset: 0x0001AA3F
		public bool HasExportedTypes
		{
			get
			{
				return this.ExportedTypes.Count > 0;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0001C84F File Offset: 0x0001AA4F
		public bool HasResources
		{
			get
			{
				return this.Resources.Count > 0;
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0001C85F File Offset: 0x0001AA5F
		public string FullName
		{
			get
			{
				return UTF8String.ToSystemStringOrEmpty(this.name);
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0001C86C File Offset: 0x0001AA6C
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x0001C874 File Offset: 0x0001AA74
		public string Location
		{
			get
			{
				return this.location;
			}
			set
			{
				this.location = value;
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0001C87D File Offset: 0x0001AA7D
		public ICorLibTypes CorLibTypes
		{
			get
			{
				return this.corLibTypes;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0001C885 File Offset: 0x0001AA85
		private TypeDefFinder TypeDefFinder
		{
			get
			{
				if (this.typeDefFinder == null)
				{
					Interlocked.CompareExchange<TypeDefFinder>(ref this.typeDefFinder, new TypeDefFinder(this.Types), null);
				}
				return this.typeDefFinder;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0001C8AD File Offset: 0x0001AAAD
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x0001C8CF File Offset: 0x0001AACF
		public ModuleContext Context
		{
			get
			{
				if (this.context == null)
				{
					Interlocked.CompareExchange<ModuleContext>(ref this.context, new ModuleContext(), null);
				}
				return this.context;
			}
			set
			{
				this.context = (value ?? new ModuleContext());
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0001C8E1 File Offset: 0x0001AAE1
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x0001C8EE File Offset: 0x0001AAEE
		public bool EnableTypeDefFindCache
		{
			get
			{
				return this.TypeDefFinder.IsCacheEnabled;
			}
			set
			{
				this.TypeDefFinder.IsCacheEnabled = value;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0001C8FC File Offset: 0x0001AAFC
		public bool IsManifestModule
		{
			get
			{
				AssemblyDef assemblyDef = this.assembly;
				return assemblyDef != null && assemblyDef.ManifestModule == this;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0001C91E File Offset: 0x0001AB1E
		public TypeDef GlobalType
		{
			get
			{
				if (this.Types.Count != 0)
				{
					return this.Types[0];
				}
				return null;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0001C93B File Offset: 0x0001AB3B
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x0001C943 File Offset: 0x0001AB43
		public bool? IsCoreLibraryModule { get; set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0001C94C File Offset: 0x0001AB4C
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x0001C964 File Offset: 0x0001AB64
		public Win32Resources Win32Resources
		{
			get
			{
				if (!this.win32Resources_isInitialized)
				{
					this.InitializeWin32Resources();
				}
				return this.win32Resources;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.win32Resources = value;
					this.win32Resources_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0001C9A8 File Offset: 0x0001ABA8
		private void InitializeWin32Resources()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.win32Resources_isInitialized)
				{
					this.win32Resources = this.GetWin32Resources_NoLock();
					this.win32Resources_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		protected virtual Win32Resources GetWin32Resources_NoLock()
		{
			return null;
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0001C9FF File Offset: 0x0001ABFF
		public PdbState PdbState
		{
			get
			{
				return this.pdbState;
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0001CA07 File Offset: 0x0001AC07
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0001CA0F File Offset: 0x0001AC0F
		public ModuleKind Kind { get; set; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0001CA18 File Offset: 0x0001AC18
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x0001CA20 File Offset: 0x0001AC20
		public Characteristics Characteristics { get; set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0001CA29 File Offset: 0x0001AC29
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x0001CA31 File Offset: 0x0001AC31
		public DllCharacteristics DllCharacteristics { get; set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0001CA3A File Offset: 0x0001AC3A
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x0001CA42 File Offset: 0x0001AC42
		public string RuntimeVersion
		{
			get
			{
				return this.runtimeVersion;
			}
			set
			{
				if (this.runtimeVersion != value)
				{
					this.runtimeVersion = value;
					this.cachedWinMDStatus = null;
					this.runtimeVersionWinMD = null;
					this.winMDVersion = null;
				}
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0001CA74 File Offset: 0x0001AC74
		public WinMDStatus WinMDStatus
		{
			get
			{
				WinMDStatus? winMDStatus = this.cachedWinMDStatus;
				if (winMDStatus != null)
				{
					return winMDStatus.Value;
				}
				winMDStatus = new WinMDStatus?(ModuleDef.CalculateWinMDStatus(this.RuntimeVersion));
				this.cachedWinMDStatus = winMDStatus;
				return winMDStatus.Value;
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0001CAB9 File Offset: 0x0001ACB9
		public bool IsWinMD
		{
			get
			{
				return this.WinMDStatus > WinMDStatus.None;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0001CAC4 File Offset: 0x0001ACC4
		public bool IsManagedWinMD
		{
			get
			{
				return this.WinMDStatus == WinMDStatus.Managed;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0001CACF File Offset: 0x0001ACCF
		public bool IsPureWinMD
		{
			get
			{
				return this.WinMDStatus == WinMDStatus.Pure;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0001CADC File Offset: 0x0001ACDC
		public string RuntimeVersionWinMD
		{
			get
			{
				string text = this.runtimeVersionWinMD;
				if (text != null)
				{
					return text;
				}
				return this.runtimeVersionWinMD = ModuleDef.CalculateRuntimeVersionWinMD(this.RuntimeVersion);
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0001CB0C File Offset: 0x0001AD0C
		public string WinMDVersion
		{
			get
			{
				string text = this.winMDVersion;
				if (text != null)
				{
					return text;
				}
				return this.winMDVersion = ModuleDef.CalculateWinMDVersion(this.RuntimeVersion);
			}
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0001CB39 File Offset: 0x0001AD39
		private static WinMDStatus CalculateWinMDStatus(string version)
		{
			if (version == null)
			{
				return WinMDStatus.None;
			}
			if (!version.StartsWith("WindowsRuntime ", StringComparison.Ordinal))
			{
				return WinMDStatus.None;
			}
			if (version.IndexOf(';') >= 0)
			{
				return WinMDStatus.Managed;
			}
			return WinMDStatus.Pure;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0001CB60 File Offset: 0x0001AD60
		private static string CalculateRuntimeVersionWinMD(string version)
		{
			if (version == null)
			{
				return null;
			}
			if (!version.StartsWith("WindowsRuntime ", StringComparison.Ordinal))
			{
				return null;
			}
			int num = version.IndexOf(';');
			if (num < 0)
			{
				return null;
			}
			string text = version.Substring(num + 1);
			if (text.StartsWith("CLR", StringComparison.OrdinalIgnoreCase))
			{
				text = text.Substring(3);
			}
			return text.TrimStart(new char[]
			{
				' '
			});
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0001CBC4 File Offset: 0x0001ADC4
		private static string CalculateWinMDVersion(string version)
		{
			if (version == null)
			{
				return null;
			}
			if (!version.StartsWith("WindowsRuntime ", StringComparison.Ordinal))
			{
				return null;
			}
			int num = version.IndexOf(';');
			if (num < 0)
			{
				return version;
			}
			return version.Substring(0, num);
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public bool IsClr10
		{
			get
			{
				string text = this.RuntimeVersion ?? string.Empty;
				return text.StartsWith("v1.0") || text.StartsWith("v1.x86") || text == "retail" || text == "COMPLUS";
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0001CC54 File Offset: 0x0001AE54
		public bool IsClr10Exactly
		{
			get
			{
				return this.RuntimeVersion == "v1.0.3705" || this.RuntimeVersion == "v1.x86ret" || this.RuntimeVersion == "retail" || this.RuntimeVersion == "COMPLUS";
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0001CCA9 File Offset: 0x0001AEA9
		public bool IsClr11
		{
			get
			{
				return (this.RuntimeVersion ?? string.Empty).StartsWith("v1.1");
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0001CCC4 File Offset: 0x0001AEC4
		public bool IsClr11Exactly
		{
			get
			{
				return this.RuntimeVersion == "v1.1.4322";
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0001CCD6 File Offset: 0x0001AED6
		public bool IsClr1x
		{
			get
			{
				return this.IsClr10 || this.IsClr11;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0001CCE8 File Offset: 0x0001AEE8
		public bool IsClr1xExactly
		{
			get
			{
				return this.IsClr10Exactly || this.IsClr11Exactly;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0001CCFA File Offset: 0x0001AEFA
		public bool IsClr20
		{
			get
			{
				return (this.RuntimeVersion ?? string.Empty).StartsWith("v2.0");
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0001CD15 File Offset: 0x0001AF15
		public bool IsClr20Exactly
		{
			get
			{
				return this.RuntimeVersion == "v2.0.50727";
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0001CD27 File Offset: 0x0001AF27
		public bool IsClr40
		{
			get
			{
				return (this.RuntimeVersion ?? string.Empty).StartsWith("v4.0");
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0001CD42 File Offset: 0x0001AF42
		public bool IsClr40Exactly
		{
			get
			{
				return this.RuntimeVersion == "v4.0.30319";
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0001CD54 File Offset: 0x0001AF54
		public bool IsEcma2002
		{
			get
			{
				return this.RuntimeVersion == "Standard CLI 2002";
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0001CD66 File Offset: 0x0001AF66
		public bool IsEcma2005
		{
			get
			{
				return this.RuntimeVersion == "Standard CLI 2005";
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0001CD78 File Offset: 0x0001AF78
		// (set) Token: 0x06000B94 RID: 2964 RVA: 0x0001CD80 File Offset: 0x0001AF80
		public Machine Machine { get; set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0001CD89 File Offset: 0x0001AF89
		public bool IsI386
		{
			get
			{
				return this.Machine.IsI386();
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x0001CD96 File Offset: 0x0001AF96
		public bool IsIA64
		{
			get
			{
				return this.Machine == Machine.IA64;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x0001CDA5 File Offset: 0x0001AFA5
		public bool IsAMD64
		{
			get
			{
				return this.Machine.IsAMD64();
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0001CDB2 File Offset: 0x0001AFB2
		public bool IsARM
		{
			get
			{
				return this.Machine.IsARMNT();
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0001CDBF File Offset: 0x0001AFBF
		public bool IsARM64
		{
			get
			{
				return this.Machine.IsARM64();
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0001CDCC File Offset: 0x0001AFCC
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		public ComImageFlags Cor20HeaderFlags
		{
			get
			{
				return (ComImageFlags)this.cor20HeaderFlags;
			}
			set
			{
				this.cor20HeaderFlags = (int)value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0001CDDD File Offset: 0x0001AFDD
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0001CDE5 File Offset: 0x0001AFE5
		public uint? Cor20HeaderRuntimeVersion { get; set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0001CDEE File Offset: 0x0001AFEE
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0001CDF6 File Offset: 0x0001AFF6
		public ushort? TablesHeaderVersion { get; set; }

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0001CE00 File Offset: 0x0001B000
		private void ModifyComImageFlags(bool set, ComImageFlags flags)
		{
			int num;
			int value;
			do
			{
				num = this.cor20HeaderFlags;
				if (set)
				{
					value = (num | (int)flags);
				}
				else
				{
					value = (num & (int)(~(int)flags));
				}
			}
			while (Interlocked.CompareExchange(ref this.cor20HeaderFlags, value, num) != num);
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x0001CE32 File Offset: 0x0001B032
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x0001CE3F File Offset: 0x0001B03F
		public bool IsILOnly
		{
			get
			{
				return (this.cor20HeaderFlags & 1) != 0;
			}
			set
			{
				this.ModifyComImageFlags(value, ComImageFlags.ILOnly);
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0001CE49 File Offset: 0x0001B049
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x0001CE56 File Offset: 0x0001B056
		public bool Is32BitRequired
		{
			get
			{
				return (this.cor20HeaderFlags & 2) != 0;
			}
			set
			{
				this.ModifyComImageFlags(value, ComImageFlags.Bit32Required);
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0001CE60 File Offset: 0x0001B060
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0001CE6D File Offset: 0x0001B06D
		public bool IsStrongNameSigned
		{
			get
			{
				return (this.cor20HeaderFlags & 8) != 0;
			}
			set
			{
				this.ModifyComImageFlags(value, ComImageFlags.StrongNameSigned);
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x0001CE77 File Offset: 0x0001B077
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0001CE85 File Offset: 0x0001B085
		public bool HasNativeEntryPoint
		{
			get
			{
				return (this.cor20HeaderFlags & 16) != 0;
			}
			set
			{
				this.ModifyComImageFlags(value, ComImageFlags.NativeEntryPoint);
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x0001CE90 File Offset: 0x0001B090
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x0001CEA1 File Offset: 0x0001B0A1
		public bool Is32BitPreferred
		{
			get
			{
				return (this.cor20HeaderFlags & 131072) != 0;
			}
			set
			{
				this.ModifyComImageFlags(value, ComImageFlags.Bit32Preferred);
			}
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0001CEAF File Offset: 0x0001B0AF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0001CEC0 File Offset: 0x0001B0C0
		protected virtual void Dispose(bool disposing)
		{
			if (!disposing)
			{
				return;
			}
			TypeDefFinder typeDefFinder = this.typeDefFinder;
			if (typeDefFinder != null)
			{
				typeDefFinder.Dispose();
				this.typeDefFinder = null;
			}
			PdbState pdbState = this.pdbState;
			if (pdbState != null)
			{
				pdbState.Dispose();
			}
			this.pdbState = null;
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0001CF00 File Offset: 0x0001B100
		public IEnumerable<TypeDef> GetTypes()
		{
			return AllTypesHelper.Types(this.Types);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0001CF0D File Offset: 0x0001B10D
		public void AddAsNonNestedType(TypeDef typeDef)
		{
			if (typeDef == null)
			{
				return;
			}
			typeDef.DeclaringType = null;
			this.Types.Add(typeDef);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0001CF28 File Offset: 0x0001B128
		public T UpdateRowId<T>(T tableRow) where T : IMDTokenProvider
		{
			if (tableRow != null && tableRow.Rid == 0U)
			{
				tableRow.Rid = this.GetNextFreeRid(tableRow.MDToken.Table);
			}
			return tableRow;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0001CF78 File Offset: 0x0001B178
		public T ForceUpdateRowId<T>(T tableRow) where T : IMDTokenProvider
		{
			if (tableRow != null)
			{
				tableRow.Rid = this.GetNextFreeRid(tableRow.MDToken.Table);
			}
			return tableRow;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0001CFB8 File Offset: 0x0001B1B8
		private uint GetNextFreeRid(Table table)
		{
			int[] array = this.lastUsedRids;
			if ((ulong)table >= (ulong)((long)array.Length))
			{
				return 0U;
			}
			return (uint)(Interlocked.Increment(ref array[(int)table]) & 16777215);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0001CFE8 File Offset: 0x0001B1E8
		public ITypeDefOrRef Import(Type type)
		{
			return new Importer(this).Import(type);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001D004 File Offset: 0x0001B204
		public TypeSig ImportAsTypeSig(Type type)
		{
			return new Importer(this).ImportAsTypeSig(type);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0001D020 File Offset: 0x0001B220
		public MemberRef Import(FieldInfo fieldInfo)
		{
			return (MemberRef)new Importer(this).Import(fieldInfo);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0001D044 File Offset: 0x0001B244
		public IMethod Import(MethodBase methodBase)
		{
			return new Importer(this).Import(methodBase);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0001D060 File Offset: 0x0001B260
		public IType Import(IType type)
		{
			return new Importer(this).Import(type);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0001D07C File Offset: 0x0001B27C
		public TypeRef Import(TypeDef type)
		{
			return (TypeRef)new Importer(this).Import(type);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
		public TypeRef Import(TypeRef type)
		{
			return (TypeRef)new Importer(this).Import(type);
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0001D0C4 File Offset: 0x0001B2C4
		public TypeSpec Import(TypeSpec type)
		{
			return new Importer(this).Import(type);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0001D0E0 File Offset: 0x0001B2E0
		public TypeSig Import(TypeSig type)
		{
			return new Importer(this).Import(type);
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		public MemberRef Import(IField field)
		{
			return (MemberRef)new Importer(this).Import(field);
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0001D120 File Offset: 0x0001B320
		public MemberRef Import(FieldDef field)
		{
			return (MemberRef)new Importer(this).Import(field);
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0001D144 File Offset: 0x0001B344
		public IMethod Import(IMethod method)
		{
			return new Importer(this).Import(method);
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0001D160 File Offset: 0x0001B360
		public MemberRef Import(MethodDef method)
		{
			return (MemberRef)new Importer(this).Import(method);
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0001D184 File Offset: 0x0001B384
		public MethodSpec Import(MethodSpec method)
		{
			return new Importer(this).Import(method);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0001D1A0 File Offset: 0x0001B3A0
		public MemberRef Import(MemberRef memberRef)
		{
			return new Importer(this).Import(memberRef);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0001D1BC File Offset: 0x0001B3BC
		public void Write(string filename)
		{
			this.Write(filename, null);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0001D1C6 File Offset: 0x0001B3C6
		public void Write(string filename, ModuleWriterOptions options)
		{
			new ModuleWriter(this, options ?? new ModuleWriterOptions(this)).Write(filename);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0001D1DF File Offset: 0x0001B3DF
		public void Write(Stream dest)
		{
			this.Write(dest, null);
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0001D1E9 File Offset: 0x0001B3E9
		public void Write(Stream dest, ModuleWriterOptions options)
		{
			new ModuleWriter(this, options ?? new ModuleWriterOptions(this)).Write(dest);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0001D202 File Offset: 0x0001B402
		public void ResetTypeDefFindCache()
		{
			this.TypeDefFinder.ResetCache();
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0001D20F File Offset: 0x0001B40F
		public ResourceData FindWin32ResourceData(ResourceName type, ResourceName name, ResourceName langId)
		{
			Win32Resources win32Resources = this.Win32Resources;
			if (win32Resources == null)
			{
				return null;
			}
			return win32Resources.Find(type, name, langId);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0001D225 File Offset: 0x0001B425
		public void CreatePdbState(PdbFileKind pdbFileKind)
		{
			this.SetPdbState(new PdbState(this, pdbFileKind));
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0001D234 File Offset: 0x0001B434
		public void SetPdbState(PdbState pdbState)
		{
			if (pdbState == null)
			{
				throw new ArgumentNullException("pdbState");
			}
			if (Interlocked.CompareExchange<PdbState>(ref this.pdbState, pdbState, null) != null)
			{
				throw new InvalidOperationException("PDB file has already been initialized");
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0001D260 File Offset: 0x0001B460
		private uint GetCor20RuntimeVersion()
		{
			uint? cor20HeaderRuntimeVersion = this.Cor20HeaderRuntimeVersion;
			if (cor20HeaderRuntimeVersion != null)
			{
				return cor20HeaderRuntimeVersion.Value;
			}
			if (!this.IsClr1x)
			{
				return 131077U;
			}
			return 131072U;
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0001D298 File Offset: 0x0001B498
		public int GetPointerSize()
		{
			return this.GetPointerSize(4);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0001D2A1 File Offset: 0x0001B4A1
		public int GetPointerSize(int defaultPointerSize)
		{
			return this.GetPointerSize(defaultPointerSize, defaultPointerSize);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		public int GetPointerSize(int defaultPointerSize, int prefer32bitPointerSize)
		{
			Machine machine = this.Machine;
			if (machine.Is64Bit())
			{
				return 8;
			}
			if (!machine.IsI386())
			{
				return 4;
			}
			if (this.GetCor20RuntimeVersion() < 131077U)
			{
				return 4;
			}
			ComImageFlags comImageFlags = (ComImageFlags)this.cor20HeaderFlags;
			if ((comImageFlags & ComImageFlags.ILOnly) == (ComImageFlags)0U)
			{
				return 4;
			}
			ComImageFlags comImageFlags2 = comImageFlags & (ComImageFlags.Bit32Required | ComImageFlags.Bit32Preferred);
			if (comImageFlags2 <= ComImageFlags.Bit32Required)
			{
				if (comImageFlags2 != (ComImageFlags)0U)
				{
					if (comImageFlags2 == ComImageFlags.Bit32Required)
					{
						return 4;
					}
				}
			}
			else if (comImageFlags2 != ComImageFlags.Bit32Preferred)
			{
				if (comImageFlags2 == (ComImageFlags.Bit32Required | ComImageFlags.Bit32Preferred))
				{
					return prefer32bitPointerSize;
				}
			}
			return defaultPointerSize;
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0001D31D File Offset: 0x0001B51D
		void IListListener<TypeDef>.OnLazyAdd(int index, ref TypeDef value)
		{
			value.Module2 = this;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0001D327 File Offset: 0x0001B527
		void IListListener<TypeDef>.OnAdd(int index, TypeDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Nested type is already owned by another type. Set DeclaringType to null first.");
			}
			if (value.Module != null)
			{
				throw new InvalidOperationException("Type is already owned by another module. Remove it from that module's type list.");
			}
			value.Module2 = this;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0001D356 File Offset: 0x0001B556
		void IListListener<TypeDef>.OnRemove(int index, TypeDef value)
		{
			value.Module2 = null;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0001D35F File Offset: 0x0001B55F
		void IListListener<TypeDef>.OnResize(int index)
		{
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0001D364 File Offset: 0x0001B564
		void IListListener<TypeDef>.OnClear()
		{
			foreach (TypeDef typeDef in this.types.GetEnumerable_NoLock())
			{
				typeDef.Module2 = null;
			}
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		public TypeDef Find(string fullName, bool isReflectionName)
		{
			return this.TypeDefFinder.Find(fullName, isReflectionName);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0001D3C3 File Offset: 0x0001B5C3
		public TypeDef Find(TypeRef typeRef)
		{
			return this.TypeDefFinder.Find(typeRef);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0001D3D4 File Offset: 0x0001B5D4
		public TypeDef Find(ITypeDefOrRef typeRef)
		{
			TypeDef typeDef = typeRef as TypeDef;
			if (typeDef != null)
			{
				if (typeDef.Module != this)
				{
					return null;
				}
				return typeDef;
			}
			else
			{
				TypeRef typeRef2 = typeRef as TypeRef;
				if (typeRef2 != null)
				{
					return this.Find(typeRef2);
				}
				TypeSpec typeSpec = typeRef as TypeSpec;
				if (typeSpec == null)
				{
					return null;
				}
				TypeDefOrRefSig typeDefOrRefSig = typeSpec.TypeSig as TypeDefOrRefSig;
				if (typeDefOrRefSig == null)
				{
					return null;
				}
				typeDef = typeDefOrRefSig.TypeDef;
				if (typeDef != null)
				{
					if (typeDef.Module != this)
					{
						return null;
					}
					return typeDef;
				}
				else
				{
					typeRef2 = typeDefOrRefSig.TypeRef;
					if (typeRef2 != null)
					{
						return this.Find(typeRef2);
					}
					return null;
				}
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0001D454 File Offset: 0x0001B654
		public static ModuleContext CreateModuleContext()
		{
			ModuleContext moduleContext = new ModuleContext();
			AssemblyResolver assemblyResolver = new AssemblyResolver(moduleContext);
			Resolver resolver = new Resolver(assemblyResolver);
			moduleContext.AssemblyResolver = assemblyResolver;
			moduleContext.Resolver = resolver;
			assemblyResolver.DefaultModuleContext = moduleContext;
			return moduleContext;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0001D48B File Offset: 0x0001B68B
		public virtual void LoadEverything(ICancellationToken cancellationToken = null)
		{
			ModuleLoader.LoadAll(this, cancellationToken);
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0001D494 File Offset: 0x0001B694
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001D49C File Offset: 0x0001B69C
		public IMDTokenProvider ResolveToken(MDToken mdToken)
		{
			return this.ResolveToken(mdToken.Raw, default(GenericParamContext));
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0001D4BF File Offset: 0x0001B6BF
		public IMDTokenProvider ResolveToken(MDToken mdToken, GenericParamContext gpContext)
		{
			return this.ResolveToken(mdToken.Raw, gpContext);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0001D4D0 File Offset: 0x0001B6D0
		public IMDTokenProvider ResolveToken(int token)
		{
			return this.ResolveToken((uint)token, default(GenericParamContext));
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0001D4ED File Offset: 0x0001B6ED
		public IMDTokenProvider ResolveToken(int token, GenericParamContext gpContext)
		{
			return this.ResolveToken((uint)token, gpContext);
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0001D4F8 File Offset: 0x0001B6F8
		public IMDTokenProvider ResolveToken(uint token)
		{
			return this.ResolveToken(token, default(GenericParamContext));
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0001D515 File Offset: 0x0001B715
		public virtual IMDTokenProvider ResolveToken(uint token, GenericParamContext gpContext)
		{
			return null;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0001D518 File Offset: 0x0001B718
		public IEnumerable<AssemblyRef> GetAssemblyRefs()
		{
			uint rid = 1U;
			for (;;)
			{
				AssemblyRef assemblyRef = this.ResolveToken(new MDToken(Table.AssemblyRef, rid).Raw) as AssemblyRef;
				if (assemblyRef == null)
				{
					break;
				}
				yield return assemblyRef;
				uint num = rid;
				rid = num + 1U;
			}
			yield break;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0001D528 File Offset: 0x0001B728
		public IEnumerable<ModuleRef> GetModuleRefs()
		{
			uint rid = 1U;
			for (;;)
			{
				ModuleRef moduleRef = this.ResolveToken(new MDToken(Table.ModuleRef, rid).Raw) as ModuleRef;
				if (moduleRef == null)
				{
					break;
				}
				yield return moduleRef;
				uint num = rid;
				rid = num + 1U;
			}
			yield break;
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0001D538 File Offset: 0x0001B738
		public IEnumerable<MemberRef> GetMemberRefs()
		{
			return this.GetMemberRefs(default(GenericParamContext));
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0001D554 File Offset: 0x0001B754
		public IEnumerable<MemberRef> GetMemberRefs(GenericParamContext gpContext)
		{
			uint rid = 1U;
			for (;;)
			{
				MemberRef memberRef = this.ResolveToken(new MDToken(Table.MemberRef, rid).Raw, gpContext) as MemberRef;
				if (memberRef == null)
				{
					break;
				}
				yield return memberRef;
				uint num = rid;
				rid = num + 1U;
			}
			yield break;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0001D56B File Offset: 0x0001B76B
		public IEnumerable<TypeRef> GetTypeRefs()
		{
			uint rid = 1U;
			for (;;)
			{
				TypeRef typeRef = this.ResolveToken(new MDToken(Table.TypeRef, rid).Raw) as TypeRef;
				if (typeRef == null)
				{
					break;
				}
				yield return typeRef;
				uint num = rid;
				rid = num + 1U;
			}
			yield break;
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0001D57C File Offset: 0x0001B77C
		public AssemblyRef GetAssemblyRef(UTF8String simpleName)
		{
			AssemblyRef assemblyRef = null;
			foreach (AssemblyRef assemblyRef2 in this.GetAssemblyRefs())
			{
				if (!(assemblyRef2.Name != simpleName) && ModuleDef.IsGreaterAssemblyRefVersion(assemblyRef, assemblyRef2))
				{
					assemblyRef = assemblyRef2;
				}
			}
			return assemblyRef;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0001D5E0 File Offset: 0x0001B7E0
		protected static bool IsGreaterAssemblyRefVersion(AssemblyRef found, AssemblyRef newOne)
		{
			if (found == null)
			{
				return true;
			}
			Version version = found.Version;
			Version version2 = newOne.Version;
			return version == null || (version2 != null && version2 >= version);
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0001D614 File Offset: 0x0001B814
		ITypeDefOrRef ISignatureReaderHelper.ResolveTypeDefOrRef(uint codedToken, GenericParamContext gpContext)
		{
			uint token;
			if (!CodedToken.TypeDefOrRef.Decode(codedToken, out token))
			{
				return null;
			}
			return this.ResolveToken(token) as ITypeDefOrRef;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0001D63E File Offset: 0x0001B83E
		TypeSig ISignatureReaderHelper.ConvertRTInternalAddress(IntPtr address)
		{
			return null;
		}

		// Token: 0x04000379 RID: 889
		protected const Characteristics DefaultCharacteristics = Characteristics.ExecutableImage | Characteristics.Bit32Machine;

		// Token: 0x0400037A RID: 890
		protected const DllCharacteristics DefaultDllCharacteristics = DllCharacteristics.DynamicBase | DllCharacteristics.NxCompat | DllCharacteristics.NoSeh | DllCharacteristics.TerminalServerAware;

		// Token: 0x0400037B RID: 891
		protected uint rid;

		// Token: 0x0400037C RID: 892
		private readonly Lock theLock = Lock.Create();

		// Token: 0x0400037D RID: 893
		protected ICorLibTypes corLibTypes;

		// Token: 0x0400037E RID: 894
		protected PdbState pdbState;

		// Token: 0x0400037F RID: 895
		private TypeDefFinder typeDefFinder;

		// Token: 0x04000380 RID: 896
		protected readonly int[] lastUsedRids = new int[64];

		// Token: 0x04000381 RID: 897
		protected ModuleContext context;

		// Token: 0x04000382 RID: 898
		private object tag;

		// Token: 0x04000383 RID: 899
		protected ushort generation;

		// Token: 0x04000384 RID: 900
		protected UTF8String name;

		// Token: 0x04000385 RID: 901
		protected Guid? mvid;

		// Token: 0x04000386 RID: 902
		protected Guid? encId;

		// Token: 0x04000387 RID: 903
		protected Guid? encBaseId;

		// Token: 0x04000388 RID: 904
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000389 RID: 905
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x0400038A RID: 906
		protected AssemblyDef assembly;

		// Token: 0x0400038B RID: 907
		protected LazyList<TypeDef> types;

		// Token: 0x0400038C RID: 908
		protected IList<ExportedType> exportedTypes;

		// Token: 0x0400038D RID: 909
		protected RVA nativeEntryPoint;

		// Token: 0x0400038E RID: 910
		protected IManagedEntryPoint managedEntryPoint;

		// Token: 0x0400038F RID: 911
		protected bool nativeAndManagedEntryPoint_initialized;

		// Token: 0x04000390 RID: 912
		protected ResourceCollection resources;

		// Token: 0x04000391 RID: 913
		protected VTableFixups vtableFixups;

		// Token: 0x04000392 RID: 914
		protected bool vtableFixups_isInitialized;

		// Token: 0x04000393 RID: 915
		protected string location;

		// Token: 0x04000395 RID: 917
		protected Win32Resources win32Resources;

		// Token: 0x04000396 RID: 918
		protected bool win32Resources_isInitialized;

		// Token: 0x0400039A RID: 922
		private string runtimeVersion;

		// Token: 0x0400039B RID: 923
		private WinMDStatus? cachedWinMDStatus;

		// Token: 0x0400039C RID: 924
		private string runtimeVersionWinMD;

		// Token: 0x0400039D RID: 925
		private string winMDVersion;

		// Token: 0x0400039F RID: 927
		protected int cor20HeaderFlags;
	}
}
