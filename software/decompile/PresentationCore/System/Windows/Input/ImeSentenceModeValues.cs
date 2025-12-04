using System;

namespace System.Windows.Input
{
	// Token: 0x020004A2 RID: 1186
	[Flags]
	public enum ImeSentenceModeValues
	{
		// Token: 0x04001FEE RID: 8174
		None = 0,
		// Token: 0x04001FEF RID: 8175
		PluralClause = 1,
		// Token: 0x04001FF0 RID: 8176
		SingleConversion = 2,
		// Token: 0x04001FF1 RID: 8177
		Automatic = 4,
		// Token: 0x04001FF2 RID: 8178
		PhrasePrediction = 8,
		// Token: 0x04001FF3 RID: 8179
		Conversation = 16,
		// Token: 0x04001FF4 RID: 8180
		DoNotCare = -2147483648
	}
}
