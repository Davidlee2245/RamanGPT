using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x02000302 RID: 770
	internal static class WpfUtils
	{
		// Token: 0x06001AA6 RID: 6822 RVA: 0x0006865C File Offset: 0x0006685C
		public static void ScrollSelectedItemIntoView(ListBox lb, bool center)
		{
			object item = lb.SelectedItem;
			if (item == null)
			{
				return;
			}
			lb.ScrollIntoView(item);
			ListBoxItem lbItem = lb.ItemContainerGenerator.ContainerFromItem(item) as ListBoxItem;
			if (lbItem == null)
			{
				return;
			}
			lbItem.Focus();
			if (!center)
			{
				return;
			}
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(lb);
			if (scrollViewer != null)
			{
				int index = lb.Items.IndexOf(item);
				int itemsPerPage = (int)Math.Max(1.0, Math.Floor(scrollViewer.ViewportHeight));
				scrollViewer.ScrollToVerticalOffset((double)Math.Max(0, index - itemsPerPage / 2));
			}
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000686E4 File Offset: 0x000668E4
		private static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
		{
			int childrenCount = VisualTreeHelper.GetChildrenCount(obj);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(obj, i);
				T res = child as T;
				if (res != null)
				{
					return res;
				}
				T res2 = WpfUtils.FindVisualChild<T>(child);
				if (res2 != null)
				{
					return res2;
				}
			}
			return default(T);
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x00068740 File Offset: 0x00066940
		public static ScrollViewer TryGetScrollViewer(ListBox lb)
		{
			return WpfUtils.FindVisualChild<ScrollViewer>(lb);
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00068748 File Offset: 0x00066948
		public static int GetItemsPerPage(ListBox lb, int defaultValue)
		{
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(lb);
			if (scrollViewer == null)
			{
				return defaultValue;
			}
			return (int)Math.Max(1.0, Math.Floor(scrollViewer.ViewportHeight));
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x0006877C File Offset: 0x0006697C
		public static void Scroll(ListBox lb, int lines)
		{
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(lb);
			if (scrollViewer == null)
			{
				return;
			}
			if (lines > 0)
			{
				while (lines-- > 0)
				{
					scrollViewer.LineUp();
				}
				return;
			}
			while (lines++ < 0)
			{
				scrollViewer.LineDown();
			}
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000687BC File Offset: 0x000669BC
		public static void ScrollToTop(ListBox lb)
		{
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(lb);
			if (scrollViewer == null)
			{
				return;
			}
			scrollViewer.ScrollToTop();
			if (lb.Items.Count != 0)
			{
				lb.SelectedItem = lb.Items[0];
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000687FC File Offset: 0x000669FC
		public static void ScrollToBottom(ListBox lb)
		{
			ScrollViewer scrollViewer = WpfUtils.TryGetScrollViewer(lb);
			if (scrollViewer == null)
			{
				return;
			}
			scrollViewer.ScrollToBottom();
			if (lb.Items.Count != 0)
			{
				lb.SelectedItem = lb.Items[lb.Items.Count - 1];
			}
		}
	}
}
