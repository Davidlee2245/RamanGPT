using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.Operations;
using dnSpy.Contracts.Text.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Text.Operations;
using dnSpy.Text.Operations;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200013F RID: 319
	internal sealed class ReplEditor : IReplEditor2, IReplEditor, ICommandTargetCollectionProvider, IUIObjectProvider2, IUIObjectProvider, IDisposable
	{
		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0002FD43 File Offset: 0x0002DF43
		public object UIObject
		{
			get
			{
				return this.wpfTextViewHost.HostControl;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0002FD50 File Offset: 0x0002DF50
		public IInputElement FocusedElement
		{
			get
			{
				return this.wpfTextView.VisualElement;
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0002FD5D File Offset: 0x0002DF5D
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.wpfTextView.VisualElement;
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0002FD6A File Offset: 0x0002DF6A
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x0002FD72 File Offset: 0x0002DF72
		public object Tag { get; set; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0002FD7B File Offset: 0x0002DF7B
		public IReplEditorOperations ReplEditorOperations { get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0002FD83 File Offset: 0x0002DF83
		public ICommandTargetCollection CommandTarget
		{
			get
			{
				return this.wpfTextView.CommandTarget;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0002FD90 File Offset: 0x0002DF90
		public IDsWpfTextView TextView
		{
			get
			{
				return this.wpfTextViewHost.TextView;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0002FD9D File Offset: 0x0002DF9D
		public IDsWpfTextViewHost TextViewHost
		{
			get
			{
				return this.wpfTextViewHost;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x0002FDA5 File Offset: 0x0002DFA5
		public string PrimaryPrompt { get; }

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0002FDAD File Offset: 0x0002DFAD
		public string SecondaryPrompt { get; }

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x0002FDB5 File Offset: 0x0002DFB5
		public IClassificationType TextClassificationType { get; }

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0002FDBD File Offset: 0x0002DFBD
		public IClassificationType ReplPrompt1ClassificationType { get; }

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x0002FDC5 File Offset: 0x0002DFC5
		public IClassificationType ReplPrompt2ClassificationType { get; }

		// Token: 0x06000A48 RID: 2632 RVA: 0x0002FDD0 File Offset: 0x0002DFD0
		public ReplEditor(ReplEditorOptions options, IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOperationsFactoryService editorOperationsFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, IThemeClassificationTypeService themeClassificationTypeService, IPickSaveFilename pickSaveFilename, ITextViewUndoManagerProvider textViewUndoManagerProvider)
		{
			this.dispatcher = Dispatcher.CurrentDispatcher;
			this.pickSaveFilename = pickSaveFilename;
			options = (((options != null) ? options.Clone() : null) ?? new ReplEditorOptions());
			options.CreateGuidObjects = CommonGuidObjectsProvider.Create(options.CreateGuidObjects, new ReplEditor.GuidObjectsProvider(this));
			this.PrimaryPrompt = options.PrimaryPrompt;
			this.SecondaryPrompt = options.SecondaryPrompt;
			this.subBuffers = new List<ReplSubBuffer>();
			this.cachedColorsList = new CachedColorsList();
			this.TextClassificationType = classificationTypeRegistryService.GetClassificationType("text");
			this.ReplPrompt1ClassificationType = classificationTypeRegistryService.GetClassificationType("Theme-ReplPrompt1");
			this.ReplPrompt2ClassificationType = classificationTypeRegistryService.GetClassificationType("Theme-ReplPrompt2");
			IContentType contentType = contentTypeRegistryService.GetContentType(options.ContentType, options.ContentTypeString) ?? textBufferFactoryService.TextContentType;
			ITextBuffer textBuffer = textBufferFactoryService.CreateTextBuffer(contentType);
			CachedColorsListTaggerProvider.AddColorizer(textBuffer, this.cachedColorsList);
			ITextViewRoleSet roles = dsTextEditorFactoryService.CreateTextViewRoleSet(options.Roles);
			IDsWpfTextView textView = dsTextEditorFactoryService.CreateTextView(textBuffer, roles, editorOptionsFactoryService.GlobalOptions, options);
			IDsWpfTextViewHost wpfTextViewHost = dsTextEditorFactoryService.CreateTextViewHost(textView, false);
			this.wpfTextViewHost = wpfTextViewHost;
			this.wpfTextView = wpfTextViewHost.TextView;
			this.textViewUndoManager = textViewUndoManagerProvider.GetTextViewUndoManager(this.wpfTextView);
			ReplEditorUtils.AddInstance(this, this.wpfTextView);
			this.wpfTextView.Options.SetOptionValue<string>(DefaultWpfViewOptions.AppearanceCategory, "text");
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.DragDropEditingId, false);
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.UseVirtualSpaceId, false);
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultDsTextViewOptions.AllowBoxSelectionId, false);
			this.wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			this.wpfTextView.TextBuffer.ChangedLowPriority += this.TextBuffer_ChangedLowPriority;
			this.wpfTextView.Closed += this.WpfTextView_Closed;
			this.wpfTextView.TextBuffer.Changed += this.TextBuffer_Changed;
			this.AddNewDocument();
			this.WriteOffsetOfPrompt(null, true);
			this.ReplEditorOperations = new ReplEditorOperations(this, this.wpfTextView, editorOperationsFactoryService);
			this.wpfTextView.VisualElement.Loaded += this.WpfTextView_Loaded;
			this.UpdateRefreshScreenOnChange();
			CustomLineNumberMargin.SetOwner(this.wpfTextView, new ReplCustomLineNumberMarginOwner(this, themeClassificationTypeService));
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0003006C File Offset: 0x0002E26C
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.StopRefreshTimer();
			this.wpfTextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.wpfTextView.TextBuffer.ChangedLowPriority -= this.TextBuffer_ChangedLowPriority;
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.TextBuffer.Changed -= this.TextBuffer_Changed;
			this.wpfTextView.VisualElement.Loaded -= this.WpfTextView_Loaded;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x00030106 File Offset: 0x0002E306
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "IReplEditor/RefreshScreenOnChange")
			{
				this.UpdateRefreshScreenOnChange();
			}
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00030120 File Offset: 0x0002E320
		private void UpdateRefreshScreenOnChange()
		{
			if (!this.wpfTextView.Options.IsReplRefreshScreenOnChangeEnabled())
			{
				this.StopRefreshTimer();
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0003013A File Offset: 0x0002E33A
		private void TextBuffer_ChangedLowPriority(object sender, TextContentChangedEventArgs e)
		{
			this.wpfTextView.VisualElement.Dispatcher.VerifyAccess();
			if (this.ChangedUserInput(e))
			{
				this.DelayScreenRefresh();
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00030160 File Offset: 0x0002E360
		private bool ChangedUserInput(TextContentChangedEventArgs e)
		{
			if (this.OffsetOfPrompt == null)
			{
				return false;
			}
			int offs = this.OffsetOfPrompt.Value;
			using (IEnumerator<ITextChange> enumerator = e.Changes.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.OldEnd > offs)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000301D8 File Offset: 0x0002E3D8
		private void StopRefreshTimer()
		{
			DispatcherTimer dispatcherTimer = this.screenRefreshTimer;
			if (dispatcherTimer != null)
			{
				dispatcherTimer.Stop();
			}
			this.screenRefreshTimer = null;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000301F4 File Offset: 0x0002E3F4
		private void DelayScreenRefresh()
		{
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			if (this.screenRefreshTimer != null)
			{
				return;
			}
			int ms = this.wpfTextView.Options.GetReplRefreshScreenOnChangeWaitMilliSeconds();
			if (ms > 0)
			{
				this.screenRefreshTimer = new DispatcherTimer(TimeSpan.FromMilliseconds((double)ms), DispatcherPriority.Normal, new EventHandler(this.RefreshScreenHandler), this.wpfTextView.VisualElement.Dispatcher);
				return;
			}
			this.RefreshScreen();
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x00030264 File Offset: 0x0002E464
		private void RefreshScreen()
		{
			if (this.OffsetOfPrompt == null)
			{
				return;
			}
			int offs = this.OffsetOfPrompt.Value;
			ITextSnapshot snapshot = this.wpfTextView.TextSnapshot;
			this.wpfTextView.InvalidateClassifications(new SnapshotSpan(snapshot, Span.FromBounds(offs, snapshot.Length)));
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x000302BA File Offset: 0x0002E4BA
		private void RefreshScreenHandler(object sender, EventArgs e)
		{
			this.StopRefreshTimer();
			this.RefreshScreen();
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x000302C8 File Offset: 0x0002E4C8
		private void MoveToEnd()
		{
			this.MoveTo(this.wpfTextView.TextSnapshot.Length);
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x000302E0 File Offset: 0x0002E4E0
		private void MoveTo(int offset)
		{
			this.wpfTextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextView.TextSnapshot, offset));
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x00030304 File Offset: 0x0002E504
		private int CaretOffset
		{
			get
			{
				return this.wpfTextView.Caret.Position.BufferPosition.Position;
			}
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00030334 File Offset: 0x0002E534
		private void WriteOffsetOfPrompt(int? newValue, bool force = false)
		{
			if (force || this.OffsetOfPrompt != null != (newValue != null))
			{
				if (newValue == null)
				{
					this.scriptOutputCachedTextColorsCollection = new CachedTextColorsCollection();
					this.cachedColorsList.AddOrUpdate(this.wpfTextView.TextSnapshot.Length, this.scriptOutputCachedTextColorsCollection);
				}
				else
				{
					this.scriptOutputCachedTextColorsCollection = null;
				}
			}
			this.OffsetOfPrompt = newValue;
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x000303A0 File Offset: 0x0002E5A0
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x000303A8 File Offset: 0x0002E5A8
		public int? OffsetOfPrompt { get; private set; }

		// Token: 0x06000A58 RID: 2648 RVA: 0x000303B4 File Offset: 0x0002E5B4
		public void Reset()
		{
			this.ClearPendingOutput();
			this.ClearUndoRedoHistory();
			this.CreateEmptyLastLineIfNeededAndMoveCaret();
			if (this.OffsetOfPrompt != null)
			{
				this.AddCodeSubBuffer();
			}
			this.scriptOutputCachedTextColorsCollection = null;
			this.WriteOffsetOfPrompt(null, true);
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000A59 RID: 2649 RVA: 0x00030400 File Offset: 0x0002E600
		public bool IsAtEditingPosition
		{
			get
			{
				return this.IsCommandMode && this.CaretOffset >= this.OffsetOfPrompt.Value;
			}
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x00030430 File Offset: 0x0002E630
		public int FilterOffset(int offset)
		{
			if (offset < this.OffsetOfPrompt.Value)
			{
				offset = this.OffsetOfPrompt.Value;
			}
			ITextSnapshotLine line = this.wpfTextView.TextSnapshot.GetLineFromPosition(offset);
			string prefixString = (line.Start.Position == this.OffsetOfPrompt.Value) ? this.PrimaryPrompt : this.SecondaryPrompt;
			if (offset - line.Start.Position < prefixString.Length)
			{
				offset = line.Start.Position + prefixString.Length;
			}
			if (offset > this.wpfTextView.TextSnapshot.Length)
			{
				offset = this.wpfTextView.TextSnapshot.Length;
			}
			return offset;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x000304F2 File Offset: 0x0002E6F2
		public void ClearInput()
		{
			this.ClearCurrentInput(false);
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x000304FC File Offset: 0x0002E6FC
		private void ClearCurrentInput(bool removePrompt)
		{
			if (!this.IsCommandMode)
			{
				return;
			}
			int offs = removePrompt ? this.OffsetOfPrompt.Value : this.FilterOffset(this.OffsetOfPrompt.Value);
			this.MoveTo(offs);
			Span span = Span.FromBounds(offs, this.wpfTextView.TextSnapshot.Length);
			if (removePrompt)
			{
				int? oldValue = this.OffsetOfPrompt;
				this.OffsetOfPrompt = null;
				this.wpfTextView.TextBuffer.Delete(span);
				this.wpfTextView.Caret.EnsureVisible();
				this.SearchText = string.Empty;
				this.OffsetOfPrompt = oldValue;
				this.WriteOffsetOfPrompt(null, false);
			}
			else
			{
				this.wpfTextView.TextBuffer.Delete(span);
				this.wpfTextView.Caret.EnsureVisible();
				this.SearchText = string.Empty;
			}
			this.wpfTextView.Selection.Clear();
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000305F4 File Offset: 0x0002E7F4
		public bool TrySubmit(bool force)
		{
			string input = this.CurrentInput;
			if (!force && !this.CommandHandler.IsCommand(input))
			{
				return false;
			}
			this.SearchText = string.Empty;
			if (!string2.IsNullOrEmpty(input))
			{
				this.replCommands.Add(input);
			}
			this.RawAppend(Environment.NewLine);
			this.MoveToEnd();
			this.wpfTextView.Caret.EnsureVisible();
			this.AddCodeSubBuffer();
			this.WriteOffsetOfPrompt(null, false);
			this.ClearUndoRedoHistory();
			this.wpfTextView.Caret.EnsureVisible();
			this.commandVersion++;
			this.CommandHandler.ExecuteCommand(input);
			return true;
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000306A8 File Offset: 0x0002E8A8
		private string CurrentInput
		{
			get
			{
				if (!this.IsCommandMode)
				{
					return string.Empty;
				}
				string s = this.wpfTextView.TextBuffer.CurrentSnapshot.GetText(this.OffsetOfPrompt.Value, this.wpfTextView.TextSnapshot.Length - this.OffsetOfPrompt.Value);
				return this.ToInputString(s, this.PrimaryPrompt);
			}
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x00030714 File Offset: 0x0002E914
		private string ToInputString(string text, string prefixString)
		{
			StringBuilder sb = new StringBuilder(text.Length);
			int so = 0;
			while (so < text.Length)
			{
				int nlOffs = text.IndexOfAny(LineConstants.newLineChars, so);
				if (nlOffs < 0)
				{
					if (text.Length - so >= prefixString.Length)
					{
						so += prefixString.Length;
					}
					sb.Append(text, so, text.Length - so);
					break;
				}
				int soNext = nlOffs;
				int nlLen = (text[soNext] == '\r' && soNext + 1 < text.Length && text[soNext + 1] == '\n') ? 2 : 1;
				soNext += nlLen;
				if (nlOffs - so >= prefixString.Length)
				{
					so += prefixString.Length;
				}
				sb.Append(text, so, soNext - so);
				so = soNext;
				prefixString = this.SecondaryPrompt;
			}
			return sb.ToString();
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x000307DF File Offset: 0x0002E9DF
		public bool CanClearScreen
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x000307E4 File Offset: 0x0002E9E4
		public void ClearScreen()
		{
			if (!this.CanClearScreen)
			{
				return;
			}
			this.ClearPendingOutput();
			bool flag = this.OffsetOfPrompt != null;
			this.AddNewDocument();
			this.ClearUndoRedoHistory();
			this.WriteOffsetOfPrompt(null, true);
			if (flag)
			{
				this.PrintPrompt();
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00030832 File Offset: 0x0002EA32
		public bool CanSaveText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00030835 File Offset: 0x0002EA35
		public void SaveText(string filenameNoExtension, string fileExtension, string filesFilter)
		{
			if (filenameNoExtension == null)
			{
				throw new ArgumentNullException("filenameNoExtension");
			}
			if (fileExtension == null)
			{
				throw new ArgumentNullException("fileExtension");
			}
			if (!this.CanSaveText)
			{
				return;
			}
			this.SaveToFile(filenameNoExtension, fileExtension, filesFilter, this.TextView.TextSnapshot.GetText());
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00030875 File Offset: 0x0002EA75
		public bool CanSaveCode
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00030878 File Offset: 0x0002EA78
		public void SaveCode(string filenameNoExtension, string fileExtension, string filesFilter)
		{
			if (filenameNoExtension == null)
			{
				throw new ArgumentNullException("filenameNoExtension");
			}
			if (fileExtension == null)
			{
				throw new ArgumentNullException("fileExtension");
			}
			if (!this.CanSaveCode)
			{
				return;
			}
			this.SaveToFile(filenameNoExtension, fileExtension, filesFilter, this.GetCode());
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x000308B0 File Offset: 0x0002EAB0
		private void SaveToFile(string filenameNoExtension, string fileExtension, string filesFilter, string fileContents)
		{
			if (fileExtension.Length > 0 && fileExtension[0] == '.')
			{
				fileExtension = fileExtension.Substring(1);
			}
			string filename = this.pickSaveFilename.GetFilename(filenameNoExtension + "." + fileExtension, fileExtension, filesFilter);
			if (filename == null)
			{
				return;
			}
			try
			{
				File.WriteAllText(filename, fileContents);
			}
			catch (Exception ex)
			{
				MsgBox.Instance.Show(ex, null, null);
			}
		}

		// Token: 0x06000A67 RID: 2663 RVA: 0x00030924 File Offset: 0x0002EB24
		private void AddNewDocument()
		{
			this.docVersion++;
			CommandTextChangedState commandTextChangedState = this.prevCommandTextChangedState;
			if (commandTextChangedState != null)
			{
				commandTextChangedState.Cancel();
			}
			this.subBuffers.Clear();
			this.scriptOutputCachedTextColorsCollection = null;
			this.cachedColorsList.Clear();
			this.OffsetOfPrompt = null;
			this.wpfTextView.TextBuffer.Replace(new Span(0, this.wpfTextView.TextBuffer.CurrentSnapshot.Length), string.Empty);
			this.ClearUndoRedoHistory();
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x000309B4 File Offset: 0x0002EBB4
		private void TextBuffer_Changed(object sender, TextContentChangedEventArgs e)
		{
			ReplEditor.<TextBuffer_Changed>d__85 <TextBuffer_Changed>d__;
			<TextBuffer_Changed>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
			<TextBuffer_Changed>d__.<>4__this = this;
			<TextBuffer_Changed>d__.e = e;
			<TextBuffer_Changed>d__.<>1__state = -1;
			<TextBuffer_Changed>d__.<>t__builder.Start<ReplEditor.<TextBuffer_Changed>d__85>(ref <TextBuffer_Changed>d__);
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x000309F3 File Offset: 0x0002EBF3
		private ReplCommandInput CreateReplCommandInput(TextContentChangedEventArgs e)
		{
			if (!this.IsCommandMode)
			{
				return null;
			}
			if (e.Changes.Count == 0)
			{
				return null;
			}
			return new ReplCommandInput(this.CurrentInput);
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00030A19 File Offset: 0x0002EC19
		public bool CanSelectPreviousCommand
		{
			get
			{
				return this.IsCommandMode && this.replCommands.CanSelectPrevious;
			}
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x00030A30 File Offset: 0x0002EC30
		public void SelectPreviousCommand()
		{
			if (!this.CanSelectPreviousCommand)
			{
				return;
			}
			this.replCommands.SelectPrevious(null);
			this.UpdateCommand(true);
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x00030A4F File Offset: 0x0002EC4F
		public bool CanSelectNextCommand
		{
			get
			{
				return this.IsCommandMode && this.replCommands.CanSelectNext;
			}
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x00030A66 File Offset: 0x0002EC66
		public void SelectNextCommand()
		{
			if (!this.CanSelectNextCommand)
			{
				return;
			}
			this.replCommands.SelectNext(null);
			this.UpdateCommand(true);
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x00030A88 File Offset: 0x0002EC88
		// (set) Token: 0x06000A6F RID: 2671 RVA: 0x00030AAE File Offset: 0x0002ECAE
		public string SearchText
		{
			get
			{
				string result;
				if ((result = this.searchText) == null)
				{
					result = (this.searchText = this.CurrentInput);
				}
				return result;
			}
			set
			{
				this.searchText = value;
			}
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x00030AB7 File Offset: 0x0002ECB7
		public void SelectSameTextPreviousCommand()
		{
			if (!this.IsCommandMode)
			{
				return;
			}
			this.replCommands.SelectPrevious(this.SearchText);
			this.UpdateCommand(false);
		}

		// Token: 0x06000A71 RID: 2673 RVA: 0x00030ADB File Offset: 0x0002ECDB
		public void SelectSameTextNextCommand()
		{
			if (!this.IsCommandMode)
			{
				return;
			}
			this.replCommands.SelectNext(this.SearchText);
			this.UpdateCommand(false);
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x00030B00 File Offset: 0x0002ED00
		private void UpdateCommand(bool clearSearchText)
		{
			if (!this.IsCommandMode)
			{
				return;
			}
			string command = this.replCommands.SelectedCommand;
			if (command == null)
			{
				return;
			}
			this.MoveToEnd();
			if (this.CurrentInput.Equals(command))
			{
				return;
			}
			this.wpfTextView.Selection.Clear();
			this.ReplEditorOperations.AddUserInput(Span.FromBounds(this.FilterOffset(this.OffsetOfPrompt.Value), this.wpfTextView.TextSnapshot.Length), command, clearSearchText);
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x00030B81 File Offset: 0x0002ED81
		private void RawAppend(string text)
		{
			this.wpfTextView.TextBuffer.Insert(this.wpfTextView.TextSnapshot.Length, text);
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x00030BA8 File Offset: 0x0002EDA8
		private void FlushScriptOutputUIThread()
		{
			this.dispatcher.VerifyAccess();
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			CaretPosition caretPos = this.wpfTextView.Caret.Position;
			bool caretIsInEditingArea = this.OffsetOfPrompt != null && this.CaretOffset >= this.OffsetOfPrompt.Value;
			ColorAndText[] newPendingOutput = null;
			StringBuilder sb = new StringBuilder();
			object obj = this.pendingScriptOutputLock;
			lock (obj)
			{
				this.pendingScriptOutput_dispatching = false;
				newPendingOutput = this.pendingScriptOutput.ToArray();
				this.pendingScriptOutput.Clear();
			}
			string currentCommand = null;
			bool isCommandMode = this.IsCommandMode;
			if (isCommandMode)
			{
				currentCommand = this.CurrentInput;
				this.cachedColorsList.RemoveLastCachedTextColorsCollection();
				this.ClearCurrentInput(true);
			}
			if (newPendingOutput != null)
			{
				foreach (ColorAndText info in newPendingOutput)
				{
					sb.Append(info.Text);
					CachedTextColorsCollection cachedTextColorsCollection = this.scriptOutputCachedTextColorsCollection;
					if (cachedTextColorsCollection != null)
					{
						cachedTextColorsCollection.Append(info.Color, info.Text);
					}
				}
			}
			this.RawAppend(sb.ToString());
			this.MoveToEnd();
			if (isCommandMode)
			{
				int posBeforeNewLine = this.wpfTextView.TextSnapshot.Length;
				this.CreateEmptyLastLineIfNeededAndMoveCaret();
				int extraLen = this.wpfTextView.TextSnapshot.Length - posBeforeNewLine;
				this.PrintPrompt();
				this.ReplEditorOperations.AddUserInput(currentCommand, true);
				if (caretIsInEditingArea)
				{
					SnapshotPoint newPos = new SnapshotPoint(this.wpfTextView.TextSnapshot, caretPos.BufferPosition.Position + sb.Length + extraLen);
					this.wpfTextView.Caret.MoveTo(newPos, caretPos.Affinity);
				}
			}
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x00030D94 File Offset: 0x0002EF94
		private void WpfTextView_Loaded(object sender, RoutedEventArgs e)
		{
			this.wpfTextView.VisualElement.Loaded -= this.WpfTextView_Loaded;
			if (this.wpfTextView.TextSnapshot.Length != 0)
			{
				this.wpfTextView.DisplayTextLineContainingBufferPosition(new SnapshotPoint(this.wpfTextView.TextSnapshot, 0), 0.0, ViewRelativePosition.Top);
				this.wpfTextView.Caret.EnsureVisible();
			}
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x00030E08 File Offset: 0x0002F008
		private void FlushScriptOutput()
		{
			if (!this.dispatcher.CheckAccess())
			{
				object obj = this.pendingScriptOutputLock;
				lock (obj)
				{
					if (this.pendingScriptOutput_dispatching)
					{
						return;
					}
					this.pendingScriptOutput_dispatching = true;
					try
					{
						this.dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.FlushScriptOutputUIThread));
						return;
					}
					catch
					{
						this.pendingScriptOutput_dispatching = false;
						throw;
					}
				}
			}
			this.FlushScriptOutputUIThread();
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x00030E98 File Offset: 0x0002F098
		private void ClearPendingOutput()
		{
			object obj = this.pendingScriptOutputLock;
			lock (obj)
			{
				this.pendingScriptOutput = new List<ColorAndText>();
				this.pendingScriptOutput_dispatching = false;
			}
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x00030EE4 File Offset: 0x0002F0E4
		void IReplEditor.OutputPrint(string text, TextColor color, bool startOnNewLine)
		{
			((IReplEditor)this).OutputPrint(text, color.Box(), startOnNewLine);
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x00030EF4 File Offset: 0x0002F0F4
		void IReplEditor.OutputPrint(string text, object color, bool startOnNewLine)
		{
			if (string2.IsNullOrEmpty(text))
			{
				return;
			}
			object obj = this.pendingScriptOutputLock;
			lock (obj)
			{
				if (startOnNewLine)
				{
					if (this.pendingScriptOutput.Count > 0)
					{
						ColorAndText last = this.pendingScriptOutput[this.pendingScriptOutput.Count - 1];
						if (last.Text.Length > 0 && last.Text[last.Text.Length - 1] != '\n')
						{
							this.pendingScriptOutput.Add(new ColorAndText(BoxedTextColor.Text, Environment.NewLine));
						}
					}
					else if (this.LastLine.Length != 0)
					{
						this.pendingScriptOutput.Add(new ColorAndText(BoxedTextColor.Text, Environment.NewLine));
					}
				}
				this.pendingScriptOutput.Add(new ColorAndText(color, text));
			}
			this.FlushScriptOutput();
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x00030FEC File Offset: 0x0002F1EC
		void IReplEditor.OutputPrintLine(string text, TextColor color, bool startOnNewLine)
		{
			((IReplEditor)this).OutputPrint(text + Environment.NewLine, color.Box(), startOnNewLine);
		}

		// Token: 0x06000A7B RID: 2683 RVA: 0x00031006 File Offset: 0x0002F206
		void IReplEditor.OutputPrintLine(string text, object color, bool startOnNewLine)
		{
			((IReplEditor)this).OutputPrint(text + Environment.NewLine, color, startOnNewLine);
		}

		// Token: 0x06000A7C RID: 2684 RVA: 0x0003101C File Offset: 0x0002F21C
		void IReplEditor.OutputPrint(IEnumerable<ColorAndText> text)
		{
			object obj = this.pendingScriptOutputLock;
			lock (obj)
			{
				this.pendingScriptOutput.AddRange(text);
			}
			this.FlushScriptOutput();
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00031068 File Offset: 0x0002F268
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00031079 File Offset: 0x0002F279
		public IReplCommandHandler CommandHandler
		{
			get
			{
				return this.replCommandHandler ?? ReplEditor.ReplCommandHandler.Null;
			}
			set
			{
				this.replCommandHandler = value;
			}
		}

		// Token: 0x06000A7F RID: 2687 RVA: 0x00031082 File Offset: 0x0002F282
		private void ClearUndoRedoHistory()
		{
			this.textViewUndoManager.ClearUndoHistory();
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000A80 RID: 2688 RVA: 0x0003108F File Offset: 0x0002F28F
		private ITextSnapshotLine LastLine
		{
			get
			{
				return this.wpfTextView.TextSnapshot.GetLineFromLineNumber(this.wpfTextView.TextSnapshot.LineCount - 1);
			}
		}

		// Token: 0x06000A81 RID: 2689 RVA: 0x000310B3 File Offset: 0x0002F2B3
		private void CreateEmptyLastLineIfNeededAndMoveCaret()
		{
			if (this.LastLine.Length != 0)
			{
				this.RawAppend(Environment.NewLine);
			}
			this.MoveToEnd();
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x000310E3 File Offset: 0x0002F2E3
		public void OnCommandExecuted()
		{
			this.PrintPrompt();
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x000310EC File Offset: 0x0002F2EC
		private void PrintPrompt()
		{
			if (this.OffsetOfPrompt != null)
			{
				return;
			}
			this.CreateEmptyLastLineIfNeededAndMoveCaret();
			this.AddOrUpdateOutputSubBuffer();
			this.WriteOffsetOfPrompt(new int?(this.wpfTextView.TextSnapshot.Length), false);
			this.CommandHandler.OnNewCommand();
			this.RawAppend(this.PrimaryPrompt);
			this.ClearUndoRedoHistory();
			this.MoveToEnd();
			this.wpfTextView.Caret.EnsureVisible();
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00031168 File Offset: 0x0002F368
		private bool IsCommandMode
		{
			get
			{
				return this.OffsetOfPrompt != null;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00031184 File Offset: 0x0002F384
		private bool IsExecMode
		{
			get
			{
				return this.OffsetOfPrompt == null;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x000311A4 File Offset: 0x0002F3A4
		public string GetCode()
		{
			int startOffset;
			int endOffset;
			if (this.TextView.Selection.IsEmpty)
			{
				startOffset = 0;
				endOffset = this.wpfTextView.TextSnapshot.Length;
			}
			else
			{
				startOffset = this.TextView.Selection.Start.Position;
				endOffset = this.TextView.Selection.End.Position;
			}
			if (endOffset <= startOffset)
			{
				return string.Empty;
			}
			StringBuilder sb = new StringBuilder();
			foreach (ReplSubBuffer buf in this.AllSubBuffers)
			{
				this.AddCode(sb, buf, startOffset, endOffset);
			}
			return sb.ToString();
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00031274 File Offset: 0x0002F474
		private void AddCode(StringBuilder sb, ReplSubBuffer buf, int startOffset, int endOffset)
		{
			if (buf.Kind != ReplBufferKind.Code)
			{
				return;
			}
			startOffset = Math.Max(startOffset, buf.Span.Start);
			endOffset = Math.Min(endOffset, buf.Span.End);
			if (startOffset >= endOffset)
			{
				return;
			}
			ITextSnapshotLine lineFromPosition = this.wpfTextView.TextSnapshot.GetLineFromPosition(buf.Span.Start);
			ITextSnapshotLine startLine = this.wpfTextView.TextSnapshot.GetLineFromPosition(startOffset);
			string prompt = (lineFromPosition.Start == startLine.Start) ? this.PrimaryPrompt : this.SecondaryPrompt;
			int offs = startOffset;
			while (offs < endOffset)
			{
				ITextSnapshotLine line = this.wpfTextView.TextSnapshot.GetLineFromPosition(offs);
				int skipChars = offs - line.Start.Position;
				if (skipChars < prompt.Length)
				{
					offs += prompt.Length - skipChars;
				}
				int eol = line.EndIncludingLineBreak.Position;
				int end = eol;
				if (end >= endOffset)
				{
					end = endOffset;
				}
				if (offs >= end)
				{
					break;
				}
				string s = this.wpfTextView.TextSnapshot.GetText(offs, end - offs);
				sb.Append(s);
				offs = eol;
				prompt = this.SecondaryPrompt;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x000313AA File Offset: 0x0002F5AA
		public bool CanCopyCode
		{
			get
			{
				return !this.wpfTextView.Selection.IsEmpty;
			}
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000313C0 File Offset: 0x0002F5C0
		public void CopyCode()
		{
			if (!this.CanCopyCode)
			{
				return;
			}
			string code = this.GetCode();
			if (code.Length > 0)
			{
				try
				{
					Clipboard.SetText(code.ToString());
				}
				catch (ExternalException)
				{
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00031408 File Offset: 0x0002F608
		private IEnumerable<ReplSubBuffer> AllSubBuffers
		{
			get
			{
				foreach (ReplSubBuffer b in this.subBuffers)
				{
					yield return b;
				}
				List<ReplSubBuffer>.Enumerator enumerator = default(List<ReplSubBuffer>.Enumerator);
				yield return this.ActiveSubBuffer;
				yield break;
				yield break;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00031418 File Offset: 0x0002F618
		private ReplSubBuffer ActiveSubBuffer
		{
			get
			{
				int startOffset = (this.subBuffers.Count == 0) ? 0 : this.subBuffers[this.subBuffers.Count - 1].Span.End;
				int endOffset = this.wpfTextView.TextSnapshot.Length;
				return new ReplSubBuffer(this.IsCommandMode ? ReplBufferKind.Code : ReplBufferKind.Output, startOffset, endOffset);
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0003147F File Offset: 0x0002F67F
		public void Dispose()
		{
			if (!this.wpfTextViewHost.IsClosed)
			{
				this.wpfTextViewHost.Close();
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0003149C File Offset: 0x0002F69C
		private void AddSubBuffer(ReplSubBuffer buffer)
		{
			if (buffer.Kind == ReplBufferKind.Output && buffer.Span.Length == 0)
			{
				return;
			}
			this.subBuffers.Add(buffer);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000314D0 File Offset: 0x0002F6D0
		private void AddCodeSubBuffer()
		{
			this.AddSubBuffer(new ReplSubBuffer(ReplBufferKind.Code, this.OffsetOfPrompt.Value, this.LastLine.Start.Position));
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0003150C File Offset: 0x0002F70C
		private void AddOrUpdateOutputSubBuffer()
		{
			int start = (this.subBuffers.Count == 0) ? 0 : this.subBuffers[this.subBuffers.Count - 1].Span.End;
			int end = this.LastLine.Start.Position;
			if (this.subBuffers.Count > 0 && this.subBuffers[this.subBuffers.Count - 1].Kind == ReplBufferKind.Output)
			{
				ReplSubBuffer buf = this.subBuffers[this.subBuffers.Count - 1];
				this.subBuffers[this.subBuffers.Count - 1] = new ReplSubBuffer(buf.Kind, buf.Span.Start, end);
				return;
			}
			this.AddSubBuffer(new ReplSubBuffer(ReplBufferKind.Output, start, this.LastLine.Start.Position));
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00031600 File Offset: 0x0002F800
		public ReplSubBufferInfo FindBuffer(int offset)
		{
			int bufferKindIndex = -1;
			foreach (ReplSubBuffer buf in this.AllSubBuffers)
			{
				if (buf.Kind != ReplBufferKind.Code)
				{
					bufferKindIndex = -1;
				}
				else
				{
					bufferKindIndex++;
				}
				if (buf.Span.Start <= offset && offset < buf.Span.End)
				{
					return new ReplSubBufferInfo(buf, bufferKindIndex);
				}
			}
			ReplSubBuffer active = this.ActiveSubBuffer;
			if (active.Kind != ReplBufferKind.Code)
			{
				bufferKindIndex = -1;
			}
			else
			{
				bufferKindIndex++;
			}
			if (active.Span.Start <= offset)
			{
				int end = active.Span.End;
				return new ReplSubBufferInfo(active, bufferKindIndex);
			}
			return new ReplSubBufferInfo(active, bufferKindIndex);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x000316D8 File Offset: 0x0002F8D8
		public bool CanReplace(SnapshotSpan span, string newText)
		{
			if (this.OffsetOfPrompt == null)
			{
				return false;
			}
			if (span.Span.Start < this.OffsetOfPrompt.Value)
			{
				return false;
			}
			if (newText.IndexOfAny(LineConstants.newLineChars) >= 0)
			{
				return false;
			}
			ITextSnapshotLine line = span.Start.GetContainingLine();
			if (span.End > line.End)
			{
				return false;
			}
			string prompt = (line.Start.Position == this.OffsetOfPrompt.Value) ? this.PrimaryPrompt : this.SecondaryPrompt;
			return span.Start.Position >= line.Start.Position + prompt.Length;
		}

		// Token: 0x04000374 RID: 884
		private readonly Dispatcher dispatcher;

		// Token: 0x04000375 RID: 885
		private readonly CachedColorsList cachedColorsList;

		// Token: 0x04000376 RID: 886
		private readonly IDsWpfTextViewHost wpfTextViewHost;

		// Token: 0x04000377 RID: 887
		private readonly IDsWpfTextView wpfTextView;

		// Token: 0x04000378 RID: 888
		private readonly ITextViewUndoManager textViewUndoManager;

		// Token: 0x04000379 RID: 889
		private readonly IPickSaveFilename pickSaveFilename;

		// Token: 0x0400037A RID: 890
		private DispatcherTimer screenRefreshTimer;

		// Token: 0x0400037B RID: 891
		private CachedTextColorsCollection scriptOutputCachedTextColorsCollection;

		// Token: 0x0400037D RID: 893
		private int commandVersion;

		// Token: 0x0400037E RID: 894
		private int docVersion;

		// Token: 0x0400037F RID: 895
		private CommandTextChangedState prevCommandTextChangedState;

		// Token: 0x04000380 RID: 896
		private readonly ReplCommands replCommands = new ReplCommands();

		// Token: 0x04000381 RID: 897
		private string searchText = string.Empty;

		// Token: 0x04000382 RID: 898
		private readonly object pendingScriptOutputLock = new object();

		// Token: 0x04000383 RID: 899
		private List<ColorAndText> pendingScriptOutput = new List<ColorAndText>();

		// Token: 0x04000384 RID: 900
		private bool pendingScriptOutput_dispatching;

		// Token: 0x04000385 RID: 901
		private IReplCommandHandler replCommandHandler;

		// Token: 0x04000386 RID: 902
		private readonly List<ReplSubBuffer> subBuffers;

		// Token: 0x020007FD RID: 2045
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003C77 RID: 15479 RVA: 0x000E96BB File Offset: 0x000E78BB
			public GuidObjectsProvider(ReplEditor replEditorUI)
			{
				this.replEditorUI = replEditorUI;
			}

			// Token: 0x06003C78 RID: 15480 RVA: 0x000E96CA File Offset: 0x000E78CA
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_REPL_EDITOR_GUID, this.replEditorUI);
				yield break;
			}

			// Token: 0x040018FA RID: 6394
			private readonly ReplEditor replEditorUI;
		}

		// Token: 0x020007FE RID: 2046
		private sealed class ReplCommandHandler : IReplCommandHandler
		{
			// Token: 0x06003C79 RID: 15481 RVA: 0x000E96DA File Offset: 0x000E78DA
			public void ExecuteCommand(string input)
			{
			}

			// Token: 0x06003C7A RID: 15482 RVA: 0x000E96DC File Offset: 0x000E78DC
			public bool IsCommand(string text)
			{
				return false;
			}

			// Token: 0x06003C7B RID: 15483 RVA: 0x000E96DF File Offset: 0x000E78DF
			public void OnNewCommand()
			{
			}

			// Token: 0x06003C7C RID: 15484 RVA: 0x000E96E1 File Offset: 0x000E78E1
			public Task OnCommandUpdatedAsync(IReplCommandInput command, CancellationToken cancellationToken)
			{
				return Task.CompletedTask;
			}

			// Token: 0x040018FB RID: 6395
			public static readonly IReplCommandHandler Null = new ReplEditor.ReplCommandHandler();
		}
	}
}
