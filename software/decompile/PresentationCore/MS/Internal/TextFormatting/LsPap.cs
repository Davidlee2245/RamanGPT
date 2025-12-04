using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200024B RID: 587
	internal struct LsPap
	{
		// Token: 0x0400113D RID: 4413
		public int cpFirst;

		// Token: 0x0400113E RID: 4414
		public int cpFirstContent;

		// Token: 0x0400113F RID: 4415
		public LsPap.Flags grpf;

		// Token: 0x04001140 RID: 4416
		public LsBreakJust lsbrj;

		// Token: 0x04001141 RID: 4417
		public LsKJust lskj;

		// Token: 0x04001142 RID: 4418
		public int fJustify;

		// Token: 0x04001143 RID: 4419
		public int durAutoDecimalTab;

		// Token: 0x04001144 RID: 4420
		public LsKEOP lskeop;

		// Token: 0x04001145 RID: 4421
		public LsTFlow lstflow;

		// Token: 0x02000282 RID: 642
		[Flags]
		public enum Flags : uint
		{
			// Token: 0x04001275 RID: 4725
			None = 0U,
			// Token: 0x04001276 RID: 4726
			fFmiVisiCondHyphens = 1U,
			// Token: 0x04001277 RID: 4727
			fFmiVisiParaMarks = 2U,
			// Token: 0x04001278 RID: 4728
			fFmiVisiSpaces = 4U,
			// Token: 0x04001279 RID: 4729
			fFmiVisiTabs = 8U,
			// Token: 0x0400127A RID: 4730
			fFmiVisiSplats = 16U,
			// Token: 0x0400127B RID: 4731
			fFmiVisiBreaks = 32U,
			// Token: 0x0400127C RID: 4732
			fFmiApplyBreakingRules = 64U,
			// Token: 0x0400127D RID: 4733
			fFmiApplyOpticalAlignment = 128U,
			// Token: 0x0400127E RID: 4734
			fFmiPunctStartLine = 256U,
			// Token: 0x0400127F RID: 4735
			fFmiHangingPunct = 512U,
			// Token: 0x04001280 RID: 4736
			fFmiPresSuppressWiggle = 1024U,
			// Token: 0x04001281 RID: 4737
			fFmiPresExactSync = 2048U,
			// Token: 0x04001282 RID: 4738
			fFmiAnm = 4096U,
			// Token: 0x04001283 RID: 4739
			fFmiAutoDecimalTab = 8192U,
			// Token: 0x04001284 RID: 4740
			fFmiUnderlineTrailSpacesRM = 16384U,
			// Token: 0x04001285 RID: 4741
			fFmiSpacesInfluenceHeight = 32768U,
			// Token: 0x04001286 RID: 4742
			fFmiIgnoreSplatBreak = 65536U,
			// Token: 0x04001287 RID: 4743
			fFmiLimSplat = 131072U,
			// Token: 0x04001288 RID: 4744
			fFmiAllowSplatLine = 262144U,
			// Token: 0x04001289 RID: 4745
			fFmiForceBreakAsNext = 524288U,
			// Token: 0x0400128A RID: 4746
			fFmiAllowHyphenation = 1048576U,
			// Token: 0x0400128B RID: 4747
			fFmiDrawInCharCodes = 2097152U,
			// Token: 0x0400128C RID: 4748
			fFmiTreatHyphenAsRegular = 4194304U,
			// Token: 0x0400128D RID: 4749
			fFmiWrapTrailingSpaces = 8388608U,
			// Token: 0x0400128E RID: 4750
			fFmiWrapAllSpaces = 16777216U,
			// Token: 0x0400128F RID: 4751
			fFmiFCheckTruncateBefore = 33554432U,
			// Token: 0x04001290 RID: 4752
			fFmiForgetLastTabAlignment = 268435456U,
			// Token: 0x04001291 RID: 4753
			fFmiIndentChangesHyphenZone = 536870912U,
			// Token: 0x04001292 RID: 4754
			fFmiNoPunctAfterAutoNumber = 1073741824U,
			// Token: 0x04001293 RID: 4755
			fFmiResolveTabsAsWord97 = 2147483648U
		}
	}
}
