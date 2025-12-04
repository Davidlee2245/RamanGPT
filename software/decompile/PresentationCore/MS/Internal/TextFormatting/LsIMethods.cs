using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200027D RID: 637
	internal struct LsIMethods
	{
		// Token: 0x040011BD RID: 4541
		public IntPtr pfnCreateILSObj;

		// Token: 0x040011BE RID: 4542
		public IntPtr pfnDestroyILSObj;

		// Token: 0x040011BF RID: 4543
		public IntPtr pfnSetDoc;

		// Token: 0x040011C0 RID: 4544
		public IntPtr pfnCreateLNObj;

		// Token: 0x040011C1 RID: 4545
		public IntPtr pfnDestroyLNObj;

		// Token: 0x040011C2 RID: 4546
		public IntPtr pfnFmt;

		// Token: 0x040011C3 RID: 4547
		public IntPtr pfnFmtResume;

		// Token: 0x040011C4 RID: 4548
		public IntPtr pfnGetModWidthPrecedingChar;

		// Token: 0x040011C5 RID: 4549
		public IntPtr pfnGetModWidthFollowingChar;

		// Token: 0x040011C6 RID: 4550
		public IntPtr pfnTruncate;

		// Token: 0x040011C7 RID: 4551
		public IntPtr pfnFindPrevBreakOppInside;

		// Token: 0x040011C8 RID: 4552
		public IntPtr pfnFindNextBreakOppInside;

		// Token: 0x040011C9 RID: 4553
		public IntPtr pfnFindBreakOppBeforeCpTruncate;

		// Token: 0x040011CA RID: 4554
		public IntPtr pfnFindBreakOppAfterCpTruncate;

		// Token: 0x040011CB RID: 4555
		public IntPtr pfnCreateStartOppInside;

		// Token: 0x040011CC RID: 4556
		public IntPtr pfnProposeBreakAfter;

		// Token: 0x040011CD RID: 4557
		public IntPtr pfnProposeBreakBefore;

		// Token: 0x040011CE RID: 4558
		public IntPtr pfnCreateBreakOppAfter;

		// Token: 0x040011CF RID: 4559
		public IntPtr pfnCreateStartOppBefore;

		// Token: 0x040011D0 RID: 4560
		public IntPtr pfnCreateDobjFragment;

		// Token: 0x040011D1 RID: 4561
		public IntPtr pfnForceBreak;

		// Token: 0x040011D2 RID: 4562
		public IntPtr pfnCreateBreakRecord;

		// Token: 0x040011D3 RID: 4563
		public IntPtr pfnSetBreak;

		// Token: 0x040011D4 RID: 4564
		public IntPtr pfnDestroyStartOpp;

		// Token: 0x040011D5 RID: 4565
		public IntPtr pfnDestroyBreakOpp;

		// Token: 0x040011D6 RID: 4566
		public IntPtr pfnDuplicateBreakRecord;

		// Token: 0x040011D7 RID: 4567
		public IntPtr pfnDestroyBreakRecord;

		// Token: 0x040011D8 RID: 4568
		public IntPtr pfnGetSpecialEffectsFromDobj;

		// Token: 0x040011D9 RID: 4569
		public IntPtr pfnGetSpecialEffectsFromDobjFragment;

		// Token: 0x040011DA RID: 4570
		public IntPtr pfnGetSubmissionInfoFromDobj;

		// Token: 0x040011DB RID: 4571
		public IntPtr pfnGetSublinesFromDobj;

		// Token: 0x040011DC RID: 4572
		public IntPtr pfnGetSubmissionInfoFromDobjFragment;

		// Token: 0x040011DD RID: 4573
		public IntPtr pfnGetSubsFromDobjFragment;

		// Token: 0x040011DE RID: 4574
		public IntPtr pfnFExpandWithPrecedingChar;

		// Token: 0x040011DF RID: 4575
		public IntPtr pfnFExpandWithFollowingChar;

		// Token: 0x040011E0 RID: 4576
		public IntPtr pfnCalcPresentation;

		// Token: 0x040011E1 RID: 4577
		public IntPtr pfnQueryPointPcp;

		// Token: 0x040011E2 RID: 4578
		public IntPtr pfnQueryCpPpoint;

		// Token: 0x040011E3 RID: 4579
		public IntPtr pfnEnum;

		// Token: 0x040011E4 RID: 4580
		public IntPtr pfnDisplay;

		// Token: 0x040011E5 RID: 4581
		public IntPtr pfnDestroyDobj;

		// Token: 0x040011E6 RID: 4582
		public IntPtr pfnDestroyDobjFragment;
	}
}
