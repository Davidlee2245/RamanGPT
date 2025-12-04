using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal
{
	// Token: 0x020000B3 RID: 179
	[FriendAccessAllowed]
	internal static class PointUtil
	{
		// Token: 0x06000218 RID: 536 RVA: 0x00087FEC File Offset: 0x000865EC
		public static Point ClientToRoot(Point point, PresentationSource presentationSource)
		{
			bool flag = true;
			return PointUtil.TryClientToRoot(point, presentationSource, true, out flag);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00088008 File Offset: 0x00086608
		public static Point TryClientToRoot(Point point, PresentationSource presentationSource, bool throwOnError, out bool success)
		{
			if (throwOnError || (presentationSource != null && presentationSource.CompositionTarget != null && !presentationSource.CompositionTarget.IsDisposed))
			{
				point = presentationSource.CompositionTarget.TransformFromDevice.Transform(point);
				point = PointUtil.TryApplyVisualTransform(point, presentationSource.RootVisual, true, throwOnError, out success);
				return point;
			}
			success = false;
			return new Point(0.0, 0.0);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00088078 File Offset: 0x00086678
		public static Point RootToClient(Point point, PresentationSource presentationSource)
		{
			point = PointUtil.ApplyVisualTransform(point, presentationSource.RootVisual, false);
			point = presentationSource.CompositionTarget.TransformToDevice.Transform(point);
			return point;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000880AC File Offset: 0x000866AC
		public static Point ApplyVisualTransform(Point point, Visual v, bool inverse)
		{
			bool flag = true;
			return PointUtil.TryApplyVisualTransform(point, v, inverse, true, out flag);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000880C8 File Offset: 0x000866C8
		public static Point TryApplyVisualTransform(Point point, Visual v, bool inverse, bool throwOnError, out bool success)
		{
			success = true;
			if (v != null)
			{
				Matrix visualTransform = PointUtil.GetVisualTransform(v);
				if (inverse)
				{
					if (!throwOnError && !visualTransform.HasInverse)
					{
						success = false;
						return new Point(0.0, 0.0);
					}
					visualTransform.Invert();
				}
				point = visualTransform.Transform(point);
			}
			return point;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00088124 File Offset: 0x00086724
		internal static Matrix GetVisualTransform(Visual v)
		{
			if (v != null)
			{
				Matrix matrix = Matrix.Identity;
				Transform transform = VisualTreeHelper.GetTransform(v);
				if (transform != null)
				{
					Matrix value = transform.Value;
					matrix = Matrix.Multiply(matrix, value);
				}
				Vector offset = VisualTreeHelper.GetOffset(v);
				matrix.Translate(offset.X, offset.Y);
				return matrix;
			}
			return Matrix.Identity;
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00088178 File Offset: 0x00086778
		public static Point ClientToScreen(Point pointClient, PresentationSource presentationSource)
		{
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return pointClient;
			}
			HandleRef handleRef = new HandleRef(hwndSource, hwndSource.CriticalHandle);
			NativeMethods.POINT pt = PointUtil.AdjustForRightToLeft(PointUtil.FromPoint(pointClient), handleRef);
			UnsafeNativeMethods.ClientToScreen(handleRef, pt);
			return PointUtil.ToPoint(pt);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000881BC File Offset: 0x000867BC
		internal static Point ScreenToClient(Point pointScreen, PresentationSource presentationSource)
		{
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return pointScreen;
			}
			HandleRef handleRef = new HandleRef(hwndSource, hwndSource.CriticalHandle);
			NativeMethods.POINT pt = PointUtil.FromPoint(pointScreen);
			SafeNativeMethods.ScreenToClient(handleRef, pt);
			pt = PointUtil.AdjustForRightToLeft(pt, handleRef);
			return PointUtil.ToPoint(pt);
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000881FF File Offset: 0x000867FF
		internal static Rect ElementToRoot(Rect rectElement, Visual element, PresentationSource presentationSource)
		{
			return element.TransformToAncestor(presentationSource.RootVisual).TransformBounds(rectElement);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00088214 File Offset: 0x00086814
		internal static Rect RootToClient(Rect rectRoot, PresentationSource presentationSource)
		{
			CompositionTarget compositionTarget = presentationSource.CompositionTarget;
			Matrix visualTransform = PointUtil.GetVisualTransform(compositionTarget.RootVisual);
			Rect rect = Rect.Transform(rectRoot, visualTransform);
			Matrix transformToDevice = compositionTarget.TransformToDevice;
			return Rect.Transform(rect, transformToDevice);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00088248 File Offset: 0x00086848
		internal static Rect ClientToScreen(Rect rectClient, HwndSource hwndSource)
		{
			Point point = PointUtil.ClientToScreen(rectClient.TopLeft, hwndSource);
			Point point2 = PointUtil.ClientToScreen(rectClient.BottomRight, hwndSource);
			return new Rect(point, point2);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00088278 File Offset: 0x00086878
		internal static NativeMethods.POINT AdjustForRightToLeft(NativeMethods.POINT pt, HandleRef handleRef)
		{
			if ((SafeNativeMethods.GetWindowStyle(handleRef, true) & 4194304) == 4194304)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				SafeNativeMethods.GetClientRect(handleRef, ref rect);
				pt.x = rect.right - pt.x;
			}
			return pt;
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000882C0 File Offset: 0x000868C0
		internal static NativeMethods.RECT AdjustForRightToLeft(NativeMethods.RECT rc, HandleRef handleRef)
		{
			if ((SafeNativeMethods.GetWindowStyle(handleRef, true) & 4194304) == 4194304)
			{
				NativeMethods.RECT rect = default(NativeMethods.RECT);
				SafeNativeMethods.GetClientRect(handleRef, ref rect);
				int num = rc.right - rc.left;
				rc.right = rect.right - rc.left;
				rc.left = rc.right - num;
			}
			return rc;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00088323 File Offset: 0x00086923
		internal static NativeMethods.POINT FromPoint(Point point)
		{
			return new NativeMethods.POINT(DoubleUtil.DoubleToInt(point.X), DoubleUtil.DoubleToInt(point.Y));
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00088342 File Offset: 0x00086942
		internal static Point ToPoint(NativeMethods.POINT pt)
		{
			return new Point((double)pt.x, (double)pt.y);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00088358 File Offset: 0x00086958
		internal static NativeMethods.RECT FromRect(Rect rect)
		{
			return new NativeMethods.RECT
			{
				top = DoubleUtil.DoubleToInt(rect.Y),
				left = DoubleUtil.DoubleToInt(rect.X),
				bottom = DoubleUtil.DoubleToInt(rect.Bottom),
				right = DoubleUtil.DoubleToInt(rect.Right)
			};
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000883BC File Offset: 0x000869BC
		internal static Rect ToRect(NativeMethods.RECT rc)
		{
			return new Rect
			{
				X = (double)rc.left,
				Y = (double)rc.top,
				Width = (double)(rc.right - rc.left),
				Height = (double)(rc.bottom - rc.top)
			};
		}
	}
}
