using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Interop;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x0200046B RID: 1131
	public sealed class AccessKeyManager
	{
		// Token: 0x06002FCC RID: 12236 RVA: 0x0012BA70 File Offset: 0x0012A070
		public static void Register(string key, IInputElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			key = AccessKeyManager.NormalizeKey(key);
			AccessKeyManager accessKeyManager = AccessKeyManager.Current;
			Hashtable keyToElements = accessKeyManager._keyToElements;
			lock (keyToElements)
			{
				ArrayList arrayList = (ArrayList)accessKeyManager._keyToElements[key];
				if (arrayList == null)
				{
					arrayList = new ArrayList(1);
					accessKeyManager._keyToElements[key] = arrayList;
				}
				else
				{
					AccessKeyManager.PurgeDead(arrayList, null);
				}
				arrayList.Add(new WeakReference(element));
			}
		}

		// Token: 0x06002FCD RID: 12237 RVA: 0x0012BB08 File Offset: 0x0012A108
		public static void Unregister(string key, IInputElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			key = AccessKeyManager.NormalizeKey(key);
			AccessKeyManager accessKeyManager = AccessKeyManager.Current;
			Hashtable keyToElements = accessKeyManager._keyToElements;
			lock (keyToElements)
			{
				ArrayList arrayList = (ArrayList)accessKeyManager._keyToElements[key];
				if (arrayList != null)
				{
					AccessKeyManager.PurgeDead(arrayList, element);
					if (arrayList.Count == 0)
					{
						accessKeyManager._keyToElements.Remove(key);
					}
				}
			}
		}

		// Token: 0x06002FCE RID: 12238 RVA: 0x0012BB90 File Offset: 0x0012A190
		public static bool IsKeyRegistered(object scope, string key)
		{
			key = AccessKeyManager.NormalizeKey(key);
			List<IInputElement> targetsForScope = AccessKeyManager.Current.GetTargetsForScope(scope, key, null, AccessKeyManager.AccessKeyInformation.Empty);
			return targetsForScope != null && targetsForScope.Count > 0;
		}

		// Token: 0x06002FCF RID: 12239 RVA: 0x0012BBC6 File Offset: 0x0012A1C6
		public static bool ProcessKey(object scope, string key, bool isMultiple)
		{
			key = AccessKeyManager.NormalizeKey(key);
			return AccessKeyManager.Current.ProcessKeyForScope(scope, key, isMultiple, false) == AccessKeyManager.ProcessKeyResult.MoreMatches;
		}

		// Token: 0x06002FD0 RID: 12240 RVA: 0x0012BBE4 File Offset: 0x0012A1E4
		private static string NormalizeKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			string nextTextElement = StringInfo.GetNextTextElement(key);
			if (key != nextTextElement)
			{
				throw new ArgumentException(SR.Get("AccessKeyManager_NotAUnicodeCharacter", new object[]
				{
					"key"
				}));
			}
			return nextTextElement.ToUpperInvariant();
		}

		// Token: 0x06002FD1 RID: 12241 RVA: 0x0012BC33 File Offset: 0x0012A233
		public static void AddAccessKeyPressedHandler(DependencyObject element, AccessKeyPressedEventHandler handler)
		{
			UIElement.AddHandler(element, AccessKeyManager.AccessKeyPressedEvent, handler);
		}

		// Token: 0x06002FD2 RID: 12242 RVA: 0x0012BC41 File Offset: 0x0012A241
		public static void RemoveAccessKeyPressedHandler(DependencyObject element, AccessKeyPressedEventHandler handler)
		{
			UIElement.RemoveHandler(element, AccessKeyManager.AccessKeyPressedEvent, handler);
		}

		// Token: 0x06002FD3 RID: 12243 RVA: 0x0012BC4F File Offset: 0x0012A24F
		private AccessKeyManager()
		{
			InputManager.Current.PostProcessInput += this.PostProcessInput;
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06002FD4 RID: 12244 RVA: 0x0012BC7A File Offset: 0x0012A27A
		private static AccessKeyManager Current
		{
			get
			{
				if (AccessKeyManager._accessKeyManager == null)
				{
					AccessKeyManager._accessKeyManager = new AccessKeyManager();
				}
				return AccessKeyManager._accessKeyManager;
			}
		}

		// Token: 0x06002FD5 RID: 12245 RVA: 0x0012BC94 File Offset: 0x0012A294
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.Handled)
			{
				return;
			}
			if (e.StagingItem.Input.RoutedEvent == Keyboard.KeyDownEvent)
			{
				this.OnKeyDown((KeyEventArgs)e.StagingItem.Input);
				return;
			}
			if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.TextInputEvent)
			{
				this.OnText((TextCompositionEventArgs)e.StagingItem.Input);
			}
		}

		// Token: 0x06002FD6 RID: 12246 RVA: 0x0012BD10 File Offset: 0x0012A310
		private AccessKeyManager.ProcessKeyResult ProcessKeyForSender(object sender, string key, bool existsElsewhere, bool userInitiated)
		{
			key = key.ToUpperInvariant();
			IInputElement sender2 = sender as IInputElement;
			List<IInputElement> targetsForSender = this.GetTargetsForSender(sender2, key);
			return this.ProcessKey(targetsForSender, key, existsElsewhere, userInitiated);
		}

		// Token: 0x06002FD7 RID: 12247 RVA: 0x0012BD40 File Offset: 0x0012A340
		private AccessKeyManager.ProcessKeyResult ProcessKeyForScope(object scope, string key, bool existsElsewhere, bool userInitiated)
		{
			List<IInputElement> targetsForScope = this.GetTargetsForScope(scope, key, null, AccessKeyManager.AccessKeyInformation.Empty);
			return this.ProcessKey(targetsForScope, key, existsElsewhere, userInitiated);
		}

		// Token: 0x06002FD8 RID: 12248 RVA: 0x0012BD68 File Offset: 0x0012A368
		private AccessKeyManager.ProcessKeyResult ProcessKey(List<IInputElement> targets, string key, bool existsElsewhere, bool userInitiated)
		{
			if (targets != null)
			{
				bool flag = true;
				UIElement uielement = null;
				bool flag2 = false;
				int num = 0;
				for (int i = 0; i < targets.Count; i++)
				{
					UIElement uielement2 = targets[i] as UIElement;
					if (uielement2.IsEnabled)
					{
						if (uielement == null)
						{
							uielement = uielement2;
							num = i;
						}
						else
						{
							if (flag2)
							{
								uielement = uielement2;
								num = i;
							}
							flag = false;
						}
						flag2 = uielement2.HasEffectiveKeyboardFocus;
					}
				}
				if (uielement != null)
				{
					AccessKeyEventArgs accessKeyEventArgs = new AccessKeyEventArgs(key, !flag || existsElsewhere, userInitiated);
					try
					{
						uielement.InvokeAccessKey(accessKeyEventArgs);
					}
					finally
					{
						accessKeyEventArgs.ClearUserInitiated();
					}
					if (num != targets.Count - 1)
					{
						return AccessKeyManager.ProcessKeyResult.MoreMatches;
					}
					return AccessKeyManager.ProcessKeyResult.LastMatch;
				}
			}
			return AccessKeyManager.ProcessKeyResult.NoMatch;
		}

		// Token: 0x06002FD9 RID: 12249 RVA: 0x0012BE14 File Offset: 0x0012A414
		private void OnText(TextCompositionEventArgs e)
		{
			string text = e.Text;
			if (text == null || text.Length == 0)
			{
				text = e.SystemText;
			}
			if (text != null && text.Length > 0 && this.ProcessKeyForSender(e.OriginalSource, text, false, e.UserInitiated) != AccessKeyManager.ProcessKeyResult.NoMatch)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06002FDA RID: 12250 RVA: 0x0012BE64 File Offset: 0x0012A464
		private void OnKeyDown(KeyEventArgs e)
		{
			KeyboardDevice keyboardDevice = (KeyboardDevice)e.Device;
			string text = null;
			Key realKey = e.RealKey;
			if (realKey != Key.Return)
			{
				if (realKey == Key.Escape)
				{
					text = "\u001b";
				}
			}
			else
			{
				text = "\r";
			}
			if (text != null && this.ProcessKeyForSender(e.OriginalSource, text, false, e.UserInitiated) != AccessKeyManager.ProcessKeyResult.NoMatch)
			{
				e.Handled = true;
			}
		}

		// Token: 0x06002FDB RID: 12251 RVA: 0x0012BEC0 File Offset: 0x0012A4C0
		private List<IInputElement> GetTargetsForSender(IInputElement sender, string key)
		{
			AccessKeyManager.AccessKeyInformation infoForElement = this.GetInfoForElement(sender, key);
			return this.GetTargetsForScope(infoForElement.Scope, key, sender, infoForElement);
		}

		// Token: 0x06002FDC RID: 12252 RVA: 0x0012BEE8 File Offset: 0x0012A4E8
		private List<IInputElement> GetTargetsForScope(object scope, string key, IInputElement sender, AccessKeyManager.AccessKeyInformation senderInfo)
		{
			if (scope == null)
			{
				scope = this.CriticalGetActiveSource();
				if (scope == null)
				{
					return null;
				}
			}
			if (CoreCompatibilityPreferences.GetIsAltKeyRequiredInAccessKeyDefaultScope() && scope is PresentationSource && (Keyboard.Modifiers & ModifierKeys.Alt) != ModifierKeys.Alt)
			{
				return null;
			}
			Hashtable keyToElements = this._keyToElements;
			List<IInputElement> list;
			lock (keyToElements)
			{
				list = AccessKeyManager.CopyAndPurgeDead(this._keyToElements[key] as ArrayList);
			}
			if (list == null)
			{
				return null;
			}
			List<IInputElement> list2 = new List<IInputElement>(1);
			for (int i = 0; i < list.Count; i++)
			{
				IInputElement inputElement = list[i];
				if (inputElement != sender)
				{
					if (this.IsTargetable(inputElement))
					{
						AccessKeyManager.AccessKeyInformation infoForElement = this.GetInfoForElement(inputElement, key);
						if (infoForElement.target != null && scope == infoForElement.Scope)
						{
							list2.Add(infoForElement.target);
						}
					}
				}
				else if (senderInfo.target != null)
				{
					list2.Add(senderInfo.target);
				}
			}
			return list2;
		}

		// Token: 0x06002FDD RID: 12253 RVA: 0x0012BFE4 File Offset: 0x0012A5E4
		private AccessKeyManager.AccessKeyInformation GetInfoForElement(IInputElement element, string key)
		{
			AccessKeyManager.AccessKeyInformation result = default(AccessKeyManager.AccessKeyInformation);
			if (element != null)
			{
				AccessKeyPressedEventArgs accessKeyPressedEventArgs = new AccessKeyPressedEventArgs(key);
				element.RaiseEvent(accessKeyPressedEventArgs);
				result.Scope = accessKeyPressedEventArgs.Scope;
				result.target = accessKeyPressedEventArgs.Target;
				if (result.Scope == null)
				{
					result.Scope = this.GetSourceForElement(element);
				}
			}
			else
			{
				result.Scope = this.CriticalGetActiveSource();
			}
			return result;
		}

		// Token: 0x06002FDE RID: 12254 RVA: 0x0012C04C File Offset: 0x0012A64C
		private PresentationSource GetSourceForElement(IInputElement element)
		{
			PresentationSource result = null;
			DependencyObject dependencyObject = element as DependencyObject;
			if (dependencyObject != null)
			{
				DependencyObject containingVisual = InputElement.GetContainingVisual(dependencyObject);
				if (containingVisual != null)
				{
					result = PresentationSource.CriticalFromVisual(containingVisual);
				}
			}
			return result;
		}

		// Token: 0x06002FDF RID: 12255 RVA: 0x0012C078 File Offset: 0x0012A678
		private PresentationSource GetActiveSource()
		{
			IntPtr activeWindow = UnsafeNativeMethods.GetActiveWindow();
			if (activeWindow != IntPtr.Zero)
			{
				return HwndSource.FromHwnd(activeWindow);
			}
			return null;
		}

		// Token: 0x06002FE0 RID: 12256 RVA: 0x0012C0A0 File Offset: 0x0012A6A0
		private PresentationSource CriticalGetActiveSource()
		{
			IntPtr activeWindow = UnsafeNativeMethods.GetActiveWindow();
			if (activeWindow != IntPtr.Zero)
			{
				return HwndSource.CriticalFromHwnd(activeWindow);
			}
			return null;
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x0012C0C8 File Offset: 0x0012A6C8
		private bool IsTargetable(IInputElement element)
		{
			DependencyObject containingUIElement = InputElement.GetContainingUIElement((DependencyObject)element);
			return containingUIElement != null && AccessKeyManager.IsVisible(containingUIElement) && AccessKeyManager.IsEnabled(containingUIElement);
		}

		// Token: 0x06002FE2 RID: 12258 RVA: 0x0012C0F8 File Offset: 0x0012A6F8
		private static bool IsVisible(DependencyObject element)
		{
			while (element != null)
			{
				UIElement uielement = element as UIElement;
				UIElement3D uielement3D = element as UIElement3D;
				Visibility visibility;
				if (uielement != null)
				{
					visibility = uielement.Visibility;
				}
				else
				{
					visibility = uielement3D.Visibility;
				}
				if (visibility != Visibility.Visible)
				{
					return false;
				}
				element = UIElementHelper.GetUIParent(element);
			}
			return true;
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x0012C139 File Offset: 0x0012A739
		private static bool IsEnabled(DependencyObject element)
		{
			return (bool)element.GetValue(UIElement.IsEnabledProperty);
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x0012C14C File Offset: 0x0012A74C
		private static void PurgeDead(ArrayList elements, object elementToRemove)
		{
			int i = 0;
			while (i < elements.Count)
			{
				object target = ((WeakReference)elements[i]).Target;
				if (target == null || target == elementToRemove)
				{
					elements.RemoveAt(i);
				}
				else
				{
					i++;
				}
			}
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x0012C18C File Offset: 0x0012A78C
		private static List<IInputElement> CopyAndPurgeDead(ArrayList elements)
		{
			if (elements == null)
			{
				return null;
			}
			List<IInputElement> list = new List<IInputElement>(elements.Count);
			int i = 0;
			while (i < elements.Count)
			{
				object target = ((WeakReference)elements[i]).Target;
				if (target == null)
				{
					elements.RemoveAt(i);
				}
				else
				{
					list.Add((IInputElement)target);
					i++;
				}
			}
			return list;
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x0012C1E6 File Offset: 0x0012A7E6
		internal static string InternalGetAccessKeyCharacter(DependencyObject d)
		{
			return AccessKeyManager.Current.GetAccessKeyCharacter(d);
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x0012C1F4 File Offset: 0x0012A7F4
		private string GetAccessKeyCharacter(DependencyObject d)
		{
			WeakReference weakReference = (WeakReference)d.GetValue(AccessKeyManager.AccessKeyElementProperty);
			IInputElement inputElement = (weakReference != null) ? ((IInputElement)weakReference.Target) : null;
			if (inputElement != null)
			{
				AccessKeyPressedEventArgs accessKeyPressedEventArgs = new AccessKeyPressedEventArgs();
				inputElement.RaiseEvent(accessKeyPressedEventArgs);
				if (accessKeyPressedEventArgs.Target == d)
				{
					foreach (object obj in AccessKeyManager.Current._keyToElements)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
						ArrayList arrayList = (ArrayList)dictionaryEntry.Value;
						for (int i = 0; i < arrayList.Count; i++)
						{
							if (((WeakReference)arrayList[i]).Target == inputElement)
							{
								return (string)dictionaryEntry.Key;
							}
						}
					}
				}
			}
			d.ClearValue(AccessKeyManager.AccessKeyElementProperty);
			foreach (object obj2 in AccessKeyManager.Current._keyToElements)
			{
				DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj2;
				ArrayList arrayList2 = (ArrayList)dictionaryEntry2.Value;
				for (int j = 0; j < arrayList2.Count; j++)
				{
					WeakReference weakReference2 = (WeakReference)arrayList2[j];
					IInputElement inputElement2 = (IInputElement)weakReference2.Target;
					if (inputElement2 != null)
					{
						AccessKeyPressedEventArgs accessKeyPressedEventArgs2 = new AccessKeyPressedEventArgs();
						inputElement2.RaiseEvent(accessKeyPressedEventArgs2);
						if (accessKeyPressedEventArgs2.Target != null)
						{
							accessKeyPressedEventArgs2.Target.SetValue(AccessKeyManager.AccessKeyElementProperty, weakReference2);
							if (accessKeyPressedEventArgs2.Target == d)
							{
								return (string)dictionaryEntry2.Key;
							}
						}
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x04001F31 RID: 7985
		public static readonly RoutedEvent AccessKeyPressedEvent = EventManager.RegisterRoutedEvent("AccessKeyPressed", RoutingStrategy.Bubble, typeof(AccessKeyPressedEventHandler), typeof(AccessKeyManager));

		// Token: 0x04001F32 RID: 7986
		private static readonly DependencyProperty AccessKeyElementProperty = DependencyProperty.RegisterAttached("AccessKeyElement", typeof(WeakReference), typeof(AccessKeyManager));

		// Token: 0x04001F33 RID: 7987
		private Hashtable _keyToElements = new Hashtable(10);

		// Token: 0x04001F34 RID: 7988
		[ThreadStatic]
		private static AccessKeyManager _accessKeyManager;

		// Token: 0x0200046C RID: 1132
		private enum ProcessKeyResult
		{
			// Token: 0x04001F36 RID: 7990
			NoMatch,
			// Token: 0x04001F37 RID: 7991
			MoreMatches,
			// Token: 0x04001F38 RID: 7992
			LastMatch
		}

		// Token: 0x0200046D RID: 1133
		private struct AccessKeyInformation
		{
			// Token: 0x17000910 RID: 2320
			// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x0012C420 File Offset: 0x0012AA20
			// (set) Token: 0x06002FEA RID: 12266 RVA: 0x0012C428 File Offset: 0x0012AA28
			public object Scope
			{
				get
				{
					return this._scope;
				}
				set
				{
					this._scope = value;
				}
			}

			// Token: 0x17000911 RID: 2321
			// (get) Token: 0x06002FEB RID: 12267 RVA: 0x0012C431 File Offset: 0x0012AA31
			public static AccessKeyManager.AccessKeyInformation Empty
			{
				get
				{
					return AccessKeyManager.AccessKeyInformation._empty;
				}
			}

			// Token: 0x04001F39 RID: 7993
			public UIElement target;

			// Token: 0x04001F3A RID: 7994
			private static AccessKeyManager.AccessKeyInformation _empty;

			// Token: 0x04001F3B RID: 7995
			private object _scope;
		}
	}
}
