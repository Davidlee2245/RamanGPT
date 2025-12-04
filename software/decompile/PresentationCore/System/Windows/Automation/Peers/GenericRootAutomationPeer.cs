using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using MS.Win32;

namespace System.Windows.Automation.Peers
{
	// Token: 0x02000419 RID: 1049
	public class GenericRootAutomationPeer : UIElementAutomationPeer
	{
		// Token: 0x06002C9C RID: 11420 RVA: 0x001211B4 File Offset: 0x0011F7B4
		public GenericRootAutomationPeer(UIElement owner) : base(owner)
		{
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x001211BD File Offset: 0x0011F7BD
		protected override string GetClassNameCore()
		{
			return "Pane";
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x001211C4 File Offset: 0x0011F7C4
		protected override AutomationControlType GetAutomationControlTypeCore()
		{
			return AutomationControlType.Pane;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x001211C8 File Offset: 0x0011F7C8
		protected override string GetNameCore()
		{
			string text = base.GetNameCore();
			if (text == string.Empty)
			{
				IntPtr hwnd = base.Hwnd;
				if (hwnd != IntPtr.Zero)
				{
					try
					{
						StringBuilder stringBuilder = new StringBuilder(512);
						UnsafeNativeMethods.GetWindowText(new HandleRef(null, hwnd), stringBuilder, stringBuilder.Capacity);
						text = stringBuilder.ToString();
					}
					catch (Win32Exception)
					{
					}
					if (text == null)
					{
						text = string.Empty;
					}
				}
			}
			return text;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x00121244 File Offset: 0x0011F844
		protected override Rect GetBoundingRectangleCore()
		{
			Rect result = new Rect(0.0, 0.0, 0.0, 0.0);
			IntPtr hwnd = base.Hwnd;
			if (hwnd != IntPtr.Zero)
			{
				NativeMethods.RECT rect = new NativeMethods.RECT(0, 0, 0, 0);
				try
				{
					SafeNativeMethods.GetWindowRect(new HandleRef(null, hwnd), ref rect);
				}
				catch (Win32Exception)
				{
				}
				result = new Rect((double)rect.left, (double)rect.top, (double)(rect.right - rect.left), (double)(rect.bottom - rect.top));
			}
			return result;
		}
	}
}
