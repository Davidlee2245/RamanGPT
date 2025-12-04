using System;

namespace System.Windows
{
	// Token: 0x020003A7 RID: 935
	internal class RoutedEventHandlerInfoList
	{
		// Token: 0x060026B9 RID: 9913 RVA: 0x0010C0A8 File Offset: 0x0010A6A8
		internal bool Contains(RoutedEventHandlerInfoList handlers)
		{
			for (RoutedEventHandlerInfoList routedEventHandlerInfoList = this; routedEventHandlerInfoList != null; routedEventHandlerInfoList = routedEventHandlerInfoList.Next)
			{
				if (routedEventHandlerInfoList == handlers)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04001C19 RID: 7193
		internal RoutedEventHandlerInfo[] Handlers;

		// Token: 0x04001C1A RID: 7194
		internal RoutedEventHandlerInfoList Next;
	}
}
