using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Data;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;

namespace dnSpy.Search
{
	// Token: 0x02000227 RID: 551
	internal sealed class SearchControlVM : ViewModelBase
	{
		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x00051FB4 File Offset: 0x000501B4
		// (set) Token: 0x0600121C RID: 4636 RVA: 0x00051FBC File Offset: 0x000501BC
		public bool CanSearch { get; set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x00051FC5 File Offset: 0x000501C5
		public ISearchSettings SearchSettings { get; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x00051FCD File Offset: 0x000501CD
		// (set) Token: 0x0600121F RID: 4639 RVA: 0x00051FD5 File Offset: 0x000501D5
		public bool TooManyResults
		{
			get
			{
				return this.tooManyResults;
			}
			set
			{
				if (this.tooManyResults != value)
				{
					this.tooManyResults = value;
					base.OnPropertyChanged("TooManyResults");
				}
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x00051FF2 File Offset: 0x000501F2
		public EnumListVM SearchLocationVM { get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x00051FFA File Offset: 0x000501FA
		public ObservableCollection<SearchTypeVM> SearchTypeVMs { get; }

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x00052002 File Offset: 0x00050202
		// (set) Token: 0x06001223 RID: 4643 RVA: 0x0005200A File Offset: 0x0005020A
		public SearchTypeVM SelectedSearchTypeVM
		{
			get
			{
				return this.selectedSearchTypeVM;
			}
			set
			{
				if (this.selectedSearchTypeVM != value)
				{
					this.selectedSearchTypeVM = value;
					base.OnPropertyChanged("SelectedSearchTypeVM");
					this.SearchSettings.SearchType = this.selectedSearchTypeVM.SearchType;
				}
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0005203D File Offset: 0x0005023D
		public ICollectionView SearchResultsCollectionView
		{
			get
			{
				return this.searchResultsCollectionView;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x00052045 File Offset: 0x00050245
		public ObservableCollection<ISearchResult> SearchResults { get; }

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0005204D File Offset: 0x0005024D
		// (set) Token: 0x06001227 RID: 4647 RVA: 0x00052055 File Offset: 0x00050255
		public ISearchResult SelectedSearchResult
		{
			get
			{
				return this.selectedSearchResult;
			}
			set
			{
				if (this.selectedSearchResult != value)
				{
					this.selectedSearchResult = value;
					base.OnPropertyChanged("SelectedSearchResult");
				}
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x00052072 File Offset: 0x00050272
		// (set) Token: 0x06001229 RID: 4649 RVA: 0x0005207A File Offset: 0x0005027A
		public string SearchText
		{
			get
			{
				return this.searchText;
			}
			set
			{
				if (this.searchText != value)
				{
					this.searchText = value;
					base.OnPropertyChanged("SearchText");
					this.delayedSearch.Start();
				}
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x000520A7 File Offset: 0x000502A7
		// (set) Token: 0x0600122B RID: 4651 RVA: 0x000520AF File Offset: 0x000502AF
		public IDecompiler Decompiler
		{
			get
			{
				return this.decompiler;
			}
			set
			{
				if (this.decompiler != value)
				{
					this.decompiler = value;
					if (this.fileSearcher != null)
					{
						this.fileSearcher.Decompiler = this.decompiler;
					}
				}
			}
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x000520DC File Offset: 0x000502DC
		public SearchControlVM(IDocumentSearcherProvider fileSearcherProvider, IDocumentTreeView documentTreeView, ISearchSettings searchSettings, IDecompiler decompiler)
		{
			this.selectedSearchTypeVM = null;
			this.fileSearcherProvider = fileSearcherProvider;
			this.documentTreeView = documentTreeView;
			this.decompiler = decompiler;
			this.SearchSettings = searchSettings;
			this.delayedSearch = new DelayedAction(500, new Action(this.DelayStartSearch));
			this.SearchTypeVMs = new ObservableCollection<SearchTypeVM>();
			this.SearchResults = new ObservableCollection<ISearchResult>();
			this.searchResultsCollectionView = (ListCollectionView)CollectionViewSource.GetDefaultView(this.SearchResults);
			this.searchResultsCollectionView.CustomSort = new SearchResult_Comparer();
			this.SearchLocationVM = new EnumListVM(SearchControlVM.searchLocationList, delegate(int a, int b)
			{
				this.SearchSettings.SearchLocation = (SearchLocation)this.SearchLocationVM.SelectedItem;
			});
			this.SearchLocationVM.SelectedItem = this.SearchSettings.SearchLocation;
			this.Add(SearchType.AssemblyDef, dnSpy_Resources.SearchWindow_Assembly, DsImages.Assembly, null, VisibleMembersFlags.AssemblyDef);
			this.Add(SearchType.ModuleDef, dnSpy_Resources.SearchWindow_Module, DsImages.ModulePublic, null, VisibleMembersFlags.ModuleDef);
			this.Add(SearchType.Namespace, dnSpy_Resources.SearchWindow_Namespace, DsImages.Namespace, null, VisibleMembersFlags.Namespace);
			this.Add(SearchType.TypeDef, dnSpy_Resources.SearchWindow_Type, DsImages.ClassPublic, dnSpy_Resources.SearchWindow_Type_Key, VisibleMembersFlags.TypeDef);
			this.Add(SearchType.FieldDef, dnSpy_Resources.SearchWindow_Field, DsImages.FieldPublic, dnSpy_Resources.SearchWindow_Field_Key, VisibleMembersFlags.FieldDef);
			this.Add(SearchType.MethodDef, dnSpy_Resources.SearchWindow_Method, DsImages.MethodPublic, dnSpy_Resources.SearchWindow_Method_Key, VisibleMembersFlags.MethodDef);
			this.Add(SearchType.PropertyDef, dnSpy_Resources.SearchWindow_Property, DsImages.Property, dnSpy_Resources.SearchWindow_Property_Key, VisibleMembersFlags.PropertyDef);
			this.Add(SearchType.EventDef, dnSpy_Resources.SearchWindow_Event, DsImages.EventPublic, dnSpy_Resources.SearchWindow_Event_Key, VisibleMembersFlags.EventDef);
			this.Add(SearchType.ParamDef, dnSpy_Resources.SearchWindow_Parameter, DsImages.Parameter, dnSpy_Resources.SearchWindow_Parameter_Key, VisibleMembersFlags.ParamDef);
			this.Add(SearchType.Local, dnSpy_Resources.SearchWindow_Local, DsImages.LocalVariable, dnSpy_Resources.SearchWindow_Local_Key, VisibleMembersFlags.Local);
			this.Add(SearchType.ParamLocal, dnSpy_Resources.SearchWindow_ParameterLocal, DsImages.LocalVariable, dnSpy_Resources.SearchWindow_ParameterLocal_Key, VisibleMembersFlags.ParamDef | VisibleMembersFlags.Local);
			this.Add(SearchType.AssemblyRef, dnSpy_Resources.SearchWindow_AssemblyRef, DsImages.Reference, null, VisibleMembersFlags.AssemblyRef);
			this.Add(SearchType.ModuleRef, dnSpy_Resources.SearchWindow_ModuleRef, DsImages.Reference, null, VisibleMembersFlags.ModuleRef);
			this.Add(SearchType.Resource, dnSpy_Resources.SearchWindow_Resource, DsImages.Dialog, dnSpy_Resources.SearchWindow_Resource_Key, VisibleMembersFlags.Resource | VisibleMembersFlags.ResourceElement);
			this.Add(SearchType.GenericTypeDef, dnSpy_Resources.SearchWindow_Generic, DsImages.Template, null, VisibleMembersFlags.GenericTypeDef);
			this.Add(SearchType.NonGenericTypeDef, dnSpy_Resources.SearchWindow_NonGeneric, DsImages.ClassPublic, null, VisibleMembersFlags.NonGenericTypeDef);
			this.Add(SearchType.EnumTypeDef, dnSpy_Resources.SearchWindow_Enum, DsImages.EnumerationPublic, null, VisibleMembersFlags.EnumTypeDef);
			this.Add(SearchType.InterfaceTypeDef, dnSpy_Resources.SearchWindow_Interface, DsImages.InterfacePublic, null, VisibleMembersFlags.InterfaceTypeDef);
			this.Add(SearchType.ClassTypeDef, dnSpy_Resources.SearchWindow_Class, DsImages.ClassPublic, null, VisibleMembersFlags.ClassTypeDef);
			this.Add(SearchType.StructTypeDef, dnSpy_Resources.SearchWindow_Struct, DsImages.StructurePublic, null, VisibleMembersFlags.StructTypeDef);
			this.Add(SearchType.DelegateTypeDef, dnSpy_Resources.SearchWindow_Delegate, DsImages.DelegatePublic, null, VisibleMembersFlags.DelegateTypeDef);
			this.Add(SearchType.Member, dnSpy_Resources.SearchWindow_Member, DsImages.Property, dnSpy_Resources.SearchWindow_Member_Key, VisibleMembersFlags.FieldDef | VisibleMembersFlags.MethodDef | VisibleMembersFlags.PropertyDef | VisibleMembersFlags.EventDef);
			this.Add(SearchType.Any, dnSpy_Resources.SearchWindow_AllAbove, DsImages.ClassPublic, dnSpy_Resources.SearchWindow_AllAbove_Key, VisibleMembersFlags.AssemblyDef | VisibleMembersFlags.ModuleDef | VisibleMembersFlags.Namespace | VisibleMembersFlags.TypeDef | VisibleMembersFlags.FieldDef | VisibleMembersFlags.MethodDef | VisibleMembersFlags.PropertyDef | VisibleMembersFlags.EventDef | VisibleMembersFlags.AssemblyRef | VisibleMembersFlags.BaseTypes | VisibleMembersFlags.DerivedTypes | VisibleMembersFlags.ModuleRef | VisibleMembersFlags.ResourceList | VisibleMembersFlags.NonNetFile | VisibleMembersFlags.ParamDef | VisibleMembersFlags.Local | VisibleMembersFlags.Resource | VisibleMembersFlags.ResourceElement | VisibleMembersFlags.Other);
			this.Add(SearchType.Literal, dnSpy_Resources.SearchWindow_Literal, DsImages.ConstantPublic, dnSpy_Resources.SearchWindow_Literal_Key, VisibleMembersFlags.FieldDef | VisibleMembersFlags.PropertyDef | VisibleMembersFlags.MethodBody | VisibleMembersFlags.ParamDef | VisibleMembersFlags.Resource | VisibleMembersFlags.ResourceElement | VisibleMembersFlags.Attributes);
			this.UpdateSearchType();
			searchSettings.PropertyChanged += this.SearchSettings_PropertyChanged;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00052414 File Offset: 0x00050614
		private void UpdateSearchType()
		{
			SearchTypeVM searchTypeVM;
			if ((searchTypeVM = this.SearchTypeVMs.FirstOrDefault((SearchTypeVM a) => a.SearchType == this.SearchSettings.SearchType)) == null)
			{
				searchTypeVM = this.SearchTypeVMs.First((SearchTypeVM a) => a.SearchType == SearchType.Any);
			}
			this.SelectedSearchTypeVM = searchTypeVM;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x0005246C File Offset: 0x0005066C
		private void Add(SearchType searchType, string name, ImageReference icon, string toolTip, VisibleMembersFlags flags)
		{
			this.SearchTypeVMs.Add(new SearchTypeVM(searchType, name, toolTip, icon, flags));
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00052485 File Offset: 0x00050685
		private void DelayStartSearch()
		{
			this.Restart();
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00052490 File Offset: 0x00050690
		private void StartSearch()
		{
			if (!this.CanSearch)
			{
				this.Clear();
				return;
			}
			this.CancelSearch();
			if (string.IsNullOrEmpty(this.SearchText))
			{
				this.SearchResults.Clear();
				return;
			}
			DocumentSearcherOptions options = new DocumentSearcherOptions
			{
				SearchComparer = this.CreateSearchComparer(),
				Filter = new FlagsDocumentTreeNodeFilter(this.selectedSearchTypeVM.Flags),
				SearchDecompiledData = this.SearchSettings.SearchDecompiledData
			};
			this.fileSearcher = this.fileSearcherProvider.Create(options, this.documentTreeView);
			this.fileSearcher.SyntaxHighlight = this.SearchSettings.SyntaxHighlight;
			this.fileSearcher.Decompiler = this.Decompiler;
			this.fileSearcher.OnSearchCompleted += this.FileSearcher_OnSearchCompleted;
			this.fileSearcher.OnNewSearchResults += this.FileSearcher_OnNewSearchResults;
			switch ((SearchLocation)this.SearchLocationVM.SelectedItem)
			{
			case SearchLocation.AllFiles:
				this.fileSearcher.Start(this.GetAllFilesToSearch());
				return;
			case SearchLocation.SelectedFiles:
				this.fileSearcher.Start(this.GetSelectedFilesToSearch());
				return;
			case SearchLocation.AllFilesInSameDir:
				this.fileSearcher.Start(this.GetAllFilesInSameDirToSearch());
				return;
			case SearchLocation.SelectedType:
				this.fileSearcher.Start(this.GetSelectedTypeToSearch());
				return;
			default:
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x000525E7 File Offset: 0x000507E7
		private bool CanSearchFile(DsDocumentNode node)
		{
			if (!this.SearchSettings.SearchFrameworkAssemblies)
			{
				string filename = node.Document.Filename;
				AssemblyDef assemblyDef = node.Document.AssemblyDef;
				return !FrameworkFileUtils.IsFrameworkAssembly(filename, (assemblyDef != null) ? assemblyDef.Name : null);
			}
			return true;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00052627 File Offset: 0x00050827
		private IEnumerable<DsDocumentNode> GetAllFilesToSearch()
		{
			return from a in this.documentTreeView.TreeView.Root.DataChildren.OfType<DsDocumentNode>()
			where this.CanSearchFile(a)
			select a;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00052654 File Offset: 0x00050854
		private IEnumerable<DsDocumentNode> GetSelectedFilesToSearch()
		{
			return (from a in this.documentTreeView.TreeView.TopLevelSelection
			select a.GetDocumentNode() into a
			where a != null && this.CanSearchFile(a)
			select a).Distinct<DsDocumentNode>();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x000526AC File Offset: 0x000508AC
		private IEnumerable<DsDocumentNode> GetAllFilesInSameDirToSearch()
		{
			IEnumerable<string> dirsEnum = from a in this.GetSelectedFilesToSearch()
			where File.Exists(a.Document.Filename)
			select Path.GetDirectoryName(a.Document.Filename);
			HashSet<string> dirs = new HashSet<string>(dirsEnum, StringComparer.OrdinalIgnoreCase);
			return from a in this.GetAllFilesToSearch()
			where File.Exists(a.Document.Filename) && dirs.Contains(Path.GetDirectoryName(a.Document.Filename))
			select a;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00052736 File Offset: 0x00050936
		private IEnumerable<SearchTypeInfo> GetSelectedTypeToSearch()
		{
			foreach (TypeNode node in (from a in this.documentTreeView.TreeView.TopLevelSelection
			select a.GetAncestorOrSelf<TypeNode>() into a
			where a != null
			select a).Distinct<TypeNode>())
			{
				DsDocumentNode fileNode = node.GetDocumentNode();
				if (fileNode != null)
				{
					yield return new SearchTypeInfo(fileNode.Document, node.TypeDef);
				}
			}
			IEnumerator<TypeNode> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00052748 File Offset: 0x00050948
		private void FileSearcher_OnSearchCompleted(object sender, EventArgs e)
		{
			if (sender == null || sender != this.fileSearcher || this.searchCompleted)
			{
				return;
			}
			this.searchCompleted = true;
			this.SearchResults.Remove(this.fileSearcher.SearchingResult);
			this.TooManyResults = this.fileSearcher.TooManyResults;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0005279C File Offset: 0x0005099C
		private void FileSearcher_OnNewSearchResults(object sender, SearchResultEventArgs e)
		{
			if (sender == null || sender != this.fileSearcher)
			{
				return;
			}
			if (this.searchCompleted)
			{
				return;
			}
			foreach (ISearchResult vm in e.Results)
			{
				this.SearchResults.Add(vm);
			}
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x000527E4 File Offset: 0x000509E4
		private ISearchComparer CreateSearchComparer()
		{
			if (this.SelectedSearchTypeVM.SearchType == SearchType.Literal)
			{
				return SearchComparerFactory.CreateLiteral(this.SearchText, this.SearchSettings.CaseSensitive, this.SearchSettings.MatchWholeWords, this.SearchSettings.MatchAnySearchTerm);
			}
			return SearchComparerFactory.Create(this.SearchText, this.SearchSettings.CaseSensitive, this.SearchSettings.MatchWholeWords, this.SearchSettings.MatchAnySearchTerm);
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00052859 File Offset: 0x00050A59
		public void Restart()
		{
			this.StopSearch();
			this.SearchResults.Clear();
			this.StartSearch();
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00052872 File Offset: 0x00050A72
		private void StopSearch()
		{
			this.CancelSearch();
			this.delayedSearch.Cancel();
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00052885 File Offset: 0x00050A85
		public void Clear()
		{
			this.SearchText = string.Empty;
			this.StopSearch();
			this.SearchResults.Clear();
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x000528A3 File Offset: 0x00050AA3
		private void CancelSearch()
		{
			this.TooManyResults = false;
			this.delayedSearch.Cancel();
			if (this.fileSearcher != null)
			{
				this.fileSearcher.Cancel();
				this.fileSearcher = null;
			}
			this.searchCompleted = false;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000528D8 File Offset: 0x00050AD8
		private void SearchSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			string propertyName = e.PropertyName;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(propertyName);
			if (num <= 1999618706U)
			{
				if (num <= 1328570222U)
				{
					if (num != 454434094U)
					{
						if (num != 1328570222U)
						{
							return;
						}
						if (!(propertyName == "SyntaxHighlight"))
						{
							return;
						}
						if (this.fileSearcher != null)
						{
							this.fileSearcher.SyntaxHighlight = this.SearchSettings.SyntaxHighlight;
							return;
						}
						return;
					}
					else if (!(propertyName == "MatchAnySearchTerm"))
					{
						return;
					}
				}
				else if (num != 1797435674U)
				{
					if (num != 1999618706U)
					{
						return;
					}
					if (!(propertyName == "SearchLocation"))
					{
						return;
					}
					this.SearchLocationVM.SelectedItem = this.SearchSettings.SearchLocation;
					this.Restart();
					return;
				}
				else if (!(propertyName == "MatchWholeWords"))
				{
					return;
				}
			}
			else if (num <= 2770713129U)
			{
				if (num != 2402063425U)
				{
					if (num != 2770713129U)
					{
						return;
					}
					if (!(propertyName == "SearchDecompiledData"))
					{
						return;
					}
				}
				else
				{
					if (!(propertyName == "SearchType"))
					{
						return;
					}
					this.UpdateSearchType();
					this.Restart();
					return;
				}
			}
			else if (num != 2942901515U)
			{
				if (num != 4248008467U)
				{
					return;
				}
				if (!(propertyName == "SearchFrameworkAssemblies"))
				{
					return;
				}
			}
			else if (!(propertyName == "CaseSensitive"))
			{
				return;
			}
			this.Restart();
		}

		// Token: 0x040007AA RID: 1962
		private const int DEFAULT_DELAY_SEARCH_MS = 500;

		// Token: 0x040007AD RID: 1965
		private bool tooManyResults;

		// Token: 0x040007AE RID: 1966
		private static readonly EnumVM[] searchLocationList = new EnumVM[]
		{
			new EnumVM(SearchLocation.AllFiles, dnSpy_Resources.SearchWindow_Where_AllFiles),
			new EnumVM(SearchLocation.SelectedFiles, dnSpy_Resources.SearchWindow_Where_SelectedFiles),
			new EnumVM(SearchLocation.AllFilesInSameDir, dnSpy_Resources.SearchWindow_Where_FilesInSameFolder),
			new EnumVM(SearchLocation.SelectedType, dnSpy_Resources.SearchWindow_Where_SelectedType)
		};

		// Token: 0x040007B1 RID: 1969
		private SearchTypeVM selectedSearchTypeVM;

		// Token: 0x040007B2 RID: 1970
		private readonly ListCollectionView searchResultsCollectionView;

		// Token: 0x040007B4 RID: 1972
		private ISearchResult selectedSearchResult;

		// Token: 0x040007B5 RID: 1973
		private string searchText = string.Empty;

		// Token: 0x040007B6 RID: 1974
		private readonly DelayedAction delayedSearch;

		// Token: 0x040007B7 RID: 1975
		private IDecompiler decompiler;

		// Token: 0x040007B8 RID: 1976
		private readonly IDocumentSearcherProvider fileSearcherProvider;

		// Token: 0x040007B9 RID: 1977
		private readonly IDocumentTreeView documentTreeView;

		// Token: 0x040007BA RID: 1978
		private IDocumentSearcher fileSearcher;

		// Token: 0x040007BB RID: 1979
		private bool searchCompleted;
	}
}
