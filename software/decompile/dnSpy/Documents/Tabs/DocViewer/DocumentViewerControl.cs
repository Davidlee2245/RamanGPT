using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;
using dnlib.DotNet;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x02000613 RID: 1555
	internal sealed class DocumentViewerControl : Grid
	{
		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06002FAB RID: 12203 RVA: 0x000C04F8 File Offset: 0x000BE6F8
		public IDsWpfTextViewHost TextViewHost
		{
			get
			{
				return this.wpfTextViewHost;
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x000C0500 File Offset: 0x000BE700
		public IDsWpfTextView TextView
		{
			get
			{
				return this.wpfTextViewHost.TextView;
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x000C050D File Offset: 0x000BE70D
		public DocumentViewerContent Content
		{
			get
			{
				return this.currentContent.Content;
			}
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x000C051C File Offset: 0x000BE71C
		public DocumentViewerControl(ITextBufferFactoryService textBufferFactoryService, IDsTextEditorFactoryService dsTextEditorFactoryService, IDocumentViewerHelper textEditorHelper)
		{
			if (textBufferFactoryService == null)
			{
				throw new ArgumentNullException("textBufferFactoryService");
			}
			if (dsTextEditorFactoryService == null)
			{
				throw new ArgumentNullException("dsTextEditorFactoryService");
			}
			if (textEditorHelper == null)
			{
				throw new ArgumentNullException("textEditorHelper");
			}
			this.textEditorHelper = textEditorHelper;
			this.defaultContentType = textBufferFactoryService.TextContentType;
			this.cachedColorsList = new CachedColorsList();
			this.emptyContent = new DocumentViewerContent(string.Empty, CachedTextColorsCollection.Empty, SpanDataCollection<ReferenceInfo>.Empty, new Dictionary<string, object>());
			this.currentContent = new DocumentViewerControl.CurrentContent(this.emptyContent, this.defaultContentType);
			this.spanReferenceCollection = SpanDataCollection<ReferenceAndId>.Empty;
			ITextBuffer textBuffer = textBufferFactoryService.CreateTextBuffer(textBufferFactoryService.TextContentType);
			CachedColorsListTaggerProvider.AddColorizer(textBuffer, this.cachedColorsList);
			ITextViewRoleSet roles = dsTextEditorFactoryService.CreateTextViewRoleSet(DocumentViewerControl.defaultRoles);
			TextViewCreatorOptions options = new TextViewCreatorOptions
			{
				EnableUndoHistory = false
			};
			IDsWpfTextView textView = dsTextEditorFactoryService.CreateTextView(textBuffer, roles, options);
			IDsWpfTextViewHost wpfTextViewHost = dsTextEditorFactoryService.CreateTextViewHost(textView, false);
			this.wpfTextViewHost = wpfTextViewHost;
			wpfTextViewHost.TextView.Options.SetOptionValue<string>(DefaultWpfViewOptions.AppearanceCategory, "text");
			wpfTextViewHost.TextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.ViewProhibitUserInputId, true);
			wpfTextViewHost.TextView.Options.SetOptionValue<bool>(DefaultTextViewHostOptions.GlyphMarginId, true);
			base.Children.Add(wpfTextViewHost.HostControl);
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06002FAF RID: 12207 RVA: 0x000C0663 File Offset: 0x000BE863
		// (set) Token: 0x06002FB0 RID: 12208 RVA: 0x000C066C File Offset: 0x000BE86C
		private WaitAdorner CurrentWaitAdorner
		{
			get
			{
				return this.__currentWaitAdorner;
			}
			set
			{
				if (this.__currentWaitAdorner != null)
				{
					this.__currentWaitAdorner.progressBar.IsIndeterminate = false;
					base.Children.Remove(this.__currentWaitAdorner);
				}
				this.__currentWaitAdorner = value;
				if (this.__currentWaitAdorner != null)
				{
					base.Children.Add(this.__currentWaitAdorner);
				}
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06002FB1 RID: 12209 RVA: 0x000C06C4 File Offset: 0x000BE8C4
		public Button CancelButton
		{
			get
			{
				WaitAdorner currentWaitAdorner = this.CurrentWaitAdorner;
				if (currentWaitAdorner == null)
				{
					return null;
				}
				return currentWaitAdorner.button;
			}
		}

		// Token: 0x06002FB2 RID: 12210 RVA: 0x000C06D8 File Offset: 0x000BE8D8
		public void ShowCancelButton(Action onCancel, string message)
		{
			WaitAdorner newWaitAdorner = new WaitAdorner(onCancel, message);
			this.CurrentWaitAdorner = newWaitAdorner;
			newWaitAdorner.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, new Duration(TimeSpan.FromSeconds(0.5)), FillBehavior.Stop));
			newWaitAdorner.MouseDown += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
			};
			newWaitAdorner.MouseUp += delegate(object s, MouseButtonEventArgs e)
			{
				e.Handled = true;
			};
			newWaitAdorner.button.IsVisibleChanged += delegate(object s, DependencyPropertyChangedEventArgs e)
			{
				if (newWaitAdorner != this.CurrentWaitAdorner)
				{
					return;
				}
				if (newWaitAdorner.button.IsVisible && this.IsKeyboardFocusWithin)
				{
					newWaitAdorner.button.Focus();
				}
			};
			if (base.IsKeyboardFocusWithin)
			{
				newWaitAdorner.button.Focus();
			}
		}

		// Token: 0x06002FB3 RID: 12211 RVA: 0x000C07CF File Offset: 0x000BE9CF
		public void HideCancelButton()
		{
			WaitAdorner currentWaitAdorner = this.CurrentWaitAdorner;
			bool flag = currentWaitAdorner != null && currentWaitAdorner.IsKeyboardFocusWithin;
			this.CurrentWaitAdorner = null;
			if (flag)
			{
				this.textEditorHelper.SetFocus();
			}
		}

		// Token: 0x06002FB4 RID: 12212 RVA: 0x000C07F8 File Offset: 0x000BE9F8
		public bool SetContent(DocumentViewerContent content, IContentType contentType)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			if (contentType == null)
			{
				contentType = this.defaultContentType;
			}
			this.HideCancelButton();
			DocumentViewerControl.CurrentContent newContent = new DocumentViewerControl.CurrentContent(content, contentType);
			if (this.currentContent.Equals(newContent))
			{
				return false;
			}
			this.currentContent = newContent;
			this.spanReferenceCollection = (newContent.Content.GetCustomData<SpanDataCollection<ReferenceAndId>>("SpanReference-Content") ?? SpanDataCollection<ReferenceAndId>.Empty);
			this.TextView.TextBuffer.ChangeContentType(contentType, null);
			this.cachedColorsList.Clear();
			this.cachedColorsList.Add(0, content.ColorCollection);
			if (!DocumentViewerControl.IsSameTextAsCurrentSnapshot(this.TextView.TextSnapshot, content.Text))
			{
				this.TextView.TextBuffer.Replace(new Span(0, this.TextView.TextBuffer.CurrentSnapshot.Length), content.Text);
				this.TextView.Caret.MoveTo(new SnapshotPoint(this.TextView.TextSnapshot, 0));
				this.TextView.Caret.EnsureVisible();
				this.TextView.Selection.Clear();
			}
			return true;
		}

		// Token: 0x06002FB5 RID: 12213 RVA: 0x000C0920 File Offset: 0x000BEB20
		private static bool IsSameTextAsCurrentSnapshot(ITextSnapshot snapshot, string text)
		{
			if (snapshot.Length != text.Length)
			{
				return false;
			}
			if (text.Length == 0)
			{
				return true;
			}
			int mid = text.Length / 2;
			if (snapshot[mid] != text[mid])
			{
				return false;
			}
			char[] buf = new char[Math.Min(1024, text.Length)];
			int count;
			for (int offset = 0; offset < text.Length; offset += count)
			{
				count = Math.Min(buf.Length, text.Length - offset);
				snapshot.CopyTo(offset, buf, 0, count);
				int i = 0;
				int j = offset;
				while (i < count)
				{
					if (buf[i] != text[j])
					{
						return false;
					}
					i++;
					j++;
				}
			}
			return true;
		}

		// Token: 0x06002FB6 RID: 12214 RVA: 0x000C09D0 File Offset: 0x000BEBD0
		public bool GoToLocation(object reference, MoveCaretOptions options)
		{
			if (reference == null)
			{
				return false;
			}
			IMemberDef member = reference as IMemberDef;
			if (member != null)
			{
				SpanData<ReferenceInfo>? spanData = this.currentContent.Content.ReferenceCollection.FirstOrNull((SpanData<ReferenceInfo> a) => a.Data.IsDefinition && a.Data.Reference == member);
				return this.GoToTarget(spanData, false, false, options);
			}
			ParamDef pd = reference as ParamDef;
			if (pd != null)
			{
				SpanData<ReferenceInfo>? spanData2 = this.currentContent.Content.ReferenceCollection.FirstOrNull(delegate(SpanData<ReferenceInfo> a)
				{
					if (a.Data.IsDefinition)
					{
						Parameter parameter = a.Data.Reference as Parameter;
						ParamDef paramDef;
						if ((paramDef = ((parameter != null) ? parameter.ParamDef : null)) == null)
						{
							SourceParameter sourceParameter = a.Data.Reference as SourceParameter;
							paramDef = ((sourceParameter != null) ? sourceParameter.Parameter.ParamDef : null);
						}
						return paramDef == pd;
					}
					return false;
				});
				return this.GoToTarget(spanData2, false, false, options);
			}
			TextReference textRef = reference as TextReference;
			if (textRef != null)
			{
				SpanData<ReferenceInfo>? spanData3 = this.currentContent.Content.ReferenceCollection.FirstOrNull((SpanData<ReferenceInfo> a) => a.Data.IsLocal == textRef.IsLocal && a.Data.IsDefinition == textRef.IsDefinition && object.Equals(a.Data.Reference, textRef.Reference));
				return this.GoToTarget(spanData3, false, false, options);
			}
			return false;
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x000C0AAC File Offset: 0x000BECAC
		private bool GoToTarget(SpanData<ReferenceInfo>? spanData, bool canFollowReference, bool canRecordHistory, MoveCaretOptions options)
		{
			return this.GoTo(spanData, false, true, canRecordHistory, canFollowReference, options);
		}

		// Token: 0x06002FB8 RID: 12216 RVA: 0x000C0ABC File Offset: 0x000BECBC
		internal bool GoTo(SpanData<ReferenceInfo>? spanData, bool newTab, bool followLocalRefs, bool canRecordHistory, bool canFollowReference, MoveCaretOptions options)
		{
			if (spanData == null)
			{
				return false;
			}
			if (spanData.Value.Data.NoFollow)
			{
				return false;
			}
			if (this.wpfTextViewHost.TextView.ViewportHeight == 0.0 && !this.wpfTextViewHost.TextView.VisualElement.IsVisible)
			{
				new DocumentViewerControl.GoToHelper(this, spanData.Value, newTab, followLocalRefs, canRecordHistory, canFollowReference, options);
				return true;
			}
			return this.GoToCore(spanData.Value, newTab, followLocalRefs, canRecordHistory, canFollowReference, options);
		}

		// Token: 0x06002FB9 RID: 12217 RVA: 0x000C0B50 File Offset: 0x000BED50
		private bool GoToCore(SpanData<ReferenceInfo> spanData, bool newTab, bool followLocalRefs, bool canRecordHistory, bool canFollowReference, MoveCaretOptions options)
		{
			if (spanData.Span.End > this.wpfTextViewHost.TextView.TextSnapshot.Length)
			{
				return false;
			}
			if (spanData.Data.NoFollow)
			{
				return false;
			}
			if (newTab)
			{
				if (!canFollowReference)
				{
					return false;
				}
				this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
				return true;
			}
			else if (followLocalRefs)
			{
				if (!this.IsOwnerOf(spanData))
				{
					if (!canFollowReference)
					{
						return false;
					}
					this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
					return true;
				}
				else
				{
					SpanData<ReferenceInfo>? localTarget = this.FindDefinition(spanData);
					if (localTarget != null)
					{
						spanData = localTarget.Value;
					}
					if (spanData.Data.IsDefinition)
					{
						if (canRecordHistory)
						{
							if (!canFollowReference)
							{
								return false;
							}
							this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
						}
						else
						{
							this.MoveCaretToSpan(spanData.Span, options);
						}
						return true;
					}
					if (spanData.Data.IsLocal)
					{
						return false;
					}
					if (!canFollowReference)
					{
						return false;
					}
					this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
					return true;
				}
			}
			else
			{
				SpanData<ReferenceInfo>? localTarget2 = this.FindDefinition(spanData);
				if (localTarget2 != null)
				{
					spanData = localTarget2.Value;
				}
				int pos = -1;
				if (!spanData.Data.IsLocal && spanData.Data.IsDefinition)
				{
					pos = spanData.Span.End;
				}
				if (pos >= 0)
				{
					if (canRecordHistory)
					{
						if (!canFollowReference)
						{
							return false;
						}
						this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
					}
					else
					{
						if ((options & MoveCaretOptions.Focus) != MoveCaretOptions.None)
						{
							this.textEditorHelper.SetFocus();
						}
						this.wpfTextViewHost.TextView.Selection.Clear();
						this.wpfTextViewHost.TextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextViewHost.TextView.TextSnapshot, pos));
						this.wpfTextViewHost.TextView.EnsureCaretVisible((options & MoveCaretOptions.Center) > MoveCaretOptions.None);
					}
					return true;
				}
				if (spanData.Data.IsLocal)
				{
					return false;
				}
				if ((options & MoveCaretOptions.Focus) != MoveCaretOptions.None)
				{
					this.textEditorHelper.SetFocus();
				}
				if (!canFollowReference)
				{
					return false;
				}
				this.textEditorHelper.FollowReference(spanData.ToTextReference(), newTab);
				return true;
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x000C0D84 File Offset: 0x000BEF84
		private bool IsOwnerOf(SpanData<ReferenceInfo> refInfo)
		{
			SpanData<ReferenceInfo>? other = this.currentContent.Content.ReferenceCollection.Find(refInfo.Span.Start, true);
			return other != null && other.Value.Span == refInfo.Span && other.Value.Data == refInfo.Data;
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x000C0DFC File Offset: 0x000BEFFC
		private SpanData<ReferenceInfo>? FindDefinition(SpanData<ReferenceInfo> spanData)
		{
			if (spanData.Data.IsDefinition)
			{
				return new SpanData<ReferenceInfo>?(spanData);
			}
			return this.currentContent.Content.ReferenceCollection.FirstOrNull((SpanData<ReferenceInfo> other) => other.Data.IsDefinition && SpanDataReferenceInfoExtensions.CompareReferences(other.Data, spanData.Data));
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x000C0E58 File Offset: 0x000BF058
		public SpanData<ReferenceInfo>? GetCurrentReferenceInfo()
		{
			CaretPosition position = this.wpfTextViewHost.TextView.Caret.Position;
			SpanData<ReferenceInfo>? spanData = SpanDataCollectionUtilities.GetCurrentSpanReference<ReferenceInfo>(this.currentContent.Content.ReferenceCollection, this.wpfTextViewHost.TextView);
			if (((spanData != null) ? spanData.GetValueOrDefault().Data.Reference : null) != null)
			{
				return spanData;
			}
			return null;
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x000C0ECC File Offset: 0x000BF0CC
		public SpanData<ReferenceInfo>? GetReferenceInfo(int position)
		{
			return this.currentContent.Content.ReferenceCollection.Find(position, true);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000C0EE5 File Offset: 0x000BF0E5
		public IEnumerable<SpanData<ReferenceInfo>> GetSelectedTextReferences()
		{
			ITextSelection selection = this.wpfTextViewHost.TextView.Selection;
			if (selection.IsEmpty)
			{
				yield break;
			}
			SpanDataCollection<ReferenceInfo> referenceCollection = this.currentContent.Content.ReferenceCollection;
			foreach (VirtualSnapshotSpan vspan in selection.VirtualSelectedSpans)
			{
				foreach (SpanData<ReferenceInfo> spanData in referenceCollection.Find(vspan.SnapshotSpan.Span))
				{
					yield return spanData;
				}
				IEnumerator<SpanData<ReferenceInfo>> enumerator2 = null;
			}
			IEnumerator<VirtualSnapshotSpan> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x000C0EF8 File Offset: 0x000BF0F8
		public void MoveCaretToPosition(int position, MoveCaretOptions options)
		{
			ITextSnapshot snapshot = this.wpfTextViewHost.TextView.TextSnapshot;
			if (position < snapshot.Length)
			{
				this.wpfTextViewHost.TextView.Caret.MoveTo(new SnapshotPoint(snapshot, position));
				this.wpfTextViewHost.TextView.EnsureCaretVisible((options & MoveCaretOptions.Center) > MoveCaretOptions.None);
			}
			this.wpfTextViewHost.TextView.Selection.Clear();
			if ((options & MoveCaretOptions.Focus) != MoveCaretOptions.None)
			{
				this.textEditorHelper.SetFocus();
			}
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000C0F77 File Offset: 0x000BF177
		public object SaveReferencePosition(IMethodDebugService methodDebugService)
		{
			return this.GetReferencePosition(methodDebugService);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000C0F80 File Offset: 0x000BF180
		public bool RestoreReferencePosition(IMethodDebugService methodDebugService, object obj)
		{
			DocumentViewerControl.ReferencePosition referencePosition = obj as DocumentViewerControl.ReferencePosition;
			return referencePosition != null && this.GoTo(methodDebugService, referencePosition, MoveCaretOptions.None);
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000C0FA4 File Offset: 0x000BF1A4
		private DocumentViewerControl.ReferencePosition GetReferencePosition(IMethodDebugService methodDebugService)
		{
			int caretPos = this.wpfTextViewHost.TextView.Caret.Position.BufferPosition.Position;
			ITextSnapshotLine line = this.wpfTextViewHost.TextView.TextSnapshot.GetLineFromPosition(caretPos);
			List<MethodSourceStatement> statements = methodDebugService.FindByTextPosition(caretPos, FindByTextPositionOptions.None).ToList<MethodSourceStatement>();
			statements.Sort(DocumentViewerControl.sortDelegate);
			SpanData<ReferenceInfo> spanData = this.currentContent.Content.ReferenceCollection.FindFrom(line.Start.Position).FirstOrDefault((SpanData<ReferenceInfo> r) => r.Data.Reference is IMemberDef && r.Data.IsDefinition && !r.Data.IsLocal);
			if (statements.Count == 0)
			{
				if (spanData.Data.Reference != null)
				{
					return new DocumentViewerControl.ReferencePosition(spanData);
				}
				return null;
			}
			else
			{
				if (spanData.Data.Reference == null)
				{
					return new DocumentViewerControl.ReferencePosition(statements);
				}
				if (statements[0].Statement.TextSpan.Start < spanData.Span.Start)
				{
					return new DocumentViewerControl.ReferencePosition(statements);
				}
				return new DocumentViewerControl.ReferencePosition(spanData);
			}
		}

		// Token: 0x06002FC3 RID: 12227 RVA: 0x000C10D0 File Offset: 0x000BF2D0
		private static int Sort(MethodSourceStatement a, MethodSourceStatement b)
		{
			return a.Statement.TextSpan.Start - b.Statement.TextSpan.Start;
		}

		// Token: 0x06002FC4 RID: 12228 RVA: 0x000C110C File Offset: 0x000BF30C
		private bool GoTo(IMethodDebugService methodDebugService, DocumentViewerControl.ReferencePosition referencePosition, MoveCaretOptions options)
		{
			if (referencePosition == null)
			{
				return false;
			}
			if (referencePosition.MethodSourceStatement != null)
			{
				MethodSourceStatement methodSourceStatement = referencePosition.MethodSourceStatement.Value;
				MethodSourceStatement? methodStatement = methodDebugService.FindByCodeOffset(methodSourceStatement.Method, methodSourceStatement.Statement.ILSpan.Start);
				if (methodStatement != null)
				{
					this.MoveCaretToPosition(methodStatement.Value.Statement.TextSpan.Start, options);
					return true;
				}
			}
			if (referencePosition.SpanData != null)
			{
				SpanData<ReferenceInfo>? spanData = this.FindReferenceInfo(referencePosition.SpanData.Value);
				if (spanData != null)
				{
					return this.GoToTarget(spanData, false, false, options);
				}
			}
			return false;
		}

		// Token: 0x06002FC5 RID: 12229 RVA: 0x000C11D4 File Offset: 0x000BF3D4
		private SpanData<ReferenceInfo>? FindReferenceInfo(SpanData<ReferenceInfo> spanData)
		{
			foreach (SpanData<ReferenceInfo> other in ((IEnumerable<SpanData<ReferenceInfo>>)this.currentContent.Content.ReferenceCollection))
			{
				if (other.Data.IsLocal == spanData.Data.IsLocal && other.Data.IsDefinition == spanData.Data.IsDefinition && SpanDataReferenceInfoExtensions.CompareReferences(other.Data, spanData.Data))
				{
					return new SpanData<ReferenceInfo>?(other);
				}
			}
			return null;
		}

		// Token: 0x06002FC6 RID: 12230 RVA: 0x000C1290 File Offset: 0x000BF490
		public void MoveReference(bool forward)
		{
			SpanData<ReferenceAndId>? spanRefData = SpanDataCollectionUtilities.GetCurrentSpanReference<ReferenceAndId>(this.spanReferenceCollection, this.TextView);
			if (((spanRefData != null) ? spanRefData.GetValueOrDefault().Data.Reference : null) != null)
			{
				foreach (SpanData<ReferenceAndId> newSpanData in DocumentViewerControl.GetReferenceInfosFrom<ReferenceAndId>(this.spanReferenceCollection, spanRefData.Value.Span.Start, forward))
				{
					if (object.Equals(newSpanData.Data.Reference, spanRefData.Value.Data.Reference))
					{
						this.MoveCaretToSpan(newSpanData.Span, MoveCaretOptions.Select | MoveCaretOptions.Focus);
						break;
					}
				}
				return;
			}
			SpanData<ReferenceInfo>? spanData = this.GetCurrentReferenceInfo();
			if (spanData != null && !spanData.Value.Data.IsHidden && !spanData.Value.Data.NoFollow)
			{
				foreach (SpanData<ReferenceInfo> newSpanData2 in this.GetReferenceInfosFrom(spanData.Value.Span.Start, forward))
				{
					if (!newSpanData2.Data.IsHidden && !newSpanData2.Data.NoFollow && SpanDataReferenceInfoExtensions.CompareReferences(newSpanData2.Data, spanData.Value.Data))
					{
						this.MoveCaretToSpan(newSpanData2.Span, MoveCaretOptions.Select | MoveCaretOptions.Focus);
						break;
					}
				}
				return;
			}
		}

		// Token: 0x06002FC7 RID: 12231 RVA: 0x000C146C File Offset: 0x000BF66C
		public void MoveToNextDefinition(bool forward)
		{
			int offset = this.wpfTextViewHost.TextView.Caret.Position.BufferPosition.Position;
			foreach (SpanData<ReferenceInfo> newSpanData in this.GetReferenceInfosFrom(offset, forward))
			{
				if (newSpanData.Data.IsDefinition && newSpanData.Data.Reference is IMemberDef)
				{
					this.MoveCaretToSpan(newSpanData.Span, MoveCaretOptions.Select | MoveCaretOptions.Focus);
					break;
				}
			}
		}

		// Token: 0x06002FC8 RID: 12232 RVA: 0x000C1514 File Offset: 0x000BF714
		public void MoveCaretToSpan(Span span, MoveCaretOptions options)
		{
			ITextSnapshot snapshot = this.wpfTextViewHost.TextView.TextSnapshot;
			if (span.End > snapshot.Length)
			{
				return;
			}
			this.MoveCaretToPosition(span.End, options);
			bool isReversed = false;
			SpanData<ReferenceInfo>? nextRef = this.GetReferenceInfo(span.End);
			if (nextRef != null && nextRef.Value.Span != span)
			{
				this.wpfTextViewHost.TextView.Caret.MoveTo(new SnapshotPoint(snapshot, span.Start));
				isReversed = true;
			}
			if ((options & MoveCaretOptions.Select) == MoveCaretOptions.None)
			{
				this.wpfTextViewHost.TextView.Selection.Clear();
				return;
			}
			this.wpfTextViewHost.TextView.Selection.Mode = TextSelectionMode.Stream;
			this.wpfTextViewHost.TextView.Selection.Select(new SnapshotSpan(snapshot, span), isReversed);
		}

		// Token: 0x06002FC9 RID: 12233 RVA: 0x000C15F3 File Offset: 0x000BF7F3
		private IEnumerable<SpanData<ReferenceInfo>> GetReferenceInfosFrom(int position, bool forward)
		{
			return DocumentViewerControl.GetReferenceInfosFrom<ReferenceInfo>(this.currentContent.Content.ReferenceCollection, position, forward);
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x000C160C File Offset: 0x000BF80C
		private static IEnumerable<SpanData<TData>> GetReferenceInfosFrom<TData>(SpanDataCollection<TData> referenceCollection, int position, bool forward)
		{
			if (referenceCollection.Count == 0)
			{
				yield break;
			}
			int startIndex = referenceCollection.GetStartIndex(position);
			if (startIndex >= 0 && startIndex + 1 < referenceCollection.Count && referenceCollection[startIndex + 1].Span.Start == position)
			{
				startIndex++;
			}
			if (forward)
			{
				if (startIndex < 0)
				{
					startIndex = referenceCollection.Count - 1;
				}
				int num;
				for (int i = 0; i < referenceCollection.Count; i = num + 1)
				{
					int index = (startIndex + i + 1) % referenceCollection.Count;
					yield return referenceCollection[index];
					num = i;
				}
			}
			else
			{
				if (startIndex < 0)
				{
					startIndex = 0;
				}
				int num;
				for (int i = 0; i < referenceCollection.Count; i = num + 1)
				{
					int index2 = (referenceCollection.Count + startIndex - (i + 1)) % referenceCollection.Count;
					yield return referenceCollection[index2];
					num = i;
				}
			}
			yield break;
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x000C162A File Offset: 0x000BF82A
		public void FollowReference()
		{
			this.GoToTarget(this.GetCurrentReferenceInfo(), true, true, MoveCaretOptions.Select | MoveCaretOptions.Focus);
		}

		// Token: 0x06002FCC RID: 12236 RVA: 0x000C163C File Offset: 0x000BF83C
		public void FollowReferenceNewTab()
		{
			if (this.textEditorHelper == null)
			{
				return;
			}
			this.GoTo(this.GetCurrentReferenceInfo(), true, true, true, true, MoveCaretOptions.Select | MoveCaretOptions.Focus);
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x000C165C File Offset: 0x000BF85C
		public void Clear()
		{
			this.CurrentWaitAdorner = null;
			this.cachedColorsList.Clear();
			this.currentContent = new DocumentViewerControl.CurrentContent(this.emptyContent, this.defaultContentType);
			this.spanReferenceCollection = SpanDataCollection<ReferenceAndId>.Empty;
			this.wpfTextViewHost.TextView.TextBuffer.Replace(new Span(0, this.wpfTextViewHost.TextView.TextBuffer.CurrentSnapshot.Length), string.Empty);
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x000C16D8 File Offset: 0x000BF8D8
		public void Dispose()
		{
			this.Clear();
			if (!this.wpfTextViewHost.IsClosed)
			{
				this.wpfTextViewHost.Close();
			}
		}

		// Token: 0x04001237 RID: 4663
		private readonly DocumentViewerContent emptyContent;

		// Token: 0x04001238 RID: 4664
		private SpanDataCollection<ReferenceAndId> spanReferenceCollection;

		// Token: 0x04001239 RID: 4665
		private readonly CachedColorsList cachedColorsList;

		// Token: 0x0400123A RID: 4666
		private readonly IContentType defaultContentType;

		// Token: 0x0400123B RID: 4667
		private readonly IDsWpfTextViewHost wpfTextViewHost;

		// Token: 0x0400123C RID: 4668
		private readonly IDocumentViewerHelper textEditorHelper;

		// Token: 0x0400123D RID: 4669
		private static readonly string[] defaultRoles = new string[]
		{
			"ANALYZABLE",
			"DEBUGGABLE",
			"DOCUMENT",
			"INTERACTIVE",
			"STRUCTURED",
			"ZOOMABLE",
			"dnSpy-DocumentViewer",
			"dnSpy-CanHaveBackgroundImage",
			"dnSpy-CanHaveIntellisenseControllers"
		};

		// Token: 0x0400123E RID: 4670
		private WaitAdorner __currentWaitAdorner;

		// Token: 0x0400123F RID: 4671
		private DocumentViewerControl.CurrentContent currentContent;

		// Token: 0x04001240 RID: 4672
		private static readonly Comparison<MethodSourceStatement> sortDelegate = new Comparison<MethodSourceStatement>(DocumentViewerControl.Sort);

		// Token: 0x02000BAE RID: 2990
		private readonly struct CurrentContent : IEquatable<DocumentViewerControl.CurrentContent>
		{
			// Token: 0x170012AB RID: 4779
			// (get) Token: 0x06004957 RID: 18775 RVA: 0x0010C919 File Offset: 0x0010AB19
			public DocumentViewerContent Content { get; }

			// Token: 0x06004958 RID: 18776 RVA: 0x0010C921 File Offset: 0x0010AB21
			public CurrentContent(DocumentViewerContent content, IContentType contentType)
			{
				this.Content = content;
				this.contentType = contentType;
			}

			// Token: 0x06004959 RID: 18777 RVA: 0x0010C931 File Offset: 0x0010AB31
			public bool Equals(DocumentViewerControl.CurrentContent other)
			{
				return this.Content == other.Content && this.contentType == other.contentType;
			}

			// Token: 0x040021E5 RID: 8677
			private readonly IContentType contentType;
		}

		// Token: 0x02000BAF RID: 2991
		private sealed class GoToHelper
		{
			// Token: 0x0600495A RID: 18778 RVA: 0x0010C954 File Offset: 0x0010AB54
			public GoToHelper(DocumentViewerControl owner, SpanData<ReferenceInfo> spanData, bool newTab, bool followLocalRefs, bool canRecordHistory, bool canFollowReference, MoveCaretOptions options)
			{
				this.owner = owner;
				this.spanData = spanData;
				this.newTab = newTab;
				this.followLocalRefs = followLocalRefs;
				this.canRecordHistory = canRecordHistory;
				this.canFollowReference = canFollowReference;
				this.options = options;
				owner.TextView.ViewportHeightChanged += this.TextView_ViewportHeightChanged;
			}

			// Token: 0x0600495B RID: 18779 RVA: 0x0010C9B4 File Offset: 0x0010ABB4
			private void TextView_ViewportHeightChanged(object sender, EventArgs e)
			{
				this.owner.TextView.ViewportHeightChanged -= this.TextView_ViewportHeightChanged;
				this.owner.GoToCore(this.spanData, this.newTab, this.followLocalRefs, this.canRecordHistory, this.canFollowReference, this.options);
			}

			// Token: 0x040021E6 RID: 8678
			private readonly DocumentViewerControl owner;

			// Token: 0x040021E7 RID: 8679
			private readonly SpanData<ReferenceInfo> spanData;

			// Token: 0x040021E8 RID: 8680
			private readonly bool newTab;

			// Token: 0x040021E9 RID: 8681
			private readonly bool followLocalRefs;

			// Token: 0x040021EA RID: 8682
			private readonly bool canRecordHistory;

			// Token: 0x040021EB RID: 8683
			private readonly bool canFollowReference;

			// Token: 0x040021EC RID: 8684
			private readonly MoveCaretOptions options;
		}

		// Token: 0x02000BB0 RID: 2992
		private sealed class ReferencePosition
		{
			// Token: 0x170012AC RID: 4780
			// (get) Token: 0x0600495C RID: 18780 RVA: 0x0010CA0D File Offset: 0x0010AC0D
			public MethodSourceStatement? MethodSourceStatement { get; }

			// Token: 0x170012AD RID: 4781
			// (get) Token: 0x0600495D RID: 18781 RVA: 0x0010CA15 File Offset: 0x0010AC15
			public SpanData<ReferenceInfo>? SpanData { get; }

			// Token: 0x0600495E RID: 18782 RVA: 0x0010CA1D File Offset: 0x0010AC1D
			public ReferencePosition(SpanData<ReferenceInfo> spanData)
			{
				this.SpanData = new SpanData<ReferenceInfo>?(spanData);
			}

			// Token: 0x0600495F RID: 18783 RVA: 0x0010CA34 File Offset: 0x0010AC34
			public ReferencePosition(IList<MethodSourceStatement> methodSourceStatements)
			{
				this.MethodSourceStatement = ((methodSourceStatements.Count > 0) ? new MethodSourceStatement?(methodSourceStatements[0]) : null);
			}
		}
	}
}
