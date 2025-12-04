using System;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000063 RID: 99
	internal abstract class CommonEditorOptions : ICommonEditorOptions
	{
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600035D RID: 861 RVA: 0x00011EA3 File Offset: 0x000100A3
		public IContentType ContentType { get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00011EAB File Offset: 0x000100AB
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00011EC8 File Offset: 0x000100C8
		public bool UseVirtualSpace
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.UseVirtualSpaceId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.UseVirtualSpaceId, value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00011EE6 File Offset: 0x000100E6
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00011F03 File Offset: 0x00010103
		public WordWrapStyles WordWrapStyle
		{
			get
			{
				return this.group.GetOptionValue<WordWrapStyles>(this.ContentType.TypeName, DefaultTextViewOptions.WordWrapStyleId);
			}
			set
			{
				this.group.SetOptionValue<WordWrapStyles>(this.ContentType.TypeName, DefaultTextViewOptions.WordWrapStyleId, value);
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00011F21 File Offset: 0x00010121
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00011F3E File Offset: 0x0001013E
		public bool LineNumberMargin
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.LineNumberMarginId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.LineNumberMarginId, value);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00011F5C File Offset: 0x0001015C
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00011F79 File Offset: 0x00010179
		public bool EnableHighlightCurrentLine
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultWpfViewOptions.EnableHighlightCurrentLineId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultWpfViewOptions.EnableHighlightCurrentLineId, value);
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00011F97 File Offset: 0x00010197
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00011FB4 File Offset: 0x000101B4
		public bool CutOrCopyBlankLineIfNoSelection
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.CutOrCopyBlankLineIfNoSelectionId, value);
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00011FD2 File Offset: 0x000101D2
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00011FEF File Offset: 0x000101EF
		public bool DisplayUrlsAsHyperlinks
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.DisplayUrlsAsHyperlinksId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.DisplayUrlsAsHyperlinksId, value);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0001200D File Offset: 0x0001020D
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0001202A File Offset: 0x0001022A
		public bool ForceClearTypeIfNeeded
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsWpfViewOptions.ForceClearTypeIfNeededId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsWpfViewOptions.ForceClearTypeIfNeededId, value);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00012048 File Offset: 0x00010248
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00012065 File Offset: 0x00010265
		public bool HorizontalScrollBar
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.HorizontalScrollBarId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.HorizontalScrollBarId, value);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00012083 File Offset: 0x00010283
		// (set) Token: 0x0600036F RID: 879 RVA: 0x000120A0 File Offset: 0x000102A0
		public bool VerticalScrollBar
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.VerticalScrollBarId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.VerticalScrollBarId, value);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000120BE File Offset: 0x000102BE
		// (set) Token: 0x06000371 RID: 881 RVA: 0x000120DB File Offset: 0x000102DB
		public int TabSize
		{
			get
			{
				return this.group.GetOptionValue<int>(this.ContentType.TypeName, DefaultOptions.TabSizeOptionId);
			}
			set
			{
				this.group.SetOptionValue<int>(this.ContentType.TypeName, DefaultOptions.TabSizeOptionId, OptionsHelpers.FilterTabSize(value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000120FE File Offset: 0x000102FE
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0001211B File Offset: 0x0001031B
		public int IndentSize
		{
			get
			{
				return this.group.GetOptionValue<int>(this.ContentType.TypeName, DefaultOptions.IndentSizeOptionId);
			}
			set
			{
				this.group.SetOptionValue<int>(this.ContentType.TypeName, DefaultOptions.IndentSizeOptionId, OptionsHelpers.FilterIndentSize(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0001213E File Offset: 0x0001033E
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0001215B File Offset: 0x0001035B
		public bool ConvertTabsToSpaces
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultOptions.ConvertTabsToSpacesOptionId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultOptions.ConvertTabsToSpacesOptionId, value);
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00012179 File Offset: 0x00010379
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00012196 File Offset: 0x00010396
		public bool ReferenceHighlighting
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.ReferenceHighlightingId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.ReferenceHighlightingId, value);
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000121B4 File Offset: 0x000103B4
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000121D1 File Offset: 0x000103D1
		public bool HighlightRelatedKeywords
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.HighlightRelatedKeywordsId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.HighlightRelatedKeywordsId, value);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000121EF File Offset: 0x000103EF
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0001220C File Offset: 0x0001040C
		public bool BraceMatching
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.BraceMatchingId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.BraceMatchingId, value);
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0001222A File Offset: 0x0001042A
		// (set) Token: 0x0600037D RID: 893 RVA: 0x00012247 File Offset: 0x00010447
		public bool LineSeparators
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.LineSeparatorsId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.LineSeparatorsId, value);
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00012265 File Offset: 0x00010465
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00012282 File Offset: 0x00010482
		public bool ShowBlockStructure
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.ShowBlockStructureId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewOptions.ShowBlockStructureId, value);
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000122A0 File Offset: 0x000104A0
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000122BD File Offset: 0x000104BD
		public BlockStructureLineKind BlockStructureLineKind
		{
			get
			{
				return this.group.GetOptionValue<BlockStructureLineKind>(this.ContentType.TypeName, DefaultDsTextViewOptions.BlockStructureLineKindId);
			}
			set
			{
				this.group.SetOptionValue<BlockStructureLineKind>(this.ContentType.TypeName, DefaultDsTextViewOptions.BlockStructureLineKindId, value);
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000382 RID: 898 RVA: 0x000122DB File Offset: 0x000104DB
		// (set) Token: 0x06000383 RID: 899 RVA: 0x000122F8 File Offset: 0x000104F8
		public bool CompressEmptyOrWhitespaceLines
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.CompressEmptyOrWhitespaceLinesId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.CompressEmptyOrWhitespaceLinesId, value);
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00012316 File Offset: 0x00010516
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00012333 File Offset: 0x00010533
		public bool CompressNonLetterLines
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.CompressNonLetterLinesId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.CompressNonLetterLinesId, value);
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00012351 File Offset: 0x00010551
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0001236E File Offset: 0x0001056E
		public bool RemoveExtraTextLineVerticalPixels
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.RemoveExtraTextLineVerticalPixelsId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultDsTextViewOptions.RemoveExtraTextLineVerticalPixelsId, value);
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000388 RID: 904 RVA: 0x0001238C File Offset: 0x0001058C
		// (set) Token: 0x06000389 RID: 905 RVA: 0x000123A9 File Offset: 0x000105A9
		public bool SelectionMargin
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.SelectionMarginId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.SelectionMarginId, value);
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600038A RID: 906 RVA: 0x000123C7 File Offset: 0x000105C7
		// (set) Token: 0x0600038B RID: 907 RVA: 0x000123E4 File Offset: 0x000105E4
		public bool GlyphMargin
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.GlyphMarginId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.GlyphMarginId, value);
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00012402 File Offset: 0x00010602
		// (set) Token: 0x0600038D RID: 909 RVA: 0x0001241F File Offset: 0x0001061F
		public bool EnableMouseWheelZoom
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultWpfViewOptions.EnableMouseWheelZoomId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultWpfViewOptions.EnableMouseWheelZoomId, value);
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0001243D File Offset: 0x0001063D
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0001245A File Offset: 0x0001065A
		public bool ZoomControl
		{
			get
			{
				return this.group.GetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.ZoomControlId);
			}
			set
			{
				this.group.SetOptionValue<bool>(this.ContentType.TypeName, DefaultTextViewHostOptions.ZoomControlId, value);
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00012478 File Offset: 0x00010678
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00012495 File Offset: 0x00010695
		public double ZoomLevel
		{
			get
			{
				return this.group.GetOptionValue<double>(this.ContentType.TypeName, DefaultWpfViewOptions.ZoomLevelId);
			}
			set
			{
				this.group.SetOptionValue<double>(this.ContentType.TypeName, DefaultWpfViewOptions.ZoomLevelId, value);
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x000124B3 File Offset: 0x000106B3
		protected CommonEditorOptions(ITextViewOptionsGroup group, IContentType contentType)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.group = group;
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			this.ContentType = contentType;
		}

		// Token: 0x04000150 RID: 336
		protected readonly ITextViewOptionsGroup group;
	}
}
