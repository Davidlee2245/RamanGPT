using System;
using MS.Internal.WindowsBase;

namespace System.Windows.Markup
{
	// Token: 0x020001B2 RID: 434
	// (Invoke) Token: 0x060010A5 RID: 4261
	[FriendAccessAllowed]
	internal delegate bool IsXmlNamespaceSupportedCallback(string xmlNamespace, out string newXmlNamespace);
}
