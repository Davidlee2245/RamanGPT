using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200060B RID: 1547
	internal sealed class DocumentViewer : DocumentTabUIContext, IDocumentViewer, IDocumentViewerHelper, IZoomable, IDisposable
	{
		// Token: 0x140000D4 RID: 212
		// (add) Token: 0x06002F66 RID: 12134 RVA: 0x000BF5DC File Offset: 0x000BD7DC
		// (remove) Token: 0x06002F67 RID: 12135 RVA: 0x000BF614 File Offset: 0x000BD814
		public event EventHandler<DocumentViewerGotNewContentEventArgs> GotNewContent;

		// Token: 0x140000D5 RID: 213
		// (add) Token: 0x06002F68 RID: 12136 RVA: 0x000BF64C File Offset: 0x000BD84C
		// (remove) Token: 0x06002F69 RID: 12137 RVA: 0x000BF684 File Offset: 0x000BD884
		public event EventHandler<DocumentViewerRemovedEventArgs> Removed;

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06002F6A RID: 12138 RVA: 0x000BF6B9 File Offset: 0x000BD8B9
		FrameworkElement IDocumentViewer.UIObject
		{
			get
			{
				return this.documentViewerControl;
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06002F6B RID: 12139 RVA: 0x000BF6C1 File Offset: 0x000BD8C1
		double IZoomable.ZoomValue
		{
			get
			{
				return this.documentViewerControl.TextView.ZoomLevel / 100.0;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06002F6C RID: 12140 RVA: 0x000BF6DD File Offset: 0x000BD8DD
		IDsWpfTextViewHost IDocumentViewer.TextViewHost
		{
			get
			{
				return this.documentViewerControl.TextViewHost;
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002F6D RID: 12141 RVA: 0x000BF6EA File Offset: 0x000BD8EA
		public IDsWpfTextView TextView
		{
			get
			{
				return this.documentViewerControl.TextView;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002F6E RID: 12142 RVA: 0x000BF6F7 File Offset: 0x000BD8F7
		ITextCaret IDocumentViewer.Caret
		{
			get
			{
				return this.documentViewerControl.TextView.Caret;
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06002F6F RID: 12143 RVA: 0x000BF709 File Offset: 0x000BD909
		ITextSelection IDocumentViewer.Selection
		{
			get
			{
				return this.documentViewerControl.TextView.Selection;
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06002F70 RID: 12144 RVA: 0x000BF71B File Offset: 0x000BD91B
		public DocumentViewerContent Content
		{
			get
			{
				return this.documentViewerControl.Content;
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06002F71 RID: 12145 RVA: 0x000BF728 File Offset: 0x000BD928
		SpanDataCollection<ReferenceInfo> IDocumentViewer.ReferenceCollection
		{
			get
			{
				return this.documentViewerControl.Content.ReferenceCollection;
			}
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000BF73C File Offset: 0x000BD93C
		public DocumentViewer(IWpfCommandService wpfCommandService, IDocumentViewerServiceImpl documentViewerServiceImpl, IMenuService menuService, DocumentViewerControl documentViewerControl)
		{
			if (menuService == null)
			{
				throw new ArgumentNullException("menuService");
			}
			if (wpfCommandService == null)
			{
				throw new ArgumentNullException("wpfCommandService");
			}
			this.wpfCommandService = wpfCommandService;
			if (documentViewerServiceImpl == null)
			{
				throw new ArgumentNullException("documentViewerServiceImpl");
			}
			this.documentViewerServiceImpl = documentViewerServiceImpl;
			if (documentViewerControl == null)
			{
				throw new ArgumentNullException("documentViewerControl");
			}
			this.documentViewerControl = documentViewerControl;
			menuService.InitializeContextMenu(documentViewerControl.TextView.VisualElement, MenuConstants.GUIDOBJ_DOCUMENTVIEWERCONTROL_GUID, new DocumentViewer.GuidObjectsProvider(this), new ContextMenuInitializer(documentViewerControl.TextView), null);
			menuService.InitializeContextMenu(documentViewerControl, Guid.NewGuid(), null, null, null);
			wpfCommandService.Add(ControlConstants.GUID_DOCUMENTVIEWER_UICONTEXT, documentViewerControl);
			documentViewerControl.TextView.Properties.AddProperty(typeof(DocumentViewer), this);
			documentViewerControl.TextView.TextBuffer.Properties.AddProperty(DocumentViewerExtensions.DocumentViewerTextBufferKey, this);
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000BF834 File Offset: 0x000BDA34
		internal static DocumentViewer TryGetInstance(ITextView textView)
		{
			DocumentViewer documentViewer;
			textView.Properties.TryGetProperty<DocumentViewer>(typeof(DocumentViewer), out documentViewer);
			return documentViewer;
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06002F74 RID: 12148 RVA: 0x000BF85C File Offset: 0x000BDA5C
		public override IInputElement FocusedElement
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("IDocumentViewer");
				}
				Button button = this.documentViewerControl.CancelButton;
				if (button != null && button.IsVisible)
				{
					return button;
				}
				return this.documentViewerControl.TextView.VisualElement;
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06002F75 RID: 12149 RVA: 0x000BF8A5 File Offset: 0x000BDAA5
		public override object UIObject
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("IDocumentViewer");
				}
				return this.documentViewerControl;
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06002F76 RID: 12150 RVA: 0x000BF8C0 File Offset: 0x000BDAC0
		public override FrameworkElement ZoomElement
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("IDocumentViewer");
				}
				return this.documentViewerControl.TextView.VisualElement;
			}
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000BF8E5 File Offset: 0x000BDAE5
		public override void OnShow()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000BF8FA File Offset: 0x000BDAFA
		public override void OnHide()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.Clear();
			this.outputData.Clear();
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000BF925 File Offset: 0x000BDB25
		public override object CreateUIState()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (this.cachedEditorPositionState != null)
			{
				return this.cachedEditorPositionState;
			}
			return new EditorPositionState(this.documentViewerControl.TextView);
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000BF95C File Offset: 0x000BDB5C
		public override void RestoreUIState(object obj)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			EditorPositionState state = obj as EditorPositionState;
			if (state == null)
			{
				return;
			}
			IDsWpfTextView textView = this.documentViewerControl.TextView;
			if (!textView.VisualElement.IsLoaded)
			{
				bool flag = this.cachedEditorPositionState == null;
				this.cachedEditorPositionState = state;
				if (flag)
				{
					textView.VisualElement.Loaded += this.VisualElement_Loaded;
					return;
				}
			}
			else
			{
				this.InitializeState(state);
			}
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000BF9D4 File Offset: 0x000BDBD4
		private void InitializeState(EditorPositionState state)
		{
			IDsWpfTextView textView = this.documentViewerControl.TextView;
			if (this.IsValid(state))
			{
				textView.ViewportLeft = state.ViewportLeft;
				textView.DisplayTextLineContainingBufferPosition(new SnapshotPoint(textView.TextSnapshot, state.TopLinePosition), state.TopLineVerticalDistance, ViewRelativePosition.Top);
				VirtualSnapshotPoint newPos = new VirtualSnapshotPoint(new SnapshotPoint(textView.TextSnapshot, state.CaretPosition), state.CaretVirtualSpaces);
				textView.Caret.MoveTo(newPos, state.CaretAffinity, true);
			}
			else
			{
				textView.Caret.MoveTo(new VirtualSnapshotPoint(textView.TextSnapshot, 0));
			}
			textView.Selection.Clear();
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000BFA78 File Offset: 0x000BDC78
		private bool IsValid(EditorPositionState state)
		{
			IDsWpfTextView textView = this.documentViewerControl.TextView;
			return (state.CaretAffinity == PositionAffinity.Successor || state.CaretAffinity == PositionAffinity.Predecessor) && state.CaretVirtualSpaces >= 0 && state.CaretVirtualSpaces <= 10000 && state.CaretPosition >= 0 && state.CaretPosition <= textView.TextSnapshot.Length && !double.IsNaN(state.ViewportLeft) && state.ViewportLeft >= 0.0 && state.ViewportLeft <= 100000.0 && state.TopLinePosition >= 0 && state.TopLinePosition <= textView.TextSnapshot.Length && !double.IsNaN(state.TopLineVerticalDistance) && Math.Abs(state.TopLineVerticalDistance) <= 10000.0;
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000BFB4F File Offset: 0x000BDD4F
		private void VisualElement_Loaded(object sender, RoutedEventArgs e)
		{
			this.documentViewerControl.TextView.VisualElement.Loaded -= this.VisualElement_Loaded;
			if (this.cachedEditorPositionState == null)
			{
				return;
			}
			this.InitializeState(this.cachedEditorPositionState);
			this.cachedEditorPositionState = null;
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000BFB90 File Offset: 0x000BDD90
		public override object DeserializeUIState(ISettingsSection section)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			PositionAffinity? caretAffinity = section.Attribute<PositionAffinity?>("CaretAffinity");
			int? caretVirtualSpaces = section.Attribute<int?>("CaretVirtualSpaces");
			int? caretPosition = section.Attribute<int?>("CaretPosition");
			double? viewportLeft = section.Attribute<double?>("ViewportLeft");
			int? topLinePosition = section.Attribute<int?>("TopLinePosition");
			double? topLineVerticalDistance = section.Attribute<double?>("TopLineVerticalDistance");
			if (caretAffinity == null || caretVirtualSpaces == null || caretPosition == null)
			{
				return null;
			}
			if (viewportLeft == null || topLinePosition == null || topLineVerticalDistance == null)
			{
				return null;
			}
			return new EditorPositionState(caretAffinity.Value, caretVirtualSpaces.Value, caretPosition.Value, viewportLeft.Value, topLinePosition.Value, topLineVerticalDistance.Value);
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000BFC74 File Offset: 0x000BDE74
		public override void SerializeUIState(ISettingsSection section, object obj)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (section == null)
			{
				throw new ArgumentNullException("section");
			}
			EditorPositionState state = obj as EditorPositionState;
			if (state == null)
			{
				return;
			}
			section.Attribute<PositionAffinity>("CaretAffinity", state.CaretAffinity);
			section.Attribute<int>("CaretVirtualSpaces", state.CaretVirtualSpaces);
			section.Attribute<int>("CaretPosition", state.CaretPosition);
			section.Attribute<double>("ViewportLeft", state.ViewportLeft);
			section.Attribute<int>("TopLinePosition", state.TopLinePosition);
			section.Attribute<double>("TopLineVerticalDistance", state.TopLineVerticalDistance);
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000BFD14 File Offset: 0x000BDF14
		public bool SetContent(DocumentViewerContent content, IContentType contentType)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (this.documentViewerControl.SetContent(content, contentType))
			{
				this.outputData.Clear();
				IContentType newContentType = this.documentViewerControl.TextView.TextBuffer.ContentType;
				EventHandler<DocumentViewerGotNewContentEventArgs> gotNewContent = this.GotNewContent;
				if (gotNewContent != null)
				{
					gotNewContent(this, new DocumentViewerGotNewContentEventArgs(this, content, newContentType));
				}
				this.documentViewerServiceImpl.RaiseNewContentEvent(this, content, newContentType);
				return true;
			}
			return false;
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000BFD9D File Offset: 0x000BDF9D
		public void AddContentData(object key, object data)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.outputData.Add(key, data);
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000BFDD0 File Offset: 0x000BDFD0
		public object GetContentData(object key)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			object data;
			this.outputData.TryGetValue(key, out data);
			return data;
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000BFE0E File Offset: 0x000BE00E
		void IDocumentViewerHelper.FollowReference(TextReference textRef, bool newTab)
		{
			if (this.isDisposed)
			{
				return;
			}
			if (base.DocumentTab == null)
			{
				return;
			}
			base.DocumentTab.FollowReference(textRef, newTab, null);
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000BFE30 File Offset: 0x000BE030
		void IDocumentViewerHelper.SetFocus()
		{
			if (this.isDisposed)
			{
				return;
			}
			IDocumentTab documentTab = base.DocumentTab;
			if (documentTab == null)
			{
				return;
			}
			documentTab.TrySetFocus();
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000BFE4C File Offset: 0x000BE04C
		void IDocumentViewerHelper.SetActive()
		{
			if (this.isDisposed)
			{
				return;
			}
			IDocumentTab tab = base.DocumentTab;
			if (tab != null)
			{
				tab.DocumentTabService.ActiveTab = tab;
			}
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000BFE78 File Offset: 0x000BE078
		public void HideCancelButton()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.HideCancelButton();
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x000BFE98 File Offset: 0x000BE098
		public void MoveCaretToReference(object @ref, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.GoToLocation(@ref, options);
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x000BFEBB File Offset: 0x000BE0BB
		public void ShowCancelButton(string message, Action onCancel)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			if (onCancel == null)
			{
				throw new ArgumentNullException("onCancel");
			}
			this.documentViewerControl.ShowCancelButton(onCancel, message);
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x000BFEEC File Offset: 0x000BE0EC
		public void Dispose()
		{
			if (this.isDisposed)
			{
				return;
			}
			this.documentViewerControl.TextView.VisualElement.Loaded -= this.VisualElement_Loaded;
			EventHandler<DocumentViewerRemovedEventArgs> removed = this.Removed;
			if (removed != null)
			{
				removed(this, new DocumentViewerRemovedEventArgs(this));
			}
			this.documentViewerServiceImpl.RaiseRemovedEvent(this);
			this.wpfCommandService.Remove(ControlConstants.GUID_DOCUMENTVIEWER_UICONTEXT, this.documentViewerControl);
			this.documentViewerControl.Dispose();
			this.outputData.Clear();
			this.isDisposed = true;
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x000BFF7A File Offset: 0x000BE17A
		public void MoveCaretToPosition(int position, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveCaretToPosition(position, options);
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000BFF9C File Offset: 0x000BE19C
		public void MoveCaretToSpan(int position, int length, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveCaretToSpan(new Span(position, length), options);
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000BFFC4 File Offset: 0x000BE1C4
		public void MoveCaretToSpan(Span span, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveCaretToSpan(span, options);
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000BFFE6 File Offset: 0x000BE1E6
		public void MoveCaretToSpan(SpanData<ReferenceInfo> refInfo, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveCaretToSpan(refInfo.Span, options);
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x000C000E File Offset: 0x000BE20E
		public SpanData<ReferenceInfo>? SelectedReference
		{
			get
			{
				if (this.isDisposed)
				{
					throw new ObjectDisposedException("IDocumentViewer");
				}
				return this.documentViewerControl.GetCurrentReferenceInfo();
			}
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000C002E File Offset: 0x000BE22E
		public IEnumerable<SpanData<ReferenceInfo>> GetSelectedReferences()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			return this.documentViewerControl.GetSelectedTextReferences();
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000C004E File Offset: 0x000BE24E
		public object SaveReferencePosition()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			return this.documentViewerControl.SaveReferencePosition(this.GetMethodDebugService());
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000C0074 File Offset: 0x000BE274
		public bool RestoreReferencePosition(object obj)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			return this.documentViewerControl.RestoreReferencePosition(this.GetMethodDebugService(), obj);
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000C009B File Offset: 0x000BE29B
		public void MoveReference(bool forward)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveReference(forward);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000C00BC File Offset: 0x000BE2BC
		public void MoveToNextDefinition(bool forward)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.MoveToNextDefinition(forward);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x000C00DD File Offset: 0x000BE2DD
		public void FollowReference()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.FollowReference();
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x000C00FD File Offset: 0x000BE2FD
		public void FollowReferenceNewTab()
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			this.documentViewerControl.FollowReferenceNewTab();
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x000C011D File Offset: 0x000BE31D
		internal bool GoTo(SpanData<ReferenceInfo>? spanData, bool newTab, bool followLocalRefs, bool canRecordHistory, bool canFollowReference, MoveCaretOptions options)
		{
			if (this.isDisposed)
			{
				throw new ObjectDisposedException("IDocumentViewer");
			}
			return this.documentViewerControl.GoTo(spanData, newTab, followLocalRefs, canRecordHistory, canFollowReference, options);
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000C0146 File Offset: 0x000BE346
		IDocumentTab IDocumentViewer.get_DocumentTab()
		{
			return base.DocumentTab;
		}

		// Token: 0x04001228 RID: 4648
		private readonly IWpfCommandService wpfCommandService;

		// Token: 0x04001229 RID: 4649
		private readonly IDocumentViewerServiceImpl documentViewerServiceImpl;

		// Token: 0x0400122A RID: 4650
		private readonly DocumentViewerControl documentViewerControl;

		// Token: 0x0400122D RID: 4653
		private EditorPositionState cachedEditorPositionState;

		// Token: 0x0400122E RID: 4654
		private readonly Dictionary<object, object> outputData = new Dictionary<object, object>();

		// Token: 0x0400122F RID: 4655
		private bool isDisposed;

		// Token: 0x02000BA9 RID: 2985
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x0600493B RID: 18747 RVA: 0x0010C5E3 File Offset: 0x0010A7E3
			public GuidObjectsProvider(DocumentViewer documentViewer)
			{
				this.documentViewer = documentViewer;
			}

			// Token: 0x0600493C RID: 18748 RVA: 0x0010C5F2 File Offset: 0x0010A7F2
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_DOCUMENTVIEWER_GUID, this.documentViewer);
				DocumentViewerControl dvCtrl = this.documentViewer.documentViewerControl;
				TextEditorPosition loc = dvCtrl.TextView.GetTextEditorPosition(args.OpenedFromKeyboard);
				if (loc != null)
				{
					yield return new GuidObject(MenuConstants.GUIDOBJ_TEXTEDITORPOSITION_GUID, loc);
					SpanData<ReferenceInfo>? @ref = dvCtrl.GetReferenceInfo(loc.Position);
					if (@ref != null)
					{
						yield return new GuidObject(MenuConstants.GUIDOBJ_CODE_REFERENCE_GUID, @ref.Value.ToTextReference());
					}
				}
				yield break;
			}

			// Token: 0x040021D2 RID: 8658
			private readonly DocumentViewer documentViewer;
		}
	}
}
