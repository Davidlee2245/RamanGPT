using System;
using System.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x020003A9 RID: 937
	internal static class GlobalEventManager
	{
		// Token: 0x060026C4 RID: 9924 RVA: 0x0010C194 File Offset: 0x0010A794
		internal static RoutedEvent RegisterRoutedEvent(string name, RoutingStrategy routingStrategy, Type handlerType, Type ownerType)
		{
			object synchronized = GlobalEventManager.Synchronized;
			RoutedEvent result;
			lock (synchronized)
			{
				RoutedEvent routedEvent = new RoutedEvent(name, routingStrategy, handlerType, ownerType);
				GlobalEventManager._countRoutedEvents++;
				GlobalEventManager.AddOwner(routedEvent, ownerType);
				result = routedEvent;
			}
			return result;
		}

		// Token: 0x060026C5 RID: 9925 RVA: 0x0010C1EC File Offset: 0x0010A7EC
		internal static void RegisterClassHandler(Type classType, RoutedEvent routedEvent, Delegate handler, bool handledEventsToo)
		{
			DependencyObjectType dependencyObjectType = DependencyObjectType.FromSystemTypeInternal(classType);
			ClassHandlersStore classHandlersStore;
			int index;
			GlobalEventManager.GetDTypedClassListeners(dependencyObjectType, routedEvent, out classHandlersStore, out index);
			object synchronized = GlobalEventManager.Synchronized;
			lock (synchronized)
			{
				RoutedEventHandlerInfoList baseClassListeners = classHandlersStore.AddToExistingHandlers(index, handler, handledEventsToo);
				ItemStructList<DependencyObjectType> activeDTypes = GlobalEventManager._dTypedClassListeners.ActiveDTypes;
				for (int i = 0; i < activeDTypes.Count; i++)
				{
					if (activeDTypes.List[i].IsSubclassOf(dependencyObjectType))
					{
						classHandlersStore = (ClassHandlersStore)GlobalEventManager._dTypedClassListeners[activeDTypes.List[i]];
						classHandlersStore.UpdateSubClassHandlers(routedEvent, baseClassListeners);
					}
				}
			}
		}

		// Token: 0x060026C6 RID: 9926 RVA: 0x0010C29C File Offset: 0x0010A89C
		internal static RoutedEvent[] GetRoutedEvents()
		{
			object synchronized = GlobalEventManager.Synchronized;
			RoutedEvent[] array;
			lock (synchronized)
			{
				array = new RoutedEvent[GlobalEventManager._countRoutedEvents];
				ItemStructList<DependencyObjectType> activeDTypes = GlobalEventManager._dTypedRoutedEventList.ActiveDTypes;
				int num = 0;
				for (int i = 0; i < activeDTypes.Count; i++)
				{
					FrugalObjectList<RoutedEvent> frugalObjectList = (FrugalObjectList<RoutedEvent>)GlobalEventManager._dTypedRoutedEventList[activeDTypes.List[i]];
					for (int j = 0; j < frugalObjectList.Count; j++)
					{
						RoutedEvent routedEvent = frugalObjectList[j];
						if (Array.IndexOf<RoutedEvent>(array, routedEvent) < 0)
						{
							array[num++] = routedEvent;
						}
					}
				}
				IDictionaryEnumerator enumerator = GlobalEventManager._ownerTypedRoutedEventList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					FrugalObjectList<RoutedEvent> frugalObjectList2 = (FrugalObjectList<RoutedEvent>)enumerator.Value;
					for (int k = 0; k < frugalObjectList2.Count; k++)
					{
						RoutedEvent routedEvent2 = frugalObjectList2[k];
						if (Array.IndexOf<RoutedEvent>(array, routedEvent2) < 0)
						{
							array[num++] = routedEvent2;
						}
					}
				}
			}
			return array;
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x0010C3B4 File Offset: 0x0010A9B4
		internal static void AddOwner(RoutedEvent routedEvent, Type ownerType)
		{
			if (ownerType == typeof(DependencyObject) || ownerType.IsSubclassOf(typeof(DependencyObject)))
			{
				DependencyObjectType dType = DependencyObjectType.FromSystemTypeInternal(ownerType);
				object obj = GlobalEventManager._dTypedRoutedEventList[dType];
				FrugalObjectList<RoutedEvent> frugalObjectList;
				if (obj == null)
				{
					frugalObjectList = new FrugalObjectList<RoutedEvent>(1);
					GlobalEventManager._dTypedRoutedEventList[dType] = frugalObjectList;
				}
				else
				{
					frugalObjectList = (FrugalObjectList<RoutedEvent>)obj;
				}
				if (!frugalObjectList.Contains(routedEvent))
				{
					frugalObjectList.Add(routedEvent);
					return;
				}
			}
			else
			{
				object obj2 = GlobalEventManager._ownerTypedRoutedEventList[ownerType];
				FrugalObjectList<RoutedEvent> frugalObjectList2;
				if (obj2 == null)
				{
					frugalObjectList2 = new FrugalObjectList<RoutedEvent>(1);
					GlobalEventManager._ownerTypedRoutedEventList[ownerType] = frugalObjectList2;
				}
				else
				{
					frugalObjectList2 = (FrugalObjectList<RoutedEvent>)obj2;
				}
				if (!frugalObjectList2.Contains(routedEvent))
				{
					frugalObjectList2.Add(routedEvent);
				}
			}
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x0010C46C File Offset: 0x0010AA6C
		internal static RoutedEvent[] GetRoutedEventsForOwner(Type ownerType)
		{
			if (ownerType == typeof(DependencyObject) || ownerType.IsSubclassOf(typeof(DependencyObject)))
			{
				DependencyObjectType dType = DependencyObjectType.FromSystemTypeInternal(ownerType);
				FrugalObjectList<RoutedEvent> frugalObjectList = (FrugalObjectList<RoutedEvent>)GlobalEventManager._dTypedRoutedEventList[dType];
				if (frugalObjectList != null)
				{
					return frugalObjectList.ToArray();
				}
			}
			else
			{
				FrugalObjectList<RoutedEvent> frugalObjectList2 = (FrugalObjectList<RoutedEvent>)GlobalEventManager._ownerTypedRoutedEventList[ownerType];
				if (frugalObjectList2 != null)
				{
					return frugalObjectList2.ToArray();
				}
			}
			return null;
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x0010C4DC File Offset: 0x0010AADC
		internal static RoutedEvent GetRoutedEventFromName(string name, Type ownerType, bool includeSupers)
		{
			if (ownerType == typeof(DependencyObject) || ownerType.IsSubclassOf(typeof(DependencyObject)))
			{
				for (DependencyObjectType dependencyObjectType = DependencyObjectType.FromSystemTypeInternal(ownerType); dependencyObjectType != null; dependencyObjectType = (includeSupers ? dependencyObjectType.BaseType : null))
				{
					FrugalObjectList<RoutedEvent> frugalObjectList = (FrugalObjectList<RoutedEvent>)GlobalEventManager._dTypedRoutedEventList[dependencyObjectType];
					if (frugalObjectList != null)
					{
						for (int i = 0; i < frugalObjectList.Count; i++)
						{
							RoutedEvent routedEvent = frugalObjectList[i];
							if (routedEvent.Name.Equals(name))
							{
								return routedEvent;
							}
						}
					}
				}
			}
			else
			{
				while (ownerType != null)
				{
					FrugalObjectList<RoutedEvent> frugalObjectList2 = (FrugalObjectList<RoutedEvent>)GlobalEventManager._ownerTypedRoutedEventList[ownerType];
					if (frugalObjectList2 != null)
					{
						for (int j = 0; j < frugalObjectList2.Count; j++)
						{
							RoutedEvent routedEvent2 = frugalObjectList2[j];
							if (routedEvent2.Name.Equals(name))
							{
								return routedEvent2;
							}
						}
					}
					ownerType = (includeSupers ? ownerType.BaseType : null);
				}
			}
			return null;
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x0010C5CC File Offset: 0x0010ABCC
		internal static RoutedEventHandlerInfoList GetDTypedClassListeners(DependencyObjectType dType, RoutedEvent routedEvent)
		{
			ClassHandlersStore classHandlersStore;
			int num;
			return GlobalEventManager.GetDTypedClassListeners(dType, routedEvent, out classHandlersStore, out num);
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x0010C5E4 File Offset: 0x0010ABE4
		internal static RoutedEventHandlerInfoList GetDTypedClassListeners(DependencyObjectType dType, RoutedEvent routedEvent, out ClassHandlersStore classListenersLists, out int index)
		{
			classListenersLists = (ClassHandlersStore)GlobalEventManager._dTypedClassListeners[dType];
			RoutedEventHandlerInfoList result;
			if (classListenersLists != null)
			{
				index = classListenersLists.GetHandlersIndex(routedEvent);
				if (index != -1)
				{
					result = classListenersLists.GetExistingHandlers(index);
					return result;
				}
			}
			object synchronized = GlobalEventManager.Synchronized;
			lock (synchronized)
			{
				result = GlobalEventManager.GetUpdatedDTypedClassListeners(dType, routedEvent, out classListenersLists, out index);
			}
			return result;
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x0010C65C File Offset: 0x0010AC5C
		private static RoutedEventHandlerInfoList GetUpdatedDTypedClassListeners(DependencyObjectType dType, RoutedEvent routedEvent, out ClassHandlersStore classListenersLists, out int index)
		{
			classListenersLists = (ClassHandlersStore)GlobalEventManager._dTypedClassListeners[dType];
			if (classListenersLists != null)
			{
				index = classListenersLists.GetHandlersIndex(routedEvent);
				if (index != -1)
				{
					return classListenersLists.GetExistingHandlers(index);
				}
			}
			DependencyObjectType dependencyObjectType = dType;
			RoutedEventHandlerInfoList routedEventHandlerInfoList = null;
			int num = -1;
			while (num == -1 && dependencyObjectType.Id != GlobalEventManager._dependencyObjectType.Id)
			{
				dependencyObjectType = dependencyObjectType.BaseType;
				ClassHandlersStore classHandlersStore = (ClassHandlersStore)GlobalEventManager._dTypedClassListeners[dependencyObjectType];
				if (classHandlersStore != null)
				{
					num = classHandlersStore.GetHandlersIndex(routedEvent);
					if (num != -1)
					{
						routedEventHandlerInfoList = classHandlersStore.GetExistingHandlers(num);
					}
				}
			}
			if (classListenersLists == null)
			{
				if (dType.SystemType == typeof(UIElement) || dType.SystemType == typeof(ContentElement))
				{
					classListenersLists = new ClassHandlersStore(80);
				}
				else
				{
					classListenersLists = new ClassHandlersStore(1);
				}
				GlobalEventManager._dTypedClassListeners[dType] = classListenersLists;
			}
			index = classListenersLists.CreateHandlersLink(routedEvent, routedEventHandlerInfoList);
			return routedEventHandlerInfoList;
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x0010C748 File Offset: 0x0010AD48
		internal static int GetNextAvailableGlobalIndex(object value)
		{
			object synchronized = GlobalEventManager.Synchronized;
			int result;
			lock (synchronized)
			{
				if (GlobalEventManager._globalIndexToEventMap.Count >= 2147483647)
				{
					throw new InvalidOperationException(SR.Get("TooManyRoutedEvents"));
				}
				result = GlobalEventManager._globalIndexToEventMap.Add(value);
			}
			return result;
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x0010C7B0 File Offset: 0x0010ADB0
		internal static object EventFromGlobalIndex(int globalIndex)
		{
			return GlobalEventManager._globalIndexToEventMap[globalIndex];
		}

		// Token: 0x04001C1D RID: 7197
		private static ArrayList _globalIndexToEventMap = new ArrayList(100);

		// Token: 0x04001C1E RID: 7198
		private static DTypeMap _dTypedRoutedEventList = new DTypeMap(10);

		// Token: 0x04001C1F RID: 7199
		private static Hashtable _ownerTypedRoutedEventList = new Hashtable(10);

		// Token: 0x04001C20 RID: 7200
		private static int _countRoutedEvents = 0;

		// Token: 0x04001C21 RID: 7201
		private static DTypeMap _dTypedClassListeners = new DTypeMap(100);

		// Token: 0x04001C22 RID: 7202
		private static DependencyObjectType _dependencyObjectType = DependencyObjectType.FromSystemTypeInternal(typeof(DependencyObject));

		// Token: 0x04001C23 RID: 7203
		internal static object Synchronized = new object();
	}
}
