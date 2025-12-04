using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using MS.Internal.WindowsRuntime.Windows.UI.ViewManagement;

namespace MS.Internal.Interop
{
	// Token: 0x020001EA RID: 490
	internal static class TipTsfHelper
	{
		// Token: 0x060017F9 RID: 6137 RVA: 0x000CADA4 File Offset: 0x000C93A4
		private static bool CheckAndDispatchKbOperation(Action<DependencyObject> kbCall, DependencyObject focusedObject)
		{
			DispatcherOperation dispatcherOperation = TipTsfHelper.s_KbOperation;
			if (dispatcherOperation != null && dispatcherOperation.Status == DispatcherOperationStatus.Pending)
			{
				TipTsfHelper.s_KbOperation.Abort();
			}
			TipTsfHelper.s_KbOperation = null;
			if (Dispatcher.CurrentDispatcher._disableProcessingCount > 0)
			{
				TipTsfHelper.s_KbOperation = Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Input, new Action(delegate()
				{
					if (Keyboard.FocusedElement == focusedObject)
					{
						kbCall(focusedObject);
					}
				}));
				return true;
			}
			return false;
		}

		// Token: 0x060017FA RID: 6138 RVA: 0x000CAE18 File Offset: 0x000C9418
		internal static void Show(DependencyObject focusedObject)
		{
			if (TipTsfHelper.s_PlatformSupported && !CoreAppContextSwitches.DisableImplicitTouchKeyboardInvocation && StylusLogic.IsStylusAndTouchSupportEnabled && !StylusLogic.IsPointerStackEnabled && !TipTsfHelper.CheckAndDispatchKbOperation(new Action<DependencyObject>(TipTsfHelper.Show), focusedObject) && TipTsfHelper.ShouldShow(focusedObject))
			{
				try
				{
					InputPane forWindow;
					InputPane inputPane = forWindow = InputPane.GetForWindow(TipTsfHelper.GetHwndSource(focusedObject));
					try
					{
						if (inputPane != null)
						{
							inputPane.TryShow();
						}
					}
					finally
					{
						if (forWindow != null)
						{
							((IDisposable)forWindow).Dispose();
						}
					}
				}
				catch (PlatformNotSupportedException)
				{
					TipTsfHelper.s_PlatformSupported = false;
				}
			}
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x000CAEA8 File Offset: 0x000C94A8
		internal static void Hide(DependencyObject focusedObject)
		{
			if (TipTsfHelper.s_PlatformSupported && StylusLogic.IsStylusAndTouchSupportEnabled && !StylusLogic.IsPointerStackEnabled && !TipTsfHelper.CheckAndDispatchKbOperation(new Action<DependencyObject>(TipTsfHelper.Hide), focusedObject))
			{
				try
				{
					InputPane forWindow;
					InputPane inputPane = forWindow = InputPane.GetForWindow(TipTsfHelper.GetHwndSource(focusedObject));
					try
					{
						if (inputPane != null)
						{
							inputPane.TryHide();
						}
					}
					finally
					{
						if (forWindow != null)
						{
							((IDisposable)forWindow).Dispose();
						}
					}
				}
				catch (PlatformNotSupportedException)
				{
					TipTsfHelper.s_PlatformSupported = false;
				}
			}
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x000CAF2C File Offset: 0x000C952C
		private static bool ShouldShow(DependencyObject focusedObject)
		{
			AutomationPeer automationPeer = null;
			UIElement uielement;
			UIElement3D uielement3D;
			ContentElement contentElement;
			if ((uielement = (focusedObject as UIElement)) != null)
			{
				automationPeer = uielement.GetAutomationPeer();
			}
			else if ((uielement3D = (focusedObject as UIElement3D)) != null)
			{
				automationPeer = uielement3D.GetAutomationPeer();
			}
			else if ((contentElement = (focusedObject as ContentElement)) != null)
			{
				automationPeer = contentElement.GetAutomationPeer();
			}
			return ((automationPeer != null) ? automationPeer.GetPattern(PatternInterface.Text) : null) != null;
		}

		// Token: 0x060017FD RID: 6141 RVA: 0x000CAF83 File Offset: 0x000C9583
		private static HwndSource GetHwndSource(DependencyObject focusedObject)
		{
			return PresentationSource.CriticalFromVisual(focusedObject) as HwndSource;
		}

		// Token: 0x04000EC2 RID: 3778
		private static bool s_PlatformSupported = true;

		// Token: 0x04000EC3 RID: 3779
		[ThreadStatic]
		private static DispatcherOperation s_KbOperation = null;
	}
}
