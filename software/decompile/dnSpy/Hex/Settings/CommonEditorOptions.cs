using System;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Settings.HexGroups;

namespace dnSpy.Hex.Settings
{
	// Token: 0x02000349 RID: 841
	internal abstract class CommonEditorOptions
	{
		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001CE5 RID: 7397 RVA: 0x00070CDA File Offset: 0x0006EEDA
		protected HexViewOptionsGroup Group { get; }

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x00070CE2 File Offset: 0x0006EEE2
		public string SubGroup { get; }

		// Token: 0x06001CE7 RID: 7399 RVA: 0x00070CEA File Offset: 0x0006EEEA
		protected CommonEditorOptions(HexViewOptionsGroup group, string subGroup)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.Group = group;
			if (subGroup == null)
			{
				throw new ArgumentNullException("subGroup");
			}
			this.SubGroup = subGroup;
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001CE8 RID: 7400 RVA: 0x00070D1E File Offset: 0x0006EF1E
		// (set) Token: 0x06001CE9 RID: 7401 RVA: 0x00070D36 File Offset: 0x0006EF36
		public HexOffsetFormat HexOffsetFormat
		{
			get
			{
				return this.Group.GetOptionValue<HexOffsetFormat>(this.SubGroup, DefaultHexViewOptions.HexOffsetFormatId);
			}
			set
			{
				this.Group.SetOptionValue<HexOffsetFormat>(this.SubGroup, DefaultHexViewOptions.HexOffsetFormatId, value);
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06001CEA RID: 7402 RVA: 0x00070D4F File Offset: 0x0006EF4F
		// (set) Token: 0x06001CEB RID: 7403 RVA: 0x00070D67 File Offset: 0x0006EF67
		public bool ValuesLowerCaseHex
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.ValuesLowerCaseHexId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.ValuesLowerCaseHexId, value);
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06001CEC RID: 7404 RVA: 0x00070D80 File Offset: 0x0006EF80
		// (set) Token: 0x06001CED RID: 7405 RVA: 0x00070D98 File Offset: 0x0006EF98
		public bool OffsetLowerCaseHex
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.OffsetLowerCaseHexId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.OffsetLowerCaseHexId, value);
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06001CEE RID: 7406 RVA: 0x00070DB1 File Offset: 0x0006EFB1
		// (set) Token: 0x06001CEF RID: 7407 RVA: 0x00070DC9 File Offset: 0x0006EFC9
		public int GroupSizeInBytes
		{
			get
			{
				return this.Group.GetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.GroupSizeInBytesId);
			}
			set
			{
				this.Group.SetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.GroupSizeInBytesId, value);
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06001CF0 RID: 7408 RVA: 0x00070DE2 File Offset: 0x0006EFE2
		// (set) Token: 0x06001CF1 RID: 7409 RVA: 0x00070DFA File Offset: 0x0006EFFA
		public bool EnableColorization
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.EnableColorizationId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.EnableColorizationId, value);
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06001CF2 RID: 7410 RVA: 0x00070E13 File Offset: 0x0006F013
		// (set) Token: 0x06001CF3 RID: 7411 RVA: 0x00070E2B File Offset: 0x0006F02B
		public bool RemoveExtraTextLineVerticalPixels
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.RemoveExtraTextLineVerticalPixelsId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.RemoveExtraTextLineVerticalPixelsId, value);
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06001CF4 RID: 7412 RVA: 0x00070E44 File Offset: 0x0006F044
		// (set) Token: 0x06001CF5 RID: 7413 RVA: 0x00070E5C File Offset: 0x0006F05C
		public bool ShowColumnLines
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.ShowColumnLinesId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.ShowColumnLinesId, value);
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06001CF6 RID: 7414 RVA: 0x00070E75 File Offset: 0x0006F075
		// (set) Token: 0x06001CF7 RID: 7415 RVA: 0x00070E8D File Offset: 0x0006F08D
		public HexColumnLineKind ColumnLine0
		{
			get
			{
				return this.Group.GetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnLine0Id);
			}
			set
			{
				this.Group.SetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnLine0Id, value);
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x06001CF8 RID: 7416 RVA: 0x00070EA6 File Offset: 0x0006F0A6
		// (set) Token: 0x06001CF9 RID: 7417 RVA: 0x00070EBE File Offset: 0x0006F0BE
		public HexColumnLineKind ColumnLine1
		{
			get
			{
				return this.Group.GetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnLine1Id);
			}
			set
			{
				this.Group.SetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnLine1Id, value);
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x06001CFA RID: 7418 RVA: 0x00070ED7 File Offset: 0x0006F0D7
		// (set) Token: 0x06001CFB RID: 7419 RVA: 0x00070EEF File Offset: 0x0006F0EF
		public HexColumnLineKind ColumnGroupLine0
		{
			get
			{
				return this.Group.GetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnGroupLine0Id);
			}
			set
			{
				this.Group.SetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnGroupLine0Id, value);
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x06001CFC RID: 7420 RVA: 0x00070F08 File Offset: 0x0006F108
		// (set) Token: 0x06001CFD RID: 7421 RVA: 0x00070F20 File Offset: 0x0006F120
		public HexColumnLineKind ColumnGroupLine1
		{
			get
			{
				return this.Group.GetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnGroupLine1Id);
			}
			set
			{
				this.Group.SetOptionValue<HexColumnLineKind>(this.SubGroup, DefaultHexViewOptions.ColumnGroupLine1Id, value);
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x00070F39 File Offset: 0x0006F139
		// (set) Token: 0x06001CFF RID: 7423 RVA: 0x00070F51 File Offset: 0x0006F151
		public bool HighlightActiveColumn
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightActiveColumnId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightActiveColumnId, value);
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x00070F6A File Offset: 0x0006F16A
		// (set) Token: 0x06001D01 RID: 7425 RVA: 0x00070F82 File Offset: 0x0006F182
		public bool HighlightCurrentValue
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightCurrentValueId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightCurrentValueId, value);
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x00070F9B File Offset: 0x0006F19B
		// (set) Token: 0x06001D03 RID: 7427 RVA: 0x00070FB3 File Offset: 0x0006F1B3
		public int HighlightCurrentValueDelayMilliSeconds
		{
			get
			{
				return this.Group.GetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.HighlightCurrentValueDelayMilliSecondsId);
			}
			set
			{
				this.Group.SetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.HighlightCurrentValueDelayMilliSecondsId, value);
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x00070FCC File Offset: 0x0006F1CC
		// (set) Token: 0x06001D05 RID: 7429 RVA: 0x00070FE4 File Offset: 0x0006F1E4
		public int EncodingCodePage
		{
			get
			{
				return this.Group.GetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.EncodingCodePageId);
			}
			set
			{
				this.Group.SetOptionValue<int>(this.SubGroup, DefaultHexViewOptions.EncodingCodePageId, value);
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x00070FFD File Offset: 0x0006F1FD
		// (set) Token: 0x06001D07 RID: 7431 RVA: 0x00071015 File Offset: 0x0006F215
		public bool HighlightStructureUnderMouseCursor
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightStructureUnderMouseCursorId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewOptions.HighlightStructureUnderMouseCursorId, value);
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x0007102E File Offset: 0x0006F22E
		// (set) Token: 0x06001D09 RID: 7433 RVA: 0x00071046 File Offset: 0x0006F246
		public bool EnableHighlightCurrentLine
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.EnableHighlightCurrentLineId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.EnableHighlightCurrentLineId, value);
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x0007105F File Offset: 0x0006F25F
		// (set) Token: 0x06001D0B RID: 7435 RVA: 0x00071077 File Offset: 0x0006F277
		public bool EnableMouseWheelZoom
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.EnableMouseWheelZoomId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.EnableMouseWheelZoomId, value);
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x00071090 File Offset: 0x0006F290
		// (set) Token: 0x06001D0D RID: 7437 RVA: 0x000710A8 File Offset: 0x0006F2A8
		public double ZoomLevel
		{
			get
			{
				return this.Group.GetOptionValue<double>(this.SubGroup, DefaultWpfHexViewOptions.ZoomLevelId);
			}
			set
			{
				this.Group.SetOptionValue<double>(this.SubGroup, DefaultWpfHexViewOptions.ZoomLevelId, value);
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x000710C1 File Offset: 0x0006F2C1
		// (set) Token: 0x06001D0F RID: 7439 RVA: 0x000710D9 File Offset: 0x0006F2D9
		public bool HorizontalScrollBar
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.HorizontalScrollBarId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.HorizontalScrollBarId, value);
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x000710F2 File Offset: 0x0006F2F2
		// (set) Token: 0x06001D11 RID: 7441 RVA: 0x0007110A File Offset: 0x0006F30A
		public bool VerticalScrollBar
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.VerticalScrollBarId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.VerticalScrollBarId, value);
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x00071123 File Offset: 0x0006F323
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x0007113B File Offset: 0x0006F33B
		public bool SelectionMargin
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.SelectionMarginId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.SelectionMarginId, value);
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x00071154 File Offset: 0x0006F354
		// (set) Token: 0x06001D15 RID: 7445 RVA: 0x0007116C File Offset: 0x0006F36C
		public bool ZoomControl
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.ZoomControlId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.ZoomControlId, value);
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x00071185 File Offset: 0x0006F385
		// (set) Token: 0x06001D17 RID: 7447 RVA: 0x0007119D File Offset: 0x0006F39D
		public bool GlyphMargin
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.GlyphMarginId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultHexViewHostOptions.GlyphMarginId, value);
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x000711B6 File Offset: 0x0006F3B6
		// (set) Token: 0x06001D19 RID: 7449 RVA: 0x000711CE File Offset: 0x0006F3CE
		public bool ForceClearTypeIfNeeded
		{
			get
			{
				return this.Group.GetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.ForceClearTypeIfNeededId);
			}
			set
			{
				this.Group.SetOptionValue<bool>(this.SubGroup, DefaultWpfHexViewOptions.ForceClearTypeIfNeededId, value);
			}
		}
	}
}
