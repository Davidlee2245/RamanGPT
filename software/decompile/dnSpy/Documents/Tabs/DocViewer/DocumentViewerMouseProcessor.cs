using System;
using System.Windows.Input;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000619 RID: 1561
	internal sealed class DocumentViewerMouseProcessor : MouseProcessorBase
	{
		// Token: 0x06002FF0 RID: 12272 RVA: 0x000C2260 File Offset: 0x000C0460
		public DocumentViewerMouseProcessor(IWpfTextView wpfTextView)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
			wpfTextView.VisualElement.PreviewKeyDown += this.VisualElement_PreviewKeyDown;
			wpfTextView.VisualElement.PreviewKeyUp += this.VisualElement_PreviewKeyUp;
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x000C22DB File Offset: 0x000C04DB
		private DocumentViewer TryGetDocumentViewer()
		{
			if (this.__documentViewer == null)
			{
				this.__documentViewer = DocumentViewer.TryGetInstance(this.wpfTextView);
			}
			return this.__documentViewer;
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x000C22FC File Offset: 0x000C04FC
		public override void PostprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			this.RestoreState();
			this.clickedRef = this.GetReferenceCore(e);
			DocumentViewerMouseProcessor.MouseReferenceInfo? mouseReferenceInfo = this.clickedRef;
			if (mouseReferenceInfo != null)
			{
				this.UpdateCursor(this.clickedRef.Value.IsClickable);
			}
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x000C2348 File Offset: 0x000C0548
		private void UpdateCursor(bool canClick)
		{
			if (this.oldCursor == null)
			{
				this.oldCursor = this.wpfTextView.VisualElement.Cursor;
			}
			this.wpfTextView.VisualElement.Cursor = (canClick ? Cursors.Hand : this.oldCursor);
			this.oldModifierKeys = Keyboard.Modifiers;
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x000C239E File Offset: 0x000C059E
		private void RestoreState()
		{
			if (this.oldCursor != null)
			{
				this.wpfTextView.VisualElement.Cursor = this.oldCursor;
			}
			this.clickedRef = null;
			this.oldCursor = null;
			this.oldModifierKeys = Keyboard.Modifiers;
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x000C23DC File Offset: 0x000C05DC
		private bool CanClick(MouseEventArgs e, DocumentViewerMouseProcessor.MouseReferenceInfo? newRef)
		{
			if (newRef == null || !newRef.Value.IsClickable)
			{
				return false;
			}
			DocumentViewerMouseProcessor.MouseReferenceInfo? mouseReferenceInfo = this.clickedRef;
			return mouseReferenceInfo == null || (this.clickedRef.Value.IsClickable && this.clickedRef.Value.IsSamePoint(newRef.Value));
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x000C2448 File Offset: 0x000C0648
		public override void PostprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			try
			{
				DocumentViewerMouseProcessor.MouseReferenceInfo? newRef = this.GetReferenceCore(e);
				if (this.CanClick(e, newRef))
				{
					DocumentViewer documentViewer = this.TryGetDocumentViewer();
					if (documentViewer != null)
					{
						SpanData<ReferenceInfo>? spanData = (newRef != null) ? newRef.GetValueOrDefault().RealSpanData : null;
						if (spanData != null)
						{
							bool newTab = (Keyboard.Modifiers & ModifierKeys.Control) > ModifierKeys.None;
							e.Handled = documentViewer.GoTo(newRef.Value.RealSpanData, newTab, false, true, true, MoveCaretOptions.None);
						}
					}
				}
			}
			finally
			{
				this.RestoreState();
				if (this.CanClick(e, this.GetReferenceCore(e)))
				{
					this.UpdateCursor(true);
				}
			}
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x000C2508 File Offset: 0x000C0708
		private void UpdateMouseCursor(MouseEventArgs e)
		{
			this.UpdateCursor(this.CanClick(e, this.GetReferenceCore(e)));
		}

		// Token: 0x06002FF8 RID: 12280 RVA: 0x000C251E File Offset: 0x000C071E
		public override void PostprocessMouseMove(MouseEventArgs e)
		{
			this.UpdateMouseCursor(e);
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x000C2528 File Offset: 0x000C0728
		private DocumentViewerMouseProcessor.MouseReferenceInfo? GetReferenceCore(MouseEventArgs e)
		{
			if (Keyboard.Modifiers != ModifierKeys.None && Keyboard.Modifiers != ModifierKeys.Control)
			{
				return null;
			}
			DocumentViewer documentViewer = this.TryGetDocumentViewer();
			if (documentViewer == null)
			{
				return null;
			}
			MouseLocation loc = MouseLocation.Create(documentViewer.TextView, e, false);
			if (loc == null)
			{
				return null;
			}
			if (loc.Position.IsInVirtualSpace)
			{
				return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, null, loc.Position));
			}
			int pos = loc.Position.Position.Position;
			SpanData<ReferenceInfo>? spanData = documentViewer.Content.ReferenceCollection.Find(pos, false);
			if (spanData == null)
			{
				return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, spanData, loc.Position));
			}
			if (spanData.Value.Data.NoFollow)
			{
				return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, null, loc.Position));
			}
			if (spanData.Value.Data.Reference == null)
			{
				return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, spanData, loc.Position));
			}
			if (Keyboard.Modifiers != ModifierKeys.Control)
			{
				if (spanData.Value.Data.IsDefinition)
				{
					return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, spanData, loc.Position));
				}
				if (spanData.Value.Data.IsLocal)
				{
					return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(null, spanData, loc.Position));
				}
			}
			return new DocumentViewerMouseProcessor.MouseReferenceInfo?(new DocumentViewerMouseProcessor.MouseReferenceInfo(spanData, spanData, loc.Position));
		}

		// Token: 0x06002FFA RID: 12282 RVA: 0x000C2706 File Offset: 0x000C0906
		public override void PostprocessMouseLeave(MouseEventArgs e)
		{
			this.RestoreState();
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x000C270E File Offset: 0x000C090E
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (e.OldSnapshot != e.NewSnapshot)
			{
				this.RestoreState();
			}
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x000C2724 File Offset: 0x000C0924
		private void VisualElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			this.UpdateModifiers();
		}

		// Token: 0x06002FFD RID: 12285 RVA: 0x000C272C File Offset: 0x000C092C
		private void VisualElement_PreviewKeyUp(object sender, KeyEventArgs e)
		{
			this.UpdateModifiers();
		}

		// Token: 0x06002FFE RID: 12286 RVA: 0x000C2734 File Offset: 0x000C0934
		private void UpdateModifiers()
		{
			if (this.oldModifierKeys != Keyboard.Modifiers)
			{
				this.UpdateMouseCursor(new MouseEventArgs(Mouse.PrimaryDevice, 0));
			}
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x000C2754 File Offset: 0x000C0954
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			this.wpfTextView.VisualElement.PreviewKeyDown -= this.VisualElement_PreviewKeyDown;
			this.wpfTextView.VisualElement.PreviewKeyUp -= this.VisualElement_PreviewKeyUp;
		}

		// Token: 0x04001253 RID: 4691
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04001254 RID: 4692
		private DocumentViewer __documentViewer;

		// Token: 0x04001255 RID: 4693
		private DocumentViewerMouseProcessor.MouseReferenceInfo? clickedRef;

		// Token: 0x04001256 RID: 4694
		private Cursor oldCursor;

		// Token: 0x04001257 RID: 4695
		private ModifierKeys oldModifierKeys;

		// Token: 0x02000BBA RID: 3002
		private readonly struct MouseReferenceInfo
		{
			// Token: 0x170012B4 RID: 4788
			// (get) Token: 0x0600498F RID: 18831 RVA: 0x0010D71C File Offset: 0x0010B91C
			public SpanData<ReferenceInfo>? SpanData { get; }

			// Token: 0x170012B5 RID: 4789
			// (get) Token: 0x06004990 RID: 18832 RVA: 0x0010D724 File Offset: 0x0010B924
			public SpanData<ReferenceInfo>? RealSpanData { get; }

			// Token: 0x170012B6 RID: 4790
			// (get) Token: 0x06004991 RID: 18833 RVA: 0x0010D72C File Offset: 0x0010B92C
			public bool IsClickable
			{
				get
				{
					return this.SpanData != null || (this.RealSpanData != null && Keyboard.Modifiers == ModifierKeys.Control);
				}
			}

			// Token: 0x06004992 RID: 18834 RVA: 0x0010D768 File Offset: 0x0010B968
			public MouseReferenceInfo(SpanData<ReferenceInfo>? spanData, SpanData<ReferenceInfo>? realSpanData, VirtualSnapshotPoint point)
			{
				this.SpanData = spanData;
				this.RealSpanData = realSpanData;
				this.virtualSpaces = point.VirtualSpaces;
				this.position = point.Position.Position;
				this.versionNumber = point.Position.Snapshot.Version.VersionNumber;
			}

			// Token: 0x06004993 RID: 18835 RVA: 0x0010D7C4 File Offset: 0x0010B9C4
			public bool IsSamePoint(DocumentViewerMouseProcessor.MouseReferenceInfo other)
			{
				return other.virtualSpaces == this.virtualSpaces && other.position == this.position && other.versionNumber == this.versionNumber;
			}

			// Token: 0x0400221B RID: 8731
			private readonly int virtualSpaces;

			// Token: 0x0400221C RID: 8732
			private readonly int position;

			// Token: 0x0400221D RID: 8733
			private readonly int versionNumber;
		}
	}
}
