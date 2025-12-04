using System;
using System.ComponentModel;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MS.Internal.KnownBoxes;

namespace System.Windows.Input
{
	// Token: 0x020003C8 RID: 968
	public static class FocusManager
	{
		// Token: 0x060027C5 RID: 10181 RVA: 0x0010DE21 File Offset: 0x0010C421
		public static void AddGotFocusHandler(DependencyObject element, RoutedEventHandler handler)
		{
			UIElement.AddHandler(element, FocusManager.GotFocusEvent, handler);
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0010DE2F File Offset: 0x0010C42F
		public static void RemoveGotFocusHandler(DependencyObject element, RoutedEventHandler handler)
		{
			UIElement.RemoveHandler(element, FocusManager.GotFocusEvent, handler);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0010DE3D File Offset: 0x0010C43D
		public static void AddLostFocusHandler(DependencyObject element, RoutedEventHandler handler)
		{
			UIElement.AddHandler(element, FocusManager.LostFocusEvent, handler);
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0010DE4B File Offset: 0x0010C44B
		public static void RemoveLostFocusHandler(DependencyObject element, RoutedEventHandler handler)
		{
			UIElement.RemoveHandler(element, FocusManager.LostFocusEvent, handler);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x0010DE59 File Offset: 0x0010C459
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public static IInputElement GetFocusedElement(DependencyObject element)
		{
			return FocusManager.GetFocusedElement(element, false);
		}

		// Token: 0x060027CA RID: 10186 RVA: 0x0010DE64 File Offset: 0x0010C464
		internal static IInputElement GetFocusedElement(DependencyObject element, bool validate)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			DependencyObject dependencyObject = (DependencyObject)element.GetValue(FocusManager.FocusedElementProperty);
			if (validate && dependencyObject != null && PresentationSource.CriticalFromVisual(element) != PresentationSource.CriticalFromVisual(dependencyObject))
			{
				FocusManager.SetFocusedElement(element, null);
				dependencyObject = null;
			}
			return (IInputElement)dependencyObject;
		}

		// Token: 0x060027CB RID: 10187 RVA: 0x0010DEB5 File Offset: 0x0010C4B5
		public static void SetFocusedElement(DependencyObject element, IInputElement value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(FocusManager.FocusedElementProperty, value);
		}

		// Token: 0x060027CC RID: 10188 RVA: 0x0010DED1 File Offset: 0x0010C4D1
		public static void SetIsFocusScope(DependencyObject element, bool value)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			element.SetValue(FocusManager.IsFocusScopeProperty, value);
		}

		// Token: 0x060027CD RID: 10189 RVA: 0x0010DEED File Offset: 0x0010C4ED
		public static bool GetIsFocusScope(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return (bool)element.GetValue(FocusManager.IsFocusScopeProperty);
		}

		// Token: 0x060027CE RID: 10190 RVA: 0x0010DF0D File Offset: 0x0010C50D
		public static DependencyObject GetFocusScope(DependencyObject element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return FocusManager._GetFocusScope(element);
		}

		// Token: 0x060027CF RID: 10191 RVA: 0x0010DF24 File Offset: 0x0010C524
		private static void OnFocusedElementChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			IInputElement element = (IInputElement)e.NewValue;
			DependencyObject dependencyObject = (DependencyObject)e.OldValue;
			DependencyObject dependencyObject2 = (DependencyObject)e.NewValue;
			if (dependencyObject != null)
			{
				dependencyObject.ClearValue(UIElement.IsFocusedPropertyKey);
			}
			if (dependencyObject2 != null)
			{
				DependencyObject dependencyObject3 = Keyboard.FocusedElement as DependencyObject;
				dependencyObject2.SetValue(UIElement.IsFocusedPropertyKey, BooleanBoxes.TrueBox);
				DependencyObject dependencyObject4 = Keyboard.FocusedElement as DependencyObject;
				if (dependencyObject3 == dependencyObject4 && dependencyObject2 != dependencyObject4 && (dependencyObject4 == null || FocusManager.GetRoot(dependencyObject2) == FocusManager.GetRoot(dependencyObject4)))
				{
					Keyboard.Focus(element);
				}
			}
		}

		// Token: 0x060027D0 RID: 10192 RVA: 0x0010DFB0 File Offset: 0x0010C5B0
		private static DependencyObject GetRoot(DependencyObject element)
		{
			if (element == null)
			{
				return null;
			}
			DependencyObject result = null;
			DependencyObject dependencyObject = element;
			ContentElement contentElement = element as ContentElement;
			if (contentElement != null)
			{
				dependencyObject = contentElement.GetUIParent();
			}
			while (dependencyObject != null)
			{
				result = dependencyObject;
				dependencyObject = VisualTreeHelper.GetParent(dependencyObject);
			}
			return result;
		}

		// Token: 0x060027D1 RID: 10193 RVA: 0x0010DFE8 File Offset: 0x0010C5E8
		private static DependencyObject _GetFocusScope(DependencyObject d)
		{
			if (d == null)
			{
				return null;
			}
			if ((bool)d.GetValue(FocusManager.IsFocusScopeProperty))
			{
				return d;
			}
			UIElement uielement = d as UIElement;
			if (uielement != null)
			{
				DependencyObject uiparentCore = uielement.GetUIParentCore();
				if (uiparentCore != null)
				{
					return FocusManager.GetFocusScope(uiparentCore);
				}
			}
			else
			{
				ContentElement contentElement = d as ContentElement;
				if (contentElement != null)
				{
					DependencyObject uiparent = contentElement.GetUIParent(true);
					if (uiparent != null)
					{
						return FocusManager._GetFocusScope(uiparent);
					}
				}
				else
				{
					UIElement3D uielement3D = d as UIElement3D;
					if (uielement3D != null)
					{
						DependencyObject uiparentCore2 = uielement3D.GetUIParentCore();
						if (uiparentCore2 != null)
						{
							return FocusManager.GetFocusScope(uiparentCore2);
						}
					}
				}
			}
			if (d is Visual || d is Visual3D)
			{
				DependencyObject parent = VisualTreeHelper.GetParent(d);
				if (parent != null)
				{
					return FocusManager._GetFocusScope(parent);
				}
			}
			return d;
		}

		// Token: 0x04001C73 RID: 7283
		public static readonly RoutedEvent GotFocusEvent = EventManager.RegisterRoutedEvent("GotFocus", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(FocusManager));

		// Token: 0x04001C74 RID: 7284
		public static readonly RoutedEvent LostFocusEvent = EventManager.RegisterRoutedEvent("LostFocus", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(FocusManager));

		// Token: 0x04001C75 RID: 7285
		public static readonly DependencyProperty FocusedElementProperty = DependencyProperty.RegisterAttached("FocusedElement", typeof(IInputElement), typeof(FocusManager), new PropertyMetadata(new PropertyChangedCallback(FocusManager.OnFocusedElementChanged)));

		// Token: 0x04001C76 RID: 7286
		public static readonly DependencyProperty IsFocusScopeProperty = DependencyProperty.RegisterAttached("IsFocusScope", typeof(bool), typeof(FocusManager), new PropertyMetadata(BooleanBoxes.FalseBox));

		// Token: 0x04001C77 RID: 7287
		private static readonly UncommonField<bool> IsFocusedElementSet = new UncommonField<bool>();

		// Token: 0x04001C78 RID: 7288
		private static readonly UncommonField<WeakReference> FocusedElementWeakCacheField = new UncommonField<WeakReference>();

		// Token: 0x04001C79 RID: 7289
		private static readonly UncommonField<bool> IsFocusedElementCacheValid = new UncommonField<bool>();

		// Token: 0x04001C7A RID: 7290
		private static readonly UncommonField<WeakReference> FocusedElementCache = new UncommonField<WeakReference>();
	}
}
