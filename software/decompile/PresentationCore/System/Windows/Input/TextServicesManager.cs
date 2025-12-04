using System;
using System.Windows.Threading;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x020004B9 RID: 1209
	internal class TextServicesManager : DispatcherObject
	{
		// Token: 0x060031B0 RID: 12720 RVA: 0x00131408 File Offset: 0x0012FA08
		internal TextServicesManager(InputManager inputManager)
		{
			this._inputManager = inputManager;
			this._inputManager.PreProcessInput += this.PreProcessInput;
			this._inputManager.PostProcessInput += this.PostProcessInput;
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x00131448 File Offset: 0x0012FA48
		internal void Focus(DependencyObject focus)
		{
			if (focus == null)
			{
				base.Dispatcher.IsTSFMessagePumpEnabled = false;
				return;
			}
			base.Dispatcher.IsTSFMessagePumpEnabled = true;
			if ((bool)focus.GetValue(InputMethod.IsInputMethodSuspendedProperty))
			{
				return;
			}
			InputMethod.Current.EnableOrDisableInputMethod((bool)focus.GetValue(InputMethod.IsInputMethodEnabledProperty));
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x001314A0 File Offset: 0x0012FAA0
		private void PreProcessInput(object sender, PreProcessInputEventArgs e)
		{
			if (!TextServicesLoader.ServicesInstalled)
			{
				return;
			}
			if (e.StagingItem.Input.RoutedEvent != Keyboard.PreviewKeyDownEvent && e.StagingItem.Input.RoutedEvent != Keyboard.PreviewKeyUpEvent)
			{
				return;
			}
			if (this.IsSysKeyDown())
			{
				return;
			}
			if (InputMethod.IsImm32ImeCurrent())
			{
				return;
			}
			DependencyObject dependencyObject = Keyboard.FocusedElement as DependencyObject;
			if (dependencyObject == null || (bool)dependencyObject.GetValue(InputMethod.IsInputMethodSuspendedProperty))
			{
				return;
			}
			KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
			if (!keyEventArgs.Handled)
			{
				TextServicesContext dispatcherCurrent = TextServicesContext.DispatcherCurrent;
				if (dispatcherCurrent != null && this.TextServicesKeystroke(dispatcherCurrent, keyEventArgs, true))
				{
					keyEventArgs.MarkImeProcessed();
				}
			}
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x0013154C File Offset: 0x0012FB4C
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (!TextServicesLoader.ServicesInstalled)
			{
				return;
			}
			if (InputMethod.IsImm32ImeCurrent())
			{
				return;
			}
			DependencyObject dependencyObject = Keyboard.FocusedElement as DependencyObject;
			if (dependencyObject == null || (bool)dependencyObject.GetValue(InputMethod.IsInputMethodSuspendedProperty))
			{
				return;
			}
			if (e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyDownEvent || e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyUpEvent)
			{
				if (this.IsSysKeyDown())
				{
					return;
				}
				KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
				if (!keyEventArgs.Handled && keyEventArgs.Key == Key.ImeProcessed)
				{
					TextServicesContext dispatcherCurrent = TextServicesContext.DispatcherCurrent;
					if (dispatcherCurrent != null && this.TextServicesKeystroke(dispatcherCurrent, keyEventArgs, false))
					{
						keyEventArgs.Handled = true;
						return;
					}
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == Keyboard.KeyDownEvent || e.StagingItem.Input.RoutedEvent == Keyboard.KeyUpEvent)
			{
				KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
				if (!keyEventArgs.Handled && keyEventArgs.Key == Key.ImeProcessed)
				{
					keyEventArgs.Handled = true;
				}
			}
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x00131664 File Offset: 0x0012FC64
		private bool TextServicesKeystroke(TextServicesContext context, KeyEventArgs keyArgs, bool test)
		{
			Key realKey = keyArgs.RealKey;
			int wParam;
			int num;
			if (realKey != Key.LeftShift)
			{
				if (realKey == Key.RightShift)
				{
					wParam = 16;
					num = 54;
				}
				else
				{
					wParam = KeyInterop.VirtualKeyFromKey(keyArgs.RealKey);
					num = 0;
				}
			}
			else
			{
				wParam = 16;
				num = 42;
			}
			int num2 = num << 16 | 1;
			TextServicesContext.KeyOp op;
			if (keyArgs.RoutedEvent == Keyboard.PreviewKeyDownEvent)
			{
				op = (test ? TextServicesContext.KeyOp.TestDown : TextServicesContext.KeyOp.Down);
			}
			else
			{
				num2 |= -1073741824;
				op = (test ? TextServicesContext.KeyOp.TestUp : TextServicesContext.KeyOp.Up);
			}
			return context.Keystroke(wParam, num2, op);
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x001316DA File Offset: 0x0012FCDA
		private bool IsSysKeyDown()
		{
			return Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt) || Keyboard.IsKeyDown(Key.F10);
		}

		// Token: 0x04002061 RID: 8289
		private readonly InputManager _inputManager;
	}
}
