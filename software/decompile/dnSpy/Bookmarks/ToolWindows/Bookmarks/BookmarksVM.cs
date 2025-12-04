using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Bookmarks.Impl;
using dnSpy.Bookmarks.UI;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Controls.ToolWindows;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.ToolWindows.Search;
using dnSpy.Properties;
using dnSpy.UI;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006EB RID: 1771
	[Export(typeof(IBookmarksVM))]
	internal sealed class BookmarksVM : ViewModelBase, IBookmarksVM, IGridViewColumnDescsProvider, ILazyToolWindowVM, IComparer<BookmarkVM>
	{
		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x060035D8 RID: 13784 RVA: 0x000D4E92 File Offset: 0x000D3092
		public BulkObservableCollection<BookmarkVM> AllItems { get; }

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x060035D9 RID: 13785 RVA: 0x000D4E9A File Offset: 0x000D309A
		public ObservableCollection<BookmarkVM> SelectedItems { get; }

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x000D4EA2 File Offset: 0x000D30A2
		public GridViewColumnDescs Descs { get; }

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x060035DB RID: 13787 RVA: 0x000D4EAA File Offset: 0x000D30AA
		// (set) Token: 0x060035DC RID: 13788 RVA: 0x000D4EB7 File Offset: 0x000D30B7
		public bool IsOpen
		{
			get
			{
				return this.lazyToolWindowVMHelper.IsOpen;
			}
			set
			{
				this.lazyToolWindowVMHelper.IsOpen = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x060035DD RID: 13789 RVA: 0x000D4EC5 File Offset: 0x000D30C5
		// (set) Token: 0x060035DE RID: 13790 RVA: 0x000D4ED2 File Offset: 0x000D30D2
		public bool IsVisible
		{
			get
			{
				return this.lazyToolWindowVMHelper.IsVisible;
			}
			set
			{
				this.lazyToolWindowVMHelper.IsVisible = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x060035DF RID: 13791 RVA: 0x000D4EE0 File Offset: 0x000D30E0
		// (set) Token: 0x060035E0 RID: 13792 RVA: 0x000D4EE8 File Offset: 0x000D30E8
		public string FilterText
		{
			get
			{
				return this.filterText;
			}
			set
			{
				if (this.filterText == value)
				{
					return;
				}
				this.filterText = value;
				base.OnPropertyChanged("FilterText");
				this.FilterList_UI(this.filterText);
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x060035E1 RID: 13793 RVA: 0x000D4F17 File Offset: 0x000D3117
		public bool SomethingMatched
		{
			get
			{
				return !this.nothingMatched;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x000D4F22 File Offset: 0x000D3122
		// (set) Token: 0x060035E3 RID: 13795 RVA: 0x000D4F2A File Offset: 0x000D312A
		public bool NothingMatched
		{
			get
			{
				return this.nothingMatched;
			}
			set
			{
				if (this.nothingMatched == value)
				{
					return;
				}
				this.nothingMatched = value;
				base.OnPropertyChanged("NothingMatched");
				base.OnPropertyChanged("SomethingMatched");
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x000D4F53 File Offset: 0x000D3153
		private IEditValueProvider NameEditValueProvider
		{
			get
			{
				this.bookmarkContext.UIDispatcher.VerifyAccess();
				if (this.nameEditValueProvider == null)
				{
					this.nameEditValueProvider = this.editValueProviderService.Create("BookmarksWindowName", Array.Empty<string>());
				}
				return this.nameEditValueProvider;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060035E5 RID: 13797 RVA: 0x000D4F8E File Offset: 0x000D318E
		private IEditValueProvider LabelsEditValueProvider
		{
			get
			{
				this.bookmarkContext.UIDispatcher.VerifyAccess();
				if (this.labelsEditValueProvider == null)
				{
					this.labelsEditValueProvider = this.editValueProviderService.Create("BookmarksWindowLabels", Array.Empty<string>());
				}
				return this.labelsEditValueProvider;
			}
		}

		// Token: 0x140000E6 RID: 230
		// (add) Token: 0x060035E6 RID: 13798 RVA: 0x000D4FCC File Offset: 0x000D31CC
		// (remove) Token: 0x060035E7 RID: 13799 RVA: 0x000D5004 File Offset: 0x000D3204
		public event EventHandler OnShowChanged;

		// Token: 0x140000E7 RID: 231
		// (add) Token: 0x060035E8 RID: 13800 RVA: 0x000D503C File Offset: 0x000D323C
		// (remove) Token: 0x060035E9 RID: 13801 RVA: 0x000D5074 File Offset: 0x000D3274
		public event EventHandler AllItemsFiltered;

		// Token: 0x060035EA RID: 13802 RVA: 0x000D50AC File Offset: 0x000D32AC
		[ImportingConstructor]
		private BookmarksVM(BookmarksSettings bookmarksSettings, BookmarkDisplaySettings bookmarkDisplaySettings, UIDispatcher uiDispatcher, BookmarkFormatterProvider bookmarkFormatterProvider, IClassificationFormatMapService classificationFormatMapService, ITextElementProvider textElementProvider, Lazy<BookmarksService> bookmarksService, Lazy<BookmarkLocationFormatterService> bookmarkLocationFormatterService, EditValueProviderService editValueProviderService)
		{
			uiDispatcher.VerifyAccess();
			this.uiDispatcher = uiDispatcher;
			this.sbOutput = new StringBuilderTextColorOutput();
			this.realAllItems = new List<BookmarkVM>();
			this.AllItems = new BulkObservableCollection<BookmarkVM>();
			this.SelectedItems = new ObservableCollection<BookmarkVM>();
			this.bmToVM = new Dictionary<Bookmark, BookmarkVM>();
			this.bookmarkFormatterProvider = bookmarkFormatterProvider;
			this.bookmarksSettings = bookmarksSettings;
			this.bookmarkDisplaySettings = bookmarkDisplaySettings;
			this.lazyToolWindowVMHelper = new LazyToolWindowVMHelper(this, uiDispatcher);
			this.bookmarksService = bookmarksService;
			this.bookmarkLocationFormatterService = bookmarkLocationFormatterService;
			this.editValueProviderService = editValueProviderService;
			IClassificationFormatMap classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.bookmarkContext = new BookmarkContext(uiDispatcher, classificationFormatMap, textElementProvider, new SearchMatcher(BookmarksVM.searchColumnDefinitions), bookmarkFormatterProvider.Create())
			{
				SyntaxHighlight = bookmarksSettings.SyntaxHighlight
			};
			this.Descs = new GridViewColumnDescs
			{
				Columns = new GridViewColumnDesc[]
				{
					new GridViewColumnDesc(0, dnSpy_Resources.Column_Name),
					new GridViewColumnDesc(1, dnSpy_Resources.Column_Labels),
					new GridViewColumnDesc(2, dnSpy_Resources.Column_Location),
					new GridViewColumnDesc(3, dnSpy_Resources.Column_Module)
				}
			};
			this.Descs.SortedColumnChanged += delegate(object a, EventArgs b)
			{
				this.SortList();
			};
		}

		// Token: 0x060035EB RID: 13803 RVA: 0x000D51EA File Offset: 0x000D33EA
		public string GetSearchHelpText()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			return this.bookmarkContext.SearchMatcher.GetHelpText();
		}

		// Token: 0x060035EC RID: 13804 RVA: 0x000D520C File Offset: 0x000D340C
		private void BMThread(Action callback)
		{
			this.uiDispatcher.UI(callback);
		}

		// Token: 0x060035ED RID: 13805 RVA: 0x000D521A File Offset: 0x000D341A
		private void BMThread_VerifyAccess()
		{
			this.uiDispatcher.VerifyAccess();
		}

		// Token: 0x060035EE RID: 13806 RVA: 0x000D5227 File Offset: 0x000D3427
		void ILazyToolWindowVM.Show()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.Initialize_UI(true);
		}

		// Token: 0x060035EF RID: 13807 RVA: 0x000D5240 File Offset: 0x000D3440
		void ILazyToolWindowVM.Hide()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.Initialize_UI(false);
		}

		// Token: 0x060035F0 RID: 13808 RVA: 0x000D525C File Offset: 0x000D345C
		private void Initialize_UI(bool enable)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.ResetSearchSettings();
			if (enable)
			{
				this.bookmarkContext.ClassificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
				this.bookmarksSettings.PropertyChanged += this.BookmarksSettings_PropertyChanged;
				this.bookmarkDisplaySettings.PropertyChanged += this.BookmarkDisplaySettings_PropertyChanged;
				this.bookmarkContext.FormatterOptions = this.GetBookmarkLocationFormatterOptions();
				this.RecreateFormatter_UI();
				this.bookmarkContext.SyntaxHighlight = this.bookmarksSettings.SyntaxHighlight;
			}
			else
			{
				this.bookmarkContext.ClassificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
				this.bookmarksSettings.PropertyChanged -= this.BookmarksSettings_PropertyChanged;
				this.bookmarkDisplaySettings.PropertyChanged -= this.BookmarkDisplaySettings_PropertyChanged;
			}
			this.BMThread(delegate
			{
				this.Initialize_BMThread(enable);
			});
		}

		// Token: 0x060035F1 RID: 13809 RVA: 0x000D5370 File Offset: 0x000D3570
		private void Initialize_BMThread(bool enable)
		{
			this.BMThread_VerifyAccess();
			if (enable)
			{
				this.bookmarksService.Value.BookmarksChanged += this.BookmarksService_BookmarksChanged;
				this.bookmarksService.Value.BookmarksModified += this.BookmarksService_BookmarksModified;
				Bookmark[] bookmarks = this.bookmarksService.Value.Bookmarks;
				if (bookmarks.Length != 0)
				{
					this.UI(delegate
					{
						this.AddItems_UI(bookmarks);
					});
				}
			}
			else
			{
				this.bookmarksService.Value.BookmarksChanged -= this.BookmarksService_BookmarksChanged;
				this.bookmarksService.Value.BookmarksModified -= this.BookmarksService_BookmarksModified;
				this.UI(delegate
				{
					this.RemoveAllBookmarks_UI();
				});
			}
			this.UI(delegate
			{
				EventHandler onShowChanged = this.OnShowChanged;
				if (onShowChanged == null)
				{
					return;
				}
				onShowChanged(this, EventArgs.Empty);
			});
		}

		// Token: 0x060035F2 RID: 13810 RVA: 0x000D545A File Offset: 0x000D365A
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.RefreshThemeFields_UI();
		}

		// Token: 0x060035F3 RID: 13811 RVA: 0x000D5474 File Offset: 0x000D3674
		private void BookmarksSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.UI(delegate
			{
				this.BookmarksSettings_PropertyChanged_UI(e.PropertyName);
			});
		}

		// Token: 0x060035F4 RID: 13812 RVA: 0x000D54A7 File Offset: 0x000D36A7
		private void BookmarksSettings_PropertyChanged_UI(string propertyName)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			if (propertyName == "SyntaxHighlight")
			{
				this.bookmarkContext.SyntaxHighlight = this.bookmarksSettings.SyntaxHighlight;
				this.RefreshThemeFields_UI();
			}
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x000D54E4 File Offset: 0x000D36E4
		private void BookmarkDisplaySettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.UI(delegate
			{
				this.BookmarkDisplaySettings_PropertyChanged_UI(e.PropertyName);
			});
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x000D5518 File Offset: 0x000D3718
		private void BookmarkDisplaySettings_PropertyChanged_UI(string propertyName)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(propertyName);
			if (num <= 2245618036U)
			{
				if (num <= 1160316819U)
				{
					if (num != 827756455U)
					{
						if (num != 1160316819U)
						{
							return;
						}
						if (!(propertyName == "ShowReturnTypes"))
						{
							return;
						}
					}
					else if (!(propertyName == "ShowIntrinsicTypeKeywords"))
					{
						return;
					}
				}
				else if (num != 1878209258U)
				{
					if (num != 2245618036U)
					{
						return;
					}
					if (!(propertyName == "ShowModuleNames"))
					{
						return;
					}
				}
				else if (!(propertyName == "ShowDeclaringTypes"))
				{
					return;
				}
			}
			else if (num <= 3156909182U)
			{
				if (num != 2408827200U)
				{
					if (num != 3156909182U)
					{
						return;
					}
					if (!(propertyName == "ShowTokens"))
					{
						return;
					}
				}
				else if (!(propertyName == "ShowNamespaces"))
				{
					return;
				}
			}
			else if (num != 3759308312U)
			{
				if (num != 3849707937U)
				{
					return;
				}
				if (!(propertyName == "ShowParameterNames"))
				{
					return;
				}
			}
			else if (!(propertyName == "ShowParameterTypes"))
			{
				return;
			}
			this.bookmarkContext.FormatterOptions = this.GetBookmarkLocationFormatterOptions();
			this.RefreshLocationColumn_UI();
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x000D5624 File Offset: 0x000D3824
		private BookmarkLocationFormatterOptions GetBookmarkLocationFormatterOptions()
		{
			BookmarkLocationFormatterOptions options = BookmarkLocationFormatterOptions.None;
			if (this.bookmarkDisplaySettings.ShowTokens)
			{
				options |= BookmarkLocationFormatterOptions.Tokens;
			}
			if (this.bookmarkDisplaySettings.ShowModuleNames)
			{
				options |= BookmarkLocationFormatterOptions.ModuleNames;
			}
			if (this.bookmarkDisplaySettings.ShowParameterTypes)
			{
				options |= BookmarkLocationFormatterOptions.ParameterTypes;
			}
			if (this.bookmarkDisplaySettings.ShowParameterNames)
			{
				options |= BookmarkLocationFormatterOptions.ParameterNames;
			}
			if (this.bookmarkDisplaySettings.ShowDeclaringTypes)
			{
				options |= BookmarkLocationFormatterOptions.DeclaringTypes;
			}
			if (this.bookmarkDisplaySettings.ShowReturnTypes)
			{
				options |= BookmarkLocationFormatterOptions.ReturnTypes;
			}
			if (this.bookmarkDisplaySettings.ShowNamespaces)
			{
				options |= BookmarkLocationFormatterOptions.Namespaces;
			}
			if (this.bookmarkDisplaySettings.ShowIntrinsicTypeKeywords)
			{
				options |= BookmarkLocationFormatterOptions.IntrinsicTypeKeywords;
			}
			if (false)
			{
				options |= BookmarkLocationFormatterOptions.DigitSeparators;
			}
			if (!true)
			{
				options |= BookmarkLocationFormatterOptions.Decimal;
			}
			return options;
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x000D56DC File Offset: 0x000D38DC
		private void RefreshThemeFields_UI()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			foreach (BookmarkVM bookmarkVM in this.realAllItems)
			{
				bookmarkVM.RefreshThemeFields_UI();
			}
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x000D573C File Offset: 0x000D393C
		private void RefreshLocationColumn_UI()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			foreach (BookmarkVM bookmarkVM in this.realAllItems)
			{
				bookmarkVM.RefreshLocationColumn_UI();
			}
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x000D579C File Offset: 0x000D399C
		private void RecreateFormatter_UI()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.bookmarkContext.Formatter = this.bookmarkFormatterProvider.Create();
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000D57C4 File Offset: 0x000D39C4
		private void UI(Action callback)
		{
			this.bookmarkContext.UIDispatcher.UI(callback);
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x000D57D8 File Offset: 0x000D39D8
		private void BookmarksService_BookmarksChanged(object sender, CollectionChangedEventArgs<Bookmark> e)
		{
			this.BMThread_VerifyAccess();
			if (e.Added)
			{
				this.UI(delegate
				{
					this.AddItems_UI(e.Objects);
				});
				return;
			}
			this.UI(delegate
			{
				List<BookmarkVM> coll = this.realAllItems;
				for (int i = coll.Count - 1; i >= 0; i--)
				{
					if (e.Objects.Contains(coll[i].Bookmark))
					{
						this.RemoveBookmarkAt_UI(i);
					}
				}
				this.InitializeNothingMatched();
			});
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000D5834 File Offset: 0x000D3A34
		private void BookmarksService_BookmarksModified(object sender, BookmarksModifiedEventArgs e)
		{
			this.BMThread_VerifyAccess();
			this.UI(delegate
			{
				foreach (BookmarkAndOldSettings info in e.Bookmarks)
				{
					BookmarkVM vm;
					if (this.bmToVM.TryGetValue(info.Bookmark, out vm))
					{
						vm.UpdateSettings_UI(info.Bookmark.Settings);
					}
				}
			});
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000D5870 File Offset: 0x000D3A70
		private void AddItems_UI(IList<Bookmark> bookmarks)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			foreach (Bookmark bm in bookmarks)
			{
				Bookmark bookmark = bm;
				BookmarkLocationFormatter formatter = this.bookmarkLocationFormatterService.Value.GetFormatter(bm.Location);
				IBookmarkContext context = this.bookmarkContext;
				int num = this.bookmarkOrder;
				this.bookmarkOrder = num + 1;
				BookmarkVM vm = new BookmarkVM(bookmark, formatter, context, num, this.NameEditValueProvider, this.LabelsEditValueProvider);
				this.bmToVM[bm] = vm;
				this.realAllItems.Add(vm);
				if (this.IsMatch_UI(vm, this.filterText))
				{
					int insertionIndex = this.GetInsertionIndex_UI(vm);
					this.AllItems.Insert(insertionIndex, vm);
				}
			}
			if (this.NothingMatched && this.AllItems.Count != 0)
			{
				this.NothingMatched = false;
			}
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x000D5964 File Offset: 0x000D3B64
		private int GetInsertionIndex_UI(BookmarkVM vm)
		{
			BulkObservableCollection<BookmarkVM> list = this.AllItems;
			int lo = 0;
			int hi = list.Count - 1;
			while (lo <= hi)
			{
				int index = (lo + hi) / 2;
				int c = this.Compare(vm, list[index]);
				if (c < 0)
				{
					hi = index - 1;
				}
				else
				{
					if (c <= 0)
					{
						return index;
					}
					lo = index + 1;
				}
			}
			return hi + 1;
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x000D59BA File Offset: 0x000D3BBA
		private void FilterList_UI(string filterText)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			if (string.IsNullOrWhiteSpace(filterText))
			{
				filterText = string.Empty;
			}
			this.bookmarkContext.SearchMatcher.SetSearchText(filterText);
			this.SortList(filterText);
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x000D59F3 File Offset: 0x000D3BF3
		private void SortList()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.SortList(this.filterText);
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x000D5A14 File Offset: 0x000D3C14
		private void SortList(string filterText)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			List<BookmarkVM> newList = new List<BookmarkVM>(this.GetFilteredItems_UI(filterText));
			newList.Sort(this);
			this.AllItems.Reset(newList);
			this.InitializeNothingMatched(filterText);
			EventHandler allItemsFiltered = this.AllItemsFiltered;
			if (allItemsFiltered == null)
			{
				return;
			}
			allItemsFiltered(this, EventArgs.Empty);
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x000D5A6E File Offset: 0x000D3C6E
		IEnumerable<BookmarkVM> IBookmarksVM.Sort(IEnumerable<BookmarkVM> bookmarks)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			List<BookmarkVM> list = new List<BookmarkVM>(bookmarks);
			list.Sort(this);
			return list;
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x000D5A8D File Offset: 0x000D3C8D
		private void InitializeNothingMatched()
		{
			this.InitializeNothingMatched(this.filterText);
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x000D5A9B File Offset: 0x000D3C9B
		private void InitializeNothingMatched(string filterText)
		{
			this.NothingMatched = (this.AllItems.Count == 0 && !string.IsNullOrWhiteSpace(filterText));
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x000D5ABC File Offset: 0x000D3CBC
		public int Compare([AllowNull] BookmarkVM x, [AllowNull] BookmarkVM y)
		{
			if (x == y)
			{
				return 0;
			}
			if (x == null)
			{
				return -1;
			}
			if (y == null)
			{
				return 1;
			}
			GridViewColumnDesc gridViewColumnDesc;
			GridViewSortDirection gridViewSortDirection;
			this.Descs.SortedColumn.Deconstruct(out gridViewColumnDesc, out gridViewSortDirection);
			GridViewColumnDesc desc = gridViewColumnDesc;
			GridViewSortDirection dir = gridViewSortDirection;
			int id;
			if (desc == null || dir == GridViewSortDirection.Default)
			{
				id = -1;
				dir = GridViewSortDirection.Ascending;
			}
			else
			{
				id = desc.Id;
			}
			int diff;
			switch (id)
			{
			case -1:
				diff = x.Order - y.Order;
				break;
			case 0:
				diff = StringComparer.OrdinalIgnoreCase.Compare(this.GetName_UI(x), this.GetName_UI(y));
				break;
			case 1:
				diff = StringComparer.OrdinalIgnoreCase.Compare(this.GetLabels_UI(x), this.GetLabels_UI(y));
				break;
			case 2:
				diff = StringComparer.OrdinalIgnoreCase.Compare(this.GetLocation_UI(x), this.GetLocation_UI(y));
				break;
			case 3:
				diff = StringComparer.OrdinalIgnoreCase.Compare(this.GetModule_UI(x), this.GetModule_UI(y));
				break;
			default:
				throw new InvalidOperationException();
			}
			if (diff == 0)
			{
				diff = x.Order - y.Order;
			}
			if (dir == GridViewSortDirection.Descending)
			{
				diff = -diff;
			}
			return diff;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x000D5BC3 File Offset: 0x000D3DC3
		private IEnumerable<BookmarkVM> GetFilteredItems_UI(string filterText)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			foreach (BookmarkVM vm in this.realAllItems)
			{
				if (this.IsMatch_UI(vm, filterText))
				{
					yield return vm;
				}
			}
			List<BookmarkVM>.Enumerator enumerator = default(List<BookmarkVM>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x000D5BDC File Offset: 0x000D3DDC
		private bool IsMatch_UI(BookmarkVM vm, string filterText)
		{
			if (filterText == string.Empty)
			{
				return true;
			}
			string[] allStrings = new string[]
			{
				this.GetName_UI(vm),
				this.GetLabels_UI(vm),
				this.GetLocation_UI(vm),
				this.GetModule_UI(vm)
			};
			this.sbOutput.Reset();
			return this.bookmarkContext.SearchMatcher.IsMatchAll(allStrings);
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x000D5C43 File Offset: 0x000D3E43
		private string GetName_UI(BookmarkVM vm)
		{
			this.sbOutput.Reset();
			this.bookmarkContext.Formatter.WriteName(this.sbOutput, vm);
			return this.sbOutput.ToString();
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x000D5C72 File Offset: 0x000D3E72
		private string GetLabels_UI(BookmarkVM vm)
		{
			this.sbOutput.Reset();
			this.bookmarkContext.Formatter.WriteLabels(this.sbOutput, vm);
			return this.sbOutput.ToString();
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x000D5CA1 File Offset: 0x000D3EA1
		private string GetLocation_UI(BookmarkVM vm)
		{
			this.sbOutput.Reset();
			this.bookmarkContext.Formatter.WriteLocation(this.sbOutput, vm);
			return this.sbOutput.ToString();
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x000D5CD0 File Offset: 0x000D3ED0
		private string GetModule_UI(BookmarkVM vm)
		{
			this.sbOutput.Reset();
			this.bookmarkContext.Formatter.WriteModule(this.sbOutput, vm);
			return this.sbOutput.ToString();
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x000D5D00 File Offset: 0x000D3F00
		private void RemoveBookmarkAt_UI(int i)
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			BookmarkVM vm = this.realAllItems[i];
			this.bmToVM.Remove(vm.Bookmark);
			vm.Dispose();
			this.realAllItems.RemoveAt(i);
			this.AllItems.Remove(vm);
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000D5D5C File Offset: 0x000D3F5C
		private void RemoveAllBookmarks_UI()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.AllItems.Reset(Array.Empty<BookmarkVM>());
			for (int i = this.realAllItems.Count - 1; i >= 0; i--)
			{
				this.RemoveBookmarkAt_UI(i);
			}
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000D5DA8 File Offset: 0x000D3FA8
		public void ResetSearchSettings()
		{
			this.bookmarkContext.UIDispatcher.VerifyAccess();
			this.FilterText = string.Empty;
		}

		// Token: 0x040014C5 RID: 5317
		private string filterText = string.Empty;

		// Token: 0x040014C6 RID: 5318
		private bool nothingMatched;

		// Token: 0x040014C7 RID: 5319
		private IEditValueProvider nameEditValueProvider;

		// Token: 0x040014C8 RID: 5320
		private IEditValueProvider labelsEditValueProvider;

		// Token: 0x040014CB RID: 5323
		private readonly UIDispatcher uiDispatcher;

		// Token: 0x040014CC RID: 5324
		private readonly BookmarkContext bookmarkContext;

		// Token: 0x040014CD RID: 5325
		private readonly BookmarkFormatterProvider bookmarkFormatterProvider;

		// Token: 0x040014CE RID: 5326
		private readonly BookmarksSettings bookmarksSettings;

		// Token: 0x040014CF RID: 5327
		private readonly BookmarkDisplaySettings bookmarkDisplaySettings;

		// Token: 0x040014D0 RID: 5328
		private readonly LazyToolWindowVMHelper lazyToolWindowVMHelper;

		// Token: 0x040014D1 RID: 5329
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x040014D2 RID: 5330
		private readonly Lazy<BookmarkLocationFormatterService> bookmarkLocationFormatterService;

		// Token: 0x040014D3 RID: 5331
		private readonly EditValueProviderService editValueProviderService;

		// Token: 0x040014D4 RID: 5332
		private readonly Dictionary<Bookmark, BookmarkVM> bmToVM;

		// Token: 0x040014D5 RID: 5333
		private readonly List<BookmarkVM> realAllItems;

		// Token: 0x040014D6 RID: 5334
		private int bookmarkOrder;

		// Token: 0x040014D7 RID: 5335
		private static readonly SearchColumnDefinition[] searchColumnDefinitions = new SearchColumnDefinition[]
		{
			new SearchColumnDefinition(PredefinedTextClassifierTags.BookmarksWindowName, "n", dnSpy_Resources.Column_Name),
			new SearchColumnDefinition(PredefinedTextClassifierTags.BookmarksWindowLabels, "l", dnSpy_Resources.Column_Labels),
			new SearchColumnDefinition(PredefinedTextClassifierTags.BookmarksWindowLocation, "o", dnSpy_Resources.Column_Location),
			new SearchColumnDefinition(PredefinedTextClassifierTags.BookmarksWindowModule, "m", dnSpy_Resources.Column_Module)
		};

		// Token: 0x040014D8 RID: 5336
		private readonly StringBuilderTextColorOutput sbOutput;
	}
}
