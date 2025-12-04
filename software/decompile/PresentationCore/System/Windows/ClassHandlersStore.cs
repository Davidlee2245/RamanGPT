using System;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x0200041D RID: 1053
	internal class ClassHandlersStore
	{
		// Token: 0x06002CD0 RID: 11472 RVA: 0x00121855 File Offset: 0x0011FE55
		internal ClassHandlersStore(int size)
		{
			this._eventHandlersList = new ItemStructList<ClassHandlers>(size);
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x0012186C File Offset: 0x0011FE6C
		internal RoutedEventHandlerInfoList AddToExistingHandlers(int index, Delegate handler, bool handledEventsToo)
		{
			RoutedEventHandlerInfo routedEventHandlerInfo = new RoutedEventHandlerInfo(handler, handledEventsToo);
			RoutedEventHandlerInfoList routedEventHandlerInfoList = this._eventHandlersList.List[index].Handlers;
			if (routedEventHandlerInfoList == null || !this._eventHandlersList.List[index].HasSelfHandlers)
			{
				routedEventHandlerInfoList = new RoutedEventHandlerInfoList();
				routedEventHandlerInfoList.Handlers = new RoutedEventHandlerInfo[1];
				routedEventHandlerInfoList.Handlers[0] = routedEventHandlerInfo;
				routedEventHandlerInfoList.Next = this._eventHandlersList.List[index].Handlers;
				this._eventHandlersList.List[index].Handlers = routedEventHandlerInfoList;
				this._eventHandlersList.List[index].HasSelfHandlers = true;
			}
			else
			{
				int num = routedEventHandlerInfoList.Handlers.Length;
				RoutedEventHandlerInfo[] array = new RoutedEventHandlerInfo[num + 1];
				Array.Copy(routedEventHandlerInfoList.Handlers, 0, array, 0, num);
				array[num] = routedEventHandlerInfo;
				routedEventHandlerInfoList.Handlers = array;
			}
			return routedEventHandlerInfoList;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x00121950 File Offset: 0x0011FF50
		internal RoutedEventHandlerInfoList GetExistingHandlers(int index)
		{
			return this._eventHandlersList.List[index].Handlers;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x00121968 File Offset: 0x0011FF68
		internal int CreateHandlersLink(RoutedEvent routedEvent, RoutedEventHandlerInfoList handlers)
		{
			this._eventHandlersList.Add(new ClassHandlers
			{
				RoutedEvent = routedEvent,
				Handlers = handlers,
				HasSelfHandlers = false
			});
			return this._eventHandlersList.Count - 1;
		}

		// Token: 0x06002CD4 RID: 11476 RVA: 0x001219B0 File Offset: 0x0011FFB0
		internal void UpdateSubClassHandlers(RoutedEvent routedEvent, RoutedEventHandlerInfoList baseClassListeners)
		{
			int handlersIndex = this.GetHandlersIndex(routedEvent);
			if (handlersIndex != -1)
			{
				bool hasSelfHandlers = this._eventHandlersList.List[handlersIndex].HasSelfHandlers;
				RoutedEventHandlerInfoList routedEventHandlerInfoList = hasSelfHandlers ? this._eventHandlersList.List[handlersIndex].Handlers.Next : this._eventHandlersList.List[handlersIndex].Handlers;
				bool flag = false;
				if (routedEventHandlerInfoList != null)
				{
					if (baseClassListeners.Next != null && baseClassListeners.Next.Contains(routedEventHandlerInfoList))
					{
						flag = true;
					}
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					if (hasSelfHandlers)
					{
						this._eventHandlersList.List[handlersIndex].Handlers.Next = baseClassListeners;
						return;
					}
					this._eventHandlersList.List[handlersIndex].Handlers = baseClassListeners;
				}
			}
		}

		// Token: 0x06002CD5 RID: 11477 RVA: 0x00121A78 File Offset: 0x00120078
		internal int GetHandlersIndex(RoutedEvent routedEvent)
		{
			for (int i = 0; i < this._eventHandlersList.Count; i++)
			{
				if (this._eventHandlersList.List[i].RoutedEvent == routedEvent)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04001E30 RID: 7728
		private ItemStructList<ClassHandlers> _eventHandlersList;
	}
}
