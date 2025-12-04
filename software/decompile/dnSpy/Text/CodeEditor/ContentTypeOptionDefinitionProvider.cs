using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.CodeEditor;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A1 RID: 417
	[ExportContentTypeOptionDefinitionProvider("CodeEditor", 1.7976931348623157E+308)]
	internal sealed class ContentTypeOptionDefinitionProvider : IContentTypeOptionDefinitionProvider
	{
		// Token: 0x06000E31 RID: 3633 RVA: 0x00040209 File Offset: 0x0003E409
		[ImportingConstructor]
		private ContentTypeOptionDefinitionProvider([ImportMany] IEnumerable<Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata>> codeEditorOptionsDefinitions)
		{
			this.codeEditorOptionsDefinitions = codeEditorOptionsDefinitions.ToArray<Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata>>();
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x0004021D File Offset: 0x0003E41D
		private IEnumerable<ICodeEditorOptionsDefinitionMetadata> GetOptionsDefinitions()
		{
			foreach (Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata> lz in this.codeEditorOptionsDefinitions)
			{
				yield return lz.Metadata;
			}
			Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata>[] array = null;
			yield return new ExportCodeEditorOptionsDefinitionAttribute("", "any", "509B12BA-9F20-4963-B357-23F182ADE8FD");
			yield break;
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0004022D File Offset: 0x0003E42D
		public IEnumerable<ContentTypeOptionDefinition> GetOptions()
		{
			foreach (ICodeEditorOptionsDefinitionMetadata md in this.GetOptionsDefinitions())
			{
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewOptions.UseVirtualSpaceId, md.UseVirtualSpace);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<WordWrapStyles>(md.ContentType, DefaultTextViewOptions.WordWrapStyleId, md.WordWrapStyle);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.LineNumberMarginId, md.ShowLineNumbers);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultWpfViewOptions.EnableHighlightCurrentLineId, md.HighlightCurrentLine);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId, md.CutOrCopyBlankLineIfNoSelection);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewOptions.DisplayUrlsAsHyperlinksId, md.DisplayUrlsAsHyperlinks);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsWpfViewOptions.ForceClearTypeIfNeededId, md.ForceClearTypeIfNeeded);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.HorizontalScrollBarId, md.HorizontalScrollBar);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.VerticalScrollBarId, md.VerticalScrollBar);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<int>(md.ContentType, DefaultOptions.TabSizeOptionId, md.TabSize);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<int>(md.ContentType, DefaultOptions.IndentSizeOptionId, md.IndentSize);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultOptions.ConvertTabsToSpacesOptionId, md.ConvertTabsToSpaces);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.ReferenceHighlightingId, md.HighlightReferences);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.HighlightRelatedKeywordsId, md.HighlightRelatedKeywords);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.BraceMatchingId, md.HighlightMatchingBrace);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.LineSeparatorsId, md.LineSeparators);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewOptions.ShowBlockStructureId, md.ShowBlockStructure);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<BlockStructureLineKind>(md.ContentType, DefaultDsTextViewOptions.BlockStructureLineKindId, md.BlockStructureLineKind);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.CompressEmptyOrWhitespaceLinesId, md.CompressEmptyOrWhitespaceLines);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.CompressNonLetterLinesId, md.CompressNonLetterLines);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultDsTextViewOptions.RemoveExtraTextLineVerticalPixelsId, md.RemoveExtraTextLineVerticalPixels);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.SelectionMarginId, md.SelectionMargin);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.GlyphMarginId, md.GlyphMargin);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultWpfViewOptions.EnableMouseWheelZoomId, md.MouseWheelZoom);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(md.ContentType, DefaultTextViewHostOptions.ZoomControlId, md.ZoomControl);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<double>(md.ContentType, DefaultWpfViewOptions.ZoomLevelId, md.ZoomLevel);
				md = null;
			}
			IEnumerator<ICodeEditorOptionsDefinitionMetadata> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x040004F1 RID: 1265
		private readonly Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata>[] codeEditorOptionsDefinitions;

		// Token: 0x02000835 RID: 2101
		private sealed class OptionDefinition<T> : ContentTypeOptionDefinition<T>
		{
			// Token: 0x06003D7C RID: 15740 RVA: 0x000EC748 File Offset: 0x000EA948
			public OptionDefinition(string contentType, EditorOptionKey<T> option, T defaultValue) : base(option)
			{
				base.ContentType = contentType;
				base.DefaultValue = defaultValue;
			}
		}
	}
}
