using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnlib.DotNet;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Search;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Search
{
	// Token: 0x0200022E RID: 558
	[Export(typeof(ISearchService))]
	internal sealed class SearchService : ISearchService, IUIObjectProvider
	{
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x000531A4 File Offset: 0x000513A4
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x000531BB File Offset: 0x000513BB
		public SearchLocation SearchLocation
		{
			get
			{
				return (SearchLocation)this.vmSearch.SearchLocationVM.SelectedItem;
			}
			set
			{
				this.vmSearch.SearchLocationVM.SelectedItem = value;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x000531D3 File Offset: 0x000513D3
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x000531E8 File Offset: 0x000513E8
		public SearchType SearchType
		{
			get
			{
				return this.vmSearch.SelectedSearchTypeVM.SearchType;
			}
			set
			{
				this.vmSearch.SelectedSearchTypeVM = this.vmSearch.SearchTypeVMs.First((SearchTypeVM a) => a.SearchType == value);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x00053229 File Offset: 0x00051429
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x00053236 File Offset: 0x00051436
		public string SearchText
		{
			get
			{
				return this.vmSearch.SearchText;
			}
			set
			{
				this.vmSearch.SearchText = value;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x00053244 File Offset: 0x00051444
		public IInputElement FocusedElement
		{
			get
			{
				return this.searchControl.SearchTextBox;
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x00053251 File Offset: 0x00051451
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.searchControl;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x00053259 File Offset: 0x00051459
		public object UIObject
		{
			get
			{
				return this.searchControl;
			}
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00053264 File Offset: 0x00051464
		[ImportingConstructor]
		private SearchService(IDecompilerService decompilerService, ISearchSettings searchSettings, IDocumentSearcherProvider fileSearcherProvider, IMenuService menuService, IWpfCommandService wpfCommandService, IDocumentTabService documentTabService, IClassificationFormatMapService classificationFormatMapService)
		{
			IClassificationFormatMap classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.documentTabService = documentTabService;
			this.searchControl = new SearchControl();
			this.vmSearch = new SearchControlVM(fileSearcherProvider, documentTabService.DocumentTreeView, searchSettings, decompilerService.Decompiler);
			this.searchControl.DataContext = this.vmSearch;
			menuService.InitializeContextMenu(this.searchControl.ListBox, MenuConstants.GUIDOBJ_SEARCH_GUID, new SearchService.GuidObjectsProvider(), null, null);
			wpfCommandService.Add(ControlConstants.GUID_SEARCH_CONTROL, this.searchControl);
			wpfCommandService.Add(ControlConstants.GUID_SEARCH_LISTBOX, this.searchControl.ListBox);
			decompilerService.DecompilerChanged += this.DecompilerService_DecompilerChanged;
			classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			searchSettings.PropertyChanged += this.SearchSettings_PropertyChanged;
			documentTabService.DocumentTreeView.DocumentService.CollectionChanged += this.DocumentService_CollectionChanged;
			this.searchControl.SearchListBoxDoubleClick += delegate(object s, EventArgs e)
			{
				this.FollowSelectedReference();
			};
			IWpfCommands commands = wpfCommandService.GetCommands(ControlConstants.GUID_SEARCH_LISTBOX);
			RelayCommand command = new RelayCommand(delegate(object a)
			{
				this.FollowSelectedReference();
			}, null);
			commands.Add(command, ModifierKeys.None, Key.Return);
			commands.Add(command, ModifierKeys.Control, Key.Return);
			commands.Add(command, ModifierKeys.Shift, Key.Return);
			this.Add(SearchType.TypeDef, Key.T);
			this.Add(SearchType.FieldDef, Key.F);
			this.Add(SearchType.MethodDef, Key.M);
			this.Add(SearchType.PropertyDef, Key.P);
			this.Add(SearchType.EventDef, Key.E);
			this.Add(SearchType.ParamDef, Key.J);
			this.Add(SearchType.Local, Key.I);
			this.Add(SearchType.ParamLocal, Key.N);
			this.Add(SearchType.Resource, Key.R);
			this.Add(SearchType.Member, Key.U);
			this.Add(SearchType.Any, Key.B);
			this.Add(SearchType.Literal, Key.L);
			this.Add(SearchLocation.AllFiles, Key.G);
			this.Add(SearchLocation.SelectedFiles, Key.S);
			this.Add(SearchLocation.AllFilesInSameDir, Key.D);
			this.Add(SearchLocation.SelectedType, Key.Q);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00053444 File Offset: 0x00051644
		private void Add(SearchType searchType, Key key)
		{
			Func<SearchTypeVM, bool> <>9__1;
			RelayCommand command = new RelayCommand(delegate(object a)
			{
				SearchControlVM searchControlVM = this.vmSearch;
				IEnumerable<SearchTypeVM> searchTypeVMs = this.vmSearch.SearchTypeVMs;
				Func<SearchTypeVM, bool> predicate;
				if ((predicate = <>9__1) == null)
				{
					predicate = (<>9__1 = ((SearchTypeVM b) => b.SearchType == searchType));
				}
				searchControlVM.SelectedSearchTypeVM = searchTypeVMs.First(predicate);
				if (!this.searchControl.SearchTextBox.IsKeyboardFocusWithin)
				{
					this.searchControl.SearchTextBox.SelectAll();
				}
				this.searchControl.SearchTextBox.Focus();
			}, null);
			this.searchControl.InputBindings.Add(new KeyBinding(command, new KeyGesture(key, ModifierKeys.Control)));
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00053494 File Offset: 0x00051694
		private void Add(SearchLocation loc, Key key)
		{
			RelayCommand command = new RelayCommand(delegate(object a)
			{
				this.vmSearch.SearchLocationVM.SelectedItem = loc;
				if (!this.searchControl.SearchTextBox.IsKeyboardFocusWithin)
				{
					this.searchControl.SearchTextBox.SelectAll();
				}
				this.searchControl.SearchTextBox.Focus();
			}, null);
			this.searchControl.InputBindings.Add(new KeyBinding(command, new KeyGesture(key, ModifierKeys.Control)));
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x000534E4 File Offset: 0x000516E4
		private void DocumentService_CollectionChanged(object sender, NotifyDocumentCollectionChangedEventArgs e)
		{
			switch (e.Type)
			{
			case NotifyDocumentCollectionType.Clear:
				this.vmSearch.Clear();
				return;
			case NotifyDocumentCollectionType.Add:
				if (e.Documents.Any((IDsDocument a) => !a.IsAutoLoaded))
				{
					this.vmSearch.Restart();
					return;
				}
				break;
			case NotifyDocumentCollectionType.Remove:
				this.vmSearch.Restart();
				break;
			default:
				return;
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x0005355C File Offset: 0x0005175C
		private void DecompilerService_DecompilerChanged(object sender, EventArgs e)
		{
			IDecompilerService decompilerService = (IDecompilerService)sender;
			this.vmSearch.Decompiler = decompilerService.Decompiler;
			this.RefreshSearchResults();
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00053587 File Offset: 0x00051787
		private void RefreshUI()
		{
			this.RefreshSearchResults();
			this.RefreshComboBox();
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00053595 File Offset: 0x00051795
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.RefreshUI();
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x0005359D File Offset: 0x0005179D
		private void SearchSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			ISearchSettings searchSettings = (ISearchSettings)sender;
			if (e.PropertyName == "SyntaxHighlight")
			{
				this.RefreshSearchResults();
			}
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x000535C0 File Offset: 0x000517C0
		private void RefreshSearchResults()
		{
			foreach (ISearchResult searchResult in this.vmSearch.SearchResults)
			{
				searchResult.RefreshUI();
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00053610 File Offset: 0x00051810
		private void RefreshComboBox()
		{
			foreach (SearchTypeVM searchTypeVM in this.vmSearch.SearchTypeVMs)
			{
				searchTypeVM.RefreshUI();
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00053660 File Offset: 0x00051860
		public void Focus()
		{
			this.searchControl.SearchTextBox.SelectAll();
			this.searchControl.SearchTextBox.Focus();
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00053683 File Offset: 0x00051883
		public void OnShow()
		{
			this.vmSearch.CanSearch = true;
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00053691 File Offset: 0x00051891
		public void OnClose()
		{
			this.vmSearch.CanSearch = false;
			this.vmSearch.Clear();
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000536AC File Offset: 0x000518AC
		private void FollowSelectedReference()
		{
			bool newTab = Keyboard.Modifiers == ModifierKeys.Control || Keyboard.Modifiers == ModifierKeys.Shift;
			this.FollowResult(this.searchControl.ListBox.SelectedItem as ISearchResult, newTab);
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x000536EC File Offset: 0x000518EC
		public void FollowResult(ISearchResult searchResult, bool newTab)
		{
			ISearchResult searchResult2 = searchResult;
			object @ref = (searchResult2 != null) ? searchResult2.Reference : null;
			if (@ref != null)
			{
				this.documentTabService.FollowReference(@ref, newTab, true, delegate(ShowTabContentEventArgs a)
				{
					if (!a.HasMovedCaret && a.Success)
					{
						BodyResult bodyResult = searchResult.ObjectInfo as BodyResult;
						if (bodyResult != null)
						{
							a.HasMovedCaret = this.GoTo(a.Tab, searchResult.Object as MethodDef, bodyResult.ILOffset);
						}
					}
				});
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00053740 File Offset: 0x00051940
		private bool GoTo(IDocumentTab tab, MethodDef method, uint ilOffset)
		{
			IDocumentViewer documentViewer = tab.TryGetDocumentViewer();
			if (documentViewer == null || method == null)
			{
				return false;
			}
			MethodSourceStatement? methodStatement = documentViewer.GetMethodDebugService().FindByCodeOffset(method, ilOffset);
			if (methodStatement == null)
			{
				return false;
			}
			documentViewer.MoveCaretToPosition(methodStatement.Value.Statement.TextSpan.Start, MoveCaretOptions.Focus);
			return true;
		}

		// Token: 0x040007CD RID: 1997
		private readonly SearchControl searchControl;

		// Token: 0x040007CE RID: 1998
		private readonly SearchControlVM vmSearch;

		// Token: 0x040007CF RID: 1999
		private readonly IDocumentTabService documentTabService;

		// Token: 0x020009B8 RID: 2488
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003FE0 RID: 16352 RVA: 0x000F002A File Offset: 0x000EE22A
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				object selectedItem = ((ListBox)args.CreatorObject.Object).SelectedItem;
				ISearchResult searchResult = selectedItem as ISearchResult;
				if (searchResult != null)
				{
					yield return new GuidObject(MenuConstants.GUIDOBJ_SEARCHRESULT_GUID, searchResult);
					object @ref = searchResult.Reference;
					if (@ref != null)
					{
						yield return new GuidObject(MenuConstants.GUIDOBJ_CODE_REFERENCE_GUID, new TextReference(@ref));
					}
				}
				yield break;
			}
		}
	}
}
