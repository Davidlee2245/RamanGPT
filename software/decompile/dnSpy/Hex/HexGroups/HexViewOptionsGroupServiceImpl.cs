using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Settings.HexGroups;

namespace dnSpy.Hex.HexGroups
{
	// Token: 0x02000384 RID: 900
	[Export(typeof(HexViewOptionsGroupService))]
	[Export(typeof(HexViewOptionsGroupServiceImpl))]
	internal sealed class HexViewOptionsGroupServiceImpl : HexViewOptionsGroupService
	{
		// Token: 0x06001ED4 RID: 7892 RVA: 0x00078184 File Offset: 0x00076384
		[ImportingConstructor]
		private HexViewOptionsGroupServiceImpl(ISettingsService settingsService, [ImportMany] IEnumerable<Lazy<HexViewOptionsGroupNameProvider, IHexViewOptionsGroupNameProviderMetadata>> hexViewOptionsGroupNameProviders, [ImportMany] IEnumerable<Lazy<TagOptionDefinitionProvider, ITagOptionDefinitionProviderMetadata>> tagOptionDefinitionProviders)
		{
			this.nameToGroup = new Dictionary<string, HexViewOptionsGroupImpl>(StringComparer.Ordinal);
			this.hexViewOptionsGroupNameProviders = (from a in hexViewOptionsGroupNameProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<HexViewOptionsGroupNameProvider, IHexViewOptionsGroupNameProviderMetadata>>();
			this.tagOptionDefinitionProviders = (from a in tagOptionDefinitionProviders
			orderby a.Metadata.Order
			select a).ToArray<Lazy<TagOptionDefinitionProvider, ITagOptionDefinitionProviderMetadata>>();
			this.optionsStorage = new OptionsStorage(settingsService);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00078214 File Offset: 0x00076414
		internal string GetSubGroup(WpfHexView hexView)
		{
			Lazy<TagOptionDefinitionProvider, ITagOptionDefinitionProviderMetadata>[] array = this.tagOptionDefinitionProviders;
			for (int i = 0; i < array.Length; i++)
			{
				string subGroup = array[i].Value.GetSubGroup(hexView);
				if (subGroup != null)
				{
					return subGroup;
				}
			}
			return null;
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x0007824B File Offset: 0x0007644B
		public override HexViewOptionsGroup GetGroup(string name)
		{
			return this.GetGroupCore(name);
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x00078254 File Offset: 0x00076454
		private HexViewOptionsGroupImpl GetGroupCore(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HexViewOptionsGroupImpl group;
			if (!this.nameToGroup.TryGetValue(name, out group))
			{
				TagOptionDefinition[] defaultOptions = this.GetDefaultOptions(name);
				this.nameToGroup.Add(name, group = new HexViewOptionsGroupImpl(this, name, defaultOptions, this.optionsStorage));
			}
			return group;
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000782A4 File Offset: 0x000764A4
		private TagOptionDefinition[] GetDefaultOptions(string groupName)
		{
			List<TagOptionDefinition> options = new List<TagOptionDefinition>();
			foreach (Lazy<TagOptionDefinitionProvider, ITagOptionDefinitionProviderMetadata> lz in this.tagOptionDefinitionProviders)
			{
				if (!(lz.Metadata.Group != groupName))
				{
					options.AddRange(lz.Value.GetOptions());
				}
			}
			return (from a in options
			where a.SubGroup != null && a.Name != null && a.Type != null
			select a).ToArray<TagOptionDefinition>();
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x00078320 File Offset: 0x00076520
		internal void HexViewCreated(WpfHexView hexView)
		{
			if (hexView.IsClosed)
			{
				return;
			}
			Lazy<HexViewOptionsGroupNameProvider, IHexViewOptionsGroupNameProviderMetadata>[] array = this.hexViewOptionsGroupNameProviders;
			for (int i = 0; i < array.Length; i++)
			{
				string name = array[i].Value.TryGetGroupName(hexView);
				if (name != null)
				{
					this.GetGroupCore(name).HexViewCreated(hexView);
					return;
				}
			}
		}

		// Token: 0x04000B37 RID: 2871
		private readonly Lazy<HexViewOptionsGroupNameProvider, IHexViewOptionsGroupNameProviderMetadata>[] hexViewOptionsGroupNameProviders;

		// Token: 0x04000B38 RID: 2872
		private readonly Lazy<TagOptionDefinitionProvider, ITagOptionDefinitionProviderMetadata>[] tagOptionDefinitionProviders;

		// Token: 0x04000B39 RID: 2873
		private readonly Dictionary<string, HexViewOptionsGroupImpl> nameToGroup;

		// Token: 0x04000B3A RID: 2874
		private readonly OptionsStorage optionsStorage;
	}
}
