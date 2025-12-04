using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Threading;
using dnSpy.Contracts.ETW;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Utilities;
using dnSpy.Properties;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Documents.Tabs.Dialogs
{
	// Token: 0x02000673 RID: 1651
	internal sealed class OpenFromGACVM : ViewModelBase, IGACFileReceiver, IDisposable
	{
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x000C8AFC File Offset: 0x000C6CFC
		public ObservableCollection<GACFileVM> Collection
		{
			get
			{
				return this.gacFileList;
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060031E2 RID: 12770 RVA: 0x000C8B04 File Offset: 0x000C6D04
		public ICollectionView CollectionView
		{
			get
			{
				return this.collectionView;
			}
		}

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x060031E3 RID: 12771 RVA: 0x000C8B0C File Offset: 0x000C6D0C
		public bool SyntaxHighlight { get; }

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x060031E4 RID: 12772 RVA: 0x000C8B14 File Offset: 0x000C6D14
		public IClassificationFormatMap ClassificationFormatMap { get; }

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x000C8B1C File Offset: 0x000C6D1C
		public ITextElementProvider TextElementProvider { get; }

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x000C8B24 File Offset: 0x000C6D24
		public string OpenGAC_Search_ToolTip
		{
			get
			{
				return ToolTipHelper.AddKeyboardShortcut(dnSpy_Resources.OpenGAC_Search_ToolTip, dnSpy_Resources.ShortCutKeyCtrlF);
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000C8B35 File Offset: 0x000C6D35
		// (set) Token: 0x060031E8 RID: 12776 RVA: 0x000C8B3D File Offset: 0x000C6D3D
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

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x000C8B5A File Offset: 0x000C6D5A
		// (set) Token: 0x060031EA RID: 12778 RVA: 0x000C8B62 File Offset: 0x000C6D62
		public bool SearchingGAC
		{
			get
			{
				return this.searchingGAC;
			}
			set
			{
				if (this.searchingGAC != value)
				{
					this.searchingGAC = value;
					base.OnPropertyChanged("SearchingGAC");
					base.OnPropertyChanged("NotSearchingGAC");
				}
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x000C8B8A File Offset: 0x000C6D8A
		public bool NotSearchingGAC
		{
			get
			{
				return !this.SearchingGAC;
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000C8B95 File Offset: 0x000C6D95
		// (set) Token: 0x060031ED RID: 12781 RVA: 0x000C8B9D File Offset: 0x000C6D9D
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

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x060031EE RID: 12782 RVA: 0x000C8BC5 File Offset: 0x000C6DC5
		// (set) Token: 0x060031EF RID: 12783 RVA: 0x000C8BCD File Offset: 0x000C6DCD
		public bool ShowDuplicates
		{
			get
			{
				return this.showDuplicates;
			}
			set
			{
				if (this.showDuplicates != value)
				{
					this.showDuplicates = value;
					base.OnPropertyChanged("ShowDuplicates");
					this.Refilter();
				}
			}
		}

		// Token: 0x060031F0 RID: 12784 RVA: 0x000C8BF0 File Offset: 0x000C6DF0
		public OpenFromGACVM(bool syntaxHighlight, IClassificationFormatMap classificationFormatMap, ITextElementProvider textElementProvider)
		{
			this.SyntaxHighlight = syntaxHighlight;
			this.ClassificationFormatMap = classificationFormatMap;
			this.TextElementProvider = textElementProvider;
			this.gacFileList = new ObservableCollection<GACFileVM>();
			this.collectionView = (ListCollectionView)CollectionViewSource.GetDefaultView(this.gacFileList);
			this.collectionView.CustomSort = new GACFileVM_Comparer();
			this.cancellationTokenSource = new CancellationTokenSource();
			this.cancellationToken = this.cancellationTokenSource.Token;
			this.searchingGAC = true;
			this.uniqueFiles = new HashSet<GACFileVM>(new GACFileVM_EqualityComparer());
			Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
			DnSpyEventSource.Log.OpenFromGACStart();
			Task.Factory.StartNew(delegate()
			{
				new GACFileFinder(this, dispatcher, this.cancellationToken).Find();
			}, this.cancellationToken).ContinueWith(delegate(Task t)
			{
				DnSpyEventSource.Log.OpenFromGACStop();
				AggregateException exception = t.Exception;
				this.SearchingGAC = false;
				this.Refilter();
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x000C8CD8 File Offset: 0x000C6ED8
		public string FilesShownInfo
		{
			get
			{
				if (this.collectionView.Count == this.gacFileList.Count)
				{
					return string.Empty;
				}
				return string.Format(dnSpy_Resources.OpenGAC_ShowFiles, this.collectionView.Count, this.gacFileList.Count);
			}
		}

		// Token: 0x060031F2 RID: 12786 RVA: 0x000C8D2D File Offset: 0x000C6F2D
		private void RefreshCounters()
		{
			base.OnPropertyChanged("FilesShownInfo");
		}

		// Token: 0x060031F3 RID: 12787 RVA: 0x000C8D3C File Offset: 0x000C6F3C
		public void AddFiles(IEnumerable<GacFileInfo> files)
		{
			foreach (GacFileInfo file in files)
			{
				GACFileVM vm = new GACFileVM(this, file);
				vm.IsDuplicate = this.uniqueFiles.Contains(vm);
				this.uniqueFiles.Add(vm);
				this.Collection.Add(vm);
			}
			this.RefreshCounters();
		}

		// Token: 0x060031F4 RID: 12788 RVA: 0x000C8DB8 File Offset: 0x000C6FB8
		private void Refilter()
		{
			string text = (this.searchText ?? string.Empty).Trim().ToUpperInvariant();
			if (text == string.Empty && this.ShowDuplicates)
			{
				this.CollectionView.Filter = null;
			}
			else
			{
				this.CollectionView.Filter = ((object o) => this.CalculateIsVisible((GACFileVM)o, text));
			}
			this.RefreshCounters();
		}

		// Token: 0x060031F5 RID: 12789 RVA: 0x000C8E38 File Offset: 0x000C7038
		private bool CalculateIsVisible(GACFileVM vm, string filterText)
		{
			if (!this.ShowDuplicates && vm.IsDuplicate)
			{
				return false;
			}
			if (string.IsNullOrEmpty(filterText))
			{
				return true;
			}
			string name = vm.Name.ToUpperInvariant();
			string version = vm.VersionString.ToUpperInvariant();
			foreach (string s in filterText.ToUpperInvariant().Split(OpenFromGACVM.sep, StringSplitOptions.RemoveEmptyEntries))
			{
				if (!name.Contains(s) && !version.Contains(s))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060031F6 RID: 12790 RVA: 0x000C8EB5 File Offset: 0x000C70B5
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

		// Token: 0x04001332 RID: 4914
		private readonly ObservableCollection<GACFileVM> gacFileList;

		// Token: 0x04001333 RID: 4915
		private readonly ListCollectionView collectionView;

		// Token: 0x04001334 RID: 4916
		private object selectedItem;

		// Token: 0x04001335 RID: 4917
		private bool searchingGAC;

		// Token: 0x04001336 RID: 4918
		private string searchText;

		// Token: 0x04001337 RID: 4919
		private bool showDuplicates;

		// Token: 0x04001338 RID: 4920
		private readonly CancellationTokenSource cancellationTokenSource;

		// Token: 0x04001339 RID: 4921
		private readonly CancellationToken cancellationToken;

		// Token: 0x0400133A RID: 4922
		private readonly HashSet<GACFileVM> uniqueFiles;

		// Token: 0x0400133B RID: 4923
		private static readonly char[] sep = new char[]
		{
			' '
		};

		// Token: 0x0400133C RID: 4924
		private bool disposed;
	}
}
