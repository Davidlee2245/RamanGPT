using System;

namespace System.Windows.Markup
{
	// Token: 0x020001AE RID: 430
	[Obsolete("IReceiveMarkupExtension has been deprecated. This interface is no longer in use.")]
	public interface IReceiveMarkupExtension
	{
		// Token: 0x06001093 RID: 4243
		void ReceiveMarkupExtension(string property, MarkupExtension markupExtension, IServiceProvider serviceProvider);
	}
}
