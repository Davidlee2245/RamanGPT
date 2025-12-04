using System;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Debugger.DotNet.Metadata;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.DotNet
{
	// Token: 0x02000732 RID: 1842
	internal abstract class DotNetBookmarkLocationSerializer : BookmarkLocationSerializer
	{
		// Token: 0x060037A0 RID: 14240 RVA: 0x000D9F8A File Offset: 0x000D818A
		protected DotNetBookmarkLocationSerializer(Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory, Lazy<DbgMetadataService> dbgMetadataService)
		{
			this.dotNetBookmarkLocationFactory = dotNetBookmarkLocationFactory;
			this.dbgMetadataService = dbgMetadataService;
		}

		// Token: 0x060037A1 RID: 14241
		protected abstract void SerializeCore(ISettingsSection section, BookmarkLocation location);

		// Token: 0x060037A2 RID: 14242 RVA: 0x000D9FA0 File Offset: 0x000D81A0
		public override void Serialize(ISettingsSection section, BookmarkLocation location)
		{
			IDotNetBookmarkLocation iloc = (IDotNetBookmarkLocation)location;
			this.SerializeCore(section, location);
			section.Attribute<uint>("Token", iloc.Token);
			section.Attribute<string>("AssemblyFullName", iloc.Module.AssemblyFullName);
			section.Attribute<string>("ModuleName", iloc.Module.ModuleName);
			if (iloc.Module.IsDynamic)
			{
				section.Attribute<bool>("IsDynamic", iloc.Module.IsDynamic);
			}
			if (iloc.Module.IsInMemory)
			{
				section.Attribute<bool>("IsInMemory", iloc.Module.IsInMemory);
			}
			if (iloc.Module.ModuleNameOnly)
			{
				section.Attribute<bool>("ModuleNameOnly", iloc.Module.ModuleNameOnly);
			}
			if (!iloc.Module.IsInMemory && !iloc.Module.IsDynamic)
			{
				string s = this.GetTokenAsString(iloc.Module, iloc.Token);
				if (s != null)
				{
					section.Attribute<string>("TokenString", s);
				}
			}
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x000DA0BC File Offset: 0x000D82BC
		public override BookmarkLocation Deserialize(ISettingsSection section)
		{
			if (section == null)
			{
				return null;
			}
			uint? token = section.Attribute<uint?>("Token");
			string assemblyFullName = section.Attribute<string>("AssemblyFullName");
			string moduleName = section.Attribute<string>("ModuleName");
			bool isDynamic = section.Attribute<bool?>("IsDynamic").GetValueOrDefault();
			bool isInMemory = section.Attribute<bool?>("IsInMemory").GetValueOrDefault();
			bool moduleNameOnly = section.Attribute<bool?>("ModuleNameOnly").GetValueOrDefault();
			if (token == null || assemblyFullName == null || moduleName == null)
			{
				return null;
			}
			ModuleId moduleId = new ModuleId(assemblyFullName, moduleName, isDynamic, isInMemory, moduleNameOnly);
			if (!isInMemory && !isDynamic)
			{
				string s = section.Attribute<string>("TokenString");
				if (!string.IsNullOrEmpty(s) && s != this.GetTokenAsString(moduleId, token.Value))
				{
					return null;
				}
			}
			return this.DeserializeCore(section, moduleId, token.Value);
		}

		// Token: 0x060037A4 RID: 14244
		protected abstract BookmarkLocation DeserializeCore(ISettingsSection section, ModuleId module, uint token);

		// Token: 0x060037A5 RID: 14245 RVA: 0x000DA199 File Offset: 0x000D8399
		private string GetTokenAsString(ModuleId moduleId, uint token)
		{
			ModuleDef moduleDef = this.dbgMetadataService.Value.TryGetMetadata(moduleId, DbgLoadModuleOptions.AutoLoaded);
			IMemberDef memberDef = ((moduleDef != null) ? moduleDef.ResolveToken(token) : null) as IMemberDef;
			if (memberDef == null)
			{
				return null;
			}
			return memberDef.ToString();
		}

		// Token: 0x0400155E RID: 5470
		protected readonly Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory;

		// Token: 0x0400155F RID: 5471
		private readonly Lazy<DbgMetadataService> dbgMetadataService;
	}
}
