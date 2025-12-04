using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Settings;

namespace dnSpy.Bookmarks.Impl
{
	// Token: 0x02000722 RID: 1826
	[Export(typeof(BookmarkDisplaySettings))]
	internal sealed class BookmarkDisplaySettingsImpl : BookmarkDisplaySettingsBase
	{
		// Token: 0x0600374D RID: 14157 RVA: 0x000D8AF4 File Offset: 0x000D6CF4
		[ImportingConstructor]
		private BookmarkDisplaySettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(BookmarkDisplaySettingsImpl.SETTINGS_GUID);
			this.ShowTokens = (sect.Attribute<bool?>("ShowTokens") ?? this.ShowTokens);
			this.ShowModuleNames = (sect.Attribute<bool?>("ShowModuleNames") ?? this.ShowModuleNames);
			this.ShowParameterTypes = (sect.Attribute<bool?>("ShowParameterTypes") ?? this.ShowParameterTypes);
			this.ShowParameterNames = (sect.Attribute<bool?>("ShowParameterNames") ?? this.ShowParameterNames);
			this.ShowDeclaringTypes = (sect.Attribute<bool?>("ShowDeclaringTypes") ?? this.ShowDeclaringTypes);
			this.ShowReturnTypes = (sect.Attribute<bool?>("ShowReturnTypes") ?? this.ShowReturnTypes);
			this.ShowNamespaces = (sect.Attribute<bool?>("ShowNamespaces") ?? this.ShowNamespaces);
			this.ShowIntrinsicTypeKeywords = (sect.Attribute<bool?>("ShowIntrinsicTypeKeywords") ?? this.ShowIntrinsicTypeKeywords);
			base.PropertyChanged += this.BookmarkDisplaySettingsImpl_PropertyChanged;
		}

		// Token: 0x0600374E RID: 14158 RVA: 0x000D8C7C File Offset: 0x000D6E7C
		private void BookmarkDisplaySettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(BookmarkDisplaySettingsImpl.SETTINGS_GUID);
			settingsSection.Attribute<bool>("ShowTokens", this.ShowTokens);
			settingsSection.Attribute<bool>("ShowModuleNames", this.ShowModuleNames);
			settingsSection.Attribute<bool>("ShowParameterTypes", this.ShowParameterTypes);
			settingsSection.Attribute<bool>("ShowParameterNames", this.ShowParameterNames);
			settingsSection.Attribute<bool>("ShowDeclaringTypes", this.ShowDeclaringTypes);
			settingsSection.Attribute<bool>("ShowReturnTypes", this.ShowReturnTypes);
			settingsSection.Attribute<bool>("ShowNamespaces", this.ShowNamespaces);
			settingsSection.Attribute<bool>("ShowIntrinsicTypeKeywords", this.ShowIntrinsicTypeKeywords);
		}

		// Token: 0x04001539 RID: 5433
		private static readonly Guid SETTINGS_GUID = new Guid("5E4C09BE-8239-4275-B797-DCBCE63AEFC4");

		// Token: 0x0400153A RID: 5434
		private readonly ISettingsService settingsService;
	}
}
