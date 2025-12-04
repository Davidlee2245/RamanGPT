using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using dnlib.DotNet;
using dnSpy.Contracts.Metadata;

namespace dnSpy.Metadata
{
	// Token: 0x02000263 RID: 611
	[Export(typeof(IModuleIdProvider))]
	internal sealed class ModuleIdProvider : IModuleIdProvider
	{
		// Token: 0x06001655 RID: 5717 RVA: 0x00058F74 File Offset: 0x00057174
		[ImportingConstructor]
		private ModuleIdProvider([ImportMany] IEnumerable<Lazy<IModuleIdFactoryProvider, IModuleIdFactoryProviderMetadata>> moduleIdFactoryProviders)
		{
			this.moduleIdFactoryProviders = (from a in moduleIdFactoryProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IModuleIdFactoryProvider, IModuleIdFactoryProviderMetadata>>();
			this.moduleDictionary = new ConditionalWeakTable<ModuleDef, StrongBox<ModuleId>>();
			this.callbackCreateCore = new ConditionalWeakTable<ModuleDef, StrongBox<ModuleId>>.CreateValueCallback(this.CreateCore);
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00058FD4 File Offset: 0x000571D4
		public ModuleId Create(ModuleDef module)
		{
			if (module == null)
			{
				return default(ModuleId);
			}
			ModuleId res = this.moduleDictionary.GetValue(module, this.callbackCreateCore).Value;
			if (res.IsDynamic)
			{
				return this.CreateCore(module).Value;
			}
			return res;
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00059020 File Offset: 0x00057220
		private StrongBox<ModuleId> CreateCore(ModuleDef module)
		{
			if (this.factories == null)
			{
				List<IModuleIdFactory> list = new List<IModuleIdFactory>(this.moduleIdFactoryProviders.Length);
				Lazy<IModuleIdFactoryProvider, IModuleIdFactoryProviderMetadata>[] array = this.moduleIdFactoryProviders;
				for (int i = 0; i < array.Length; i++)
				{
					IModuleIdFactory factory = array[i].Value.Create();
					if (factory != null)
					{
						list.Add(factory);
					}
				}
				this.factories = list.ToArray();
			}
			IModuleIdFactory[] array2 = this.factories;
			for (int i = 0; i < array2.Length; i++)
			{
				ModuleId? id = array2[i].Create(module);
				if (id != null)
				{
					return new StrongBox<ModuleId>(id.Value);
				}
			}
			return new StrongBox<ModuleId>(ModuleId.CreateFromFile(module));
		}

		// Token: 0x0400083D RID: 2109
		private readonly Lazy<IModuleIdFactoryProvider, IModuleIdFactoryProviderMetadata>[] moduleIdFactoryProviders;

		// Token: 0x0400083E RID: 2110
		private readonly ConditionalWeakTable<ModuleDef, StrongBox<ModuleId>> moduleDictionary;

		// Token: 0x0400083F RID: 2111
		private readonly ConditionalWeakTable<ModuleDef, StrongBox<ModuleId>>.CreateValueCallback callbackCreateCore;

		// Token: 0x04000840 RID: 2112
		private IModuleIdFactory[] factories;
	}
}
