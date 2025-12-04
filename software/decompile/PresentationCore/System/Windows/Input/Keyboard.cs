using System;

namespace System.Windows.Input
{
	// Token: 0x020000F6 RID: 246
	public static class Keyboard
	{
		// Token: 0x06000B76 RID: 2934 RVA: 0x0009EEA3 File Offset: 0x0009D4A3
		public static void AddPreviewKeyDownHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.PreviewKeyDownEvent, handler);
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0009EEB1 File Offset: 0x0009D4B1
		public static void RemovePreviewKeyDownHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.PreviewKeyDownEvent, handler);
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0009EEBF File Offset: 0x0009D4BF
		public static void AddKeyDownHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.KeyDownEvent, handler);
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0009EECD File Offset: 0x0009D4CD
		public static void RemoveKeyDownHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.KeyDownEvent, handler);
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0009EEDB File Offset: 0x0009D4DB
		public static void AddPreviewKeyUpHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.PreviewKeyUpEvent, handler);
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0009EEE9 File Offset: 0x0009D4E9
		public static void RemovePreviewKeyUpHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.PreviewKeyUpEvent, handler);
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0009EEF7 File Offset: 0x0009D4F7
		public static void AddKeyUpHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.KeyUpEvent, handler);
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0009EF05 File Offset: 0x0009D505
		public static void RemoveKeyUpHandler(DependencyObject element, KeyEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.KeyUpEvent, handler);
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0009EF13 File Offset: 0x0009D513
		public static void AddPreviewGotKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.PreviewGotKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0009EF21 File Offset: 0x0009D521
		public static void RemovePreviewGotKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.PreviewGotKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0009EF2F File Offset: 0x0009D52F
		public static void AddPreviewKeyboardInputProviderAcquireFocusHandler(DependencyObject element, KeyboardInputProviderAcquireFocusEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.PreviewKeyboardInputProviderAcquireFocusEvent, handler);
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x0009EF3D File Offset: 0x0009D53D
		public static void RemovePreviewKeyboardInputProviderAcquireFocusHandler(DependencyObject element, KeyboardInputProviderAcquireFocusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.PreviewKeyboardInputProviderAcquireFocusEvent, handler);
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0009EF4B File Offset: 0x0009D54B
		public static void AddKeyboardInputProviderAcquireFocusHandler(DependencyObject element, KeyboardInputProviderAcquireFocusEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.KeyboardInputProviderAcquireFocusEvent, handler);
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0009EF59 File Offset: 0x0009D559
		public static void RemoveKeyboardInputProviderAcquireFocusHandler(DependencyObject element, KeyboardInputProviderAcquireFocusEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.KeyboardInputProviderAcquireFocusEvent, handler);
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x0009EF67 File Offset: 0x0009D567
		public static void AddGotKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.GotKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x0009EF75 File Offset: 0x0009D575
		public static void RemoveGotKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.GotKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x0009EF83 File Offset: 0x0009D583
		public static void AddPreviewLostKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.PreviewLostKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0009EF91 File Offset: 0x0009D591
		public static void RemovePreviewLostKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.PreviewLostKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x0009EF9F File Offset: 0x0009D59F
		public static void AddLostKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.AddHandler(element, Keyboard.LostKeyboardFocusEvent, handler);
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0009EFAD File Offset: 0x0009D5AD
		public static void RemoveLostKeyboardFocusHandler(DependencyObject element, KeyboardFocusChangedEventHandler handler)
		{
			UIElement.RemoveHandler(element, Keyboard.LostKeyboardFocusEvent, handler);
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0009EFBB File Offset: 0x0009D5BB
		public static IInputElement FocusedElement
		{
			get
			{
				return Keyboard.PrimaryDevice.FocusedElement;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x0009EFC7 File Offset: 0x0009D5C7
		public static void ClearFocus()
		{
			Keyboard.PrimaryDevice.ClearFocus();
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0009EFD3 File Offset: 0x0009D5D3
		public static IInputElement Focus(IInputElement element)
		{
			return Keyboard.PrimaryDevice.Focus(element);
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0009EFE0 File Offset: 0x0009D5E0
		// (set) Token: 0x06000B8E RID: 2958 RVA: 0x0009EFEC File Offset: 0x0009D5EC
		public static RestoreFocusMode DefaultRestoreFocusMode
		{
			get
			{
				return Keyboard.PrimaryDevice.DefaultRestoreFocusMode;
			}
			set
			{
				Keyboard.PrimaryDevice.DefaultRestoreFocusMode = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0009EFF9 File Offset: 0x0009D5F9
		public static ModifierKeys Modifiers
		{
			get
			{
				return Keyboard.PrimaryDevice.Modifiers;
			}
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x0009F005 File Offset: 0x0009D605
		public static bool IsKeyDown(Key key)
		{
			return Keyboard.PrimaryDevice.IsKeyDown(key);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x0009F012 File Offset: 0x0009D612
		public static bool IsKeyUp(Key key)
		{
			return Keyboard.PrimaryDevice.IsKeyUp(key);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x0009F01F File Offset: 0x0009D61F
		public static bool IsKeyToggled(Key key)
		{
			return Keyboard.PrimaryDevice.IsKeyToggled(key);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x0009F02C File Offset: 0x0009D62C
		public static KeyStates GetKeyStates(Key key)
		{
			return Keyboard.PrimaryDevice.GetKeyStates(key);
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0009F039 File Offset: 0x0009D639
		public static KeyboardDevice PrimaryDevice
		{
			get
			{
				return InputManager.UnsecureCurrent.PrimaryKeyboardDevice;
			}
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x0009F045 File Offset: 0x0009D645
		internal static bool IsValidKey(Key key)
		{
			return key >= Key.None && key <= Key.OemClear;
		}

		// Token: 0x06000B96 RID: 2966 RVA: 0x0009F058 File Offset: 0x0009D658
		internal static bool IsFocusable(DependencyObject element)
		{
			if (element == null)
			{
				return false;
			}
			UIElement uielement = element as UIElement;
			if (uielement != null && !uielement.IsVisible)
			{
				return false;
			}
			if (!(bool)element.GetValue(UIElement.IsEnabledProperty))
			{
				return false;
			}
			bool flag = false;
			BaseValueSourceInternal valueSource = element.GetValueSource(UIElement.FocusableProperty, null, out flag);
			bool flag2 = (bool)element.GetValue(UIElement.FocusableProperty);
			if (!flag2 && valueSource == BaseValueSourceInternal.Default && !flag)
			{
				if (FocusManager.GetIsFocusScope(element))
				{
					return true;
				}
				if (uielement != null && uielement.InternalVisualParent == null && PresentationSource.CriticalFromVisual(uielement) != null)
				{
					return true;
				}
			}
			return flag2;
		}

		// Token: 0x04000721 RID: 1825
		public static readonly RoutedEvent PreviewKeyDownEvent = EventManager.RegisterRoutedEvent("PreviewKeyDown", RoutingStrategy.Tunnel, typeof(KeyEventHandler), typeof(Keyboard));

		// Token: 0x04000722 RID: 1826
		public static readonly RoutedEvent KeyDownEvent = EventManager.RegisterRoutedEvent("KeyDown", RoutingStrategy.Bubble, typeof(KeyEventHandler), typeof(Keyboard));

		// Token: 0x04000723 RID: 1827
		public static readonly RoutedEvent PreviewKeyUpEvent = EventManager.RegisterRoutedEvent("PreviewKeyUp", RoutingStrategy.Tunnel, typeof(KeyEventHandler), typeof(Keyboard));

		// Token: 0x04000724 RID: 1828
		public static readonly RoutedEvent KeyUpEvent = EventManager.RegisterRoutedEvent("KeyUp", RoutingStrategy.Bubble, typeof(KeyEventHandler), typeof(Keyboard));

		// Token: 0x04000725 RID: 1829
		public static readonly RoutedEvent PreviewGotKeyboardFocusEvent = EventManager.RegisterRoutedEvent("PreviewGotKeyboardFocus", RoutingStrategy.Tunnel, typeof(KeyboardFocusChangedEventHandler), typeof(Keyboard));

		// Token: 0x04000726 RID: 1830
		public static readonly RoutedEvent PreviewKeyboardInputProviderAcquireFocusEvent = EventManager.RegisterRoutedEvent("PreviewKeyboardInputProviderAcquireFocus", RoutingStrategy.Tunnel, typeof(KeyboardInputProviderAcquireFocusEventHandler), typeof(Keyboard));

		// Token: 0x04000727 RID: 1831
		public static readonly RoutedEvent KeyboardInputProviderAcquireFocusEvent = EventManager.RegisterRoutedEvent("KeyboardInputProviderAcquireFocus", RoutingStrategy.Bubble, typeof(KeyboardInputProviderAcquireFocusEventHandler), typeof(Keyboard));

		// Token: 0x04000728 RID: 1832
		public static readonly RoutedEvent GotKeyboardFocusEvent = EventManager.RegisterRoutedEvent("GotKeyboardFocus", RoutingStrategy.Bubble, typeof(KeyboardFocusChangedEventHandler), typeof(Keyboard));

		// Token: 0x04000729 RID: 1833
		public static readonly RoutedEvent PreviewLostKeyboardFocusEvent = EventManager.RegisterRoutedEvent("PreviewLostKeyboardFocus", RoutingStrategy.Tunnel, typeof(KeyboardFocusChangedEventHandler), typeof(Keyboard));

		// Token: 0x0400072A RID: 1834
		public static readonly RoutedEvent LostKeyboardFocusEvent = EventManager.RegisterRoutedEvent("LostKeyboardFocus", RoutingStrategy.Bubble, typeof(KeyboardFocusChangedEventHandler), typeof(Keyboard));
	}
}
