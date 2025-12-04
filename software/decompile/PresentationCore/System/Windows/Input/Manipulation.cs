using System;
using System.ComponentModel;
using System.Windows.Input.Manipulations;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020003EE RID: 1006
	public static class Manipulation
	{
		// Token: 0x060029EC RID: 10732 RVA: 0x00117116 File Offset: 0x00115716
		public static bool IsManipulationActive(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return Manipulation.GetActiveManipulationDevice(element) != null;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x00117130 File Offset: 0x00115730
		private static ManipulationDevice GetActiveManipulationDevice(UIElement element)
		{
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null && manipulationDevice.IsManipulationActive)
			{
				return manipulationDevice;
			}
			return null;
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x00117154 File Offset: 0x00115754
		public static void StartInertia(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				manipulationDevice.CompleteManipulation(true);
			}
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x00117180 File Offset: 0x00115780
		public static void CompleteManipulation(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (!Manipulation.TryCompleteManipulation(element))
			{
				throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
			}
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x001171A8 File Offset: 0x001157A8
		internal static bool TryCompleteManipulation(UIElement element)
		{
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				manipulationDevice.CompleteManipulation(false);
				return true;
			}
			return false;
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x001171CC File Offset: 0x001157CC
		public static void SetManipulationMode(UIElement element, ManipulationModes mode)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice activeManipulationDevice = Manipulation.GetActiveManipulationDevice(element);
			if (activeManipulationDevice != null)
			{
				activeManipulationDevice.ManipulationMode = mode;
				return;
			}
			throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x00117208 File Offset: 0x00115808
		public static ManipulationModes GetManipulationMode(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				return manipulationDevice.ManipulationMode;
			}
			return ManipulationModes.None;
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x00117238 File Offset: 0x00115838
		public static void SetManipulationContainer(UIElement element, IInputElement container)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice activeManipulationDevice = Manipulation.GetActiveManipulationDevice(element);
			if (activeManipulationDevice != null)
			{
				activeManipulationDevice.ManipulationContainer = container;
				return;
			}
			throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x00117274 File Offset: 0x00115874
		public static IInputElement GetManipulationContainer(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				return manipulationDevice.ManipulationContainer;
			}
			return null;
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x001172A4 File Offset: 0x001158A4
		public static void SetManipulationPivot(UIElement element, ManipulationPivot pivot)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice activeManipulationDevice = Manipulation.GetActiveManipulationDevice(element);
			if (activeManipulationDevice != null)
			{
				activeManipulationDevice.ManipulationPivot = pivot;
				return;
			}
			throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x001172E0 File Offset: 0x001158E0
		public static ManipulationPivot GetManipulationPivot(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				return manipulationDevice.ManipulationPivot;
			}
			return null;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x00117310 File Offset: 0x00115910
		public static void AddManipulator(UIElement element, IManipulator manipulator)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (manipulator == null)
			{
				throw new ArgumentNullException("manipulator");
			}
			if (!element.IsManipulationEnabled)
			{
				throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotEnabled"));
			}
			ManipulationDevice.AddManipulationDevice(element).AddManipulator(manipulator);
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x0011735D File Offset: 0x0011595D
		public static void RemoveManipulator(UIElement element, IManipulator manipulator)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (manipulator == null)
			{
				throw new ArgumentNullException("manipulator");
			}
			if (!Manipulation.TryRemoveManipulator(element, manipulator))
			{
				throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
			}
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x00117394 File Offset: 0x00115994
		internal static bool TryRemoveManipulator(UIElement element, IManipulator manipulator)
		{
			ManipulationDevice manipulationDevice = ManipulationDevice.GetManipulationDevice(element);
			if (manipulationDevice != null)
			{
				manipulationDevice.RemoveManipulator(manipulator);
				return true;
			}
			return false;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x001173B8 File Offset: 0x001159B8
		[Browsable(false)]
		public static void SetManipulationParameter(UIElement element, ManipulationParameters2D parameter)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (parameter == null)
			{
				throw new ArgumentNullException("parameter");
			}
			ManipulationDevice activeManipulationDevice = Manipulation.GetActiveManipulationDevice(element);
			if (activeManipulationDevice != null)
			{
				activeManipulationDevice.SetManipulationParameters(parameter);
				return;
			}
			throw new InvalidOperationException(SR.Get("Manipulation_ManipulationNotActive"));
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x00117404 File Offset: 0x00115A04
		internal static UIElement FindManipulationParent(Visual visual)
		{
			while (visual != null)
			{
				UIElement uielement = visual as UIElement;
				if (uielement != null && uielement.IsManipulationEnabled)
				{
					return uielement;
				}
				visual = (VisualTreeHelper.GetParent(visual) as Visual);
			}
			return null;
		}

		// Token: 0x04001D41 RID: 7489
		internal static readonly RoutedEvent ManipulationStartingEvent = EventManager.RegisterRoutedEvent("ManipulationStarting", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationStartingEventArgs>), typeof(ManipulationDevice));

		// Token: 0x04001D42 RID: 7490
		internal static readonly RoutedEvent ManipulationStartedEvent = EventManager.RegisterRoutedEvent("ManipulationStarted", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationStartedEventArgs>), typeof(ManipulationDevice));

		// Token: 0x04001D43 RID: 7491
		internal static readonly RoutedEvent ManipulationDeltaEvent = EventManager.RegisterRoutedEvent("ManipulationDelta", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationDeltaEventArgs>), typeof(ManipulationDevice));

		// Token: 0x04001D44 RID: 7492
		internal static readonly RoutedEvent ManipulationInertiaStartingEvent = EventManager.RegisterRoutedEvent("ManipulationInertiaStarting", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationInertiaStartingEventArgs>), typeof(ManipulationDevice));

		// Token: 0x04001D45 RID: 7493
		internal static readonly RoutedEvent ManipulationBoundaryFeedbackEvent = EventManager.RegisterRoutedEvent("ManipulationBoundaryFeedback", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationBoundaryFeedbackEventArgs>), typeof(ManipulationDevice));

		// Token: 0x04001D46 RID: 7494
		internal static readonly RoutedEvent ManipulationCompletedEvent = EventManager.RegisterRoutedEvent("ManipulationCompleted", RoutingStrategy.Bubble, typeof(EventHandler<ManipulationCompletedEventArgs>), typeof(ManipulationDevice));
	}
}
