using System;

namespace MS.Internal.TextFormatting
{
	// Token: 0x0200021E RID: 542
	internal enum LsErr
	{
		// Token: 0x04001022 RID: 4130
		None,
		// Token: 0x04001023 RID: 4131
		InvalidParameter = -1,
		// Token: 0x04001024 RID: 4132
		OutOfMemory = -2,
		// Token: 0x04001025 RID: 4133
		NullOutputParameter = -3,
		// Token: 0x04001026 RID: 4134
		InvalidContext = -4,
		// Token: 0x04001027 RID: 4135
		InvalidLine = -5,
		// Token: 0x04001028 RID: 4136
		InvalidDnode = -6,
		// Token: 0x04001029 RID: 4137
		InvalidDeviceResolution = -7,
		// Token: 0x0400102A RID: 4138
		InvalidRun = -8,
		// Token: 0x0400102B RID: 4139
		MismatchLineContext = -9,
		// Token: 0x0400102C RID: 4140
		ContextInUse = -10,
		// Token: 0x0400102D RID: 4141
		DuplicateSpecialCharacter = -11,
		// Token: 0x0400102E RID: 4142
		InvalidAutonumRun = -12,
		// Token: 0x0400102F RID: 4143
		FormattingFunctionDisabled = -13,
		// Token: 0x04001030 RID: 4144
		UnfinishedDnode = -14,
		// Token: 0x04001031 RID: 4145
		InvalidDnodeType = -15,
		// Token: 0x04001032 RID: 4146
		InvalidPenDnode = -16,
		// Token: 0x04001033 RID: 4147
		InvalidNonPenDnode = -17,
		// Token: 0x04001034 RID: 4148
		InvalidBaselinePenDnode = -18,
		// Token: 0x04001035 RID: 4149
		InvalidFormatterResult = -19,
		// Token: 0x04001036 RID: 4150
		InvalidObjectIdFetched = -20,
		// Token: 0x04001037 RID: 4151
		InvalidDcpFetched = -21,
		// Token: 0x04001038 RID: 4152
		InvalidCpContentFetched = -22,
		// Token: 0x04001039 RID: 4153
		InvalidBookmarkType = -23,
		// Token: 0x0400103A RID: 4154
		SetDocDisabled = -24,
		// Token: 0x0400103B RID: 4155
		FiniFunctionDisabled = -25,
		// Token: 0x0400103C RID: 4156
		CurrentDnodeIsNotTab = -26,
		// Token: 0x0400103D RID: 4157
		PendingTabIsNotResolved = -27,
		// Token: 0x0400103E RID: 4158
		WrongFiniFunction = -28,
		// Token: 0x0400103F RID: 4159
		InvalidBreakingClass = -29,
		// Token: 0x04001040 RID: 4160
		BreakingTableNotSet = -30,
		// Token: 0x04001041 RID: 4161
		InvalidModWidthClass = -31,
		// Token: 0x04001042 RID: 4162
		ModWidthPairsNotSet = -32,
		// Token: 0x04001043 RID: 4163
		WrongTruncationPoint = -33,
		// Token: 0x04001044 RID: 4164
		WrongBreak = -34,
		// Token: 0x04001045 RID: 4165
		DupInvalid = -35,
		// Token: 0x04001046 RID: 4166
		RubyInvalidVersion = -36,
		// Token: 0x04001047 RID: 4167
		TatenakayokoInvalidVersion = -37,
		// Token: 0x04001048 RID: 4168
		WarichuInvalidVersion = -38,
		// Token: 0x04001049 RID: 4169
		WarichuInvalidData = -39,
		// Token: 0x0400104A RID: 4170
		CreateSublineDisabled = -40,
		// Token: 0x0400104B RID: 4171
		CurrentSublineDoesNotExist = -41,
		// Token: 0x0400104C RID: 4172
		CpOutsideSubline = -42,
		// Token: 0x0400104D RID: 4173
		HihInvalidVersion = -43,
		// Token: 0x0400104E RID: 4174
		InsufficientQueryDepth = -44,
		// Token: 0x0400104F RID: 4175
		InvalidBreakRecord = -45,
		// Token: 0x04001050 RID: 4176
		InvalidPap = -46,
		// Token: 0x04001051 RID: 4177
		ContradictoryQueryInput = -47,
		// Token: 0x04001052 RID: 4178
		LineIsNotActive = -48,
		// Token: 0x04001053 RID: 4179
		TooLongParagraph = -49,
		// Token: 0x04001054 RID: 4180
		TooManyCharsToGlyph = -50,
		// Token: 0x04001055 RID: 4181
		WrongHyphenationPosition = -51,
		// Token: 0x04001056 RID: 4182
		TooManyPriorities = -52,
		// Token: 0x04001057 RID: 4183
		WrongGivenCp = -53,
		// Token: 0x04001058 RID: 4184
		WrongCpFirstForGetBreaks = -54,
		// Token: 0x04001059 RID: 4185
		WrongJustTypeForGetBreaks = -55,
		// Token: 0x0400105A RID: 4186
		WrongJustTypeForCreateLineGivenCp = -56,
		// Token: 0x0400105B RID: 4187
		TooLongGlyphContext = -57,
		// Token: 0x0400105C RID: 4188
		InvalidCharToGlyphMapping = -58,
		// Token: 0x0400105D RID: 4189
		InvalidMathUsage = -59,
		// Token: 0x0400105E RID: 4190
		InconsistentChp = -60,
		// Token: 0x0400105F RID: 4191
		StoppedInSubline = -61,
		// Token: 0x04001060 RID: 4192
		PenPositionCouldNotBeUsed = -62,
		// Token: 0x04001061 RID: 4193
		DebugFlagsInShip = -63,
		// Token: 0x04001062 RID: 4194
		InvalidOrderTabs = -64,
		// Token: 0x04001063 RID: 4195
		OutputArrayTooSmall = -110,
		// Token: 0x04001064 RID: 4196
		SystemRestrictionsExceeded = -100,
		// Token: 0x04001065 RID: 4197
		LsInternalError = -1000,
		// Token: 0x04001066 RID: 4198
		NotImplemented = -10000,
		// Token: 0x04001067 RID: 4199
		ClientAbort = -100000
	}
}
