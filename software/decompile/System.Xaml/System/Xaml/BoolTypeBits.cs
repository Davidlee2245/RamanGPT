using System;

namespace System.Xaml
{
	// Token: 0x02000035 RID: 53
	[Flags]
	internal enum BoolTypeBits
	{
		// Token: 0x040001E0 RID: 480
		Constructible = 1,
		// Token: 0x040001E1 RID: 481
		XmlData = 2,
		// Token: 0x040001E2 RID: 482
		MarkupExtension = 4,
		// Token: 0x040001E3 RID: 483
		Nullable = 8,
		// Token: 0x040001E4 RID: 484
		NameScope = 16,
		// Token: 0x040001E5 RID: 485
		ConstructionRequiresArguments = 32,
		// Token: 0x040001E6 RID: 486
		Public = 64,
		// Token: 0x040001E7 RID: 487
		Unknown = 256,
		// Token: 0x040001E8 RID: 488
		TrimSurroundingWhitespace = 4096,
		// Token: 0x040001E9 RID: 489
		WhitespaceSignificantCollection = 8192,
		// Token: 0x040001EA RID: 490
		UsableDuringInitialization = 16384,
		// Token: 0x040001EB RID: 491
		Ambient = 32768,
		// Token: 0x040001EC RID: 492
		Default = 73,
		// Token: 0x040001ED RID: 493
		AllValid = -65536
	}
}
