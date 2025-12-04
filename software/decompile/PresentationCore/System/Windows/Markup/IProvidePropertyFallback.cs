using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000469 RID: 1129
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	internal interface IProvidePropertyFallback
	{
		// Token: 0x06002FC7 RID: 12231
		bool CanProvidePropertyFallback(string property);

		// Token: 0x06002FC8 RID: 12232
		object ProvidePropertyFallback(string property, Exception cause);
	}
}
