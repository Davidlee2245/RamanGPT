using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Settings;

namespace dnSpy.Search
{
	// Token: 0x02000231 RID: 561
	[Export]
	[Export(typeof(ISearchSettings))]
	internal sealed class SearchSettingsImpl : SearchSettings
	{
		// Token: 0x060012B9 RID: 4793 RVA: 0x00053978 File Offset: 0x00051B78
		[ImportingConstructor]
		private SearchSettingsImpl(ISettingsService settingsService)
		{
			this.settingsService = settingsService;
			ISettingsSection sect = settingsService.GetOrCreateSection(SearchSettingsImpl.SETTINGS_GUID);
			base.SearchLocation = (sect.Attribute<SearchLocation?>("SearchLocation") ?? base.SearchLocation);
			base.SearchType = (sect.Attribute<SearchType?>("SearchType") ?? base.SearchType);
			base.SyntaxHighlight = (sect.Attribute<bool?>("SyntaxHighlight") ?? base.SyntaxHighlight);
			base.MatchWholeWords = (sect.Attribute<bool?>("MatchWholeWords") ?? base.MatchWholeWords);
			base.CaseSensitive = (sect.Attribute<bool?>("CaseSensitive") ?? base.CaseSensitive);
			base.MatchAnySearchTerm = (sect.Attribute<bool?>("MatchAnySearchTerm") ?? base.MatchAnySearchTerm);
			base.SearchDecompiledData = (sect.Attribute<bool?>("SearchDecompiledData") ?? base.SearchDecompiledData);
			base.SearchFrameworkAssemblies = (sect.Attribute<bool?>("SearchFrameworkAssemblies") ?? base.SearchFrameworkAssemblies);
			base.PropertyChanged += this.SearchSettingsImpl_PropertyChanged;
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00053B00 File Offset: 0x00051D00
		private void SearchSettingsImpl_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISettingsSection settingsSection = this.settingsService.RecreateSection(SearchSettingsImpl.SETTINGS_GUID);
			settingsSection.Attribute<SearchLocation>("SearchLocation", base.SearchLocation);
			settingsSection.Attribute<SearchType>("SearchType", base.SearchType);
			settingsSection.Attribute<bool>("SyntaxHighlight", base.SyntaxHighlight);
			settingsSection.Attribute<bool>("MatchWholeWords", base.MatchWholeWords);
			settingsSection.Attribute<bool>("CaseSensitive", base.CaseSensitive);
			settingsSection.Attribute<bool>("MatchAnySearchTerm", base.MatchAnySearchTerm);
			settingsSection.Attribute<bool>("SearchDecompiledData", base.SearchDecompiledData);
			settingsSection.Attribute<bool>("SearchFrameworkAssemblies", base.SearchFrameworkAssemblies);
		}

		// Token: 0x040007D8 RID: 2008
		private static readonly Guid SETTINGS_GUID = new Guid("68377C1D-228A-4317-AB10-11796F6DEB18");

		// Token: 0x040007D9 RID: 2009
		private readonly ISettingsService settingsService;
	}
}
