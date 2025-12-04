using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Resources;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;
using dnSpy.Images;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000206 RID: 518
	internal sealed class ShowAppSettingsDialog : ViewModelBase, IDisposable, IContentConverter, IPageUIObjectLoader
	{
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0004C06F File Offset: 0x0004A26F
		public object TreeViewUIObject
		{
			get
			{
				return this.pageContext.TreeView.UIObject;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001159 RID: 4441 RVA: 0x0004C081 File Offset: 0x0004A281
		// (set) Token: 0x0600115A RID: 4442 RVA: 0x0004C089 File Offset: 0x0004A289
		public Guid? LastSelectedGuid { get; private set; }

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x0004C092 File Offset: 0x0004A292
		// (set) Token: 0x0600115C RID: 4444 RVA: 0x0004C09A File Offset: 0x0004A29A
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
					this.FilterTreeView(this.searchText);
				}
			}
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x0004C0C8 File Offset: 0x0004A2C8
		public ShowAppSettingsDialog(IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider, ITreeViewService treeViewService, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider, Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata>[] appSettingsPageContainers, Lazy<IAppSettingsPageProvider>[] appSettingsPageProviders, Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>[] appSettingsModifiedListeners)
		{
			this.classificationFormatMap = classificationFormatMap;
			this.textElementProvider = textElementProvider;
			this.treeViewService = treeViewService;
			this.appSettingsPageContainers = appSettingsPageContainers;
			this.appSettingsPageProviders = appSettingsPageProviders;
			this.appSettingsModifiedListeners = appSettingsModifiedListeners;
			this.pageContext = new PageContext
			{
				PageUIObjectLoader = this,
				TreeViewNodeTextElementProvider = treeViewNodeTextElementProvider,
				SearchMatcher = new SearchMatcher()
			};
			this.pageContext.SearchMatcher.SetSearchText(this.SearchText);
			this.converterVersion = 0;
		}

		// Token: 0x0600115E RID: 4446 RVA: 0x0004C16C File Offset: 0x0004A36C
		object IPageUIObjectLoader.GetUIObject(AppSettingsPage page)
		{
			Cursor oldCursor = this.appSettingsDlg.Cursor;
			object uiobject;
			try
			{
				this.appSettingsDlg.Cursor = Cursors.Wait;
				uiobject = page.UIObject;
			}
			finally
			{
				this.appSettingsDlg.Cursor = oldCursor;
			}
			return uiobject;
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x0004C1BC File Offset: 0x0004A3BC
		public void Select(Guid value)
		{
			AppSettingsPageVM page = this.allPages.FirstOrDefault((AppSettingsPageVM a) => a.Page.Guid == value);
			if (((page != null) ? page.Parent : null) == null)
			{
				return;
			}
			this.pageContext.TreeView.SelectItems(new AppSettingsPageVM[]
			{
				page
			});
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x0004C218 File Offset: 0x0004A418
		public void Show(Guid? guid, Window ownerWindow)
		{
			this.LastSelectedGuid = guid;
			this.allPages = this.CreateSettingsPages();
			this.rootVM = this.CreateRootVM(this.allPages);
			if (this.rootVM.Children.Count == 0)
			{
				return;
			}
			this.pageContext.TreeView = this.CreateTreeView(this.rootVM);
			this.appSettingsDlg = new AppSettingsDlg();
			this.appSettingsDlg.DataContext = this;
			this.InitializeKeyboardBindings();
			ContentConverterProperties.SetContentConverter(this.appSettingsDlg, this);
			ContentConverterProperties.SetContentConverterVersion(this.appSettingsDlg, this.converterVersion);
			Window window = this.appSettingsDlg;
			if (ownerWindow == null)
			{
				throw new ArgumentNullException("ownerWindow");
			}
			window.Owner = ownerWindow;
			AppSettingsPageVM selectedItem = null;
			if (guid != null)
			{
				selectedItem = this.allPages.FirstOrDefault((AppSettingsPageVM a) => a.Page.Guid == guid.Value);
			}
			if (selectedItem == null)
			{
				selectedItem = this.rootVM.Children.FirstOrDefault<AppSettingsPageVM>();
			}
			if (guid == null && selectedItem != null)
			{
				selectedItem = selectedItem.VisiblePage;
			}
			if (selectedItem != null)
			{
				this.pageContext.TreeView.SelectItems(new AppSettingsPageVM[]
				{
					selectedItem
				});
			}
			bool? flag = this.appSettingsDlg.ShowDialog();
			bool flag2 = true;
			bool saveSettings = flag.GetValueOrDefault() == flag2 & flag != null;
			AppSettingsPageVM appSettingsPageVM = this.pageContext.TreeView.SelectedItem as AppSettingsPageVM;
			Guid? lastSelectedGuid;
			if (appSettingsPageVM == null)
			{
				lastSelectedGuid = null;
			}
			else
			{
				AppSettingsPageVM visiblePage = appSettingsPageVM.VisiblePage;
				lastSelectedGuid = ((visiblePage != null) ? new Guid?(visiblePage.Page.Guid) : null);
			}
			this.LastSelectedGuid = lastSelectedGuid;
			AppRefreshSettings appRefreshSettings = new AppRefreshSettings();
			if (saveSettings)
			{
				foreach (AppSettingsPageVM page in this.allPages)
				{
					IAppSettingsPage2 page2 = page.Page as IAppSettingsPage2;
					if (page2 != null)
					{
						page2.OnApply(appRefreshSettings);
					}
					else
					{
						page.Page.OnApply();
					}
				}
			}
			AppSettingsPageVM[] array = this.allPages;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Page.OnClosed();
			}
			if (saveSettings)
			{
				Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>[] array2 = this.appSettingsModifiedListeners;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Value.OnSettingsModified(appRefreshSettings);
				}
			}
			this.pageContext.TreeView.Root.Children.Clear();
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x0004C484 File Offset: 0x0004A684
		private void InitializeKeyboardBindings()
		{
			RelayCommand cmd = new RelayCommand(delegate(object a)
			{
				this.appSettingsDlg.searchTextBox.Focus();
				this.appSettingsDlg.searchTextBox.SelectAll();
			}, null);
			this.appSettingsDlg.InputBindings.Add(new KeyBinding(cmd, Key.E, ModifierKeys.Control));
			this.appSettingsDlg.InputBindings.Add(new KeyBinding(cmd, Key.F, ModifierKeys.Control));
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x0004C4D8 File Offset: 0x0004A6D8
		private void FilterTreeView(string searchText)
		{
			if (string.IsNullOrWhiteSpace(searchText))
			{
				searchText = string.Empty;
			}
			if (searchText == string.Empty)
			{
				if (!this.isFiltering)
				{
					return;
				}
				this.pageContext.SearchMatcher.SetSearchText(string.Empty);
				foreach (AppSettingsPageVM page in this.allPages)
				{
					page.TreeNode.IsHidden = false;
					page.TreeNode.IsExpanded = page.SavedIsExpanded;
				}
				this.isFiltering = false;
			}
			else
			{
				this.pageContext.SearchMatcher.SetSearchText(searchText);
				if (!this.isFiltering)
				{
					foreach (AppSettingsPageVM appSettingsPageVM in this.allPages)
					{
						appSettingsPageVM.SavedIsExpanded = appSettingsPageVM.TreeNode.IsExpanded;
					}
				}
				this.FilterChildren(this.rootVM, this.pageContext.SearchMatcher);
				this.isFiltering = true;
			}
			this.RefreshAllNodes();
			if (this.pageContext.TreeView.SelectedItem == null)
			{
				AppSettingsPageVM first = this.rootVM.Children.FirstOrDefault((AppSettingsPageVM a) => !a.TreeNode.IsHidden);
				if (first != null)
				{
					this.pageContext.TreeView.SelectItems(new AppSettingsPageVM[]
					{
						first
					});
					this.appSettingsDlg.searchTextBox.Focus();
					this.pageContext.TreeView.UIObject.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(delegate()
					{
						this.appSettingsDlg.searchTextBox.Focus();
					}));
				}
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x0004C660 File Offset: 0x0004A860
		private void RefreshAllNodes()
		{
			AppSettingsPageVM[] array = this.allPages;
			int i;
			for (i = 0; i < array.Length; i++)
			{
				array[i].ClearUICache();
			}
			array = this.allPages;
			for (i = 0; i < array.Length; i++)
			{
				array[i].RefreshUI();
			}
			DependencyObject depo = this.appSettingsDlg;
			i = this.converterVersion + 1;
			this.converterVersion = i;
			ContentConverterProperties.SetContentConverterVersion(depo, i);
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x0004C6C4 File Offset: 0x0004A8C4
		private void FilterChildren(AppSettingsPageVM page, SearchMatcher matcher)
		{
			bool atLeastOneChildVisible = false;
			foreach (AppSettingsPageVM child in page.Children)
			{
				this.FilterChildren(child, matcher);
				atLeastOneChildVisible |= !child.TreeNode.IsHidden;
			}
			bool isVisible = atLeastOneChildVisible || this.IsVisible(page, matcher);
			page.TreeNode.IsHidden = !isVisible;
			if (isVisible)
			{
				page.TreeNode.IsExpanded = true;
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x0004C758 File Offset: 0x0004A958
		private bool IsVisible(AppSettingsPageVM page, SearchMatcher matcher)
		{
			this.pageStringsList.Clear();
			this.pageTitlesList.Clear();
			AppSettingsPageVM p = page;
			while (p.Parent != null)
			{
				this.pageTitlesList.Add(p.Page.Title);
				p = p.Parent;
			}
			foreach (string s in page.GetSearchableStrings(this.appSettingsDlg))
			{
				this.pageStringsList.Add(s);
			}
			bool result = matcher.IsMatchAll(this.pageTitlesList, this.pageStringsList);
			this.pageStringsList.Clear();
			this.pageTitlesList.Clear();
			return result;
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x0004C818 File Offset: 0x0004AA18
		object IContentConverter.Convert(object content, object ownerControl)
		{
			object result = this.TryConvert(content, ownerControl);
			if (result != null)
			{
				return result;
			}
			TextControl textControl = ownerControl as TextControl;
			if (textControl != null)
			{
				return new TextBlock
				{
					Text = (textControl.Content as string),
					TextTrimming = textControl.TextTrimming,
					TextWrapping = textControl.TextWrapping
				};
			}
			return content;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x0004C870 File Offset: 0x0004AA70
		private object TryConvert(object content, object ownerControl)
		{
			if (!this.isFiltering)
			{
				return null;
			}
			string textContent = content as string;
			if (textContent == null)
			{
				return null;
			}
			textContent = UIHelpers.RemoveAccessKeys(textContent);
			if (!this.pageContext.SearchMatcher.IsMatchAny(textContent))
			{
				return null;
			}
			AppSettingsTextClassifierContext context = new AppSettingsTextClassifierContext(this.pageContext.SearchMatcher, textContent, PredefinedTextClassifierTags.OptionsDialogText, true, null);
			return this.textElementProvider.CreateTextElement(this.classificationFormatMap, context, "OptionsDialogText", ShowAppSettingsDialog.GetTextFlags(ownerControl));
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x0004C8E8 File Offset: 0x0004AAE8
		private static TextElementFlags GetTextFlags(object ownerControl)
		{
			TextTrimming textTrimming = TextTrimming.None;
			TextWrapping textWrapping = TextWrapping.NoWrap;
			TextControl textControl = ownerControl as TextControl;
			if (textControl != null)
			{
				textTrimming = textControl.TextTrimming;
				textWrapping = textControl.TextWrapping;
			}
			TextElementFlags flags = TextElementFlags.None;
			switch (textTrimming)
			{
			case TextTrimming.None:
				flags |= TextElementFlags.None;
				break;
			case TextTrimming.CharacterEllipsis:
				flags |= TextElementFlags.CharacterEllipsis;
				break;
			case TextTrimming.WordEllipsis:
				flags |= TextElementFlags.WordEllipsis;
				break;
			}
			switch (textWrapping)
			{
			case TextWrapping.WrapWithOverflow:
				flags |= TextElementFlags.WrapWithOverflow;
				break;
			case TextWrapping.NoWrap:
				flags |= TextElementFlags.None;
				break;
			case TextWrapping.Wrap:
				flags |= TextElementFlags.Wrap;
				break;
			}
			return flags;
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x0004C960 File Offset: 0x0004AB60
		private ITreeView CreateTreeView(AppSettingsPageVM rootVM)
		{
			TreeViewOptions options = new TreeViewOptions
			{
				CanDragAndDrop = false,
				SelectionMode = SelectionMode.Single,
				ForegroundBrushResourceKey = "AppSettingsTreeViewForeground",
				RootNode = rootVM
			};
			ITreeView treeView = this.treeViewService.Create(new Guid("99334011-E467-456F-A0DF-BD4DBD0F0519"), options);
			treeView.UIObject.Padding = new Thickness(0.0, 2.0, 0.0, 2.0);
			treeView.UIObject.BorderThickness = new Thickness(1.0);
			treeView.UIObject.SetResourceReference(Control.BorderBrushProperty, "AppSettingsTreeViewBorder");
			treeView.UIObject.SetResourceReference(Control.ForegroundProperty, "AppSettingsTreeViewForeground");
			treeView.UIObject.SetResourceReference(Control.BackgroundProperty, "AppSettingsTreeViewBackground");
			return treeView;
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0004CA38 File Offset: 0x0004AC38
		private AppSettingsPageVM CreateRootVM(AppSettingsPageVM[] allVMs)
		{
			AppSettingsPageVM rootVM = this.InitializeChildren(allVMs);
			this.RemoveEmptyNodes(rootVM);
			this.SortChildren(rootVM);
			return rootVM;
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x0004CA5C File Offset: 0x0004AC5C
		private void RemoveEmptyNodes(AppSettingsPageVM page)
		{
			for (int i = page.Children.Count - 1; i >= 0; i--)
			{
				AppSettingsPageVM child = page.Children[i];
				this.RemoveEmptyNodes(child);
				if (child.Children.Count == 0 && child.Page is ShowAppSettingsDialog.AppSettingsPageContainer)
				{
					page.Children.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x0004CABC File Offset: 0x0004ACBC
		private void SortChildren(AppSettingsPageVM page)
		{
			page.Children.Sort(ShowAppSettingsDialog.AppSettingsPageVMSorter.Instance);
			foreach (AppSettingsPageVM child in page.Children)
			{
				this.SortChildren(child);
			}
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0004CB20 File Offset: 0x0004AD20
		private AppSettingsPageVM InitializeChildren(AppSettingsPageVM[] pages)
		{
			Dictionary<Guid, AppSettingsPageVM> dict = new Dictionary<Guid, AppSettingsPageVM>(pages.Length);
			foreach (AppSettingsPageVM page in pages)
			{
				dict.Add(page.Page.Guid, page);
			}
			foreach (AppSettingsPageVM page2 in pages)
			{
				AppSettingsPageVM parentPage;
				if (!(page2.Page.Guid == ShowAppSettingsDialog.rootGuid) && dict.TryGetValue(page2.Page.ParentGuid, out parentPage))
				{
					page2.Parent = parentPage;
					parentPage.Children.Add(page2);
				}
			}
			return pages.First((AppSettingsPageVM a) => a.Page.Guid == ShowAppSettingsDialog.rootGuid);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0004CBDC File Offset: 0x0004ADDC
		private AppSettingsPageVM[] CreateSettingsPages()
		{
			Dictionary<Guid, AppSettingsPageVM> dict = new Dictionary<Guid, AppSettingsPageVM>();
			dict.Add(ShowAppSettingsDialog.rootGuid, new AppSettingsPageVM(new ShowAppSettingsDialog.AppSettingsPageContainer(string.Empty, 0.0, ShowAppSettingsDialog.rootGuid, ShowAppSettingsDialog.rootGuid, ImageReference.None), this.pageContext));
			foreach (Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata> lz in this.appSettingsPageContainers)
			{
				AppSettingsPageVM page = ShowAppSettingsDialog.TryCreate(lz.Value, lz.Metadata, this.pageContext);
				if (page != null && !dict.ContainsKey(page.Page.Guid))
				{
					dict.Add(page.Page.Guid, page);
				}
			}
			Lazy<IAppSettingsPageProvider>[] array2 = this.appSettingsPageProviders;
			for (int i = 0; i < array2.Length; i++)
			{
				foreach (AppSettingsPage page2 in array2[i].Value.Create())
				{
					if (page2 != null)
					{
						AppSettingsPageVM vm = new AppSettingsPageVM(page2, this.pageContext);
						if (!dict.ContainsKey(vm.Page.Guid))
						{
							dict.Add(vm.Page.Guid, vm);
						}
					}
				}
			}
			return dict.Values.ToArray<AppSettingsPageVM>();
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x0004CD2C File Offset: 0x0004AF2C
		private static AppSettingsPageVM TryCreate(object obj, IAppSettingsPageContainerMetadata md, PageContext context)
		{
			Guid? guid = (md.Guid == null) ? null : ShowAppSettingsDialog.TryParseGuid(md.Guid);
			if (guid == null)
			{
				return null;
			}
			Guid? parentGuid = (md.ParentGuid == null) ? new Guid?(ShowAppSettingsDialog.rootGuid) : ShowAppSettingsDialog.TryParseGuid(md.ParentGuid);
			if (parentGuid == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(md.Title))
			{
				return null;
			}
			string @string = ResourceHelper.GetString(obj, md.Title);
			ImageReference icon = ImageReferenceHelper.GetImageReference(obj, md.Icon) ?? ImageReference.None;
			return new AppSettingsPageVM(new ShowAppSettingsDialog.AppSettingsPageContainer(@string, md.Order, guid.Value, parentGuid.Value, icon), context);
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x0004CDF0 File Offset: 0x0004AFF0
		private static Guid? TryParseGuid(string guidString)
		{
			Guid guid;
			if (Guid.TryParse(guidString, out guid))
			{
				return new Guid?(guid);
			}
			return null;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x0004CE17 File Offset: 0x0004B017
		public void Dispose()
		{
			PageContext pageContext = this.pageContext;
			if (pageContext == null)
			{
				return;
			}
			ITreeView treeView = pageContext.TreeView;
			if (treeView == null)
			{
				return;
			}
			treeView.Dispose();
		}

		// Token: 0x04000756 RID: 1878
		private static readonly Guid rootGuid = Guid.Empty;

		// Token: 0x04000757 RID: 1879
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000758 RID: 1880
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04000759 RID: 1881
		private readonly ITreeViewService treeViewService;

		// Token: 0x0400075A RID: 1882
		private readonly Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata>[] appSettingsPageContainers;

		// Token: 0x0400075B RID: 1883
		private readonly Lazy<IAppSettingsPageProvider>[] appSettingsPageProviders;

		// Token: 0x0400075C RID: 1884
		private readonly Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>[] appSettingsModifiedListeners;

		// Token: 0x0400075D RID: 1885
		private readonly PageContext pageContext;

		// Token: 0x0400075E RID: 1886
		private AppSettingsPageVM[] allPages;

		// Token: 0x0400075F RID: 1887
		private AppSettingsPageVM rootVM;

		// Token: 0x04000760 RID: 1888
		private AppSettingsDlg appSettingsDlg;

		// Token: 0x04000761 RID: 1889
		private int converterVersion;

		// Token: 0x04000763 RID: 1891
		private string searchText = string.Empty;

		// Token: 0x04000764 RID: 1892
		private bool isFiltering;

		// Token: 0x04000765 RID: 1893
		private readonly List<string> pageTitlesList = new List<string>();

		// Token: 0x04000766 RID: 1894
		private readonly List<string> pageStringsList = new List<string>();

		// Token: 0x020009A6 RID: 2470
		private sealed class AppSettingsPageVMSorter : IComparer<AppSettingsPageVM>
		{
			// Token: 0x06003F93 RID: 16275 RVA: 0x000EF9BC File Offset: 0x000EDBBC
			public int Compare([AllowNull] AppSettingsPageVM x, [AllowNull] AppSettingsPageVM y)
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
				return x.Order.CompareTo(y.Order);
			}

			// Token: 0x04001A54 RID: 6740
			public static readonly ShowAppSettingsDialog.AppSettingsPageVMSorter Instance = new ShowAppSettingsDialog.AppSettingsPageVMSorter();
		}

		// Token: 0x020009A7 RID: 2471
		private sealed class AppSettingsPageContainer : AppSettingsPage
		{
			// Token: 0x170010D9 RID: 4313
			// (get) Token: 0x06003F96 RID: 16278 RVA: 0x000EFA01 File Offset: 0x000EDC01
			public override Guid ParentGuid
			{
				get
				{
					return this.parentGuid;
				}
			}

			// Token: 0x170010DA RID: 4314
			// (get) Token: 0x06003F97 RID: 16279 RVA: 0x000EFA09 File Offset: 0x000EDC09
			public override Guid Guid
			{
				get
				{
					return this.guid;
				}
			}

			// Token: 0x170010DB RID: 4315
			// (get) Token: 0x06003F98 RID: 16280 RVA: 0x000EFA11 File Offset: 0x000EDC11
			public override double Order
			{
				get
				{
					return this.order;
				}
			}

			// Token: 0x170010DC RID: 4316
			// (get) Token: 0x06003F99 RID: 16281 RVA: 0x000EFA19 File Offset: 0x000EDC19
			public override string Title
			{
				get
				{
					return this.title;
				}
			}

			// Token: 0x170010DD RID: 4317
			// (get) Token: 0x06003F9A RID: 16282 RVA: 0x000EFA21 File Offset: 0x000EDC21
			public override ImageReference Icon
			{
				get
				{
					return this.icon;
				}
			}

			// Token: 0x170010DE RID: 4318
			// (get) Token: 0x06003F9B RID: 16283 RVA: 0x000EFA29 File Offset: 0x000EDC29
			public override object UIObject
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06003F9C RID: 16284 RVA: 0x000EFA2C File Offset: 0x000EDC2C
			public AppSettingsPageContainer(string title, double order, Guid guid, Guid parentGuid, ImageReference icon)
			{
				this.title = title;
				this.order = order;
				this.guid = guid;
				this.parentGuid = parentGuid;
				this.icon = icon;
			}

			// Token: 0x06003F9D RID: 16285 RVA: 0x000EFA59 File Offset: 0x000EDC59
			public override void OnApply()
			{
			}

			// Token: 0x04001A55 RID: 6741
			private readonly string title;

			// Token: 0x04001A56 RID: 6742
			private readonly double order;

			// Token: 0x04001A57 RID: 6743
			private readonly Guid guid;

			// Token: 0x04001A58 RID: 6744
			private readonly Guid parentGuid;

			// Token: 0x04001A59 RID: 6745
			private readonly ImageReference icon;
		}
	}
}
