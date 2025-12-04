using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace MS.Internal.Automation
{
	// Token: 0x020002F3 RID: 755
	internal static class EventMap
	{
		// Token: 0x06001FC4 RID: 8132 RVA: 0x000E81D8 File Offset: 0x000E67D8
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool IsKnownLegacyEvent(int id)
		{
			if (id != AutomationElementIdentifiers.ToolTipOpenedEvent.Id && id != AutomationElementIdentifiers.ToolTipClosedEvent.Id && id != AutomationElementIdentifiers.MenuOpenedEvent.Id && id != AutomationElementIdentifiers.MenuClosedEvent.Id && id != AutomationElementIdentifiers.AutomationFocusChangedEvent.Id && id != InvokePatternIdentifiers.InvokedEvent.Id && id != SelectionItemPatternIdentifiers.ElementAddedToSelectionEvent.Id && id != SelectionItemPatternIdentifiers.ElementRemovedFromSelectionEvent.Id && id != SelectionItemPatternIdentifiers.ElementSelectedEvent.Id && id != SelectionPatternIdentifiers.InvalidatedEvent.Id && id != TextPatternIdentifiers.TextSelectionChangedEvent.Id && id != TextPatternIdentifiers.TextChangedEvent.Id && id != AutomationElementIdentifiers.AsyncContentLoadedEvent.Id && id != AutomationElementIdentifiers.AutomationPropertyChangedEvent.Id && id != AutomationElementIdentifiers.StructureChangedEvent.Id)
			{
				AutomationEvent inputReachedTargetEvent = SynchronizedInputPatternIdentifiers.InputReachedTargetEvent;
				int? num = (inputReachedTargetEvent != null) ? new int?(inputReachedTargetEvent.Id) : null;
				if (!(id == num.GetValueOrDefault() & num != null))
				{
					AutomationEvent inputReachedOtherElementEvent = SynchronizedInputPatternIdentifiers.InputReachedOtherElementEvent;
					num = ((inputReachedOtherElementEvent != null) ? new int?(inputReachedOtherElementEvent.Id) : null);
					if (!(id == num.GetValueOrDefault() & num != null))
					{
						AutomationEvent inputDiscardedEvent = SynchronizedInputPatternIdentifiers.InputDiscardedEvent;
						num = ((inputDiscardedEvent != null) ? new int?(inputDiscardedEvent.Id) : null);
						if (!(id == num.GetValueOrDefault() & num != null))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000E8374 File Offset: 0x000E6974
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool IsKnownNewEvent(int id)
		{
			AutomationEvent liveRegionChangedEvent = AutomationElementIdentifiers.LiveRegionChangedEvent;
			int? num = (liveRegionChangedEvent != null) ? new int?(liveRegionChangedEvent.Id) : null;
			return id == num.GetValueOrDefault() & num != null;
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000E83B7 File Offset: 0x000E69B7
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static bool IsKnownEvent(int id)
		{
			return EventMap.IsKnownLegacyEvent(id) || (!AccessibilitySwitches.UseNetFx47CompatibleAccessibilityFeatures && EventMap.IsKnownNewEvent(id));
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x000E83D4 File Offset: 0x000E69D4
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static AutomationEvent GetRegisteredEventObjectHelper(AutomationEvents eventId)
		{
			AutomationEvent automationEvent;
			switch (eventId)
			{
			case AutomationEvents.ToolTipOpened:
				automationEvent = AutomationElementIdentifiers.ToolTipOpenedEvent;
				break;
			case AutomationEvents.ToolTipClosed:
				automationEvent = AutomationElementIdentifiers.ToolTipClosedEvent;
				break;
			case AutomationEvents.MenuOpened:
				automationEvent = AutomationElementIdentifiers.MenuOpenedEvent;
				break;
			case AutomationEvents.MenuClosed:
				automationEvent = AutomationElementIdentifiers.MenuClosedEvent;
				break;
			case AutomationEvents.AutomationFocusChanged:
				automationEvent = AutomationElementIdentifiers.AutomationFocusChangedEvent;
				break;
			case AutomationEvents.InvokePatternOnInvoked:
				automationEvent = InvokePatternIdentifiers.InvokedEvent;
				break;
			case AutomationEvents.SelectionItemPatternOnElementAddedToSelection:
				automationEvent = SelectionItemPatternIdentifiers.ElementAddedToSelectionEvent;
				break;
			case AutomationEvents.SelectionItemPatternOnElementRemovedFromSelection:
				automationEvent = SelectionItemPatternIdentifiers.ElementRemovedFromSelectionEvent;
				break;
			case AutomationEvents.SelectionItemPatternOnElementSelected:
				automationEvent = SelectionItemPatternIdentifiers.ElementSelectedEvent;
				break;
			case AutomationEvents.SelectionPatternOnInvalidated:
				automationEvent = SelectionPatternIdentifiers.InvalidatedEvent;
				break;
			case AutomationEvents.TextPatternOnTextSelectionChanged:
				automationEvent = TextPatternIdentifiers.TextSelectionChangedEvent;
				break;
			case AutomationEvents.TextPatternOnTextChanged:
				automationEvent = TextPatternIdentifiers.TextChangedEvent;
				break;
			case AutomationEvents.AsyncContentLoaded:
				automationEvent = AutomationElementIdentifiers.AsyncContentLoadedEvent;
				break;
			case AutomationEvents.PropertyChanged:
				automationEvent = AutomationElementIdentifiers.AutomationPropertyChangedEvent;
				break;
			case AutomationEvents.StructureChanged:
				automationEvent = AutomationElementIdentifiers.StructureChangedEvent;
				break;
			case AutomationEvents.InputReachedTarget:
				automationEvent = SynchronizedInputPatternIdentifiers.InputReachedTargetEvent;
				break;
			case AutomationEvents.InputReachedOtherElement:
				automationEvent = SynchronizedInputPatternIdentifiers.InputReachedOtherElementEvent;
				break;
			case AutomationEvents.InputDiscarded:
				automationEvent = SynchronizedInputPatternIdentifiers.InputDiscardedEvent;
				break;
			case AutomationEvents.LiveRegionChanged:
				automationEvent = AutomationElementIdentifiers.LiveRegionChangedEvent;
				break;
			default:
				throw new ArgumentException(SR.Get("Automation_InvalidEventId"), "eventId");
			}
			if (automationEvent != null && !EventMap._eventsTable.ContainsKey(automationEvent.Id))
			{
				automationEvent = null;
			}
			return automationEvent;
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x000E8514 File Offset: 0x000E6B14
		internal static void AddEvent(int idEvent)
		{
			if (EventMap.IsKnownEvent(idEvent))
			{
				bool flag = false;
				object @lock = EventMap._lock;
				lock (@lock)
				{
					if (EventMap._eventsTable == null)
					{
						EventMap._eventsTable = new Hashtable(20, 0.1f);
						flag = true;
					}
					if (EventMap._eventsTable.ContainsKey(idEvent))
					{
						((EventMap.EventInfo)EventMap._eventsTable[idEvent]).NumberOfListeners++;
					}
					else
					{
						EventMap._eventsTable[idEvent] = new EventMap.EventInfo();
					}
				}
				if (flag)
				{
					EventMap.NotifySources();
				}
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x000E85C8 File Offset: 0x000E6BC8
		internal static void RemoveEvent(int idEvent)
		{
			object @lock = EventMap._lock;
			lock (@lock)
			{
				if (EventMap._eventsTable != null && EventMap._eventsTable.ContainsKey(idEvent))
				{
					EventMap.EventInfo eventInfo = (EventMap.EventInfo)EventMap._eventsTable[idEvent];
					eventInfo.NumberOfListeners--;
					if (eventInfo.NumberOfListeners <= 0)
					{
						EventMap._eventsTable.Remove(idEvent);
						if (EventMap._eventsTable.Count == 0)
						{
							EventMap._eventsTable = null;
						}
					}
				}
			}
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000E8668 File Offset: 0x000E6C68
		internal static bool HasRegisteredEvent(AutomationEvents eventId)
		{
			object @lock = EventMap._lock;
			lock (@lock)
			{
				if (EventMap._eventsTable != null && EventMap._eventsTable.Count != 0)
				{
					return EventMap.GetRegisteredEventObjectHelper(eventId) != null;
				}
			}
			return false;
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000E86C4 File Offset: 0x000E6CC4
		internal static AutomationEvent GetRegisteredEvent(AutomationEvents eventId)
		{
			object @lock = EventMap._lock;
			lock (@lock)
			{
				if (EventMap._eventsTable != null && EventMap._eventsTable.Count != 0)
				{
					return EventMap.GetRegisteredEventObjectHelper(eventId);
				}
			}
			return null;
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x000E871C File Offset: 0x000E6D1C
		internal static bool HasListeners
		{
			get
			{
				return EventMap._eventsTable != null;
			}
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x000E8728 File Offset: 0x000E6D28
		private static void NotifySources()
		{
			foreach (object obj in PresentationSource.CriticalCurrentSources)
			{
				PresentationSource presentationSource = (PresentationSource)obj;
				if (!presentationSource.IsDisposed)
				{
					presentationSource.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(EventMap.NotifySource), new object[]
					{
						presentationSource
					});
				}
			}
		}

		// Token: 0x06001FCE RID: 8142 RVA: 0x000E87A8 File Offset: 0x000E6DA8
		private static object NotifySource(object args)
		{
			PresentationSource presentationSource = ((object[])args)[0] as PresentationSource;
			if (presentationSource != null && !presentationSource.IsDisposed)
			{
				presentationSource.RootVisual = presentationSource.RootVisual;
			}
			return null;
		}

		// Token: 0x0400153A RID: 5434
		private static Hashtable _eventsTable;

		// Token: 0x0400153B RID: 5435
		private static readonly object _lock = new object();

		// Token: 0x020002F7 RID: 759
		private class EventInfo
		{
			// Token: 0x06001FDF RID: 8159 RVA: 0x000E88B8 File Offset: 0x000E6EB8
			internal EventInfo()
			{
				this.NumberOfListeners = 1;
			}

			// Token: 0x04001546 RID: 5446
			internal int NumberOfListeners;
		}
	}
}
