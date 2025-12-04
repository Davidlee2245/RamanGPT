using System;
using System.Windows.Input;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000C6 RID: 198
	[FriendAccessAllowed]
	internal static class CommandLibraryHelper
	{
		// Token: 0x06000424 RID: 1060 RVA: 0x0008F87E File Offset: 0x0008DE7E
		internal static RoutedUICommand CreateUICommand(string name, Type ownerType, byte commandId)
		{
			return new RoutedUICommand(name, ownerType, commandId)
			{
				AreInputGesturesDelayLoaded = true
			};
		}
	}
}
