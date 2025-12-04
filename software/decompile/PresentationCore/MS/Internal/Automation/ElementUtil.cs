using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MS.Internal.Media;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.Automation
{
	// Token: 0x020002EC RID: 748
	internal class ElementUtil
	{
		// Token: 0x06001F2D RID: 7981 RVA: 0x00084533 File Offset: 0x00082B33
		private ElementUtil()
		{
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000E6DA4 File Offset: 0x000E53A4
		internal static Visual GetParent(Visual el)
		{
			return VisualTreeHelper.GetParent(el) as Visual;
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000E6DB1 File Offset: 0x000E53B1
		internal static Visual GetFirstChild(Visual el)
		{
			if (el == null)
			{
				return null;
			}
			return ElementUtil.FindVisibleSibling(el, 0, true);
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x000E6DC0 File Offset: 0x000E53C0
		internal static Visual GetLastChild(Visual el)
		{
			if (el == null)
			{
				return null;
			}
			return ElementUtil.FindVisibleSibling(el, el.InternalVisualChildrenCount - 1, false);
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x000E6DD8 File Offset: 0x000E53D8
		internal static Visual GetNextSibling(Visual el)
		{
			Visual visual = VisualTreeHelper.GetParent(el) as Visual;
			if (visual == null)
			{
				return null;
			}
			return ElementUtil.FindVisibleSibling(visual, el, true);
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x000E6E00 File Offset: 0x000E5400
		internal static Visual GetPreviousSibling(Visual el)
		{
			Visual visual = VisualTreeHelper.GetParent(el) as Visual;
			if (visual == null)
			{
				return null;
			}
			return ElementUtil.FindVisibleSibling(visual, el, false);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000E6E28 File Offset: 0x000E5428
		internal static Visual GetRoot(Visual el)
		{
			Visual visual = el;
			for (;;)
			{
				Visual visual2 = VisualTreeHelper.GetParent(visual) as Visual;
				if (visual2 == null)
				{
					break;
				}
				visual = visual2;
			}
			return visual;
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x000E6E4C File Offset: 0x000E544C
		internal static Rect GetLocalRect(UIElement element)
		{
			Visual root = ElementUtil.GetRoot(element);
			double height = element.RenderSize.Height;
			double width = element.RenderSize.Width;
			Rect rect = new Rect(0.0, 0.0, width, height);
			return element.TransformToAncestor(root).TransformBounds(rect);
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x000E6EA8 File Offset: 0x000E54A8
		internal static Rect GetScreenRect(IntPtr hwnd, UIElement el)
		{
			Rect localRect = ElementUtil.GetLocalRect(el);
			NativeMethods.RECT rect = new NativeMethods.RECT((int)localRect.Left, (int)localRect.Top, (int)localRect.Right, (int)localRect.Bottom);
			try
			{
				SafeSecurityHelper.TransformLocalRectToScreen(new HandleRef(null, hwnd), ref rect);
			}
			catch (Win32Exception)
			{
				return Rect.Empty;
			}
			localRect = new Rect((double)rect.left, (double)rect.top, (double)(rect.right - rect.left), (double)(rect.bottom - rect.top));
			return localRect;
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000E6F40 File Offset: 0x000E5540
		internal static Visual GetElementFromPoint(IntPtr hwnd, Visual root, Point pointScreen)
		{
			HwndSource hwndSource = HwndSource.CriticalFromHwnd(hwnd);
			if (hwndSource == null)
			{
				return null;
			}
			Point point = PointUtil.ClientToRoot(PointUtil.ScreenToClient(pointScreen, hwndSource), hwndSource);
			PointHitTestResult pointHitTestResult = VisualTreeUtils.AsNearestPointHitTestResult(VisualTreeHelper.HitTest(root, point));
			if (pointHitTestResult == null)
			{
				return null;
			}
			return pointHitTestResult.VisualHit;
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000E6F80 File Offset: 0x000E5580
		internal static void CheckEnabled(Visual visual)
		{
			UIElement uielement = visual as UIElement;
			if (uielement != null && !uielement.IsEnabled)
			{
				throw new ElementNotEnabledException();
			}
		}

		// Token: 0x06001F38 RID: 7992 RVA: 0x000E6FA8 File Offset: 0x000E55A8
		internal static object Invoke(AutomationPeer peer, DispatcherOperationCallback work, object arg)
		{
			Dispatcher dispatcher = peer.Dispatcher;
			if (dispatcher == null)
			{
				throw new ElementNotAvailableException();
			}
			Exception remoteException = null;
			bool completed = false;
			object result = dispatcher.Invoke(DispatcherPriority.Send, TimeSpan.FromMinutes(3.0), new DispatcherOperationCallback(delegate(object unused)
			{
				object result2;
				try
				{
					result2 = work(arg);
				}
				catch (Exception remoteException)
				{
					Exception remoteException = remoteException;
					result2 = null;
				}
				catch
				{
					Exception remoteException = null;
					result2 = null;
				}
				finally
				{
					completed = true;
				}
				return result2;
			}), null);
			if (completed)
			{
				if (remoteException != null)
				{
					throw remoteException;
				}
				return result;
			}
			else
			{
				if (dispatcher.HasShutdownStarted)
				{
					throw new InvalidOperationException(SR.Get("AutomationDispatcherShutdown"));
				}
				throw new TimeoutException(SR.Get("AutomationTimeout"));
			}
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x000E704C File Offset: 0x000E564C
		private static Visual FindVisibleSibling(Visual parent, int start, bool searchForwards)
		{
			int num = start;
			int internalVisualChildrenCount = parent.InternalVisualChildrenCount;
			while (num >= 0 && num < internalVisualChildrenCount)
			{
				Visual visual = parent.InternalGetVisualChild(num);
				if (!(visual is UIElement) || ((UIElement)visual).Visibility == Visibility.Visible)
				{
					return visual;
				}
				num += (searchForwards ? 1 : -1);
			}
			return null;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x000E7098 File Offset: 0x000E5698
		private static Visual FindVisibleSibling(Visual parent, Visual child, bool searchForwards)
		{
			int internalVisualChildrenCount = parent.InternalVisualChildrenCount;
			int num = 0;
			while (num < internalVisualChildrenCount && parent.InternalGetVisualChild(num) != child)
			{
				num++;
			}
			if (searchForwards)
			{
				return ElementUtil.FindVisibleSibling(parent, num + 1, searchForwards);
			}
			return ElementUtil.FindVisibleSibling(parent, num - 1, searchForwards);
		}
	}
}
