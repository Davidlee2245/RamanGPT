using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Documents.Tabs.DocViewer.Settings
{
	// Token: 0x0200064E RID: 1614
	[ExportContentTypeOptionDefinitionProvider("DocumentViewer", 1.7976931348623157E+308)]
	internal sealed class ContentTypeOptionDefinitionProvider : IContentTypeOptionDefinitionProvider
	{
		// Token: 0x06003108 RID: 12552 RVA: 0x000C6DAF File Offset: 0x000C4FAF
		public IEnumerable<ContentTypeOptionDefinition> GetOptions()
		{
			string[] contentTypes = new string[]
			{
				"any"
			};
			foreach (string contentType in contentTypes)
			{
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewOptions.UseVirtualSpaceId, false);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<WordWrapStyles>(contentType, DefaultTextViewOptions.WordWrapStyleId, WordWrapStyles.WordWrap | WordWrapStyles.VisibleGlyphs | WordWrapStyles.AutoIndent);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.LineNumberMarginId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultWpfViewOptions.EnableHighlightCurrentLineId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewOptions.DisplayUrlsAsHyperlinksId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsWpfViewOptions.ForceClearTypeIfNeededId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.HorizontalScrollBarId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.VerticalScrollBarId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<int>(contentType, DefaultOptions.TabSizeOptionId, 4);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<int>(contentType, DefaultOptions.IndentSizeOptionId, 4);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultOptions.ConvertTabsToSpacesOptionId, false);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.ReferenceHighlightingId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.HighlightRelatedKeywordsId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.BraceMatchingId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.LineSeparatorsId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewOptions.ShowBlockStructureId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<BlockStructureLineKind>(contentType, DefaultDsTextViewOptions.BlockStructureLineKindId, BlockStructureLineKind.Dashed_3_3);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.CompressEmptyOrWhitespaceLinesId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.CompressNonLetterLinesId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultDsTextViewOptions.RemoveExtraTextLineVerticalPixelsId, false);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.SelectionMarginId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.GlyphMarginId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultWpfViewOptions.EnableMouseWheelZoomId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.ZoomControlId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<double>(contentType, DefaultWpfViewOptions.ZoomLevelId, 100.0);
				contentType = null;
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x02000BE4 RID: 3044
		private sealed class OptionDefinition<T> : ContentTypeOptionDefinition<T>
		{
			// Token: 0x06004A37 RID: 18999 RVA: 0x0010F413 File Offset: 0x0010D613
			public OptionDefinition(string contentType, EditorOptionKey<T> option, T defaultValue) : base(option)
			{
				base.ContentType = contentType;
				base.DefaultValue = defaultValue;
			}
		}
	}
}
