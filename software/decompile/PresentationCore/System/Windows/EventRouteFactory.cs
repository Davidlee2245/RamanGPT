using System;

namespace System.Windows
{
	// Token: 0x02000403 RID: 1027
	internal static class EventRouteFactory
	{
		// Token: 0x06002B81 RID: 11137 RVA: 0x0011B9D0 File Offset: 0x00119FD0
		internal static EventRoute FetchObject(RoutedEvent routedEvent)
		{
			EventRoute eventRoute = EventRouteFactory.Pop();
			if (eventRoute == null)
			{
				eventRoute = new EventRoute(routedEvent);
			}
			else
			{
				eventRoute.RoutedEvent = routedEvent;
			}
			return eventRoute;
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x0011B9F7 File Offset: 0x00119FF7
		internal static void RecycleObject(EventRoute eventRoute)
		{
			eventRoute.Clear();
			EventRouteFactory.Push(eventRoute);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x0011BA08 File Offset: 0x0011A008
		private static void Push(EventRoute eventRoute)
		{
			object synchronized = EventRouteFactory._synchronized;
			lock (synchronized)
			{
				if (EventRouteFactory._eventRouteStack == null)
				{
					EventRouteFactory._eventRouteStack = new EventRoute[2];
					EventRouteFactory._stackTop = 0;
				}
				if (EventRouteFactory._stackTop < 2)
				{
					EventRouteFactory._eventRouteStack[EventRouteFactory._stackTop++] = eventRoute;
				}
			}
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x0011BA78 File Offset: 0x0011A078
		private static EventRoute Pop()
		{
			object synchronized = EventRouteFactory._synchronized;
			lock (synchronized)
			{
				if (EventRouteFactory._stackTop > 0)
				{
					EventRoute result = EventRouteFactory._eventRouteStack[--EventRouteFactory._stackTop];
					EventRouteFactory._eventRouteStack[EventRouteFactory._stackTop] = null;
					return result;
				}
			}
			return null;
		}

		// Token: 0x04001DD2 RID: 7634
		private static EventRoute[] _eventRouteStack;

		// Token: 0x04001DD3 RID: 7635
		private static int _stackTop;

		// Token: 0x04001DD4 RID: 7636
		private static object _synchronized = new object();
	}
}
