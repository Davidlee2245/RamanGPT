using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000129 RID: 297
	internal sealed class LogEditor : ILogEditor, IUIObjectProvider2, IUIObjectProvider, IDisposable
	{
		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600098F RID: 2447 RVA: 0x0002BAD6 File Offset: 0x00029CD6
		public object UIObject
		{
			get
			{
				return this.wpfTextViewHost.HostControl;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0002BAE3 File Offset: 0x00029CE3
		public IInputElement FocusedElement
		{
			get
			{
				return this.wpfTextView.VisualElement;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000991 RID: 2449 RVA: 0x0002BAF0 File Offset: 0x00029CF0
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.wpfTextView.VisualElement;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002BAFD File Offset: 0x00029CFD
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0002BB05 File Offset: 0x00029D05
		public object Tag { get; set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0002BB0E File Offset: 0x00029D0E
		public IDsWpfTextView TextView
		{
			get
			{
				return this.wpfTextViewHost.TextView;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000995 RID: 2453 RVA: 0x0002BB1B File Offset: 0x00029D1B
		public IDsWpfTextViewHost TextViewHost
		{
			get
			{
				return this.wpfTextViewHost;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0002BB23 File Offset: 0x00029D23
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0002BB35 File Offset: 0x00029D35
		public WordWrapStyles WordWrapStyle
		{
			get
			{
				return this.wpfTextView.Options.WordWrapStyle();
			}
			set
			{
				this.wpfTextView.Options.SetOptionValue<WordWrapStyles>(DefaultTextViewOptions.WordWrapStyleId, value);
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002BB4D File Offset: 0x00029D4D
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0002BB5F File Offset: 0x00029D5F
		public bool ShowLineNumbers
		{
			get
			{
				return this.wpfTextView.Options.IsLineNumberMarginEnabled();
			}
			set
			{
				this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewHostOptions.LineNumberMarginId, value);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0002BB78 File Offset: 0x00029D78
		public LogEditor(LogEditorOptions options, IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService)
		{
			this.dispatcher = Dispatcher.CurrentDispatcher;
			this.cachedColorsList = new CachedColorsList();
			options = (((options != null) ? options.Clone() : null) ?? new LogEditorOptions());
			options.CreateGuidObjects = CommonGuidObjectsProvider.Create(options.CreateGuidObjects, new LogEditor.GuidObjectsProvider(this));
			IContentType contentType = contentTypeRegistryService.GetContentType(options.ContentType, options.ContentTypeString) ?? textBufferFactoryService.TextContentType;
			ITextBuffer textBuffer = textBufferFactoryService.CreateTextBuffer(contentType);
			CachedColorsListTaggerProvider.AddColorizer(textBuffer, this.cachedColorsList);
			List<string> rolesList = new List<string>(LogEditor.defaultRoles);
			rolesList.AddRange(options.ExtraRoles);
			ITextViewRoleSet roles = dsTextEditorFactoryService.CreateTextViewRoleSet(rolesList);
			IDsWpfTextView textView = dsTextEditorFactoryService.CreateTextView(textBuffer, roles, editorOptionsFactoryService.GlobalOptions, options);
			IDsWpfTextViewHost wpfTextViewHost = dsTextEditorFactoryService.CreateTextViewHost(textView, false);
			this.wpfTextViewHost = wpfTextViewHost;
			this.wpfTextView = wpfTextViewHost.TextView;
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.DragDropEditingId, false);
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.ViewProhibitUserInputId, true);
			this.wpfTextView.Options.SetOptionValue<bool>(DefaultTextViewOptions.AutoScrollId, true);
			this.SetNewDocument();
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0002BCB4 File Offset: 0x00029EB4
		private void SetNewDocument()
		{
			this.cachedTextColorsCollection = new CachedTextColorsCollection();
			this.wpfTextView.TextBuffer.Replace(new Span(0, this.wpfTextView.TextBuffer.CurrentSnapshot.Length), string.Empty);
			this.ClearUndoRedoHistory();
			this.cachedColorsList.Clear();
			this.cachedColorsList.Add(0, this.cachedTextColorsCollection);
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0002BD20 File Offset: 0x00029F20
		private void ClearUndoRedoHistory()
		{
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0002BD22 File Offset: 0x00029F22
		public void Clear()
		{
			this.ClearPendingOutput();
			this.SetNewDocument();
			this.wpfTextView.Selection.Clear();
			this.wpfTextView.Caret.MoveTo(new SnapshotPoint(this.wpfTextView.TextSnapshot, 0));
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0002BD62 File Offset: 0x00029F62
		public string GetText()
		{
			return this.wpfTextView.TextSnapshot.GetText();
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x0002BD74 File Offset: 0x00029F74
		public void Write(string text, object color)
		{
			this.OutputPrint(text, color, false);
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x0002BD7F File Offset: 0x00029F7F
		public void Write(string text, TextColor color)
		{
			this.OutputPrint(text, color.Box(), false);
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0002BD8F File Offset: 0x00029F8F
		public void WriteLine(string text, TextColor color)
		{
			this.WriteLine(text, color.Box());
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0002BD9E File Offset: 0x00029F9E
		public void WriteLine(string text, object color)
		{
			this.OutputPrint(text, color, false);
			this.OutputPrint(Environment.NewLine, color, false);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0002BDB8 File Offset: 0x00029FB8
		public void Write(IEnumerable<ColorAndText> text)
		{
			IList<ColorAndText> list = text as IList<ColorAndText>;
			if (list == null)
			{
				list = text.ToArray<ColorAndText>();
			}
			if (list.Count == 0)
			{
				return;
			}
			object obj = this.pendingOutputLock;
			lock (obj)
			{
				this.pendingOutput.AddRange(list);
			}
			this.FlushOutput();
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002BE20 File Offset: 0x0002A020
		private void OutputPrint(string text, object color, bool startOnNewLine = false)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			object obj = this.pendingOutputLock;
			lock (obj)
			{
				if (startOnNewLine)
				{
					if (this.pendingOutput.Count > 0)
					{
						ColorAndText last = this.pendingOutput[this.pendingOutput.Count - 1];
						if (last.Text.Length > 0 && last.Text[last.Text.Length - 1] != '\n')
						{
							this.pendingOutput.Add(new ColorAndText(BoxedTextColor.Text, Environment.NewLine));
						}
					}
					else if (this.LastLine.Length != 0)
					{
						this.pendingOutput.Add(new ColorAndText(BoxedTextColor.Text, Environment.NewLine));
					}
				}
				this.pendingOutput.Add(new ColorAndText(color, text));
			}
			this.FlushOutput();
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x0002BF18 File Offset: 0x0002A118
		private ITextSnapshotLine LastLine
		{
			get
			{
				return this.wpfTextView.TextSnapshot.GetLineFromLineNumber(this.wpfTextView.TextSnapshot.LineCount - 1);
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002BF3C File Offset: 0x0002A13C
		private void RawAppend(string text)
		{
			this.wpfTextView.TextBuffer.Insert(this.wpfTextView.TextSnapshot.Length, text);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002BF60 File Offset: 0x0002A160
		private void FlushOutputUIThread()
		{
			this.dispatcher.VerifyAccess();
			if (this.wpfTextViewHost.IsClosed)
			{
				return;
			}
			StringBuilder sb = new StringBuilder();
			object obj = this.pendingOutputLock;
			ColorAndText[] newPendingOutput;
			lock (obj)
			{
				this.pendingOutput_dispatching = false;
				newPendingOutput = this.pendingOutput.ToArray();
				this.pendingOutput.Clear();
			}
			foreach (ColorAndText info in newPendingOutput)
			{
				sb.Append(info.Text);
				this.cachedTextColorsCollection.Append(info.Color, info.Text);
			}
			if (sb.Length == 0)
			{
				return;
			}
			this.RawAppend(sb.ToString());
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002C034 File Offset: 0x0002A234
		private void FlushOutput()
		{
			if (!this.dispatcher.CheckAccess())
			{
				object obj = this.pendingOutputLock;
				lock (obj)
				{
					if (this.pendingOutput_dispatching)
					{
						return;
					}
					this.pendingOutput_dispatching = true;
					try
					{
						this.dispatcher.BeginInvoke(DispatcherPriority.Send, new Action(this.FlushOutputUIThread));
						return;
					}
					catch
					{
						this.pendingOutput_dispatching = false;
						throw;
					}
				}
			}
			this.FlushOutputUIThread();
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002C0C4 File Offset: 0x0002A2C4
		private void ClearPendingOutput()
		{
			object obj = this.pendingOutputLock;
			lock (obj)
			{
				this.pendingOutput = new List<ColorAndText>();
				this.pendingOutput_dispatching = false;
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002C110 File Offset: 0x0002A310
		public void Dispose()
		{
			if (!this.wpfTextViewHost.IsClosed)
			{
				this.wpfTextViewHost.Close();
			}
		}

		// Token: 0x04000332 RID: 818
		private readonly IDsWpfTextViewHost wpfTextViewHost;

		// Token: 0x04000333 RID: 819
		private readonly IDsWpfTextView wpfTextView;

		// Token: 0x04000334 RID: 820
		private readonly CachedColorsList cachedColorsList;

		// Token: 0x04000335 RID: 821
		private readonly Dispatcher dispatcher;

		// Token: 0x04000336 RID: 822
		private CachedTextColorsCollection cachedTextColorsCollection;

		// Token: 0x04000337 RID: 823
		private static readonly string[] defaultRoles = new string[]
		{
			"INTERACTIVE",
			"ZOOMABLE",
			"dnSpy-CanHaveCurrentLineHighlighter",
			"dnSpy-CanHaveBackgroundImage",
			"dnSpy-CanHaveLineNumberMargin",
			"dnSpy-LogEditor"
		};

		// Token: 0x04000338 RID: 824
		private readonly object pendingOutputLock = new object();

		// Token: 0x04000339 RID: 825
		private List<ColorAndText> pendingOutput = new List<ColorAndText>();

		// Token: 0x0400033A RID: 826
		private bool pendingOutput_dispatching;

		// Token: 0x020007F4 RID: 2036
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003C3E RID: 15422 RVA: 0x000E89C8 File Offset: 0x000E6BC8
			public GuidObjectsProvider(LogEditor logEditorUI)
			{
				this.logEditorUI = logEditorUI;
			}

			// Token: 0x06003C3F RID: 15423 RVA: 0x000E89D7 File Offset: 0x000E6BD7
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_LOG_EDITOR_GUID, this.logEditorUI);
				yield break;
			}

			// Token: 0x040018BF RID: 6335
			private readonly LogEditor logEditorUI;
		}
	}
}
