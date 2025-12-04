using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text.Classification;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000679 RID: 1657
	internal sealed class TabsVM : ViewModelBase
	{
		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x0600320D RID: 12813 RVA: 0x000C928E File Offset: 0x000C748E
		public ICommand SaveCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.Save();
				}, (object a) => this.CanSave);
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x0600320E RID: 12814 RVA: 0x000C92AD File Offset: 0x000C74AD
		public ICommand CloseTabCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.CloseTab();
				}, (object a) => this.CanCloseTab);
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x0600320F RID: 12815 RVA: 0x000C92CC File Offset: 0x000C74CC
		public ObservableCollection<TabVM> Collection
		{
			get
			{
				return this.tabsList;
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003210 RID: 12816 RVA: 0x000C92D4 File Offset: 0x000C74D4
		public ITabsVMSettings Settings { get; }

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003211 RID: 12817 RVA: 0x000C92DC File Offset: 0x000C74DC
		// (set) Token: 0x06003212 RID: 12818 RVA: 0x000C92E4 File Offset: 0x000C74E4
		public TabVM[] SelectedItems
		{
			get
			{
				return this.selectedItems;
			}
			set
			{
				this.selectedItems = (value ?? Array.Empty<TabVM>());
				this.InitializeSaveText();
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x06003213 RID: 12819 RVA: 0x000C92FC File Offset: 0x000C74FC
		// (set) Token: 0x06003214 RID: 12820 RVA: 0x000C9304 File Offset: 0x000C7504
		public object SelectedItem
		{
			get
			{
				return this.selectedItem;
			}
			set
			{
				if (this.selectedItem != value)
				{
					this.selectedItem = value;
					base.OnPropertyChanged("SelectedItem");
					this.InitializeSaveText();
				}
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x06003215 RID: 12821 RVA: 0x000C9327 File Offset: 0x000C7527
		// (set) Token: 0x06003216 RID: 12822 RVA: 0x000C932F File Offset: 0x000C752F
		public string SaveText
		{
			get
			{
				return this.saveText;
			}
			set
			{
				if (this.saveText != value)
				{
					this.saveText = value;
					base.OnPropertyChanged("SaveText");
				}
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003217 RID: 12823 RVA: 0x000C9351 File Offset: 0x000C7551
		public IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003218 RID: 12824 RVA: 0x000C9359 File Offset: 0x000C7559
		public ITextElementProvider TextElementProvider { get; }

		// Token: 0x06003219 RID: 12825 RVA: 0x000C9364 File Offset: 0x000C7564
		public TabsVM(IDocumentTabService documentTabService, ISaveService saveService, ITabsVMSettings tabsVMSettings, IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider)
		{
			this.documentTabService = documentTabService;
			this.saveService = saveService;
			this.ClassificationFormatMap = classificationFormatMap;
			this.TextElementProvider = textElementProvider;
			this.Settings = tabsVMSettings;
			this.tabsList = new ObservableCollection<TabVM>(from a in documentTabService.SortedTabs
			select new TabVM(this, a));
			this.SelectedItem = ((this.tabsList.Count == 0) ? null : this.tabsList[0]);
			this.InitializeSaveText();
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x000C93F4 File Offset: 0x000C75F4
		private void InitializeSaveText()
		{
			TabVM vm = (this.selectedItems.Length == 0) ? null : this.selectedItems[0];
			this.SaveText = this.saveService.GetMenuHeader((vm != null) ? vm.Tab : null);
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x0600321B RID: 12827 RVA: 0x000C9433 File Offset: 0x000C7633
		private bool CanSave
		{
			get
			{
				return this.SelectedItems.Length == 1 && this.saveService.CanSave(this.SelectedItems[0].Tab);
			}
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000C945A File Offset: 0x000C765A
		private void Save()
		{
			if (!this.CanSave)
			{
				return;
			}
			this.saveService.Save(this.SelectedItems[0].Tab);
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x0600321D RID: 12829 RVA: 0x000C947D File Offset: 0x000C767D
		private bool CanCloseTab
		{
			get
			{
				return this.SelectedItems.Length != 0;
			}
		}

		// Token: 0x0600321E RID: 12830 RVA: 0x000C948C File Offset: 0x000C768C
		private void CloseTab()
		{
			object oldSelItem = this.SelectedItem;
			bool resetSelItem = false;
			foreach (TabVM vm in this.SelectedItems.ToArray<TabVM>())
			{
				resetSelItem |= (oldSelItem == vm);
				if (this.lastActivated == vm)
				{
					this.lastActivated = null;
				}
				this.documentTabService.Close(vm.Tab);
				this.Collection.Remove(vm);
			}
			if (resetSelItem)
			{
				this.SelectedItem = ((this.tabsList.Count == 0) ? null : this.tabsList[0]);
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x000C951F File Offset: 0x000C771F
		public void Activate(TabVM vm)
		{
			if (vm == null)
			{
				return;
			}
			this.LastActivated = vm;
			this.documentTabService.SetFocus(vm.Tab);
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003220 RID: 12832 RVA: 0x000C953D File Offset: 0x000C773D
		// (set) Token: 0x06003221 RID: 12833 RVA: 0x000C9545 File Offset: 0x000C7745
		public TabVM LastActivated
		{
			get
			{
				return this.lastActivated;
			}
			set
			{
				this.lastActivated = value;
			}
		}

		// Token: 0x04001342 RID: 4930
		private readonly IDocumentTabService documentTabService;

		// Token: 0x04001343 RID: 4931
		private readonly ObservableCollection<TabVM> tabsList;

		// Token: 0x04001344 RID: 4932
		private readonly ISaveService saveService;

		// Token: 0x04001345 RID: 4933
		private TabVM[] selectedItems = Array.Empty<TabVM>();

		// Token: 0x04001346 RID: 4934
		private object selectedItem;

		// Token: 0x04001347 RID: 4935
		private string saveText;

		// Token: 0x0400134A RID: 4938
		private TabVM lastActivated;
	}
}
