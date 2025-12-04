using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x02000096 RID: 150
	[TypeForwardedFrom("WindowsBase, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public abstract class MarkupExtension
	{
		// Token: 0x060006EB RID: 1771
		public abstract object ProvideValue(IServiceProvider serviceProvider);
	}
}
