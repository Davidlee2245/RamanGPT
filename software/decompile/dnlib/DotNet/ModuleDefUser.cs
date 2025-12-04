using System;
using dnlib.PE;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x020000F3 RID: 243
	public class ModuleDefUser : ModuleDef
	{
		// Token: 0x06000BE8 RID: 3048 RVA: 0x0001D664 File Offset: 0x0001B864
		public ModuleDefUser() : this(null, null)
		{
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0001D681 File Offset: 0x0001B881
		public ModuleDefUser(UTF8String name) : this(name, new Guid?(Guid.NewGuid()))
		{
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0001D694 File Offset: 0x0001B894
		public ModuleDefUser(UTF8String name, Guid? mvid) : this(name, mvid, null)
		{
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
		public ModuleDefUser(UTF8String name, Guid? mvid, AssemblyRef corLibAssemblyRef)
		{
			base.Kind = ModuleKind.Windows;
			base.Characteristics = (Characteristics.ExecutableImage | Characteristics.Bit32Machine);
			base.DllCharacteristics = (DllCharacteristics.DynamicBase | DllCharacteristics.NxCompat | DllCharacteristics.NoSeh | DllCharacteristics.TerminalServerAware);
			base.RuntimeVersion = "v2.0.50727";
			base.Machine = Machine.I386;
			this.cor20HeaderFlags = 1;
			base.Cor20HeaderRuntimeVersion = new uint?(131077U);
			base.TablesHeaderVersion = new ushort?((ushort)512);
			this.types = new LazyList<TypeDef>(this);
			this.exportedTypes = new LazyList<ExportedType>();
			this.resources = new ResourceCollection();
			this.corLibTypes = new CorLibTypes(this, corLibAssemblyRef);
			this.types = new LazyList<TypeDef>(this);
			this.name = name;
			this.mvid = mvid;
			this.types.Add(this.CreateModuleType());
			base.UpdateRowId<ModuleDefUser>(this);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0001D770 File Offset: 0x0001B970
		private TypeDef CreateModuleType()
		{
			TypeDefUser typeDefUser = base.UpdateRowId<TypeDefUser>(new TypeDefUser(UTF8String.Empty, "<Module>", null));
			typeDefUser.Attributes = TypeAttributes.NotPublic;
			return typeDefUser;
		}
	}
}
