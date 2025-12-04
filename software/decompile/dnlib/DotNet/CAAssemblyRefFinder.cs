using System;

namespace dnlib.DotNet
{
	// Token: 0x02000071 RID: 113
	internal sealed class CAAssemblyRefFinder : IAssemblyRefFinder
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		public CAAssemblyRefFinder(ModuleDef module)
		{
			this.module = module;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		public AssemblyRef FindAssemblyRef(TypeRef nonNestedTypeRef)
		{
			AssemblyDef assembly = this.module.Assembly;
			if (assembly != null)
			{
				TypeDefMD typeDefMD = assembly.Find(nonNestedTypeRef) as TypeDefMD;
				if (typeDefMD != null && typeDefMD.ReaderModule == this.module)
				{
					return this.module.UpdateRowId<AssemblyRefUser>(new AssemblyRefUser(assembly));
				}
			}
			else if (this.module.Find(nonNestedTypeRef) != null)
			{
				return AssemblyRef.CurrentAssembly;
			}
			AssemblyDef assemblyDef = this.module.Context.AssemblyResolver.Resolve(this.module.CorLibTypes.AssemblyRef, this.module);
			if (assemblyDef != null && assemblyDef.Find(nonNestedTypeRef) != null)
			{
				return this.module.CorLibTypes.AssemblyRef;
			}
			if (assembly != null)
			{
				return this.module.UpdateRowId<AssemblyRefUser>(new AssemblyRefUser(assembly));
			}
			return AssemblyRef.CurrentAssembly;
		}

		// Token: 0x040001E6 RID: 486
		private readonly ModuleDef module;
	}
}
