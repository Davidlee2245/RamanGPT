using System;
using System.Runtime.CompilerServices;

namespace System.Windows.Markup
{
	// Token: 0x0200009B RID: 155
	[MarkupExtensionReturnType(typeof(object))]
	[TypeForwardedFrom("PresentationFramework, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public class NullExtension : MarkupExtension
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x00020633 File Offset: 0x0001F433
		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			return null;
		}
	}
}
