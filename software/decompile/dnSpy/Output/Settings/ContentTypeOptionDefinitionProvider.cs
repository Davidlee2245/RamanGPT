using System;
using System.Collections.Generic;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Output.Settings
{
	// Token: 0x02000258 RID: 600
	[ExportContentTypeOptionDefinitionProvider("OutputWindow", 1.7976931348623157E+308)]
	internal sealed class ContentTypeOptionDefinitionProvider : IContentTypeOptionDefinitionProvider
	{
		// Token: 0x0600162A RID: 5674 RVA: 0x00058C3B File Offset: 0x00056E3B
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
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.GlyphMarginId, false);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultWpfViewOptions.EnableMouseWheelZoomId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultTextViewHostOptions.ZoomControlId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<double>(contentType, DefaultWpfViewOptions.ZoomLevelId, 100.0);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<bool>(contentType, DefaultOutputOptions.ShowTimestampsId, true);
				yield return new ContentTypeOptionDefinitionProvider.OptionDefinition<string>(contentType, DefaultOutputOptions.TimestampDateTimeFormatId, "HH:mm:ss.fff");
				contentType = null;
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x020009CD RID: 2509
		private sealed class OptionDefinition<T> : ContentTypeOptionDefinition<T>
		{
			// Token: 0x0600402E RID: 16430 RVA: 0x000F07E7 File Offset: 0x000EE9E7
			public OptionDefinition(string contentType, EditorOptionKey<T> option, T defaultValue) : base(option)
			{
				base.ContentType = contentType;
				base.DefaultValue = defaultValue;
			}
		}
	}
}
