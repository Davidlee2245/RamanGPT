using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.TreeView;
using dnSpy.Contracts.ETW;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Tabs;
using dnSpy.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005DD RID: 1501
	internal sealed class TabContentImpl : ViewModelBase, ITabContent, IDocumentTab, IFocusable
	{
		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x06002E5A RID: 11866 RVA: 0x000BBB6C File Offset: 0x000B9D6C
		public IDocumentTabService DocumentTabService
		{
			get
			{
				return this.documentTabService;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000BBB74 File Offset: 0x000B9D74
		public bool IsActiveTab
		{
			get
			{
				return this.DocumentTabService.ActiveTab == this;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x06002E5C RID: 11868 RVA: 0x000BBB84 File Offset: 0x000B9D84
		// (set) Token: 0x06002E5D RID: 11869 RVA: 0x000BBB94 File Offset: 0x000B9D94
		public DocumentTabContent Content
		{
			get
			{
				return this.tabHistory.Current;
			}
			private set
			{
				bool saveCurrent = !(this.tabHistory.Current is NullDocumentTabContent);
				this.tabHistory.SetCurrent(value, saveCurrent);
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x06002E5E RID: 11870 RVA: 0x000BBBC5 File Offset: 0x000B9DC5
		// (set) Token: 0x06002E5F RID: 11871 RVA: 0x000BBBD0 File Offset: 0x000B9DD0
		public DocumentTabUIContext UIContext
		{
			get
			{
				return this.uiContext;
			}
			private set
			{
				this.uiContextVersion++;
				DocumentTabUIContext newValue = value;
				if (newValue == null)
				{
					newValue = new NullDocumentTabUIContext();
				}
				if (this.uiContext != newValue)
				{
					this.uiContext.OnHide();
					this.elementZoomer.InstallZoom(newValue, newValue.ZoomElement);
					newValue.OnShow();
					this.uiContext = newValue;
					this.UIObject = this.uiContext.UIObject;
				}
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x06002E60 RID: 11872 RVA: 0x000BBC3A File Offset: 0x000B9E3A
		// (set) Token: 0x06002E61 RID: 11873 RVA: 0x000BBC42 File Offset: 0x000B9E42
		public string Title
		{
			get
			{
				return this.title;
			}
			set
			{
				if (this.title != value)
				{
					this.title = value;
					base.OnPropertyChanged("Title");
				}
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x000BBC64 File Offset: 0x000B9E64
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x000BBC6C File Offset: 0x000B9E6C
		public object ToolTip
		{
			get
			{
				return this.toolTip;
			}
			set
			{
				if (!object.Equals(this.toolTip, value))
				{
					this.toolTip = value;
					base.OnPropertyChanged("ToolTip");
				}
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x000BBC8E File Offset: 0x000B9E8E
		// (set) Token: 0x06002E65 RID: 11877 RVA: 0x000BBC96 File Offset: 0x000B9E96
		public object UIObject
		{
			get
			{
				return this.uiObject;
			}
			set
			{
				if (this.uiObject != value)
				{
					this.uiObject = value;
					base.OnPropertyChanged("UIObject");
				}
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x000BBCB3 File Offset: 0x000B9EB3
		IInputElement ITabContent.FocusedElement
		{
			get
			{
				DocumentTabUIContext uicontext = this.UIContext;
				if (uicontext == null)
				{
					return null;
				}
				return uicontext.FocusedElement;
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000BBCC6 File Offset: 0x000B9EC6
		bool IFocusable.CanFocus
		{
			get
			{
				IFocusable focusable = this.UIContext as IFocusable;
				return focusable != null && focusable.CanFocus;
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000BBCE0 File Offset: 0x000B9EE0
		void IFocusable.Focus()
		{
			IFocusable focusable = this.UIContext as IFocusable;
			if (focusable != null)
			{
				focusable.Focus();
			}
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000BBD04 File Offset: 0x000B9F04
		public TabContentImpl(DocumentTabService documentTabService, IDocumentTabUIContextLocator documentTabUIContextLocator, Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>[] referenceDocumentTabContentProviders, Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>[] defaultDocumentTabContentProviders, Lazy<IReferenceHandler, IReferenceHandlerMetadata>[] referenceHandlers)
		{
			this.elementZoomer = new TabElementZoomer();
			this.tabHistory = new TabHistory();
			this.tabHistory.SetCurrent(new NullDocumentTabContent(), false);
			this.documentTabService = documentTabService;
			this.documentTabUIContextLocator = documentTabUIContextLocator;
			this.referenceDocumentTabContentProviders = referenceDocumentTabContentProviders;
			this.defaultDocumentTabContentProviders = defaultDocumentTabContentProviders;
			this.referenceHandlers = referenceHandlers;
			this.uiContext = new NullDocumentTabUIContext();
			this.uiObject = this.uiContext.UIObject;
		}

		// Token: 0x06002E6A RID: 11882 RVA: 0x000BBD80 File Offset: 0x000B9F80
		void ITabContent.OnVisibilityChanged(TabContentVisibilityEvent visEvent)
		{
			if (visEvent == TabContentVisibilityEvent.Removed)
			{
				this.CancelAsyncWorker();
				this.elementZoomer.Dispose();
				IDisposable id = this.documentTabUIContextLocator as IDisposable;
				if (id != null)
				{
					id.Dispose();
				}
				this.documentTabService.OnRemoved(this);
				this.tabHistory.Dispose();
				this.removed = true;
			}
		}

		// Token: 0x06002E6B RID: 11883 RVA: 0x000BBDD8 File Offset: 0x000B9FD8
		private bool NotifyReferenceHandlers(object @ref, DocumentTabContent sourceContent, Action<ShowTabContentEventArgs> onShown)
		{
			TabContentImpl.ReferenceHandlerContext context = new TabContentImpl.ReferenceHandlerContext(@ref, this.Content, sourceContent);
			Lazy<IReferenceHandler, IReferenceHandlerMetadata>[] array = this.referenceHandlers;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].Value.OnFollowReference(context))
				{
					if (onShown != null)
					{
						onShown(new ShowTabContentEventArgs(ShowTabContentResult.ReferenceHandler, this));
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002E6C RID: 11884 RVA: 0x000BBE2B File Offset: 0x000BA02B
		public void FollowReference(object @ref, DocumentTabContent sourceContent, Action<ShowTabContentEventArgs> onShown)
		{
			if (this.removed)
			{
				if (onShown != null)
				{
					onShown(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
				}
				return;
			}
			if (this.NotifyReferenceHandlers(@ref, this.Content, onShown))
			{
				return;
			}
			this.FollowReferenceCore(@ref, sourceContent, onShown);
		}

		// Token: 0x06002E6D RID: 11885 RVA: 0x000BBE60 File Offset: 0x000BA060
		private void FollowReferenceCore(object @ref, DocumentTabContent sourceContent, Action<ShowTabContentEventArgs> onShown)
		{
			DocumentTabReferenceResult result = this.TryCreateContentFromReference(@ref, sourceContent);
			if (result != null)
			{
				this.Show(result.DocumentTabContent, result.UIState, delegate(ShowTabContentEventArgs e)
				{
					Action<ShowTabContentEventArgs> onShown3 = onShown;
					if (onShown3 != null)
					{
						onShown3(e);
					}
					Action<ShowTabContentEventArgs> onShownHandler = result.OnShownHandler;
					if (onShownHandler == null)
					{
						return;
					}
					onShownHandler(e);
				});
				return;
			}
			DocumentTabContent defaultContent = this.TryCreateDefaultContent();
			if (defaultContent != null)
			{
				this.Show(defaultContent, null, delegate(ShowTabContentEventArgs e)
				{
					Action<ShowTabContentEventArgs> onShown3 = onShown;
					if (onShown3 == null)
					{
						return;
					}
					onShown3(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
				});
				return;
			}
			Action<ShowTabContentEventArgs> onShown2 = onShown;
			if (onShown2 == null)
			{
				return;
			}
			onShown2(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
		}

		// Token: 0x06002E6E RID: 11886 RVA: 0x000BBEF8 File Offset: 0x000BA0F8
		public void FollowReferenceNewTab(object @ref, Action<ShowTabContentEventArgs> onShown)
		{
			if (this.removed)
			{
				if (onShown != null)
				{
					onShown(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
				}
				return;
			}
			if (this.NotifyReferenceHandlers(@ref, this.Content, onShown))
			{
				return;
			}
			TabContentImpl tab = (TabContentImpl)this.DocumentTabService.OpenEmptyTab();
			tab.FollowReferenceCore(@ref, this.Content, onShown);
			this.DocumentTabService.SetFocus(tab);
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x000BBF5A File Offset: 0x000BA15A
		public void FollowReference(object @ref, bool newTab, Action<ShowTabContentEventArgs> onShown)
		{
			if (this.removed)
			{
				if (onShown != null)
				{
					onShown(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
				}
				return;
			}
			if (newTab)
			{
				this.FollowReferenceNewTab(@ref, onShown);
				return;
			}
			this.FollowReference(@ref, this.Content, onShown);
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x000BBF90 File Offset: 0x000BA190
		private DocumentTabReferenceResult TryCreateContentFromReference(object @ref, DocumentTabContent sourceContent)
		{
			Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>[] array = this.referenceDocumentTabContentProviders;
			for (int i = 0; i < array.Length; i++)
			{
				DocumentTabReferenceResult c = array[i].Value.Create(this.DocumentTabService, sourceContent, @ref);
				if (c != null)
				{
					return c;
				}
			}
			return null;
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x000BBFD0 File Offset: 0x000BA1D0
		private DocumentTabContent TryCreateDefaultContent()
		{
			Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>[] array = this.defaultDocumentTabContentProviders;
			for (int i = 0; i < array.Length; i++)
			{
				DocumentTabContent c = array[i].Value.Create(this.DocumentTabService);
				if (c != null)
				{
					return c;
				}
			}
			return null;
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x000BC00C File Offset: 0x000BA20C
		public void Show(DocumentTabContent tabContent, object uiState, Action<ShowTabContentEventArgs> onShown)
		{
			if (this.removed)
			{
				if (onShown != null)
				{
					onShown(new ShowTabContentEventArgs(ShowTabContentResult.Failed, this));
				}
				return;
			}
			if (tabContent == null)
			{
				throw new ArgumentNullException("tabContent");
			}
			this.HideCurrentContent();
			this.Content = tabContent;
			this.ShowInternal(tabContent, uiState, onShown, false);
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x000BC04C File Offset: 0x000BA24C
		private void HideCurrentContent()
		{
			this.CancelAsyncWorker();
			DocumentTabContent content = this.Content;
			if (content == null)
			{
				return;
			}
			content.OnHide();
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x000BC064 File Offset: 0x000BA264
		private void ShowInternal(DocumentTabContent tabContent, object uiState, Action<ShowTabContentEventArgs> onShownHandler, bool isRefresh)
		{
			this.UIContext = tabContent.CreateUIContext(this.documentTabUIContextLocator);
			DocumentTabUIContext cachedUIContext = this.UIContext;
			cachedUIContext.DocumentTab = this;
			tabContent.DocumentTab = this;
			this.UpdateTitleAndToolTip();
			DnSpyEventSource.Log.ShowDocumentTabContentStart();
			TabContentImpl.ShowContext showCtx = new TabContentImpl.ShowContext(cachedUIContext, isRefresh);
			tabContent.OnShow(showCtx);
			bool asyncShow = false;
			AsyncDocumentTabContent asyncTabContent = tabContent as AsyncDocumentTabContent;
			if (asyncTabContent != null)
			{
				if (asyncTabContent.NeedAsyncWork(showCtx))
				{
					asyncShow = true;
					TabContentImpl.AsyncWorkerContext ctx = new TabContentImpl.AsyncWorkerContext();
					this.asyncWorkerContext = ctx;
					TabContentImpl.AsyncShowContext asyncShowCtx = new TabContentImpl.AsyncShowContext(showCtx, ctx);
					Task.Run(() => asyncTabContent.CreateContentAsync(asyncShowCtx), ctx.CancellationToken).ContinueWith(delegate(Task t)
					{
						bool canShowAsyncOutput = ctx == this.asyncWorkerContext && cachedUIContext.DocumentTab == this && this.UIContext == cachedUIContext;
						if (this.asyncWorkerContext == ctx)
						{
							this.asyncWorkerContext = null;
						}
						ctx.Dispose();
						asyncTabContent.OnShowAsync(showCtx, new AsyncShowResult(t, canShowAsyncOutput));
						bool success = !t.IsFaulted && !t.IsCanceled;
						this.OnShown(uiState, onShownHandler, showCtx, success ? ShowTabContentResult.ShowedContent : ShowTabContentResult.Failed);
					}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
				}
				else
				{
					asyncTabContent.OnShowAsync(showCtx, new AsyncShowResult());
				}
			}
			if (!asyncShow)
			{
				this.OnShown(uiState, onShownHandler, showCtx, ShowTabContentResult.ShowedContent);
			}
			this.documentTabService.OnNewTabContentShown(this);
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x000BC1C1 File Offset: 0x000BA3C1
		public bool IsAsyncExecInProgress
		{
			get
			{
				return this.asyncWorkerContext != null;
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x000BC1CC File Offset: 0x000BA3CC
		public void AsyncExec(Action<CancellationTokenSource> preExec, Action asyncAction, Action<IAsyncShowResult> postExec)
		{
			this.CancelAsyncWorker();
			TabContentImpl.AsyncWorkerContext ctx = new TabContentImpl.AsyncWorkerContext();
			this.asyncWorkerContext = ctx;
			preExec(ctx.CancellationTokenSource);
			Task.Factory.StartNew(delegate()
			{
				asyncAction();
			}, ctx.CancellationToken).ContinueWith(delegate(Task t)
			{
				if (this.asyncWorkerContext == ctx)
				{
					this.asyncWorkerContext = null;
				}
				ctx.Dispose();
				postExec(new AsyncShowResult(t, false));
			}, CancellationToken.None, TaskContinuationOptions.None, TaskScheduler.FromCurrentSynchronizationContext());
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x000BC260 File Offset: 0x000BA460
		private void CancelAsyncWorker()
		{
			if (this.asyncWorkerContext == null)
			{
				return;
			}
			this.asyncWorkerContext.Cancel();
			this.asyncWorkerContext = null;
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x000BC280 File Offset: 0x000BA480
		private void OnShown(object uiState, Action<ShowTabContentEventArgs> onShownHandler, IShowContext showCtx, ShowTabContentResult result)
		{
			if (uiState != null)
			{
				this.RestoreUIState(uiState);
			}
			if (onShownHandler != null || showCtx.OnShown != null)
			{
				ShowTabContentEventArgs e = new ShowTabContentEventArgs(result, this);
				if (onShownHandler != null)
				{
					onShownHandler(e);
				}
				Action<ShowTabContentEventArgs> onShown = showCtx.OnShown;
				if (onShown != null)
				{
					onShown(e);
				}
			}
			DnSpyEventSource.Log.ShowDocumentTabContentStop();
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x000BC2D4 File Offset: 0x000BA4D4
		private void RestoreUIState(object uiState)
		{
			if (uiState == null)
			{
				return;
			}
			this.UIContext.RestoreUIState(uiState);
			UIElement uiel = (this.UIContext.FocusedElement as UIElement) ?? (this.UIContext.UIObject as UIElement);
			if (uiel == null || uiel.IsVisible)
			{
				return;
			}
			int uiContextVersionTmp = this.uiContextVersion;
			new TabContentImpl.OnVisibleHelper(uiel, delegate()
			{
				if (uiContextVersionTmp == this.uiContextVersion)
				{
					this.UIContext.RestoreUIState(uiState);
				}
			});
		}

		// Token: 0x06002E7A RID: 11898 RVA: 0x000BC35F File Offset: 0x000BA55F
		internal void UpdateTitleAndToolTip()
		{
			this.Title = this.Content.Title;
			this.ToolTip = this.Content.ToolTip;
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06002E7B RID: 11899 RVA: 0x000BC383 File Offset: 0x000BA583
		public bool CanNavigateBackward
		{
			get
			{
				return !this.removed && this.tabHistory.CanNavigateBackward;
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x000BC39A File Offset: 0x000BA59A
		public bool CanNavigateForward
		{
			get
			{
				return !this.removed && this.tabHistory.CanNavigateForward;
			}
		}

		// Token: 0x06002E7D RID: 11901 RVA: 0x000BC3B4 File Offset: 0x000BA5B4
		public void NavigateBackward()
		{
			if (!this.CanNavigateBackward)
			{
				return;
			}
			this.HideCurrentContent();
			object uiState = this.tabHistory.NavigateBackward();
			this.ShowInternal(this.tabHistory.Current, uiState, null, false);
		}

		// Token: 0x06002E7E RID: 11902 RVA: 0x000BC3F0 File Offset: 0x000BA5F0
		public void NavigateForward()
		{
			if (!this.CanNavigateForward)
			{
				return;
			}
			this.HideCurrentContent();
			object uiState = this.tabHistory.NavigateForward();
			this.ShowInternal(this.tabHistory.Current, uiState, null, false);
		}

		// Token: 0x06002E7F RID: 11903 RVA: 0x000BC42C File Offset: 0x000BA62C
		public void Refresh()
		{
			if (this.removed)
			{
				return;
			}
			this.HideCurrentContent();
			this.ShowInternal(this.Content, this.UIContext.CreateUIState(), null, true);
		}

		// Token: 0x06002E80 RID: 11904 RVA: 0x000BC456 File Offset: 0x000BA656
		public void TrySetFocus()
		{
			if (this.removed)
			{
				return;
			}
			if (this.IsActiveTab)
			{
				this.DocumentTabService.SetFocus(this);
			}
		}

		// Token: 0x06002E81 RID: 11905 RVA: 0x000BC475 File Offset: 0x000BA675
		public void Close()
		{
			this.DocumentTabService.Close(this);
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x000BC483 File Offset: 0x000BA683
		public void OnSelected()
		{
			this.Content.OnSelected();
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x000BC490 File Offset: 0x000BA690
		public void OnUnselected()
		{
			this.Content.OnUnselected();
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x000BC49D File Offset: 0x000BA69D
		internal void OnTabsLoaded()
		{
			this.OnSelected();
		}

		// Token: 0x06002E85 RID: 11909 RVA: 0x000BC4A8 File Offset: 0x000BA6A8
		public void DeserializeUI(ISettingsSection tabContentUI)
		{
			double? zoom = tabContentUI.Attribute<double?>("zoom");
			this.elementZoomer.ZoomValue = (zoom ?? 1.0);
		}

		// Token: 0x06002E86 RID: 11910 RVA: 0x000BC4E9 File Offset: 0x000BA6E9
		public void SerializeUI(ISettingsSection tabContentUI)
		{
			tabContentUI.Attribute<double>("zoom", this.elementZoomer.ZoomValue);
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x000BC504 File Offset: 0x000BA704
		public void OnNodesRemoved(HashSet<DsDocumentNode> removedDocuments, Func<DocumentTabContent> createEmptyContent)
		{
			this.tabHistory.RemoveFromBackwardList((DocumentTabContent a) => this.CheckRemove(a, removedDocuments));
			this.tabHistory.RemoveFromForwardList((DocumentTabContent a) => this.CheckRemove(a, removedDocuments));
			if (this.CheckRemove(this.tabHistory.Current, removedDocuments))
			{
				this.tabHistory.OverwriteCurrent(createEmptyContent());
				this.Refresh();
			}
		}

		// Token: 0x06002E88 RID: 11912 RVA: 0x000BC584 File Offset: 0x000BA784
		private bool CheckRemove(DocumentTabContent content, HashSet<DsDocumentNode> removedDocuments)
		{
			return content.Nodes.Any((DocumentTreeNodeData a) => removedDocuments.Contains(a.GetDocumentNode()));
		}

		// Token: 0x040011C6 RID: 4550
		private readonly TabHistory tabHistory;

		// Token: 0x040011C7 RID: 4551
		private readonly DocumentTabService documentTabService;

		// Token: 0x040011C8 RID: 4552
		private DocumentTabUIContext uiContext;

		// Token: 0x040011C9 RID: 4553
		private int uiContextVersion;

		// Token: 0x040011CA RID: 4554
		private string title;

		// Token: 0x040011CB RID: 4555
		private object toolTip;

		// Token: 0x040011CC RID: 4556
		private object uiObject;

		// Token: 0x040011CD RID: 4557
		private readonly IDocumentTabUIContextLocator documentTabUIContextLocator;

		// Token: 0x040011CE RID: 4558
		private readonly Lazy<IReferenceDocumentTabContentProvider, IReferenceDocumentTabContentProviderMetadata>[] referenceDocumentTabContentProviders;

		// Token: 0x040011CF RID: 4559
		private readonly Lazy<IDefaultDocumentTabContentProvider, IDefaultDocumentTabContentProviderMetadata>[] defaultDocumentTabContentProviders;

		// Token: 0x040011D0 RID: 4560
		private readonly Lazy<IReferenceHandler, IReferenceHandlerMetadata>[] referenceHandlers;

		// Token: 0x040011D1 RID: 4561
		private readonly TabElementZoomer elementZoomer;

		// Token: 0x040011D2 RID: 4562
		private bool removed;

		// Token: 0x040011D3 RID: 4563
		private TabContentImpl.AsyncWorkerContext asyncWorkerContext;

		// Token: 0x040011D4 RID: 4564
		private const string ZOOM_ATTR = "zoom";

		// Token: 0x02000B90 RID: 2960
		private sealed class ReferenceHandlerContext : IReferenceHandlerContext
		{
			// Token: 0x17001292 RID: 4754
			// (get) Token: 0x060048DD RID: 18653 RVA: 0x0010B897 File Offset: 0x00109A97
			public object Reference { get; }

			// Token: 0x17001293 RID: 4755
			// (get) Token: 0x060048DE RID: 18654 RVA: 0x0010B89F File Offset: 0x00109A9F
			public DocumentTabContent Content { get; }

			// Token: 0x17001294 RID: 4756
			// (get) Token: 0x060048DF RID: 18655 RVA: 0x0010B8A7 File Offset: 0x00109AA7
			public DocumentTabContent SourceContent { get; }

			// Token: 0x060048E0 RID: 18656 RVA: 0x0010B8AF File Offset: 0x00109AAF
			public ReferenceHandlerContext(object @ref, DocumentTabContent content, DocumentTabContent sourceContent)
			{
				this.Reference = @ref;
				this.Content = content;
				this.SourceContent = sourceContent;
			}
		}

		// Token: 0x02000B91 RID: 2961
		private sealed class ShowContext : IShowContext
		{
			// Token: 0x17001295 RID: 4757
			// (get) Token: 0x060048E1 RID: 18657 RVA: 0x0010B8CC File Offset: 0x00109ACC
			public DocumentTabUIContext UIContext { get; }

			// Token: 0x17001296 RID: 4758
			// (get) Token: 0x060048E2 RID: 18658 RVA: 0x0010B8D4 File Offset: 0x00109AD4
			public bool IsRefresh { get; }

			// Token: 0x17001297 RID: 4759
			// (get) Token: 0x060048E3 RID: 18659 RVA: 0x0010B8DC File Offset: 0x00109ADC
			// (set) Token: 0x060048E4 RID: 18660 RVA: 0x0010B8E4 File Offset: 0x00109AE4
			public object Tag { get; set; }

			// Token: 0x17001298 RID: 4760
			// (get) Token: 0x060048E5 RID: 18661 RVA: 0x0010B8ED File Offset: 0x00109AED
			// (set) Token: 0x060048E6 RID: 18662 RVA: 0x0010B8F5 File Offset: 0x00109AF5
			public Action<ShowTabContentEventArgs> OnShown { get; set; }

			// Token: 0x060048E7 RID: 18663 RVA: 0x0010B8FE File Offset: 0x00109AFE
			public ShowContext(DocumentTabUIContext uiCtx, bool isRefresh)
			{
				this.UIContext = uiCtx;
				this.IsRefresh = isRefresh;
			}
		}

		// Token: 0x02000B92 RID: 2962
		private sealed class AsyncShowContext : IAsyncShowContext, IShowContext
		{
			// Token: 0x17001299 RID: 4761
			// (get) Token: 0x060048E8 RID: 18664 RVA: 0x0010B914 File Offset: 0x00109B14
			public DocumentTabUIContext UIContext
			{
				get
				{
					return this.showContext.UIContext;
				}
			}

			// Token: 0x1700129A RID: 4762
			// (get) Token: 0x060048E9 RID: 18665 RVA: 0x0010B921 File Offset: 0x00109B21
			public bool IsRefresh
			{
				get
				{
					return this.showContext.IsRefresh;
				}
			}

			// Token: 0x1700129B RID: 4763
			// (get) Token: 0x060048EA RID: 18666 RVA: 0x0010B92E File Offset: 0x00109B2E
			// (set) Token: 0x060048EB RID: 18667 RVA: 0x0010B93B File Offset: 0x00109B3B
			public object Tag
			{
				get
				{
					return this.showContext.Tag;
				}
				set
				{
					this.showContext.Tag = value;
				}
			}

			// Token: 0x1700129C RID: 4764
			// (get) Token: 0x060048EC RID: 18668 RVA: 0x0010B949 File Offset: 0x00109B49
			// (set) Token: 0x060048ED RID: 18669 RVA: 0x0010B956 File Offset: 0x00109B56
			public Action<ShowTabContentEventArgs> OnShown
			{
				get
				{
					return this.showContext.OnShown;
				}
				set
				{
					this.showContext.OnShown = value;
				}
			}

			// Token: 0x1700129D RID: 4765
			// (get) Token: 0x060048EE RID: 18670 RVA: 0x0010B964 File Offset: 0x00109B64
			public CancellationToken CancellationToken
			{
				get
				{
					return this.asyncWorkerContext.CancellationToken;
				}
			}

			// Token: 0x060048EF RID: 18671 RVA: 0x0010B971 File Offset: 0x00109B71
			public AsyncShowContext(IShowContext showContext, TabContentImpl.AsyncWorkerContext asyncWorkerContext)
			{
				this.showContext = showContext;
				this.asyncWorkerContext = asyncWorkerContext;
			}

			// Token: 0x060048F0 RID: 18672 RVA: 0x0010B987 File Offset: 0x00109B87
			public void Cancel()
			{
				this.asyncWorkerContext.Cancel();
			}

			// Token: 0x04002191 RID: 8593
			private readonly IShowContext showContext;

			// Token: 0x04002192 RID: 8594
			private readonly TabContentImpl.AsyncWorkerContext asyncWorkerContext;
		}

		// Token: 0x02000B93 RID: 2963
		private sealed class AsyncWorkerContext : IDisposable
		{
			// Token: 0x060048F1 RID: 18673 RVA: 0x0010B994 File Offset: 0x00109B94
			public AsyncWorkerContext()
			{
				this.CancellationTokenSource = new CancellationTokenSource();
				this.CancellationToken = this.CancellationTokenSource.Token;
			}

			// Token: 0x060048F2 RID: 18674 RVA: 0x0010B9B8 File Offset: 0x00109BB8
			public void Cancel()
			{
				if (!this.disposed)
				{
					this.CancellationTokenSource.Cancel();
				}
			}

			// Token: 0x060048F3 RID: 18675 RVA: 0x0010B9CD File Offset: 0x00109BCD
			public void Dispose()
			{
				this.disposed = true;
				this.CancellationTokenSource.Dispose();
			}

			// Token: 0x04002193 RID: 8595
			public readonly CancellationTokenSource CancellationTokenSource;

			// Token: 0x04002194 RID: 8596
			public readonly CancellationToken CancellationToken;

			// Token: 0x04002195 RID: 8597
			private bool disposed;
		}

		// Token: 0x02000B94 RID: 2964
		private sealed class OnVisibleHelper
		{
			// Token: 0x060048F4 RID: 18676 RVA: 0x0010B9E1 File Offset: 0x00109BE1
			public OnVisibleHelper(UIElement uiel, Action exec)
			{
				this.uiel = uiel;
				this.exec = exec;
				this.uiel.IsVisibleChanged += this.UIElement_IsVisibleChanged;
			}

			// Token: 0x060048F5 RID: 18677 RVA: 0x0010BA0E File Offset: 0x00109C0E
			private void UIElement_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				this.uiel.IsVisibleChanged -= this.UIElement_IsVisibleChanged;
				this.exec();
			}

			// Token: 0x04002196 RID: 8598
			private readonly UIElement uiel;

			// Token: 0x04002197 RID: 8599
			private readonly Action exec;
		}
	}
}
