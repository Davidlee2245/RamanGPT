using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MS.Internal
{
	// Token: 0x020000F2 RID: 242
	internal static class SynchronizedInputHelper
	{
		// Token: 0x060009C4 RID: 2500 RVA: 0x0009C624 File Offset: 0x0009AC24
		internal static DependencyObject GetUIParentCore(DependencyObject o)
		{
			UIElement uielement = o as UIElement;
			if (uielement != null)
			{
				return uielement.GetUIParentCore();
			}
			ContentElement contentElement = o as ContentElement;
			if (contentElement != null)
			{
				return contentElement.GetUIParentCore();
			}
			UIElement3D uielement3D = o as UIElement3D;
			if (uielement3D != null)
			{
				return uielement3D.GetUIParentCore();
			}
			return null;
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0009C668 File Offset: 0x0009AC68
		internal static bool IsMappedEvent(RoutedEventArgs args)
		{
			RoutedEvent routedEvent = args.RoutedEvent;
			return routedEvent == Keyboard.KeyUpEvent || routedEvent == Keyboard.KeyDownEvent || routedEvent == TextCompositionManager.TextInputEvent || routedEvent == Mouse.MouseDownEvent || routedEvent == Mouse.MouseUpEvent;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0009C6A8 File Offset: 0x0009ACA8
		internal static SynchronizedInputType GetPairedInputType(SynchronizedInputType inputType)
		{
			SynchronizedInputType result = SynchronizedInputType.KeyDown;
			if (inputType <= SynchronizedInputType.MouseLeftButtonDown)
			{
				switch (inputType)
				{
				case SynchronizedInputType.KeyUp:
					result = SynchronizedInputType.KeyDown;
					break;
				case SynchronizedInputType.KeyDown:
					result = SynchronizedInputType.KeyUp;
					break;
				case (SynchronizedInputType)3:
					break;
				case SynchronizedInputType.MouseLeftButtonUp:
					result = SynchronizedInputType.MouseLeftButtonDown;
					break;
				default:
					if (inputType == SynchronizedInputType.MouseLeftButtonDown)
					{
						result = SynchronizedInputType.MouseLeftButtonUp;
					}
					break;
				}
			}
			else if (inputType != SynchronizedInputType.MouseRightButtonUp)
			{
				if (inputType == SynchronizedInputType.MouseRightButtonDown)
				{
					result = SynchronizedInputType.MouseRightButtonUp;
				}
			}
			else
			{
				result = SynchronizedInputType.MouseRightButtonDown;
			}
			return result;
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0009C6FE File Offset: 0x0009ACFE
		internal static bool IsListening(RoutedEventArgs args)
		{
			return Array.IndexOf<RoutedEvent>(InputManager.SynchronizedInputEvents, args.RoutedEvent) >= 0;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0009C716 File Offset: 0x0009AD16
		internal static bool IsListening(DependencyObject o, RoutedEventArgs args)
		{
			return InputManager.ListeningElement == o && Array.IndexOf<RoutedEvent>(InputManager.SynchronizedInputEvents, args.RoutedEvent) >= 0;
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0009C736 File Offset: 0x0009AD36
		internal static bool ShouldContinueListening(RoutedEventArgs args)
		{
			return args.RoutedEvent == Keyboard.KeyDownEvent;
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0009C748 File Offset: 0x0009AD48
		internal static void AddParentPreOpportunityHandler(DependencyObject o, EventRoute route, RoutedEventArgs args)
		{
			DependencyObject dependencyObject = null;
			if (o is Visual || o is Visual3D)
			{
				dependencyObject = UIElementHelper.GetUIParent(o);
			}
			DependencyObject uiparentCore = SynchronizedInputHelper.GetUIParentCore(o);
			if (uiparentCore != null && uiparentCore != dependencyObject)
			{
				UIElement uielement = uiparentCore as UIElement;
				if (uielement != null)
				{
					uielement.AddSynchronizedInputPreOpportunityHandler(route, args);
					return;
				}
				ContentElement contentElement = uiparentCore as ContentElement;
				if (contentElement != null)
				{
					contentElement.AddSynchronizedInputPreOpportunityHandler(route, args);
					return;
				}
				UIElement3D uielement3D = uiparentCore as UIElement3D;
				if (uielement3D != null)
				{
					uielement3D.AddSynchronizedInputPreOpportunityHandler(route, args);
				}
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0009C7B7 File Offset: 0x0009ADB7
		internal static void AddHandlerToRoute(DependencyObject o, EventRoute route, RoutedEventHandler eventHandler, bool handledToo)
		{
			route.Add(o, eventHandler, handledToo);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0009C7C4 File Offset: 0x0009ADC4
		internal static void PreOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (args is KeyboardEventArgs)
			{
				InputManager.SynchronizedInputState = SynchronizedInputStates.HadOpportunity;
				return;
			}
			if (args is TextCompositionEventArgs)
			{
				InputManager.SynchronizedInputState = SynchronizedInputStates.HadOpportunity;
				return;
			}
			MouseButtonEventArgs mouseButtonEventArgs = args as MouseButtonEventArgs;
			if (mouseButtonEventArgs != null)
			{
				MouseButton changedButton = mouseButtonEventArgs.ChangedButton;
				if (changedButton != MouseButton.Left)
				{
					if (changedButton != MouseButton.Right)
					{
						return;
					}
					if (InputManager.SynchronizeInputType == SynchronizedInputType.MouseRightButtonDown || InputManager.SynchronizeInputType == SynchronizedInputType.MouseRightButtonUp)
					{
						InputManager.SynchronizedInputState = SynchronizedInputStates.HadOpportunity;
					}
				}
				else if (InputManager.SynchronizeInputType == SynchronizedInputType.MouseLeftButtonDown || InputManager.SynchronizeInputType == SynchronizedInputType.MouseLeftButtonUp)
				{
					InputManager.SynchronizedInputState = SynchronizedInputStates.HadOpportunity;
					return;
				}
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0009C838 File Offset: 0x0009AE38
		internal static void PostOpportunityHandler(object sender, RoutedEventArgs args)
		{
			if (args is KeyboardEventArgs)
			{
				InputManager.SynchronizedInputState = SynchronizedInputStates.Handled;
				return;
			}
			if (args is TextCompositionEventArgs)
			{
				InputManager.SynchronizedInputState = SynchronizedInputStates.Handled;
				return;
			}
			MouseButtonEventArgs mouseButtonEventArgs = args as MouseButtonEventArgs;
			if (mouseButtonEventArgs != null)
			{
				MouseButton changedButton = mouseButtonEventArgs.ChangedButton;
				if (changedButton != MouseButton.Left)
				{
					if (changedButton != MouseButton.Right)
					{
						return;
					}
					if (InputManager.SynchronizeInputType == SynchronizedInputType.MouseRightButtonDown || InputManager.SynchronizeInputType == SynchronizedInputType.MouseRightButtonUp)
					{
						InputManager.SynchronizedInputState = SynchronizedInputStates.Handled;
					}
				}
				else if (InputManager.SynchronizeInputType == SynchronizedInputType.MouseLeftButtonDown || InputManager.SynchronizeInputType == SynchronizedInputType.MouseLeftButtonUp)
				{
					InputManager.SynchronizedInputState = SynchronizedInputStates.Handled;
					return;
				}
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0009C8AC File Offset: 0x0009AEAC
		internal static RoutedEvent[] MapInputTypeToRoutedEvents(SynchronizedInputType inputType)
		{
			if (inputType <= SynchronizedInputType.MouseLeftButtonDown)
			{
				switch (inputType)
				{
				case SynchronizedInputType.KeyUp:
					return new RoutedEvent[]
					{
						Keyboard.KeyUpEvent
					};
				case SynchronizedInputType.KeyDown:
					return new RoutedEvent[]
					{
						Keyboard.KeyDownEvent,
						TextCompositionManager.TextInputEvent
					};
				case (SynchronizedInputType)3:
					goto IL_7C;
				case SynchronizedInputType.MouseLeftButtonUp:
					goto IL_6B;
				default:
					if (inputType != SynchronizedInputType.MouseLeftButtonDown)
					{
						goto IL_7C;
					}
					break;
				}
			}
			else
			{
				if (inputType == SynchronizedInputType.MouseRightButtonUp)
				{
					goto IL_6B;
				}
				if (inputType != SynchronizedInputType.MouseRightButtonDown)
				{
					goto IL_7C;
				}
			}
			return new RoutedEvent[]
			{
				Mouse.MouseDownEvent
			};
			IL_6B:
			return new RoutedEvent[]
			{
				Mouse.MouseUpEvent
			};
			IL_7C:
			return null;
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0009C938 File Offset: 0x0009AF38
		internal static void RaiseAutomationEvents()
		{
			if (InputElement.IsUIElement(InputManager.ListeningElement))
			{
				SynchronizedInputHelper.RaiseAutomationEvent(((UIElement)InputManager.ListeningElement).GetAutomationPeer());
				return;
			}
			if (InputElement.IsContentElement(InputManager.ListeningElement))
			{
				SynchronizedInputHelper.RaiseAutomationEvent(((ContentElement)InputManager.ListeningElement).GetAutomationPeer());
				return;
			}
			if (InputElement.IsUIElement3D(InputManager.ListeningElement))
			{
				SynchronizedInputHelper.RaiseAutomationEvent(((UIElement3D)InputManager.ListeningElement).GetAutomationPeer());
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0009C9A8 File Offset: 0x0009AFA8
		internal static void RaiseAutomationEvent(AutomationPeer peer)
		{
			if (peer != null)
			{
				SynchronizedInputStates synchronizedInputState = InputManager.SynchronizedInputState;
				if (synchronizedInputState == SynchronizedInputStates.Handled)
				{
					peer.RaiseAutomationEvent(AutomationEvents.InputReachedTarget);
					return;
				}
				if (synchronizedInputState == SynchronizedInputStates.Discarded)
				{
					peer.RaiseAutomationEvent(AutomationEvents.InputDiscarded);
					return;
				}
				peer.RaiseAutomationEvent(AutomationEvents.InputReachedOtherElement);
			}
		}
	}
}
