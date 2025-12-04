using System;
using System.Collections.Generic;
using System.Threading;
using dnSpy.Text.AvalonEdit;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text
{
	// Token: 0x0200003D RID: 61
	internal sealed class TextBuffer : ITextBuffer2, ITextBuffer, IPropertyOwner
	{
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001DE RID: 478 RVA: 0x0000DECD File Offset: 0x0000C0CD
		public IContentType ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		public void ChangeContentType(IContentType newContentType, object editTag)
		{
			this.VerifyAccess();
			if (newContentType == null)
			{
				throw new ArgumentNullException("newContentType");
			}
			if (this.contentType != newContentType)
			{
				IContentType oldContentType = this.contentType;
				this.contentType = newContentType;
				TextSnapshot beforeSnapshot = this.CurrentSnapshot;
				this.CreateNewCurrentSnapshot(Array.Empty<ITextChange>(), null, null);
				TextSnapshot afterSnapshot = this.CurrentSnapshot;
				EventHandler<ContentTypeChangedEventArgs> contentTypeChanged = this.ContentTypeChanged;
				if (contentTypeChanged == null)
				{
					return;
				}
				contentTypeChanged(this, new ContentTypeChangedEventArgs(beforeSnapshot, afterSnapshot, oldContentType, this.contentType, editTag));
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000DF54 File Offset: 0x0000C154
		private void CreateNewCurrentSnapshot(IList<ITextChange> changes, int? reiteratedVersionNumber = null, ITextSource afterTextSource = null)
		{
			if (changes != null)
			{
				this.currentTextVersion = this.currentTextVersion.SetChanges(changes, reiteratedVersionNumber);
			}
			ITextSource textSource = afterTextSource ?? this.Document.CreateSnapshot();
			TextImage textImage = new TextImage(this, textSource, this.currentTextVersion.ImageVersion);
			this.CurrentSnapshot = new TextSnapshot(textImage, this.ContentType, this, this.currentTextVersion);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
		ITextSnapshot ITextBuffer.CurrentSnapshot
		{
			get
			{
				return this.CurrentSnapshot;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000DFBC File Offset: 0x0000C1BC
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000DFC4 File Offset: 0x0000C1C4
		public TextSnapshot CurrentSnapshot { get; private set; }

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x060001E4 RID: 484 RVA: 0x0000DFD0 File Offset: 0x0000C1D0
		// (remove) Token: 0x060001E5 RID: 485 RVA: 0x0000E008 File Offset: 0x0000C208
		public event EventHandler<ContentTypeChangedEventArgs> ContentTypeChanged;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060001E6 RID: 486 RVA: 0x0000E040 File Offset: 0x0000C240
		// (remove) Token: 0x060001E7 RID: 487 RVA: 0x0000E078 File Offset: 0x0000C278
		public event EventHandler<TextContentChangedEventArgs> ChangedHighPriority;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060001E8 RID: 488 RVA: 0x0000E0B0 File Offset: 0x0000C2B0
		// (remove) Token: 0x060001E9 RID: 489 RVA: 0x0000E0E8 File Offset: 0x0000C2E8
		public event EventHandler<TextContentChangedEventArgs> Changed;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x060001EA RID: 490 RVA: 0x0000E120 File Offset: 0x0000C320
		// (remove) Token: 0x060001EB RID: 491 RVA: 0x0000E158 File Offset: 0x0000C358
		public event EventHandler<TextContentChangedEventArgs> ChangedLowPriority;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060001EC RID: 492 RVA: 0x0000E190 File Offset: 0x0000C390
		// (remove) Token: 0x060001ED RID: 493 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
		public event EventHandler<TextContentChangingEventArgs> Changing;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x060001EE RID: 494 RVA: 0x0000E200 File Offset: 0x0000C400
		// (remove) Token: 0x060001EF RID: 495 RVA: 0x0000E238 File Offset: 0x0000C438
		public event EventHandler PostChanged;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060001F0 RID: 496 RVA: 0x0000E270 File Offset: 0x0000C470
		// (remove) Token: 0x060001F1 RID: 497 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
		public event EventHandler<SnapshotSpanEventArgs> ReadOnlyRegionsChanged;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060001F2 RID: 498 RVA: 0x0000E2DD File Offset: 0x0000C4DD
		// (remove) Token: 0x060001F3 RID: 499 RVA: 0x0000E2E4 File Offset: 0x0000C4E4
		event EventHandler<TextContentChangedEventArgs> ITextBuffer2.ChangedOnBackground
		{
			add
			{
				throw new NotImplementedException();
			}
			remove
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000E2EB File Offset: 0x0000C4EB
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000E2F4 File Offset: 0x0000C4F4
		internal TextDocument Document
		{
			get
			{
				return this.document;
			}
			private set
			{
				if (this.document != null)
				{
					throw new InvalidOperationException();
				}
				this.document = value;
				this.CreateNewCurrentSnapshot(null, null, null);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000E327 File Offset: 0x0000C527
		public PropertyCollection Properties { get; }

		// Token: 0x060001F7 RID: 503 RVA: 0x0000E330 File Offset: 0x0000C530
		public TextBuffer(IContentType contentType, string text)
		{
			this.document = null;
			this.CurrentSnapshot = null;
			this.Properties = new PropertyCollection();
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.contentType = contentType;
			this.currentTextVersion = new TextVersion(this, (text != null) ? text.Length : 0, 0, 0, new object());
			this.Document = new TextDocument(text);
			this.Document.SetOwnerThread(null);
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000E3A9 File Offset: 0x0000C5A9
		public bool EditInProgress
		{
			get
			{
				return this.textEditInProgress != null;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000E3B4 File Offset: 0x0000C5B4
		public bool CheckEditAccess()
		{
			return this.CheckAccess();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000E3BC File Offset: 0x0000C5BC
		public ITextEdit CreateEdit()
		{
			return this.CreateEdit(EditOptions.None, null, null);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000E3E0 File Offset: 0x0000C5E0
		public ITextEdit CreateEdit(EditOptions options, int? reiteratedVersionNumber, object editTag)
		{
			this.VerifyAccess();
			if (this.EditInProgress)
			{
				throw new InvalidOperationException("An edit operation is in progress");
			}
			return this.textEditInProgress = new TextEdit(this, options, reiteratedVersionNumber, editTag);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000E418 File Offset: 0x0000C618
		internal void Cancel(TextEdit textEdit)
		{
			this.VerifyAccess();
			if (textEdit != this.textEditInProgress)
			{
				throw new InvalidOperationException();
			}
			this.textEditInProgress = null;
			EventHandler postChanged = this.PostChanged;
			if (postChanged == null)
			{
				return;
			}
			postChanged(this, EventArgs.Empty);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000E44C File Offset: 0x0000C64C
		public ITextSnapshot Delete(Span deleteSpan)
		{
			ITextSnapshot result;
			using (ITextEdit textEdit = this.CreateEdit())
			{
				textEdit.Delete(deleteSpan);
				result = textEdit.Apply();
			}
			return result;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000E48C File Offset: 0x0000C68C
		public ITextSnapshot Insert(int position, string text)
		{
			ITextSnapshot result;
			using (ITextEdit textEdit = this.CreateEdit())
			{
				textEdit.Insert(position, text);
				result = textEdit.Apply();
			}
			return result;
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000E4D0 File Offset: 0x0000C6D0
		public ITextSnapshot Replace(Span replaceSpan, string replaceWith)
		{
			ITextSnapshot result;
			using (ITextEdit textEdit = this.CreateEdit())
			{
				textEdit.Replace(replaceSpan, replaceWith);
				result = textEdit.Apply();
			}
			return result;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000E514 File Offset: 0x0000C714
		private bool RaiseChangingGetIsCanceled(object editTag)
		{
			EventHandler<TextContentChangingEventArgs> c = this.Changing;
			if (c == null)
			{
				return false;
			}
			Action<TextContentChangingEventArgs> cancelAction = null;
			TextContentChangingEventArgs args = new TextContentChangingEventArgs(this.CurrentSnapshot, editTag, cancelAction);
			Delegate[] invocationList = c.GetInvocationList();
			for (int i = 0; i < invocationList.Length; i++)
			{
				((EventHandler<TextContentChangingEventArgs>)invocationList[i])(this, args);
				if (args.Canceled)
				{
					break;
				}
			}
			return args.Canceled;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000E574 File Offset: 0x0000C774
		internal void ApplyChanges(TextEdit textEdit, List<ITextChange> changes, EditOptions options, int? reiteratedVersionNumber, object editTag)
		{
			this.VerifyAccess();
			if (textEdit != this.textEditInProgress)
			{
				throw new InvalidOperationException();
			}
			this.textEditInProgress = null;
			if (this.RaiseChangingGetIsCanceled(editTag))
			{
				EventHandler postChanged = this.PostChanged;
				if (postChanged == null)
				{
					return;
				}
				postChanged(this, EventArgs.Empty);
				return;
			}
			else
			{
				if (changes.Count != 0)
				{
					changes.Sort((ITextChange a, ITextChange b) => b.OldPosition - a.OldPosition);
					for (int i = 1; i < changes.Count; i++)
					{
						if (changes[i - 1].OldSpan.OverlapsWith(changes[i].OldSpan))
						{
							throw new InvalidOperationException("Two edit operations overlap");
						}
					}
					TextSnapshot beforeSnapshot = this.CurrentSnapshot;
					this.Document.BeginUpdate();
					foreach (ITextChange change in changes)
					{
						this.Document.Replace(change.OldPosition, change.OldLength, change.NewText);
					}
					this.Document.EndUpdate();
					this.CreateNewCurrentSnapshot(changes, reiteratedVersionNumber, this.Document.CreateSnapshot());
					TextSnapshot afterSnapshot = this.CurrentSnapshot;
					TextContentChangedEventArgs args = null;
					EventHandler<TextContentChangedEventArgs> changedHighPriority = this.ChangedHighPriority;
					if (changedHighPriority != null)
					{
						TextContentChangedEventArgs e;
						if ((e = args) == null)
						{
							e = (args = new TextContentChangedEventArgs(beforeSnapshot, afterSnapshot, options, editTag));
						}
						changedHighPriority(this, e);
					}
					EventHandler<TextContentChangedEventArgs> changed = this.Changed;
					if (changed != null)
					{
						TextContentChangedEventArgs e2;
						if ((e2 = args) == null)
						{
							e2 = (args = new TextContentChangedEventArgs(beforeSnapshot, afterSnapshot, options, editTag));
						}
						changed(this, e2);
					}
					EventHandler<TextContentChangedEventArgs> changedLowPriority = this.ChangedLowPriority;
					if (changedLowPriority != null)
					{
						TextContentChangedEventArgs e3;
						if ((e3 = args) == null)
						{
							e3 = new TextContentChangedEventArgs(beforeSnapshot, afterSnapshot, options, editTag);
						}
						changedLowPriority(this, e3);
					}
				}
				EventHandler postChanged2 = this.PostChanged;
				if (postChanged2 == null)
				{
					return;
				}
				postChanged2(this, EventArgs.Empty);
				return;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000E744 File Offset: 0x0000C944
		internal bool IsSafeToAccessDocumentFromSnapshot(TextImage snapshot)
		{
			return snapshot == this.CurrentSnapshot.TextImage && this.CheckAccess();
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000E75C File Offset: 0x0000C95C
		public void TakeThreadOwnership()
		{
			if (this.ownerThread != null && this.ownerThread != Thread.CurrentThread)
			{
				throw new InvalidOperationException();
			}
			this.ownerThread = Thread.CurrentThread;
			this.Document.SetOwnerThread(this.ownerThread);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000E795 File Offset: 0x0000C995
		private bool CheckAccess()
		{
			return this.ownerThread == null || this.ownerThread == Thread.CurrentThread;
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000E7AE File Offset: 0x0000C9AE
		private void VerifyAccess()
		{
			if (!this.CheckAccess())
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000E7BE File Offset: 0x0000C9BE
		public IReadOnlyRegionEdit CreateReadOnlyRegionEdit()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000E7C5 File Offset: 0x0000C9C5
		public bool IsReadOnly(int position)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000E7CC File Offset: 0x0000C9CC
		public bool IsReadOnly(int position, bool isEdit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000E7D3 File Offset: 0x0000C9D3
		public bool IsReadOnly(Span span)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600020A RID: 522 RVA: 0x0000E7DA File Offset: 0x0000C9DA
		public bool IsReadOnly(Span span, bool isEdit)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000E7E1 File Offset: 0x0000C9E1
		public NormalizedSpanCollection GetReadOnlyExtents(Span span)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040000AE RID: 174
		private IContentType contentType;

		// Token: 0x040000AF RID: 175
		private TextVersion currentTextVersion;

		// Token: 0x040000B8 RID: 184
		private TextDocument document;

		// Token: 0x040000BA RID: 186
		private TextEdit textEditInProgress;

		// Token: 0x040000BB RID: 187
		private Thread ownerThread;
	}
}
