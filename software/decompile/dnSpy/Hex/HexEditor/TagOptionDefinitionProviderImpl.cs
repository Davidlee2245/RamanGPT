using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Settings.HexEditor;
using dnSpy.Contracts.Settings.HexGroups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x02000391 RID: 913
	[ExportTagOptionDefinitionProvider("HexEditor", 1.7976931348623157E+308)]
	internal sealed class TagOptionDefinitionProviderImpl : TagOptionDefinitionProvider
	{
		// Token: 0x06001F04 RID: 7940 RVA: 0x00078B10 File Offset: 0x00076D10
		[ImportingConstructor]
		private TagOptionDefinitionProviderImpl([ImportMany] IEnumerable<Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata>> hexEditorOptionsDefinitions)
		{
			this.hexEditorOptionsDefinitions = hexEditorOptionsDefinitions.ToArray<Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata>>();
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00078B24 File Offset: 0x00076D24
		private IEnumerable<IHexEditorOptionsDefinitionMetadata> GetOptionsDefinitions()
		{
			foreach (Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata> lz in this.hexEditorOptionsDefinitions)
			{
				yield return lz.Metadata;
			}
			Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata>[] array = null;
			yield return new ExportHexEditorOptionsDefinitionAttribute(string.Empty, string.Empty, "7ACED6FB-E26B-42F7-8B7B-90C3A83776ED", base.GetType());
			yield break;
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00078B34 File Offset: 0x00076D34
		public override IEnumerable<TagOptionDefinition> GetOptions()
		{
			foreach (IHexEditorOptionsDefinitionMetadata md in this.GetOptionsDefinitions())
			{
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<HexOffsetFormat>(md.SubGroup, DefaultHexViewOptions.HexOffsetFormatId, md.HexOffsetFormat);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.ValuesLowerCaseHexId, md.ValuesLowerCaseHex);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.OffsetLowerCaseHexId, md.OffsetLowerCaseHex);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<int>(md.SubGroup, DefaultHexViewOptions.GroupSizeInBytesId, md.GroupSizeInBytes);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.EnableColorizationId, md.EnableColorization);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.RemoveExtraTextLineVerticalPixelsId, md.RemoveExtraTextLineVerticalPixels);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.ShowColumnLinesId, md.ShowColumnLines);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<HexColumnLineKind>(md.SubGroup, DefaultHexViewOptions.ColumnLine0Id, md.ColumnLine0);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<HexColumnLineKind>(md.SubGroup, DefaultHexViewOptions.ColumnLine1Id, md.ColumnLine1);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<HexColumnLineKind>(md.SubGroup, DefaultHexViewOptions.ColumnGroupLine0Id, md.ColumnGroupLine0);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<HexColumnLineKind>(md.SubGroup, DefaultHexViewOptions.ColumnGroupLine1Id, md.ColumnGroupLine1);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.HighlightActiveColumnId, md.HighlightActiveColumn);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.HighlightCurrentValueId, md.HighlightCurrentValue);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<int>(md.SubGroup, DefaultHexViewOptions.HighlightCurrentValueDelayMilliSecondsId, md.HighlightCurrentValueDelayMilliSeconds);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<int>(md.SubGroup, DefaultHexViewOptions.EncodingCodePageId, md.EncodingCodePage);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewOptions.HighlightStructureUnderMouseCursorId, md.HighlightStructureUnderMouseCursor);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultWpfHexViewOptions.EnableHighlightCurrentLineId, md.EnableHighlightCurrentLine);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultWpfHexViewOptions.EnableMouseWheelZoomId, md.EnableMouseWheelZoom);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<double>(md.SubGroup, DefaultWpfHexViewOptions.ZoomLevelId, md.ZoomLevel);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewHostOptions.HorizontalScrollBarId, md.HorizontalScrollBar);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewHostOptions.VerticalScrollBarId, md.VerticalScrollBar);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewHostOptions.SelectionMarginId, md.SelectionMargin);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewHostOptions.ZoomControlId, md.ZoomControl);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultHexViewHostOptions.GlyphMarginId, md.GlyphMargin);
				yield return new TagOptionDefinitionProviderImpl.OptionDefinition<bool>(md.SubGroup, DefaultWpfHexViewOptions.ForceClearTypeIfNeededId, md.ForceClearTypeIfNeeded);
				md = null;
			}
			IEnumerator<IHexEditorOptionsDefinitionMetadata> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x00078B44 File Offset: 0x00076D44
		public override string GetSubGroup(WpfHexView hexView)
		{
			foreach (Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata> lz in this.hexEditorOptionsDefinitions)
			{
				if (hexView.Roles.Contains(lz.Metadata.SubGroup))
				{
					return lz.Metadata.SubGroup;
				}
			}
			return null;
		}

		// Token: 0x04000B58 RID: 2904
		private readonly Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata>[] hexEditorOptionsDefinitions;

		// Token: 0x02000A44 RID: 2628
		private sealed class OptionDefinition<T> : TagOptionDefinition<T>
		{
			// Token: 0x06004298 RID: 17048 RVA: 0x000F9002 File Offset: 0x000F7202
			public OptionDefinition(string subGroup, EditorOptionKey<T> option, T defaultValue) : base(option)
			{
				base.SubGroup = subGroup;
				base.DefaultValue = defaultValue;
			}
		}
	}
}
