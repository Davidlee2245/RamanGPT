using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Search;
using dnSpy.Contracts.Text;
using dnSpy.Properties;

namespace dnSpy.Search
{
	// Token: 0x02000220 RID: 544
	internal sealed class DocumentSearcher : IDocumentSearcher
	{
		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x0004E40E File Offset: 0x0004C60E
		// (set) Token: 0x060011C6 RID: 4550 RVA: 0x0004E420 File Offset: 0x0004C620
		public bool SyntaxHighlight
		{
			get
			{
				return this.filterSearcherOptions.Context.SyntaxHighlight;
			}
			set
			{
				this.filterSearcherOptions.Context.SyntaxHighlight = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x0004E433 File Offset: 0x0004C633
		// (set) Token: 0x060011C8 RID: 4552 RVA: 0x0004E445 File Offset: 0x0004C645
		public IDecompiler Decompiler
		{
			get
			{
				return this.filterSearcherOptions.Context.Decompiler;
			}
			set
			{
				SearchResultContext context = this.filterSearcherOptions.Context;
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				context.Decompiler = value;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0004E467 File Offset: 0x0004C667
		// (set) Token: 0x060011CA RID: 4554 RVA: 0x0004E46F File Offset: 0x0004C66F
		public bool TooManyResults { get; set; }

		// Token: 0x060011CB RID: 4555 RVA: 0x0004E478 File Offset: 0x0004C678
		public DocumentSearcher(DocumentSearcherOptions options, IDocumentTreeView documentTreeView, IDotNetImageService dotNetImageService, SearchResultContext searchResultContext)
		{
			if (options.Filter == null)
			{
				throw new ArgumentException("options.Filter is null", "options");
			}
			if (options.SearchComparer == null)
			{
				throw new ArgumentException("options.SearchComparer is null", "options");
			}
			this.options = options.Clone();
			this.cancellationTokenSource = new CancellationTokenSource();
			this.cancellationToken = this.cancellationTokenSource.Token;
			this.filterSearcherOptions = new FilterSearcherOptions
			{
				Dispatcher = Dispatcher.CurrentDispatcher,
				DocumentTreeView = documentTreeView,
				DotNetImageService = dotNetImageService,
				Filter = options.Filter,
				SearchComparer = options.SearchComparer,
				OnMatch = delegate(SearchResult r)
				{
					this.AddSearchResult(r);
				},
				Context = searchResultContext,
				CancellationToken = this.cancellationToken,
				SearchDecompiledData = options.SearchDecompiledData
			};
		}

		// Token: 0x14000058 RID: 88
		// (add) Token: 0x060011CC RID: 4556 RVA: 0x0004E568 File Offset: 0x0004C768
		// (remove) Token: 0x060011CD RID: 4557 RVA: 0x0004E5A0 File Offset: 0x0004C7A0
		public event EventHandler OnSearchCompleted;

		// Token: 0x14000059 RID: 89
		// (add) Token: 0x060011CE RID: 4558 RVA: 0x0004E5D8 File Offset: 0x0004C7D8
		// (remove) Token: 0x060011CF RID: 4559 RVA: 0x0004E610 File Offset: 0x0004C810
		public event EventHandler<SearchResultEventArgs> OnNewSearchResults;

		// Token: 0x060011D0 RID: 4560 RVA: 0x0004E645 File Offset: 0x0004C845
		public void Cancel()
		{
			if (!this.disposed)
			{
				this.cancellationTokenSource.Cancel();
			}
		}

		// Token: 0x060011D1 RID: 4561 RVA: 0x0004E65A File Offset: 0x0004C85A
		public void Start(IEnumerable<DsDocumentNode> files)
		{
			this.StartInternal(files.ToArray<DsDocumentNode>());
		}

		// Token: 0x060011D2 RID: 4562 RVA: 0x0004E668 File Offset: 0x0004C868
		public void Start(IEnumerable<SearchTypeInfo> typeInfos)
		{
			this.StartInternal(typeInfos.ToArray<SearchTypeInfo>());
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0004E678 File Offset: 0x0004C878
		private void StartInternal(object o)
		{
			if (this.hasStarted)
			{
				throw new InvalidOperationException();
			}
			this.hasStarted = true;
			Task.Factory.StartNew(new Action<object>(this.SearchNewThread), o, this.cancellationToken).ContinueWith(delegate(Task t)
			{
				AggregateException exception = t.Exception;
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060011D4 RID: 4564 RVA: 0x0004E6E7 File Offset: 0x0004C8E7
		// (set) Token: 0x060011D5 RID: 4565 RVA: 0x0004E6EF File Offset: 0x0004C8EF
		public ISearchResult SearchingResult { get; set; }

		// Token: 0x060011D6 RID: 4566 RVA: 0x0004E6F8 File Offset: 0x0004C8F8
		private void SearchNewThread(object o)
		{
			try
			{
				SearchResult searchMsg = SearchResult.CreateMessage(this.filterSearcherOptions.Context, dnSpy_Resources.Searching, BoxedTextColor.Text, true);
				this.SearchingResult = searchMsg;
				this.AddSearchResultNoCheck(searchMsg);
				ParallelOptions opts = new ParallelOptions
				{
					CancellationToken = this.cancellationToken,
					MaxDegreeOfParallelism = Environment.ProcessorCount
				};
				if (o is DsDocumentNode[])
				{
					Parallel.ForEach<DsDocumentNode>((DsDocumentNode[])o, opts, delegate(DsDocumentNode node)
					{
						this.cancellationToken.ThrowIfCancellationRequested();
						new FilterSearcher(this.filterSearcherOptions).SearchAssemblies(new DsDocumentNode[]
						{
							node
						});
					});
				}
				else
				{
					if (!(o is SearchTypeInfo[]))
					{
						throw new InvalidOperationException();
					}
					Parallel.ForEach<SearchTypeInfo>((SearchTypeInfo[])o, opts, delegate(SearchTypeInfo info)
					{
						this.cancellationToken.ThrowIfCancellationRequested();
						new FilterSearcher(this.filterSearcherOptions).SearchTypes(new SearchTypeInfo[]
						{
							info
						});
					});
				}
			}
			catch (AggregateException ex)
			{
				if (ex.InnerExceptions.Any((Exception a) => a is TooManyResultsException))
				{
					this.TooManyResults = true;
				}
				else
				{
					this.Cancel();
				}
			}
			catch (TooManyResultsException)
			{
				this.TooManyResults = true;
			}
			catch
			{
				this.Cancel();
			}
			finally
			{
				this.filterSearcherOptions.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.SearchCompleted));
			}
		}

		// Token: 0x060011D7 RID: 4567 RVA: 0x0004E83C File Offset: 0x0004CA3C
		private void SearchCompleted()
		{
			this.disposed = true;
			this.cancellationTokenSource.Cancel();
			this.cancellationTokenSource.Dispose();
			EventHandler onSearchCompleted = this.OnSearchCompleted;
			if (onSearchCompleted == null)
			{
				return;
			}
			onSearchCompleted(this, EventArgs.Empty);
		}

		// Token: 0x060011D8 RID: 4568 RVA: 0x0004E874 File Offset: 0x0004CA74
		private void AddSearchResult(SearchResult result)
		{
			this.cancellationToken.ThrowIfCancellationRequested();
			object obj = this.lockObj;
			lock (obj)
			{
				int num = this.totalResultsFound;
				this.totalResultsFound = num + 1;
				if (num >= this.options.MaxResults)
				{
					if (this.totalResultsFound == this.options.MaxResults + 1)
					{
						this.AddSearchResultNoCheck(SearchResult.CreateMessage(this.filterSearcherOptions.Context, string.Format(dnSpy_Resources.SearchAbortedMessage, this.options.MaxResults), BoxedTextColor.Error, true));
					}
					throw new TooManyResultsException();
				}
			}
			this.AddSearchResultNoCheck(result);
		}

		// Token: 0x060011D9 RID: 4569 RVA: 0x0004E930 File Offset: 0x0004CB30
		private void AddSearchResultNoCheck(SearchResult result)
		{
			object obj = this.lockObj;
			bool start;
			lock (obj)
			{
				this.newSearchResults.Add(result);
				start = (this.newSearchResults.Count == 1);
			}
			if (start)
			{
				this.filterSearcherOptions.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.EmptySearchResultsQueue));
			}
		}

		// Token: 0x060011DA RID: 4570 RVA: 0x0004E9A8 File Offset: 0x0004CBA8
		private void EmptySearchResultsQueue()
		{
			object obj = this.lockObj;
			ISearchResult[] results;
			lock (obj)
			{
				results = this.newSearchResults.ToArray();
				this.newSearchResults.Clear();
			}
			if (this.cancellationTokenSource.IsCancellationRequested)
			{
				return;
			}
			EventHandler<SearchResultEventArgs> onNewSearchResults = this.OnNewSearchResults;
			if (onNewSearchResults == null)
			{
				return;
			}
			onNewSearchResults(this, new SearchResultEventArgs(results));
		}

		// Token: 0x04000781 RID: 1921
		private const DispatcherPriority DISPATCHER_PRIO = DispatcherPriority.Background;

		// Token: 0x04000782 RID: 1922
		private readonly DocumentSearcherOptions options;

		// Token: 0x04000783 RID: 1923
		private readonly CancellationTokenSource cancellationTokenSource;

		// Token: 0x04000784 RID: 1924
		private readonly CancellationToken cancellationToken;

		// Token: 0x04000785 RID: 1925
		private readonly FilterSearcherOptions filterSearcherOptions;

		// Token: 0x04000789 RID: 1929
		private bool hasStarted;

		// Token: 0x0400078B RID: 1931
		private bool disposed;

		// Token: 0x0400078C RID: 1932
		private int totalResultsFound;

		// Token: 0x0400078D RID: 1933
		private readonly object lockObj = new object();

		// Token: 0x0400078E RID: 1934
		private readonly List<ISearchResult> newSearchResults = new List<ISearchResult>();
	}
}
