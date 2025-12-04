using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Settings.Repl;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006B RID: 107
	[ExportContentTypeOptionDefinitionProvider("REPL", 1.7976931348623157E+308)]
	internal sealed class ContentTypeOptionDefinitionProvider : IContentTypeOptionDefinitionProvider
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x000129BF File Offset: 0x00010BBF
		[ImportingConstructor]
		private ContentTypeOptionDefinitionProvider([ImportMany] IEnumerable<Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata>> replOptionsDefinitions)
		{
			this.replOptionsDefinitions = replOptionsDefinitions.ToArray<Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata>>();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x000129D3 File Offset: 0x00010BD3
		private IEnumerable<IReplOptionsDefinitionMetadata> GetOptionsDefinitions()
		{
			foreach (Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata> lz in this.replOptionsDefinitions)
			{
				yield return lz.Metadata;
			}
			Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata>[] array = null;
			yield return new ExportReplOptionsDefinitionAttribute("", "any", "6ECB7A27-C123-4592-A0F5-1AAA7153041A");
			yield break;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x000129E3 File Offset: 0x00010BE3
		public IEnumerable<ContentTypeOptionDefinition> GetOptions()
		{
			foreach (IReplOptionsDefinitionMetadata md in this.GetOptionsDefinitions())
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
			IEnumerator<IReplOptionsDefinitionMetadata> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x04000165 RID: 357
		private readonly Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata>[] replOptionsDefinitions;

		// Token: 0x02000796 RID: 1942
		private sealed class OptionDefinition<T> : ContentTypeOptionDefinition<T>
		{
			// Token: 0x06003A4B RID: 14923 RVA: 0x000E1317 File Offset: 0x000DF517
			public OptionDefinition(string contentType, EditorOptionKey<T> option, T defaultValue) : base(option)
			{
				base.ContentType = contentType;
				base.DefaultValue = defaultValue;
			}
		}
	}
}
