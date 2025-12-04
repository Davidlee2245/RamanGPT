using System;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000153 RID: 339
	[FriendAccessAllowed]
	internal enum BaseValueSourceInternal : short
	{
		// Token: 0x040011CA RID: 4554
		Unknown,
		// Token: 0x040011CB RID: 4555
		Default,
		// Token: 0x040011CC RID: 4556
		Inherited,
		// Token: 0x040011CD RID: 4557
		ThemeStyle,
		// Token: 0x040011CE RID: 4558
		ThemeStyleTrigger,
		// Token: 0x040011CF RID: 4559
		Style,
		// Token: 0x040011D0 RID: 4560
		TemplateTrigger,
		// Token: 0x040011D1 RID: 4561
		StyleTrigger,
		// Token: 0x040011D2 RID: 4562
		ImplicitReference,
		// Token: 0x040011D3 RID: 4563
		ParentTemplate,
		// Token: 0x040011D4 RID: 4564
		ParentTemplateTrigger,
		// Token: 0x040011D5 RID: 4565
		Local
	}
}
