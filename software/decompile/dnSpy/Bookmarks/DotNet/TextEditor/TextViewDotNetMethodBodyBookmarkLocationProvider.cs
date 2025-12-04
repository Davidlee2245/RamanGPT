using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Bookmarks.TextEditor;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.DotNet.TextEditor
{
	// Token: 0x02000742 RID: 1858
	[Export(typeof(TextViewBookmarkLocationProvider))]
	internal sealed class TextViewDotNetMethodBodyBookmarkLocationProvider : TextViewBookmarkLocationProvider
	{
		// Token: 0x060037ED RID: 14317 RVA: 0x000DAC44 File Offset: 0x000D8E44
		[ImportingConstructor]
		private TextViewDotNetMethodBodyBookmarkLocationProvider(Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory, IModuleIdProvider moduleIdProvider)
		{
			this.dotNetBookmarkLocationFactory = dotNetBookmarkLocationFactory;
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x000DAC5C File Offset: 0x000D8E5C
		public override TextViewBookmarkLocationResult? CreateLocation(IDocumentTab tab, ITextView textView, VirtualSnapshotPoint position)
		{
			IDocumentViewer documentViewer = tab.TryGetDocumentViewer();
			if (documentViewer == null)
			{
				return null;
			}
			IMethodDebugService methodDebugService = documentViewer.GetMethodDebugService();
			if (methodDebugService == null)
			{
				return null;
			}
			SnapshotPoint startPos = position.Position.GetContainingLine().Start;
			IList<MethodSourceStatement> methodStatements = methodDebugService.FindByTextPosition(startPos, FindByTextPositionOptions.None);
			if (methodStatements.Count == 0)
			{
				return null;
			}
			TextSpan textSpan = methodStatements[0].Statement.TextSpan;
			ITextSnapshot snapshot = textView.TextSnapshot;
			if (textSpan.End > snapshot.Length)
			{
				return null;
			}
			VirtualSnapshotSpan span = new VirtualSnapshotSpan(new SnapshotSpan(snapshot, new Span(textSpan.Start, textSpan.Length)));
			MethodSourceStatement statement = methodStatements[0];
			ModuleId moduleId = this.moduleIdProvider.Create(statement.Method.Module);
			return new TextViewBookmarkLocationResult?(new TextViewBookmarkLocationResult(this.dotNetBookmarkLocationFactory.Value.CreateMethodBodyLocation(moduleId, statement.Method.MDToken.Raw, statement.Statement.ILSpan.Start), span));
		}

		// Token: 0x04001575 RID: 5493
		private readonly Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory;

		// Token: 0x04001576 RID: 5494
		private readonly IModuleIdProvider moduleIdProvider;
	}
}
