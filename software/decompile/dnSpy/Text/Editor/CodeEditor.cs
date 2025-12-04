using System;
using System.Collections.Generic;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C6 RID: 198
	internal sealed class CodeEditor : ICodeEditor, IUIObjectProvider2, IUIObjectProvider, IDisposable
	{
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000214D1 File Offset: 0x0001F6D1
		public IDsWpfTextView TextView
		{
			get
			{
				return this.TextViewHost.TextView;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x000214DE File Offset: 0x0001F6DE
		public IDsWpfTextViewHost TextViewHost { get; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x000214E6 File Offset: 0x0001F6E6
		public ITextBuffer TextBuffer
		{
			get
			{
				return this.TextViewHost.TextView.TextBuffer;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x000214F8 File Offset: 0x0001F6F8
		public object UIObject
		{
			get
			{
				return this.TextViewHost.HostControl;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00021505 File Offset: 0x0001F705
		public IInputElement FocusedElement
		{
			get
			{
				return this.TextViewHost.TextView.VisualElement;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x00021517 File Offset: 0x0001F717
		public FrameworkElement ZoomElement
		{
			get
			{
				return this.TextViewHost.TextView.VisualElement;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00021529 File Offset: 0x0001F729
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00021531 File Offset: 0x0001F731
		public object Tag { get; set; }

		// Token: 0x06000742 RID: 1858 RVA: 0x0002153C File Offset: 0x0001F73C
		public CodeEditor(CodeEditorOptions options, IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService)
		{
			options = (((options != null) ? options.Clone() : null) ?? new CodeEditorOptions());
			options.CreateGuidObjects = CommonGuidObjectsProvider.Create(options.CreateGuidObjects, new CodeEditor.GuidObjectsProvider(this));
			IContentType contentType = contentTypeRegistryService.GetContentType(options.ContentType, options.ContentTypeString) ?? textBufferFactoryService.TextContentType;
			ITextBuffer textBuffer = options.TextBuffer;
			if (textBuffer == null)
			{
				textBuffer = textBufferFactoryService.CreateTextBuffer(contentType);
			}
			ITextViewRoleSet roles = dsTextEditorFactoryService.CreateTextViewRoleSet(options.Roles);
			IDsWpfTextView textView = dsTextEditorFactoryService.CreateTextView(textBuffer, roles, editorOptionsFactoryService.GlobalOptions, options);
			this.TextViewHost = dsTextEditorFactoryService.CreateTextViewHost(textView, false);
			this.TextViewHost.TextView.Options.SetOptionValue<string>(DefaultWpfViewOptions.AppearanceCategory, "text");
			this.TextViewHost.TextView.Options.SetOptionValue<bool>(DefaultDsTextViewOptions.RefreshScreenOnChangeId, true);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00021614 File Offset: 0x0001F814
		public void Dispose()
		{
			if (!this.TextViewHost.IsClosed)
			{
				this.TextViewHost.Close();
			}
		}

		// Token: 0x020007C3 RID: 1987
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003B3F RID: 15167 RVA: 0x000E5166 File Offset: 0x000E3366
			public GuidObjectsProvider(CodeEditor codeEditorUI)
			{
				this.codeEditor = codeEditorUI;
			}

			// Token: 0x06003B40 RID: 15168 RVA: 0x000E5175 File Offset: 0x000E3375
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_CODE_EDITOR_GUID, this.codeEditor);
				yield break;
			}

			// Token: 0x040017F6 RID: 6134
			private readonly CodeEditor codeEditor;
		}
	}
}
