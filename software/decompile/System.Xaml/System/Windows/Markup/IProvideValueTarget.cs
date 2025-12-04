using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000091 RID: 145
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public interface IProvideValueTarget
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060006E3 RID: 1763
		object TargetObject { get; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060006E4 RID: 1764
		object TargetProperty { get; }
	}
}
