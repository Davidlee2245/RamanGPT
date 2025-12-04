using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using dnSpy.Bookmarks.Impl;
using dnSpy.Bookmarks.TextEditor;
using dnSpy.Bookmarks.UI;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Bookmarks;
using dnSpy.Contracts.Bookmarks.Navigator;
using dnSpy.Contracts.Documents;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Text;
using dnSpy.Properties;

namespace dnSpy.Bookmarks.ToolWindows.Bookmarks
{
	// Token: 0x020006E7 RID: 1767
	[Export(typeof(BookmarksOperations))]
	internal sealed class BookmarksOperationsImpl : BookmarksOperations
	{
		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x000D4311 File Offset: 0x000D2511
		private BulkObservableCollection<BookmarkVM> AllItems
		{
			get
			{
				return this.bookmarksVM.AllItems;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x000D431E File Offset: 0x000D251E
		private ObservableCollection<BookmarkVM> SelectedItems
		{
			get
			{
				return this.bookmarksVM.SelectedItems;
			}
		}

		// Token: 0x17000E95 RID: 3733
		// (get) Token: 0x0600357A RID: 13690 RVA: 0x000D432B File Offset: 0x000D252B
		private IEnumerable<BookmarkVM> SortedSelectedItems
		{
			get
			{
				return this.bookmarksVM.Sort(this.SelectedItems);
			}
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x0600357B RID: 13691 RVA: 0x000D433E File Offset: 0x000D253E
		private IEnumerable<BookmarkVM> SortedAllItems
		{
			get
			{
				return this.bookmarksVM.Sort(this.AllItems);
			}
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x000D4354 File Offset: 0x000D2554
		[ImportingConstructor]
		private BookmarksOperationsImpl(IBookmarksVM bookmarksVM, BookmarkDisplaySettings bookmarkDisplaySettings, Lazy<BookmarksService> bookmarksService, Lazy<BookmarkLocationSerializerService> bookmarkLocationSerializerService, Lazy<ISettingsServiceFactory> settingsServiceFactory, IPickFilename pickFilename, IMessageBoxService messageBoxService, Lazy<BookmarkSerializerService> bookmarkSerializerService, Lazy<TextViewBookmarkService> textViewBookmarkService, Lazy<ReferenceNavigatorService> referenceNavigatorService, Lazy<BookmarkNavigator> bookmarkNavigator)
		{
			this.bookmarksVM = bookmarksVM;
			this.bookmarkDisplaySettings = bookmarkDisplaySettings;
			this.bookmarksService = bookmarksService;
			this.bookmarkLocationSerializerService = bookmarkLocationSerializerService;
			this.settingsServiceFactory = settingsServiceFactory;
			this.pickFilename = pickFilename;
			this.messageBoxService = messageBoxService;
			this.bookmarkSerializerService = bookmarkSerializerService;
			this.textViewBookmarkService = textViewBookmarkService;
			this.referenceNavigatorService = referenceNavigatorService;
			this.bookmarkNavigator = bookmarkNavigator;
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x0600357D RID: 13693 RVA: 0x000D43BC File Offset: 0x000D25BC
		public override bool CanCopy
		{
			get
			{
				return this.SelectedItems.Count != 0;
			}
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x000D43CC File Offset: 0x000D25CC
		public override void Copy()
		{
			StringBuilderTextColorOutput output = new StringBuilderTextColorOutput();
			foreach (BookmarkVM vm in this.SortedSelectedItems)
			{
				BookmarkFormatter formatter = vm.Context.Formatter;
				bool needTab = false;
				foreach (GridViewColumnDesc column in this.bookmarksVM.Descs.Columns)
				{
					if (column.IsVisible && !(column.Name == string.Empty))
					{
						if (needTab)
						{
							output.Write(BoxedTextColor.Text, "\t");
						}
						switch (column.Id)
						{
						case 0:
							formatter.WriteName(output, vm);
							break;
						case 1:
							formatter.WriteLabels(output, vm);
							break;
						case 2:
							formatter.WriteLocation(output, vm);
							break;
						case 3:
							formatter.WriteModule(output, vm);
							break;
						default:
							throw new InvalidOperationException();
						}
						needTab = true;
					}
				}
				output.WriteLine<StringBuilderTextColorOutput>();
			}
			string s = output.ToString();
			if (s.Length > 0)
			{
				try
				{
					Clipboard.SetText(s);
				}
				catch (ExternalException)
				{
				}
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x0600357F RID: 13695 RVA: 0x000D4518 File Offset: 0x000D2718
		public override bool CanSelectAll
		{
			get
			{
				return this.SelectedItems.Count != this.AllItems.Count;
			}
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x000D4538 File Offset: 0x000D2738
		public override void SelectAll()
		{
			this.SelectedItems.Clear();
			foreach (BookmarkVM vm in this.AllItems)
			{
				this.SelectedItems.Add(vm);
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003581 RID: 13697 RVA: 0x000D459C File Offset: 0x000D279C
		public override bool CanRemoveBookmarks
		{
			get
			{
				return this.SelectedItems.Count > 0;
			}
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x000D45AC File Offset: 0x000D27AC
		public override void RemoveBookmarks()
		{
			Bookmark[] bms = (from a in this.SelectedItems
			select a.Bookmark).ToArray<Bookmark>();
			this.bookmarksService.Value.Remove(bms);
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003583 RID: 13699 RVA: 0x000D45FA File Offset: 0x000D27FA
		public override bool CanRemoveMatchingBookmarks
		{
			get
			{
				return this.AllItems.Count > 0;
			}
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x000D460C File Offset: 0x000D280C
		public override void RemoveMatchingBookmarks()
		{
			this.bookmarksService.Value.Remove((from a in this.AllItems
			select a.Bookmark).ToArray<Bookmark>());
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003585 RID: 13701 RVA: 0x000D4658 File Offset: 0x000D2858
		public override bool IsEditingValues
		{
			get
			{
				using (IEnumerator<BookmarkVM> enumerator = this.SelectedItems.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsEditingValues)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003586 RID: 13702 RVA: 0x000D46AC File Offset: 0x000D28AC
		public override bool CanToggleCreateBookmark
		{
			get
			{
				return this.textViewBookmarkService.Value.CanToggleCreateBookmark;
			}
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x000D46BE File Offset: 0x000D28BE
		public override void ToggleCreateBookmark()
		{
			this.textViewBookmarkService.Value.ToggleCreateBookmark();
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003588 RID: 13704 RVA: 0x000D46D0 File Offset: 0x000D28D0
		public override bool CanSelectPreviousBookmark
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmark;
			}
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x000D46E2 File Offset: 0x000D28E2
		public override void SelectPreviousBookmark()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmark();
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x0600358A RID: 13706 RVA: 0x000D46F4 File Offset: 0x000D28F4
		public override bool CanSelectNextBookmark
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmark;
			}
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x000D4706 File Offset: 0x000D2906
		public override void SelectNextBookmark()
		{
			this.bookmarkNavigator.Value.SelectNextBookmark();
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x0600358C RID: 13708 RVA: 0x000D4718 File Offset: 0x000D2918
		public override bool CanSelectPreviousBookmarkWithSameLabel
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmarkWithSameLabel;
			}
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x000D472A File Offset: 0x000D292A
		public override void SelectPreviousBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkWithSameLabel();
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x0600358E RID: 13710 RVA: 0x000D473C File Offset: 0x000D293C
		public override bool CanSelectNextBookmarkWithSameLabel
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmarkWithSameLabel;
			}
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x000D474E File Offset: 0x000D294E
		public override void SelectNextBookmarkWithSameLabel()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkWithSameLabel();
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003590 RID: 13712 RVA: 0x000D4760 File Offset: 0x000D2960
		public override bool CanSelectPreviousBookmarkInDocument
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectPreviousBookmarkInDocument;
			}
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x000D4772 File Offset: 0x000D2972
		public override void SelectPreviousBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectPreviousBookmarkInDocument();
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003592 RID: 13714 RVA: 0x000D4784 File Offset: 0x000D2984
		public override bool CanSelectNextBookmarkInDocument
		{
			get
			{
				return this.bookmarkNavigator.Value.CanSelectNextBookmarkInDocument;
			}
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x000D4796 File Offset: 0x000D2996
		public override void SelectNextBookmarkInDocument()
		{
			this.bookmarkNavigator.Value.SelectNextBookmarkInDocument();
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003594 RID: 13716 RVA: 0x000D47A8 File Offset: 0x000D29A8
		public override bool CanToggleEnabled
		{
			get
			{
				return this.SelectedItems.Count > 0 && !this.IsEditingValues;
			}
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x000D47C3 File Offset: 0x000D29C3
		public override void ToggleEnabled()
		{
			this.ToggleBookmarks(this.SelectedItems);
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003596 RID: 13718 RVA: 0x000D47D1 File Offset: 0x000D29D1
		public override bool CanToggleMatchingBookmarks
		{
			get
			{
				return this.AllItems.Count > 0;
			}
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x000D47E1 File Offset: 0x000D29E1
		public override void ToggleMatchingBookmarks()
		{
			this.ToggleBookmarks(this.AllItems);
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003598 RID: 13720 RVA: 0x000D47EF File Offset: 0x000D29EF
		public override bool CanEnableBookmarks
		{
			get
			{
				if (this.SelectedItems.Count != 0)
				{
					return this.SelectedItems.Any((BookmarkVM a) => !a.IsEnabled);
				}
				return false;
			}
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x000D482A File Offset: 0x000D2A2A
		public override void EnableBookmarks()
		{
			this.EnableDisableBookmarks(this.SelectedItems, true);
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x0600359A RID: 13722 RVA: 0x000D4839 File Offset: 0x000D2A39
		public override bool CanDisableBookmarks
		{
			get
			{
				if (this.SelectedItems.Count != 0)
				{
					return this.SelectedItems.Any((BookmarkVM a) => a.IsEnabled);
				}
				return false;
			}
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x000D4874 File Offset: 0x000D2A74
		public override void DisableBookmarks()
		{
			this.EnableDisableBookmarks(this.SelectedItems, false);
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x000D4884 File Offset: 0x000D2A84
		private void ToggleBookmarks(IList<BookmarkVM> bookmarks)
		{
			bool allSet = bookmarks.All((BookmarkVM a) => a.IsEnabled);
			this.EnableDisableBookmarks(bookmarks, !allSet);
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x000D48C4 File Offset: 0x000D2AC4
		private void EnableDisableBookmarks(IList<BookmarkVM> bookmarks, bool enable)
		{
			List<BookmarkAndSettings> newSettings = new List<BookmarkAndSettings>(bookmarks.Count);
			for (int i = 0; i < bookmarks.Count; i++)
			{
				BookmarkVM vm = bookmarks[i];
				BookmarkSettings settings = vm.Bookmark.Settings;
				if (settings.IsEnabled != enable)
				{
					settings.IsEnabled = enable;
					newSettings.Add(new BookmarkAndSettings(vm.Bookmark, settings));
				}
			}
			if (newSettings.Count > 0)
			{
				this.bookmarksService.Value.Modify(newSettings.ToArray());
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x0600359E RID: 13726 RVA: 0x000D4945 File Offset: 0x000D2B45
		public override bool CanExportSelectedBookmarks
		{
			get
			{
				return this.SelectedItems.Count > 0;
			}
		}

		// Token: 0x0600359F RID: 13727 RVA: 0x000D4955 File Offset: 0x000D2B55
		public override void ExportSelectedBookmarks()
		{
			this.SaveBookmarks(this.SortedSelectedItems);
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x060035A0 RID: 13728 RVA: 0x000D4963 File Offset: 0x000D2B63
		public override bool CanExportMatchingBookmarks
		{
			get
			{
				return this.AllItems.Count > 0;
			}
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x000D4973 File Offset: 0x000D2B73
		public override void ExportMatchingBookmarks()
		{
			this.SaveBookmarks(this.SortedAllItems);
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x000D4984 File Offset: 0x000D2B84
		private void SaveBookmarks(IEnumerable<BookmarkVM> vms)
		{
			if (!vms.Any<BookmarkVM>())
			{
				return;
			}
			this.bookmarkSerializerService.Value.Save((from a in vms
			select a.Bookmark).ToArray<Bookmark>());
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x060035A3 RID: 13731 RVA: 0x000D49D4 File Offset: 0x000D2BD4
		public override bool CanImportBookmarks
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060035A4 RID: 13732 RVA: 0x000D49D8 File Offset: 0x000D2BD8
		public override void ImportBookmarks()
		{
			string filename = this.pickFilename.GetFilename(null, "xml", PickFilenameConstants.XmlFilenameFilter);
			if (!File.Exists(filename))
			{
				return;
			}
			ISettingsService2 settingsService = this.settingsServiceFactory.Value.Create();
			try
			{
				settingsService.Open(filename);
			}
			catch (Exception ex)
			{
				this.messageBoxService.Show(ex, null, null);
				return;
			}
			dnSpy.Contracts.Bookmarks.BookmarkInfo[] bookmarks = new BookmarksSerializer(settingsService, this.bookmarkLocationSerializerService.Value).Load();
			this.bookmarksService.Value.Add(bookmarks);
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x000D4A70 File Offset: 0x000D2C70
		public override bool CanResetSearchSettings
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060035A6 RID: 13734 RVA: 0x000D4A73 File Offset: 0x000D2C73
		public override void ResetSearchSettings()
		{
			this.bookmarksVM.ResetSearchSettings();
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x060035A7 RID: 13735 RVA: 0x000D4A80 File Offset: 0x000D2C80
		public override bool CanGoToLocation
		{
			get
			{
				return this.SelectedItems.Count == 1;
			}
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x000D4A90 File Offset: 0x000D2C90
		public override void GoToLocation(bool newTab)
		{
			if (!this.CanGoToLocation)
			{
				return;
			}
			object[] array;
			if (!newTab)
			{
				array = Array.Empty<object>();
			}
			else
			{
				(array = new object[1])[0] = "NewTab";
			}
			object[] options = array;
			Bookmark bookmark = this.SelectedItems[0].Bookmark;
			this.bookmarkNavigator.Value.ActiveBookmark = bookmark;
			this.referenceNavigatorService.Value.GoTo(bookmark.Location, options);
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x060035A9 RID: 13737 RVA: 0x000D4AF9 File Offset: 0x000D2CF9
		public override bool CanEditName
		{
			get
			{
				return this.SelectedItems.Count == 1 && !this.SelectedItems[0].NameEditableValue.IsEditingValue;
			}
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x000D4B24 File Offset: 0x000D2D24
		public override void EditName()
		{
			if (!this.CanEditName)
			{
				return;
			}
			this.SelectedItems[0].ClearEditingValueProperties();
			this.SelectedItems[0].NameEditableValue.IsEditingValue = true;
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x060035AB RID: 13739 RVA: 0x000D4B57 File Offset: 0x000D2D57
		public override bool CanEditLabels
		{
			get
			{
				return (this.SelectedItems.Count == 1 && !this.SelectedItems[0].LabelsEditableValue.IsEditingValue) || this.SelectedItems.Count > 1;
			}
		}

		// Token: 0x060035AC RID: 13740 RVA: 0x000D4B90 File Offset: 0x000D2D90
		public override void EditLabels()
		{
			if (!this.CanEditLabels)
			{
				return;
			}
			foreach (BookmarkVM bookmarkVM in this.bookmarksVM.AllItems)
			{
				bookmarkVM.ClearEditingValueProperties();
			}
			if (this.SelectedItems.Count == 1)
			{
				this.SelectedItems[0].LabelsEditableValue.IsEditingValue = true;
				return;
			}
			string newLabels = this.messageBoxService.Ask<string>(dnSpy_Resources.EditLabelsMsgBoxLabel, this.SelectedItems[0].GetLabelsString(), dnSpy_Resources.EditLabelsTitle, null, null, null);
			if (newLabels != null)
			{
				ReadOnlyCollection<string> labelsColl = BookmarkVM.CreateLabelsCollection(newLabels);
				this.bookmarksService.Value.Modify(this.SelectedItems.Select(delegate(BookmarkVM a)
				{
					Bookmark bookmark = a.Bookmark;
					BookmarkSettings settings = bookmark.Settings;
					settings.Labels = labelsColl;
					return new BookmarkAndSettings(bookmark, settings);
				}).ToArray<BookmarkAndSettings>());
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x060035AD RID: 13741 RVA: 0x000D4C80 File Offset: 0x000D2E80
		// (set) Token: 0x060035AE RID: 13742 RVA: 0x000D4C8D File Offset: 0x000D2E8D
		public override bool ShowTokens
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowTokens;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowTokens = value;
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x060035AF RID: 13743 RVA: 0x000D4C9B File Offset: 0x000D2E9B
		// (set) Token: 0x060035B0 RID: 13744 RVA: 0x000D4CA8 File Offset: 0x000D2EA8
		public override bool ShowModuleNames
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowModuleNames;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowModuleNames = value;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x060035B1 RID: 13745 RVA: 0x000D4CB6 File Offset: 0x000D2EB6
		// (set) Token: 0x060035B2 RID: 13746 RVA: 0x000D4CC3 File Offset: 0x000D2EC3
		public override bool ShowParameterTypes
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowParameterTypes;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowParameterTypes = value;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x060035B3 RID: 13747 RVA: 0x000D4CD1 File Offset: 0x000D2ED1
		// (set) Token: 0x060035B4 RID: 13748 RVA: 0x000D4CDE File Offset: 0x000D2EDE
		public override bool ShowParameterNames
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowParameterNames;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowParameterNames = value;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x060035B5 RID: 13749 RVA: 0x000D4CEC File Offset: 0x000D2EEC
		// (set) Token: 0x060035B6 RID: 13750 RVA: 0x000D4CF9 File Offset: 0x000D2EF9
		public override bool ShowDeclaringTypes
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowDeclaringTypes;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowDeclaringTypes = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x060035B7 RID: 13751 RVA: 0x000D4D07 File Offset: 0x000D2F07
		// (set) Token: 0x060035B8 RID: 13752 RVA: 0x000D4D14 File Offset: 0x000D2F14
		public override bool ShowReturnTypes
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowReturnTypes;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowReturnTypes = value;
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x060035B9 RID: 13753 RVA: 0x000D4D22 File Offset: 0x000D2F22
		// (set) Token: 0x060035BA RID: 13754 RVA: 0x000D4D2F File Offset: 0x000D2F2F
		public override bool ShowNamespaces
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowNamespaces;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowNamespaces = value;
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x060035BB RID: 13755 RVA: 0x000D4D3D File Offset: 0x000D2F3D
		// (set) Token: 0x060035BC RID: 13756 RVA: 0x000D4D4A File Offset: 0x000D2F4A
		public override bool ShowIntrinsicTypeKeywords
		{
			get
			{
				return this.bookmarkDisplaySettings.ShowIntrinsicTypeKeywords;
			}
			set
			{
				this.bookmarkDisplaySettings.ShowIntrinsicTypeKeywords = value;
			}
		}

		// Token: 0x040014B2 RID: 5298
		private readonly IBookmarksVM bookmarksVM;

		// Token: 0x040014B3 RID: 5299
		private readonly BookmarkDisplaySettings bookmarkDisplaySettings;

		// Token: 0x040014B4 RID: 5300
		private readonly Lazy<BookmarksService> bookmarksService;

		// Token: 0x040014B5 RID: 5301
		private readonly Lazy<BookmarkLocationSerializerService> bookmarkLocationSerializerService;

		// Token: 0x040014B6 RID: 5302
		private readonly Lazy<ISettingsServiceFactory> settingsServiceFactory;

		// Token: 0x040014B7 RID: 5303
		private readonly IPickFilename pickFilename;

		// Token: 0x040014B8 RID: 5304
		private readonly IMessageBoxService messageBoxService;

		// Token: 0x040014B9 RID: 5305
		private readonly Lazy<BookmarkSerializerService> bookmarkSerializerService;

		// Token: 0x040014BA RID: 5306
		private readonly Lazy<TextViewBookmarkService> textViewBookmarkService;

		// Token: 0x040014BB RID: 5307
		private readonly Lazy<ReferenceNavigatorService> referenceNavigatorService;

		// Token: 0x040014BC RID: 5308
		private readonly Lazy<BookmarkNavigator> bookmarkNavigator;
	}
}
