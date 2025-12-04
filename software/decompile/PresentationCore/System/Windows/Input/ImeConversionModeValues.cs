using System;

namespace System.Windows.Input
{
	// Token: 0x020004A1 RID: 1185
	[Flags]
	public enum ImeConversionModeValues
	{
		// Token: 0x04001FE2 RID: 8162
		Native = 1,
		// Token: 0x04001FE3 RID: 8163
		Katakana = 2,
		// Token: 0x04001FE4 RID: 8164
		FullShape = 4,
		// Token: 0x04001FE5 RID: 8165
		Roman = 8,
		// Token: 0x04001FE6 RID: 8166
		CharCode = 16,
		// Token: 0x04001FE7 RID: 8167
		NoConversion = 32,
		// Token: 0x04001FE8 RID: 8168
		Eudc = 64,
		// Token: 0x04001FE9 RID: 8169
		Symbol = 128,
		// Token: 0x04001FEA RID: 8170
		Fixed = 256,
		// Token: 0x04001FEB RID: 8171
		Alphanumeric = 512,
		// Token: 0x04001FEC RID: 8172
		DoNotCare = -2147483648
	}
}
