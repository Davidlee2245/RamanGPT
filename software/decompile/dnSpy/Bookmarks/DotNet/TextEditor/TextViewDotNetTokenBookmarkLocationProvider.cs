using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnSpy.Contracts.Bookmarks.TextEditor;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Documents.Tabs.DocViewer;
using dnSpy.Contracts.Metadata;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Bookmarks.DotNet.TextEditor
{
	// Token: 0x02000743 RID: 1859
	[Export(typeof(TextViewBookmarkLocationProvider))]
	internal sealed class TextViewDotNetTokenBookmarkLocationProvider : TextViewBookmarkLocationProvider
	{
		// Token: 0x060037EF RID: 14319 RVA: 0x000DAD97 File Offset: 0x000D8F97
		[ImportingConstructor]
		private TextViewDotNetTokenBookmarkLocationProvider(Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory, IModuleIdProvider moduleIdProvider)
		{
			this.dotNetBookmarkLocationFactory = dotNetBookmarkLocationFactory;
			this.moduleIdProvider = moduleIdProvider;
		}

		// Token: 0x060037F0 RID: 14320 RVA: 0x000DADB0 File Offset: 0x000D8FB0
		public override TextViewBookmarkLocationResult? CreateLocation(IDocumentTab tab, ITextView textView, VirtualSnapshotPoint position)
		{
			IDocumentViewer documentViewer = tab.TryGetDocumentViewer();
			if (documentViewer == null)
			{
				TextViewBookmarkLocationResult? result = null;
				return result;
			}
			int startPos = position.Position.GetContainingLine().Start.Position;
			foreach (SpanData<ReferenceInfo> data in documentViewer.ReferenceCollection.FindFrom(startPos))
			{
				if (data.Data.IsDefinition)
				{
					IMemberDef def = data.Data.Reference as IMemberDef;
					if (def != null)
					{
						Span span = data.Span;
						ITextSnapshot snapshot = textView.TextSnapshot;
						if (span.End > snapshot.Length)
						{
							TextViewBookmarkLocationResult? result = null;
							return result;
						}
						ModuleId moduleId = this.moduleIdProvider.Create(def.Module);
						return new TextViewBookmarkLocationResult?(new TextViewBookmarkLocationResult(this.dotNetBookmarkLocationFactory.Value.CreateTokenLocation(moduleId, def.MDToken.Raw), new SnapshotSpan(snapshot, span)));
					}
				}
			}
			return null;
		}

		// Token: 0x04001577 RID: 5495
		private readonly Lazy<DotNetBookmarkLocationFactory> dotNetBookmarkLocationFactory;

		// Token: 0x04001578 RID: 5496
		private readonly IModuleIdProvider moduleIdProvider;
	}
}
