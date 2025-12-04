using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x0200066B RID: 1643
	internal sealed class OpenDocumentListVM : ViewModelBase, IDisposable
	{
		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x060031AC RID: 12716 RVA: 0x000C8168 File Offset: 0x000C6368
		public ICommand RemoveCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.Remove();
				}, (object a) => this.CanRemove);
			}
		}

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x000C8187 File Offset: 0x000C6387
		public ICommand CreateListCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.CreateList();
				}, (object a) => this.CanCreateList);
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x060031AE RID: 12718 RVA: 0x000C81A6 File Offset: 0x000C63A6
		public ObservableCollection<DocumentListVM> Collection
		{
			get
			{
				return this.documentListColl;
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060031AF RID: 12719 RVA: 0x000C81AE File Offset: 0x000C63AE
		public ICollectionView CollectionView
		{
			get
			{
				return this.collectionView;
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x060031B0 RID: 12720 RVA: 0x000C81B6 File Offset: 0x000C63B6
		public bool SyntaxHighlight { get; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x060031B1 RID: 12721 RVA: 0x000C81BE File Offset: 0x000C63BE
		// (set) Token: 0x060031B2 RID: 12722 RVA: 0x000C81C6 File Offset: 0x000C63C6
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
				}
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x060031B3 RID: 12723 RVA: 0x000C81E3 File Offset: 0x000C63E3
		// (set) Token: 0x060031B4 RID: 12724 RVA: 0x000C81EB File Offset: 0x000C63EB
		public DocumentListVM[] SelectedItems
		{
			get
			{
				return this.selectedItems;
			}
			set
			{
				this.selectedItems = (value ?? Array.Empty<DocumentListVM>());
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x000C81FD File Offset: 0x000C63FD
		// (set) Token: 0x060031B6 RID: 12726 RVA: 0x000C8205 File Offset: 0x000C6405
		public bool SearchingForDefaultLists
		{
			get
			{
				return this.searchingForDefaultLists;
			}
			set
			{
				if (this.searchingForDefaultLists != value)
				{
					this.searchingForDefaultLists = value;
					base.OnPropertyChanged("SearchingForDefaultLists");
					base.OnPropertyChanged("NotSearchingForDefaultLists");
				}
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060031B7 RID: 12727 RVA: 0x000C822D File Offset: 0x000C642D
		public bool NotSearchingForDefaultLists
		{
			get
			{
				return !this.SearchingForDefaultLists;
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060031B8 RID: 12728 RVA: 0x000C8238 File Offset: 0x000C6438
		// (set) Token: 0x060031B9 RID: 12729 RVA: 0x000C8240 File Offset: 0x000C6440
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
					this.Refilter();
				}
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060031BA RID: 12730 RVA: 0x000C8268 File Offset: 0x000C6468
		// (set) Token: 0x060031BB RID: 12731 RVA: 0x000C8270 File Offset: 0x000C6470
		public bool ShowSavedLists
		{
			get
			{
				return this.showSavedLists;
			}
			set
			{
				if (this.showSavedLists != value)
				{
					this.showSavedLists = value;
					base.OnPropertyChanged("ShowSavedLists");
					this.Refilter();
				}
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060031BC RID: 12732 RVA: 0x000C8293 File Offset: 0x000C6493
		public IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x000C829B File Offset: 0x000C649B
		public ITextElementProvider TextElementProvider { get; }

		// Token: 0x060031BE RID: 12734 RVA: 0x000C82A4 File Offset: 0x000C64A4
		public OpenDocumentListVM(bool syntaxHighlight, IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider, DocumentListService documentListService, Func<string, string> askUser)
		{
			this.SyntaxHighlight = syntaxHighlight;
			this.ClassificationFormatMap = classificationFormatMap;
			this.TextElementProvider = textElementProvider;
			this.documentListService = documentListService;
			this.askUser = askUser;
			this.documentListColl = new ObservableCollection<DocumentListVM>();
			this.collectionView = (ListCollectionView)CollectionViewSource.GetDefaultView(this.documentListColl);
			this.collectionView.CustomSort = new DocumentListVM_Comparer();
			this.selectedItems = Array.Empty<DocumentListVM>();
			this.removedDocumentLists = new HashSet<DocumentListVM>();
			this.addedDocumentLists = new List<DocumentListVM>();
			this.cancellationTokenSource = new CancellationTokenSource();
			this.cancellationToken = this.cancellationTokenSource.Token;
			this.searchingForDefaultLists = true;
			HashSet<string> hash = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (DocumentList documentList in documentListService.DocumentLists)
			{
				hash.Add(documentList.Name);
				this.documentListColl.Add(new DocumentListVM(this, documentList, true, true));
			}
			this.Refilter();
			Task.Factory.StartNew<DefaultDocumentList[]>(() => new DefaultDocumentListFinder(this.cancellationToken).Find(), this.cancellationToken).ContinueWith(delegate(Task<DefaultDocumentList[]> t)
			{
				AggregateException exception = t.Exception;
				this.SearchingForDefaultLists = false;
				if (!t.IsCanceled && !t.IsFaulted)
				{
					foreach (DefaultDocumentList defaultList in t.Result)
					{
						if (!hash.Contains(defaultList.Name))
						{
							DocumentList documentList2 = new DocumentList(defaultList);
							this.documentListColl.Add(new DocumentListVM(this, documentList2, false, false));
						}
					}
					this.Refilter();
				}
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
		}

		// Token: 0x060031BF RID: 12735 RVA: 0x000C83F0 File Offset: 0x000C65F0
		private void Refilter()
		{
			string text = (this.searchText ?? string.Empty).Trim().ToUpperInvariant();
			if (text == string.Empty && !this.ShowSavedLists)
			{
				this.CollectionView.Filter = null;
				return;
			}
			this.CollectionView.Filter = ((object o) => this.CalculateIsVisible((DocumentListVM)o, text));
		}

		// Token: 0x060031C0 RID: 12736 RVA: 0x000C8468 File Offset: 0x000C6668
		private bool CalculateIsVisible(DocumentListVM vm, string filterText)
		{
			if (string.IsNullOrEmpty(filterText) && !this.ShowSavedLists)
			{
				return true;
			}
			if (this.ShowSavedLists && !vm.IsUserList)
			{
				return false;
			}
			string name = vm.Name.ToUpperInvariant();
			foreach (string s in filterText.ToUpperInvariant().Split(OpenDocumentListVM.sep, StringSplitOptions.RemoveEmptyEntries))
			{
				if (!name.Contains(s))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x000C84D5 File Offset: 0x000C66D5
		public bool CanRemove
		{
			get
			{
				return this.SelectedItems.Length != 0;
			}
		}

		// Token: 0x060031C2 RID: 12738 RVA: 0x000C84E4 File Offset: 0x000C66E4
		public void Remove()
		{
			if (!this.CanRemove)
			{
				return;
			}
			foreach (DocumentListVM vm in this.SelectedItems.ToArray<DocumentListVM>())
			{
				if (vm.IsExistingList)
				{
					this.removedDocumentLists.Add(vm);
				}
				this.documentListColl.Remove(vm);
			}
		}

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x000C853A File Offset: 0x000C673A
		private bool CanCreateList
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060031C4 RID: 12740 RVA: 0x000C8540 File Offset: 0x000C6740
		private void CreateList()
		{
			if (!this.CanCreateList)
			{
				return;
			}
			string name = this.askUser(dnSpy_Resources.OpenList_AskForName);
			if (string.IsNullOrEmpty(name))
			{
				return;
			}
			DocumentListVM vm = new DocumentListVM(this, new DocumentList(name), false, true);
			this.addedDocumentLists.Add(vm);
			this.documentListColl.Add(vm);
		}

		// Token: 0x060031C5 RID: 12741 RVA: 0x000C8598 File Offset: 0x000C6798
		public void Save()
		{
			foreach (DocumentListVM removed in this.removedDocumentLists)
			{
				if (removed.IsExistingList && this.documentListService.SelectedDocumentList != removed.DocumentList)
				{
					this.documentListService.Remove(removed.DocumentList);
				}
			}
			foreach (DocumentListVM added in this.addedDocumentLists)
			{
				if (!this.removedDocumentLists.Contains(added))
				{
					this.documentListService.Add(added.DocumentList);
				}
			}
		}

		// Token: 0x060031C6 RID: 12742 RVA: 0x000C8670 File Offset: 0x000C6870
		public void Dispose()
		{
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			this.cancellationTokenSource.Cancel();
			this.cancellationTokenSource.Dispose();
		}

		// Token: 0x04001311 RID: 4881
		private readonly ObservableCollection<DocumentListVM> documentListColl;

		// Token: 0x04001312 RID: 4882
		private readonly ListCollectionView collectionView;

		// Token: 0x04001313 RID: 4883
		private object selectedItem;

		// Token: 0x04001314 RID: 4884
		private DocumentListVM[] selectedItems;

		// Token: 0x04001315 RID: 4885
		private bool searchingForDefaultLists;

		// Token: 0x04001316 RID: 4886
		private string searchText;

		// Token: 0x04001317 RID: 4887
		private bool showSavedLists;

		// Token: 0x04001318 RID: 4888
		private readonly DocumentListService documentListService;

		// Token: 0x04001319 RID: 4889
		private readonly HashSet<DocumentListVM> removedDocumentLists;

		// Token: 0x0400131A RID: 4890
		private readonly List<DocumentListVM> addedDocumentLists;

		// Token: 0x0400131B RID: 4891
		private readonly Func<string, string> askUser;

		// Token: 0x0400131C RID: 4892
		private readonly CancellationTokenSource cancellationTokenSource;

		// Token: 0x0400131D RID: 4893
		private readonly CancellationToken cancellationToken;

		// Token: 0x04001320 RID: 4896
		private static readonly char[] sep = new char[]
		{
			' '
		};

		// Token: 0x04001321 RID: 4897
		private bool disposed;
	}
}
