using System;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Settings
{
	// Token: 0x02000065 RID: 101
	internal interface ICommonEditorOptions
	{
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003A3 RID: 931
		IContentType ContentType { get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003A4 RID: 932
		// (set) Token: 0x060003A5 RID: 933
		bool UseVirtualSpace { get; set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003A6 RID: 934
		// (set) Token: 0x060003A7 RID: 935
		WordWrapStyles WordWrapStyle { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003A8 RID: 936
		// (set) Token: 0x060003A9 RID: 937
		bool LineNumberMargin { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003AA RID: 938
		// (set) Token: 0x060003AB RID: 939
		bool EnableHighlightCurrentLine { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003AC RID: 940
		// (set) Token: 0x060003AD RID: 941
		bool CutOrCopyBlankLineIfNoSelection { get; set; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003AE RID: 942
		// (set) Token: 0x060003AF RID: 943
		bool DisplayUrlsAsHyperlinks { get; set; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003B0 RID: 944
		// (set) Token: 0x060003B1 RID: 945
		bool ForceClearTypeIfNeeded { get; set; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003B2 RID: 946
		// (set) Token: 0x060003B3 RID: 947
		bool HorizontalScrollBar { get; set; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003B4 RID: 948
		// (set) Token: 0x060003B5 RID: 949
		bool VerticalScrollBar { get; set; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003B6 RID: 950
		// (set) Token: 0x060003B7 RID: 951
		int TabSize { get; set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003B8 RID: 952
		// (set) Token: 0x060003B9 RID: 953
		int IndentSize { get; set; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003BA RID: 954
		// (set) Token: 0x060003BB RID: 955
		bool ConvertTabsToSpaces { get; set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003BC RID: 956
		// (set) Token: 0x060003BD RID: 957
		bool ReferenceHighlighting { get; set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003BE RID: 958
		// (set) Token: 0x060003BF RID: 959
		bool HighlightRelatedKeywords { get; set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003C0 RID: 960
		// (set) Token: 0x060003C1 RID: 961
		bool BraceMatching { get; set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003C2 RID: 962
		// (set) Token: 0x060003C3 RID: 963
		bool LineSeparators { get; set; }

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003C4 RID: 964
		// (set) Token: 0x060003C5 RID: 965
		bool ShowBlockStructure { get; set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003C6 RID: 966
		// (set) Token: 0x060003C7 RID: 967
		BlockStructureLineKind BlockStructureLineKind { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003C8 RID: 968
		// (set) Token: 0x060003C9 RID: 969
		bool CompressEmptyOrWhitespaceLines { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003CA RID: 970
		// (set) Token: 0x060003CB RID: 971
		bool CompressNonLetterLines { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003CC RID: 972
		// (set) Token: 0x060003CD RID: 973
		bool RemoveExtraTextLineVerticalPixels { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003CE RID: 974
		// (set) Token: 0x060003CF RID: 975
		bool SelectionMargin { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003D0 RID: 976
		// (set) Token: 0x060003D1 RID: 977
		bool GlyphMargin { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003D2 RID: 978
		// (set) Token: 0x060003D3 RID: 979
		bool EnableMouseWheelZoom { get; set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003D4 RID: 980
		// (set) Token: 0x060003D5 RID: 981
		bool ZoomControl { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003D6 RID: 982
		// (set) Token: 0x060003D7 RID: 983
		double ZoomLevel { get; set; }
	}
}
