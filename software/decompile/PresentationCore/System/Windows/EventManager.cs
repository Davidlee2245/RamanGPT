using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020003DE RID: 990
	public static class EventManager
	{
		// Token: 0x06002958 RID: 10584 RVA: 0x001157B4 File Offset: 0x00113DB4
		public static RoutedEvent RegisterRoutedEvent(string name, RoutingStrategy routingStrategy, Type handlerType, Type ownerType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (routingStrategy != RoutingStrategy.Tunnel && routingStrategy != RoutingStrategy.Bubble && routingStrategy != RoutingStrategy.Direct)
			{
				throw new InvalidEnumArgumentException("routingStrategy", (int)routingStrategy, typeof(RoutingStrategy));
			}
			if (handlerType == null)
			{
				throw new ArgumentNullException("handlerType");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			if (GlobalEventManager.GetRoutedEventFromName(name, ownerType, false) != null)
			{
				throw new ArgumentException(SR.Get("DuplicateEventName", new object[]
				{
					name,
					ownerType
				}));
			}
			return GlobalEventManager.RegisterRoutedEvent(name, routingStrategy, handlerType, ownerType);
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x00115849 File Offset: 0x00113E49
		public static void RegisterClassHandler(Type classType, RoutedEvent routedEvent, Delegate handler)
		{
			EventManager.RegisterClassHandler(classType, routedEvent, handler, false);
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x00115854 File Offset: 0x00113E54
		public static void RegisterClassHandler(Type classType, RoutedEvent routedEvent, Delegate handler, bool handledEventsToo)
		{
			if (classType == null)
			{
				throw new ArgumentNullException("classType");
			}
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (!typeof(UIElement).IsAssignableFrom(classType) && !typeof(ContentElement).IsAssignableFrom(classType) && !typeof(UIElement3D).IsAssignableFrom(classType))
			{
				throw new ArgumentException(SR.Get("ClassTypeIllegal"));
			}
			if (!routedEvent.IsLegalHandler(handler))
			{
				throw new ArgumentException(SR.Get("HandlerTypeIllegal"));
			}
			GlobalEventManager.RegisterClassHandler(classType, routedEvent, handler, handledEventsToo);
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x001158F9 File Offset: 0x00113EF9
		public static RoutedEvent[] GetRoutedEvents()
		{
			return GlobalEventManager.GetRoutedEvents();
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x00115900 File Offset: 0x00113F00
		public static RoutedEvent[] GetRoutedEventsForOwner(Type ownerType)
		{
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			return GlobalEventManager.GetRoutedEventsForOwner(ownerType);
		}

		// Token: 0x0600295D RID: 10589 RVA: 0x0011591C File Offset: 0x00113F1C
		[FriendAccessAllowed]
		internal static RoutedEvent GetRoutedEventFromName(string name, Type ownerType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			return GlobalEventManager.GetRoutedEventFromName(name, ownerType, true);
		}
	}
}
