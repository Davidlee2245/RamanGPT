using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Interop;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020003CC RID: 972
	public class InputMethod : DispatcherObject
	{
		// Token: 0x06002887 RID: 10375 RVA: 0x00088418 File Offset: 0x00086A18
		internal InputMethod()
		{
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x001127A1 File Offset: 0x00110DA1
		public static void SetIsInputMethodEnabled(DependencyObject target, bool value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.IsInputMethodEnabledProperty, value);
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x001127BD File Offset: 0x00110DBD
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetIsInputMethodEnabled(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (bool)target.GetValue(InputMethod.IsInputMethodEnabledProperty);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x001127DD File Offset: 0x00110DDD
		public static void SetIsInputMethodSuspended(DependencyObject target, bool value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.IsInputMethodSuspendedProperty, value);
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x001127F9 File Offset: 0x00110DF9
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static bool GetIsInputMethodSuspended(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (bool)target.GetValue(InputMethod.IsInputMethodSuspendedProperty);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x00112819 File Offset: 0x00110E19
		public static void SetPreferredImeState(DependencyObject target, InputMethodState value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.PreferredImeStateProperty, value);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0011283A File Offset: 0x00110E3A
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static InputMethodState GetPreferredImeState(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (InputMethodState)target.GetValue(InputMethod.PreferredImeStateProperty);
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0011285A File Offset: 0x00110E5A
		public static void SetPreferredImeConversionMode(DependencyObject target, ImeConversionModeValues value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.PreferredImeConversionModeProperty, value);
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x0011287B File Offset: 0x00110E7B
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static ImeConversionModeValues GetPreferredImeConversionMode(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (ImeConversionModeValues)target.GetValue(InputMethod.PreferredImeConversionModeProperty);
		}

		// Token: 0x06002890 RID: 10384 RVA: 0x0011289B File Offset: 0x00110E9B
		public static void SetPreferredImeSentenceMode(DependencyObject target, ImeSentenceModeValues value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.PreferredImeSentenceModeProperty, value);
		}

		// Token: 0x06002891 RID: 10385 RVA: 0x001128BC File Offset: 0x00110EBC
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static ImeSentenceModeValues GetPreferredImeSentenceMode(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (ImeSentenceModeValues)target.GetValue(InputMethod.PreferredImeSentenceModeProperty);
		}

		// Token: 0x06002892 RID: 10386 RVA: 0x001128DC File Offset: 0x00110EDC
		public static void SetInputScope(DependencyObject target, InputScope value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(InputMethod.InputScopeProperty, value);
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x001128F8 File Offset: 0x00110EF8
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static InputScope GetInputScope(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (InputScope)target.GetValue(InputMethod.InputScopeProperty);
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06002894 RID: 10388 RVA: 0x00112918 File Offset: 0x00110F18
		public static InputMethod Current
		{
			get
			{
				InputMethod inputMethod = null;
				Dispatcher dispatcher = Dispatcher.FromThread(Thread.CurrentThread);
				if (dispatcher != null)
				{
					inputMethod = (dispatcher.InputMethod as InputMethod);
					if (inputMethod == null)
					{
						inputMethod = new InputMethod();
						dispatcher.InputMethod = inputMethod;
					}
				}
				return inputMethod;
			}
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x00112952 File Offset: 0x00110F52
		public void ShowConfigureUI()
		{
			this.ShowConfigureUI(null);
		}

		// Token: 0x06002896 RID: 10390 RVA: 0x0011295B File Offset: 0x00110F5B
		public void ShowConfigureUI(UIElement element)
		{
			this._ShowConfigureUI(element, true);
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x00112966 File Offset: 0x00110F66
		public void ShowRegisterWordUI()
		{
			this.ShowRegisterWordUI("");
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x00112973 File Offset: 0x00110F73
		public void ShowRegisterWordUI(string registeredText)
		{
			this.ShowRegisterWordUI(null, registeredText);
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x0011297D File Offset: 0x00110F7D
		public void ShowRegisterWordUI(UIElement element, string registeredText)
		{
			this._ShowRegisterWordUI(element, true, registeredText);
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x0011298C File Offset: 0x00110F8C
		// (set) Token: 0x0600289B RID: 10395 RVA: 0x00112A08 File Offset: 0x00111008
		public InputMethodState ImeState
		{
			get
			{
				if (!InputMethod.IsImm32ImeCurrent())
				{
					TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeState);
					if (compartment != null)
					{
						if (!compartment.BooleanValue)
						{
							return InputMethodState.Off;
						}
						return InputMethodState.On;
					}
				}
				else
				{
					IntPtr intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
					if (intPtr != IntPtr.Zero)
					{
						IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
						bool flag = UnsafeNativeMethods.ImmGetOpenStatus(new HandleRef(this, handle));
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
						if (!flag)
						{
							return InputMethodState.Off;
						}
						return InputMethodState.On;
					}
				}
				return InputMethodState.Off;
			}
			set
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeState);
				if (compartment != null && compartment.BooleanValue != (value == InputMethodState.On))
				{
					compartment.BooleanValue = (value == InputMethodState.On);
				}
				if (InputMethod._immEnabled)
				{
					IntPtr intPtr = IntPtr.Zero;
					intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
					if (intPtr != IntPtr.Zero)
					{
						IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
						if (UnsafeNativeMethods.ImmGetOpenStatus(new HandleRef(this, handle)) != (value == InputMethodState.On))
						{
							UnsafeNativeMethods.ImmSetOpenStatus(new HandleRef(this, handle), value == InputMethodState.On);
						}
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
					}
				}
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x00112AA4 File Offset: 0x001110A4
		// (set) Token: 0x0600289D RID: 10397 RVA: 0x00112AD0 File Offset: 0x001110D0
		public InputMethodState MicrophoneState
		{
			get
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.MicrophoneState);
				if (compartment == null)
				{
					return InputMethodState.Off;
				}
				if (!compartment.BooleanValue)
				{
					return InputMethodState.Off;
				}
				return InputMethodState.On;
			}
			set
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.MicrophoneState);
				if (compartment != null && compartment.BooleanValue != (value == InputMethodState.On))
				{
					compartment.BooleanValue = (value == InputMethodState.On);
				}
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x00112B04 File Offset: 0x00111104
		// (set) Token: 0x0600289F RID: 10399 RVA: 0x00112B30 File Offset: 0x00111130
		public InputMethodState HandwritingState
		{
			get
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.HandwritingState);
				if (compartment == null)
				{
					return InputMethodState.Off;
				}
				if (!compartment.BooleanValue)
				{
					return InputMethodState.Off;
				}
				return InputMethodState.On;
			}
			set
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.HandwritingState);
				if (compartment != null && compartment.BooleanValue != (value == InputMethodState.On))
				{
					compartment.BooleanValue = (value == InputMethodState.On);
				}
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x060028A0 RID: 10400 RVA: 0x00112B64 File Offset: 0x00111164
		// (set) Token: 0x060028A1 RID: 10401 RVA: 0x00112B98 File Offset: 0x00111198
		public SpeechMode SpeechMode
		{
			get
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.SpeechMode);
				if (compartment != null)
				{
					int intValue = compartment.IntValue;
					if ((intValue & 1) != 0)
					{
						return SpeechMode.Dictation;
					}
					if ((intValue & 8) != 0)
					{
						return SpeechMode.Command;
					}
				}
				return SpeechMode.Indeterminate;
			}
			set
			{
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.SpeechMode);
				if (compartment != null)
				{
					int num = compartment.IntValue;
					if (value == SpeechMode.Dictation)
					{
						num &= -9;
						num |= 1;
						if (compartment.IntValue != num)
						{
							compartment.IntValue = num;
							return;
						}
					}
					else if (value == SpeechMode.Command)
					{
						num &= -2;
						num |= 8;
						if (compartment.IntValue != num)
						{
							compartment.IntValue = num;
						}
					}
				}
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x00112BF8 File Offset: 0x001111F8
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x00112D94 File Offset: 0x00111394
		public ImeConversionModeValues ImeConversionMode
		{
			get
			{
				if (!InputMethod.IsImm32ImeCurrent())
				{
					TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeConversionModeValues);
					if (compartment != null)
					{
						int intValue = compartment.IntValue;
						ImeConversionModeValues imeConversionModeValues = (ImeConversionModeValues)0;
						if ((intValue & 3) == 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Alphanumeric;
						}
						if ((intValue & 1) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Native;
						}
						if ((intValue & 2) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Katakana;
						}
						if ((intValue & 8) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.FullShape;
						}
						if ((intValue & 16) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Roman;
						}
						if ((intValue & 32) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.CharCode;
						}
						if ((intValue & 256) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.NoConversion;
						}
						if ((intValue & 512) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Eudc;
						}
						if ((intValue & 1024) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Symbol;
						}
						if ((intValue & 2048) != 0)
						{
							imeConversionModeValues |= ImeConversionModeValues.Fixed;
						}
						return imeConversionModeValues;
					}
				}
				else
				{
					IntPtr intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
					if (intPtr != IntPtr.Zero)
					{
						int num = 0;
						int num2 = 0;
						IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
						UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(this, handle), ref num, ref num2);
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
						ImeConversionModeValues imeConversionModeValues2 = (ImeConversionModeValues)0;
						if ((num & 3) == 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Alphanumeric;
						}
						if ((num & 1) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Native;
						}
						if ((num & 2) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Katakana;
						}
						if ((num & 8) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.FullShape;
						}
						if ((num & 16) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Roman;
						}
						if ((num & 32) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.CharCode;
						}
						if ((num & 256) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.NoConversion;
						}
						if ((num & 512) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Eudc;
						}
						if ((num & 1024) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Symbol;
						}
						if ((num & 2048) != 0)
						{
							imeConversionModeValues2 |= ImeConversionModeValues.Fixed;
						}
						return imeConversionModeValues2;
					}
				}
				return ImeConversionModeValues.Alphanumeric;
			}
			set
			{
				if (!this.IsValidConversionMode(value))
				{
					throw new ArgumentException(SR.Get("InputMethod_InvalidConversionMode", new object[]
					{
						value
					}));
				}
				IntPtr intPtr = IntPtr.Zero;
				if (InputMethod._immEnabled)
				{
					intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
				}
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeConversionModeValues);
				if (compartment != null)
				{
					UnsafeNativeMethods.ConversionModeFlags conversionModeFlags;
					if (InputMethod._immEnabled)
					{
						conversionModeFlags = this.Imm32ConversionModeToTSFConversionMode(intPtr);
					}
					else
					{
						conversionModeFlags = (UnsafeNativeMethods.ConversionModeFlags)compartment.IntValue;
					}
					UnsafeNativeMethods.ConversionModeFlags conversionModeFlags2 = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ALPHANUMERIC;
					if ((value & ImeConversionModeValues.Native) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE;
					}
					if ((value & ImeConversionModeValues.Katakana) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA;
					}
					if ((value & ImeConversionModeValues.FullShape) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE;
					}
					if ((value & ImeConversionModeValues.Roman) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ROMAN;
					}
					if ((value & ImeConversionModeValues.CharCode) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_CHARCODE;
					}
					if ((value & ImeConversionModeValues.NoConversion) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NOCONVERSION;
					}
					if ((value & ImeConversionModeValues.Eudc) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_EUDC;
					}
					if ((value & ImeConversionModeValues.Symbol) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_SYMBOL;
					}
					if ((value & ImeConversionModeValues.Fixed) != (ImeConversionModeValues)0)
					{
						conversionModeFlags2 |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FIXED;
					}
					if (conversionModeFlags != conversionModeFlags2)
					{
						UnsafeNativeMethods.ConversionModeFlags conversionModeFlags3 = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ALPHANUMERIC;
						if (conversionModeFlags2 == (UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE | UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE))
						{
							conversionModeFlags3 = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA;
						}
						else if (conversionModeFlags2 == (UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE | UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA))
						{
							conversionModeFlags3 = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE;
						}
						else if (conversionModeFlags2 == UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE)
						{
							conversionModeFlags3 = (UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE | UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA);
						}
						else if (conversionModeFlags2 == UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ALPHANUMERIC)
						{
							conversionModeFlags3 = (UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE | UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA | UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE);
						}
						else if (conversionModeFlags2 == UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE)
						{
							conversionModeFlags3 = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE;
						}
						conversionModeFlags2 |= conversionModeFlags;
						conversionModeFlags2 &= ~conversionModeFlags3;
						compartment.IntValue = (int)conversionModeFlags2;
					}
				}
				if (InputMethod._immEnabled && intPtr != IntPtr.Zero)
				{
					int num = 0;
					int sentence = 0;
					IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
					UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(this, handle), ref num, ref sentence);
					int num2 = 0;
					if ((value & ImeConversionModeValues.Native) != (ImeConversionModeValues)0)
					{
						num2 |= 1;
					}
					if ((value & ImeConversionModeValues.Katakana) != (ImeConversionModeValues)0)
					{
						num2 |= 2;
					}
					if ((value & ImeConversionModeValues.FullShape) != (ImeConversionModeValues)0)
					{
						num2 |= 8;
					}
					if ((value & ImeConversionModeValues.Roman) != (ImeConversionModeValues)0)
					{
						num2 |= 16;
					}
					if ((value & ImeConversionModeValues.CharCode) != (ImeConversionModeValues)0)
					{
						num2 |= 32;
					}
					if ((value & ImeConversionModeValues.NoConversion) != (ImeConversionModeValues)0)
					{
						num2 |= 256;
					}
					if ((value & ImeConversionModeValues.Eudc) != (ImeConversionModeValues)0)
					{
						num2 |= 512;
					}
					if ((value & ImeConversionModeValues.Symbol) != (ImeConversionModeValues)0)
					{
						num2 |= 1024;
					}
					if ((value & ImeConversionModeValues.Fixed) != (ImeConversionModeValues)0)
					{
						num2 |= 2048;
					}
					if (num != num2)
					{
						int num3 = 0;
						if (num2 == 9)
						{
							num3 = 2;
						}
						else if (num2 == 3)
						{
							num3 = 8;
						}
						else if (num2 == 8)
						{
							num3 = 3;
						}
						else if (num2 == 0)
						{
							num3 = 11;
						}
						else if (num2 == 1)
						{
							num3 = 8;
						}
						num2 |= num;
						num2 &= ~num3;
						UnsafeNativeMethods.ImmSetConversionStatus(new HandleRef(this, handle), num2, sentence);
					}
					UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
				}
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x00112FF4 File Offset: 0x001115F4
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x001130FC File Offset: 0x001116FC
		public ImeSentenceModeValues ImeSentenceMode
		{
			get
			{
				if (!InputMethod.IsImm32ImeCurrent())
				{
					TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeSentenceModeValues);
					if (compartment != null)
					{
						UnsafeNativeMethods.SentenceModeFlags intValue = (UnsafeNativeMethods.SentenceModeFlags)compartment.IntValue;
						ImeSentenceModeValues imeSentenceModeValues = ImeSentenceModeValues.None;
						if (intValue == UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							return ImeSentenceModeValues.None;
						}
						if ((intValue & UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_PLAURALCLAUSE) != UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							imeSentenceModeValues |= ImeSentenceModeValues.PluralClause;
						}
						if ((intValue & UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_SINGLECONVERT) != UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							imeSentenceModeValues |= ImeSentenceModeValues.SingleConversion;
						}
						if ((intValue & UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_AUTOMATIC) != UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							imeSentenceModeValues |= ImeSentenceModeValues.Automatic;
						}
						if ((intValue & UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_PHRASEPREDICT) != UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							imeSentenceModeValues |= ImeSentenceModeValues.PhrasePrediction;
						}
						if ((intValue & UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_CONVERSATION) != UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE)
						{
							imeSentenceModeValues |= ImeSentenceModeValues.Conversation;
						}
						return imeSentenceModeValues;
					}
				}
				else
				{
					IntPtr intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
					if (intPtr != IntPtr.Zero)
					{
						ImeSentenceModeValues imeSentenceModeValues2 = ImeSentenceModeValues.None;
						int num = 0;
						int num2 = 0;
						IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
						UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(this, handle), ref num, ref num2);
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
						if (num2 == 0)
						{
							return ImeSentenceModeValues.None;
						}
						if ((num2 & 1) != 0)
						{
							imeSentenceModeValues2 |= ImeSentenceModeValues.PluralClause;
						}
						if ((num2 & 2) != 0)
						{
							imeSentenceModeValues2 |= ImeSentenceModeValues.SingleConversion;
						}
						if ((num2 & 4) != 0)
						{
							imeSentenceModeValues2 |= ImeSentenceModeValues.Automatic;
						}
						if ((num2 & 8) != 0)
						{
							imeSentenceModeValues2 |= ImeSentenceModeValues.PhrasePrediction;
						}
						if ((num2 & 16) != 0)
						{
							imeSentenceModeValues2 |= ImeSentenceModeValues.Conversation;
						}
						return imeSentenceModeValues2;
					}
				}
				return ImeSentenceModeValues.None;
			}
			set
			{
				if (!this.IsValidSentenceMode(value))
				{
					throw new ArgumentException(SR.Get("InputMethod_InvalidSentenceMode", new object[]
					{
						value
					}));
				}
				TextServicesCompartment compartment = TextServicesCompartmentContext.Current.GetCompartment(InputMethodStateType.ImeSentenceModeValues);
				if (compartment != null)
				{
					UnsafeNativeMethods.SentenceModeFlags sentenceModeFlags = UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_NONE;
					if ((value & ImeSentenceModeValues.PluralClause) != ImeSentenceModeValues.None)
					{
						sentenceModeFlags |= UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_PLAURALCLAUSE;
					}
					if ((value & ImeSentenceModeValues.SingleConversion) != ImeSentenceModeValues.None)
					{
						sentenceModeFlags |= UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_SINGLECONVERT;
					}
					if ((value & ImeSentenceModeValues.Automatic) != ImeSentenceModeValues.None)
					{
						sentenceModeFlags |= UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_AUTOMATIC;
					}
					if ((value & ImeSentenceModeValues.PhrasePrediction) != ImeSentenceModeValues.None)
					{
						sentenceModeFlags |= UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_PHRASEPREDICT;
					}
					if ((value & ImeSentenceModeValues.Conversation) != ImeSentenceModeValues.None)
					{
						sentenceModeFlags |= UnsafeNativeMethods.SentenceModeFlags.TF_SENTENCEMODE_CONVERSATION;
					}
					if (compartment.IntValue != (int)sentenceModeFlags)
					{
						compartment.IntValue = (int)sentenceModeFlags;
					}
				}
				if (InputMethod._immEnabled)
				{
					IntPtr intPtr = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
					if (intPtr != IntPtr.Zero)
					{
						int conversion = 0;
						int num = 0;
						IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, intPtr));
						UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(this, handle), ref conversion, ref num);
						int num2 = 0;
						if ((value & ImeSentenceModeValues.PluralClause) != ImeSentenceModeValues.None)
						{
							num2 |= 1;
						}
						if ((value & ImeSentenceModeValues.SingleConversion) != ImeSentenceModeValues.None)
						{
							num2 |= 2;
						}
						if ((value & ImeSentenceModeValues.Automatic) != ImeSentenceModeValues.None)
						{
							num2 |= 4;
						}
						if ((value & ImeSentenceModeValues.PhrasePrediction) != ImeSentenceModeValues.None)
						{
							num2 |= 8;
						}
						if ((value & ImeSentenceModeValues.Conversation) != ImeSentenceModeValues.None)
						{
							num2 |= 16;
						}
						if (num != num2)
						{
							UnsafeNativeMethods.ImmSetConversionStatus(new HandleRef(this, handle), conversion, num2);
						}
						UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, intPtr), new HandleRef(this, handle));
					}
				}
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x00113233 File Offset: 0x00111833
		public bool CanShowConfigurationUI
		{
			get
			{
				return this._ShowConfigureUI(null, false);
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060028A7 RID: 10407 RVA: 0x0011323D File Offset: 0x0011183D
		public bool CanShowRegisterWordUI
		{
			get
			{
				return this._ShowRegisterWordUI(null, false, "");
			}
		}

		// Token: 0x1400016E RID: 366
		// (add) Token: 0x060028A8 RID: 10408 RVA: 0x0011324C File Offset: 0x0011184C
		// (remove) Token: 0x060028A9 RID: 10409 RVA: 0x00113278 File Offset: 0x00111878
		public event InputMethodStateChangedEventHandler StateChanged
		{
			add
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this._StateChanged == null && TextServicesLoader.ServicesInstalled)
				{
					this.InitializeCompartmentEventSink();
				}
				this._StateChanged += value;
			}
			remove
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._StateChanged -= value;
				if (this._StateChanged == null && TextServicesLoader.ServicesInstalled)
				{
					this.UninitializeCompartmentEventSink();
				}
			}
		}

		// Token: 0x060028AA RID: 10410 RVA: 0x001132A4 File Offset: 0x001118A4
		internal void GotKeyboardFocus(DependencyObject focus)
		{
			if (focus == null)
			{
				return;
			}
			object value = focus.GetValue(InputMethod.PreferredImeStateProperty);
			if (value != null && (InputMethodState)value != InputMethodState.DoNotCare)
			{
				this.ImeState = (InputMethodState)value;
			}
			value = focus.GetValue(InputMethod.PreferredImeConversionModeProperty);
			if (value != null && ((ImeConversionModeValues)value & ImeConversionModeValues.DoNotCare) == (ImeConversionModeValues)0)
			{
				this.ImeConversionMode = (ImeConversionModeValues)value;
			}
			value = focus.GetValue(InputMethod.PreferredImeSentenceModeProperty);
			if (value != null && ((ImeSentenceModeValues)value & ImeSentenceModeValues.DoNotCare) == ImeSentenceModeValues.None)
			{
				this.ImeSentenceMode = (ImeSentenceModeValues)value;
			}
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x0011332C File Offset: 0x0011192C
		internal void OnChange(ref Guid rguid)
		{
			if (this._StateChanged != null)
			{
				InputMethodStateType statetype = InputMethodEventTypeInfo.ToType(ref rguid);
				this._StateChanged(this, new InputMethodStateChangedEventArgs(statetype));
			}
		}

		// Token: 0x060028AC RID: 10412 RVA: 0x0011335A File Offset: 0x0011195A
		internal static bool IsImm32ImeCurrent()
		{
			return InputMethod._immEnabled && InputMethod.IsImm32Ime(SafeNativeMethods.GetKeyboardLayout(0));
		}

		// Token: 0x060028AD RID: 10413 RVA: 0x00113370 File Offset: 0x00111970
		internal static bool IsImm32Ime(IntPtr hkl)
		{
			return !(hkl == IntPtr.Zero) && ((long)NativeMethods.IntPtrToInt32(hkl) & (long)((ulong)-268435456)) == (long)((ulong)-536870912);
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x00113397 File Offset: 0x00111997
		private static void IsInputMethodEnabled_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if ((IInputElement)d == Keyboard.FocusedElement)
			{
				InputMethod.Current.EnableOrDisableInputMethod((bool)e.NewValue);
			}
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x001133BC File Offset: 0x001119BC
		internal void EnableOrDisableInputMethod(bool bEnabled)
		{
			if (TextServicesLoader.ServicesInstalled && TextServicesContext.DispatcherCurrent != null)
			{
				if (bEnabled)
				{
					TextServicesContext.DispatcherCurrent.SetFocusOnDefaultTextStore();
				}
				else
				{
					TextServicesContext.DispatcherCurrent.SetFocusOnEmptyDim();
				}
			}
			if (InputMethod._immEnabled)
			{
				IntPtr handle = InputMethod.HwndFromInputElement(Keyboard.FocusedElement);
				if (bEnabled)
				{
					if (this.DefaultImc != IntPtr.Zero)
					{
						UnsafeNativeMethods.ImmAssociateContext(new HandleRef(this, handle), new HandleRef(this, InputMethod._defaultImc.Value));
						return;
					}
				}
				else
				{
					UnsafeNativeMethods.ImmAssociateContext(new HandleRef(this, handle), new HandleRef(this, IntPtr.Zero));
				}
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x0011344D File Offset: 0x00111A4D
		// (set) Token: 0x060028B1 RID: 10417 RVA: 0x00113455 File Offset: 0x00111A55
		internal TextServicesContext TextServicesContext
		{
			get
			{
				return this._textservicesContext;
			}
			set
			{
				this._textservicesContext = value;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x0011345E File Offset: 0x00111A5E
		// (set) Token: 0x060028B3 RID: 10419 RVA: 0x00113466 File Offset: 0x00111A66
		internal TextServicesCompartmentContext TextServicesCompartmentContext
		{
			get
			{
				return this._textservicesCompartmentContext;
			}
			set
			{
				this._textservicesCompartmentContext = value;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x0011346F File Offset: 0x00111A6F
		// (set) Token: 0x060028B5 RID: 10421 RVA: 0x00113477 File Offset: 0x00111A77
		internal InputLanguageManager InputLanguageManager
		{
			get
			{
				return this._inputlanguagemanager;
			}
			set
			{
				this._inputlanguagemanager = value;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060028B6 RID: 10422 RVA: 0x00113480 File Offset: 0x00111A80
		// (set) Token: 0x060028B7 RID: 10423 RVA: 0x00113488 File Offset: 0x00111A88
		internal DefaultTextStore DefaultTextStore
		{
			get
			{
				return this._defaulttextstore;
			}
			set
			{
				this._defaulttextstore = value;
			}
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x00113494 File Offset: 0x00111A94
		private UnsafeNativeMethods.ConversionModeFlags Imm32ConversionModeToTSFConversionMode(IntPtr hwnd)
		{
			UnsafeNativeMethods.ConversionModeFlags conversionModeFlags = UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ALPHANUMERIC;
			if (hwnd != IntPtr.Zero)
			{
				int num = 0;
				int num2 = 0;
				IntPtr handle = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, hwnd));
				UnsafeNativeMethods.ImmGetConversionStatus(new HandleRef(this, handle), ref num, ref num2);
				UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, hwnd), new HandleRef(this, handle));
				if ((num & 1) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NATIVE;
				}
				if ((num & 2) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_KATAKANA;
				}
				if ((num & 8) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FULLSHAPE;
				}
				if ((num & 16) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_ROMAN;
				}
				if ((num & 32) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_CHARCODE;
				}
				if ((num & 256) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_NOCONVERSION;
				}
				if ((num & 512) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_EUDC;
				}
				if ((num & 1024) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_SYMBOL;
				}
				if ((num & 2048) != 0)
				{
					conversionModeFlags |= UnsafeNativeMethods.ConversionModeFlags.TF_CONVERSIONMODE_FIXED;
				}
			}
			return conversionModeFlags;
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x00113560 File Offset: 0x00111B60
		private void InitializeCompartmentEventSink()
		{
			for (int i = 0; i < InputMethodEventTypeInfo.InfoList.Length; i++)
			{
				InputMethodEventTypeInfo inputMethodEventTypeInfo = InputMethodEventTypeInfo.InfoList[i];
				TextServicesCompartment textServicesCompartment = null;
				if (inputMethodEventTypeInfo.Scope == CompartmentScope.Thread)
				{
					textServicesCompartment = TextServicesCompartmentContext.Current.GetThreadCompartment(inputMethodEventTypeInfo.Guid);
				}
				else if (inputMethodEventTypeInfo.Scope == CompartmentScope.Global)
				{
					textServicesCompartment = TextServicesCompartmentContext.Current.GetGlobalCompartment(inputMethodEventTypeInfo.Guid);
				}
				if (textServicesCompartment != null)
				{
					if (this._sink == null)
					{
						this._sink = new TextServicesCompartmentEventSink(this);
					}
					textServicesCompartment.AdviseNotifySink(this._sink);
				}
			}
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x001135E4 File Offset: 0x00111BE4
		private void UninitializeCompartmentEventSink()
		{
			for (int i = 0; i < InputMethodEventTypeInfo.InfoList.Length; i++)
			{
				InputMethodEventTypeInfo inputMethodEventTypeInfo = InputMethodEventTypeInfo.InfoList[i];
				TextServicesCompartment textServicesCompartment = null;
				if (inputMethodEventTypeInfo.Scope == CompartmentScope.Thread)
				{
					textServicesCompartment = TextServicesCompartmentContext.Current.GetThreadCompartment(inputMethodEventTypeInfo.Guid);
				}
				else if (inputMethodEventTypeInfo.Scope == CompartmentScope.Global)
				{
					textServicesCompartment = TextServicesCompartmentContext.Current.GetGlobalCompartment(inputMethodEventTypeInfo.Guid);
				}
				if (textServicesCompartment != null)
				{
					textServicesCompartment.UnadviseNotifySink();
				}
			}
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x0011364C File Offset: 0x00111C4C
		private bool _ShowConfigureUI(UIElement element, bool fShow)
		{
			bool result = false;
			IntPtr keyboardLayout = SafeNativeMethods.GetKeyboardLayout(0);
			if (!InputMethod.IsImm32Ime(keyboardLayout))
			{
				UnsafeNativeMethods.TF_LANGUAGEPROFILE tf_LANGUAGEPROFILE;
				UnsafeNativeMethods.ITfFunctionProvider functionPrvForCurrentKeyboardTIP = this.GetFunctionPrvForCurrentKeyboardTIP(out tf_LANGUAGEPROFILE);
				if (functionPrvForCurrentKeyboardTIP != null)
				{
					Guid iid_ITfFnConfigure = UnsafeNativeMethods.IID_ITfFnConfigure;
					Guid guid_Null = UnsafeNativeMethods.Guid_Null;
					object obj;
					functionPrvForCurrentKeyboardTIP.GetFunction(ref guid_Null, ref iid_ITfFnConfigure, out obj);
					UnsafeNativeMethods.ITfFnConfigure tfFnConfigure = obj as UnsafeNativeMethods.ITfFnConfigure;
					if (tfFnConfigure != null)
					{
						result = true;
						if (fShow)
						{
							tfFnConfigure.Show(InputMethod.HwndFromInputElement(element), tf_LANGUAGEPROFILE.langid, ref tf_LANGUAGEPROFILE.guidProfile);
						}
						Marshal.ReleaseComObject(tfFnConfigure);
					}
					Marshal.ReleaseComObject(functionPrvForCurrentKeyboardTIP);
				}
			}
			else
			{
				result = true;
				if (fShow)
				{
					UnsafeNativeMethods.ImmConfigureIME(new HandleRef(this, keyboardLayout), new HandleRef(this, InputMethod.HwndFromInputElement(element)), 1, IntPtr.Zero);
				}
			}
			return result;
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x001136F4 File Offset: 0x00111CF4
		private bool _ShowRegisterWordUI(UIElement element, bool fShow, string strRegister)
		{
			bool result = false;
			IntPtr keyboardLayout = SafeNativeMethods.GetKeyboardLayout(0);
			if (!InputMethod.IsImm32Ime(keyboardLayout))
			{
				UnsafeNativeMethods.TF_LANGUAGEPROFILE tf_LANGUAGEPROFILE;
				UnsafeNativeMethods.ITfFunctionProvider functionPrvForCurrentKeyboardTIP = this.GetFunctionPrvForCurrentKeyboardTIP(out tf_LANGUAGEPROFILE);
				if (functionPrvForCurrentKeyboardTIP != null)
				{
					Guid iid_ITfFnConfigureRegisterWord = UnsafeNativeMethods.IID_ITfFnConfigureRegisterWord;
					Guid guid_Null = UnsafeNativeMethods.Guid_Null;
					object obj;
					functionPrvForCurrentKeyboardTIP.GetFunction(ref guid_Null, ref iid_ITfFnConfigureRegisterWord, out obj);
					UnsafeNativeMethods.ITfFnConfigureRegisterWord tfFnConfigureRegisterWord = obj as UnsafeNativeMethods.ITfFnConfigureRegisterWord;
					if (tfFnConfigureRegisterWord != null)
					{
						result = true;
						if (fShow)
						{
							tfFnConfigureRegisterWord.Show(InputMethod.HwndFromInputElement(element), tf_LANGUAGEPROFILE.langid, ref tf_LANGUAGEPROFILE.guidProfile, strRegister);
						}
						Marshal.ReleaseComObject(tfFnConfigureRegisterWord);
					}
					Marshal.ReleaseComObject(functionPrvForCurrentKeyboardTIP);
				}
			}
			else
			{
				result = true;
				if (fShow)
				{
					NativeMethods.REGISTERWORD registerword = default(NativeMethods.REGISTERWORD);
					registerword.lpReading = null;
					registerword.lpWord = strRegister;
					UnsafeNativeMethods.ImmConfigureIME(new HandleRef(this, keyboardLayout), new HandleRef(this, InputMethod.HwndFromInputElement(element)), 2, ref registerword);
				}
			}
			return result;
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x001137B8 File Offset: 0x00111DB8
		private static IntPtr HwndFromInputElement(IInputElement element)
		{
			IntPtr result = (IntPtr)0;
			if (element != null)
			{
				DependencyObject dependencyObject = element as DependencyObject;
				if (dependencyObject != null)
				{
					DependencyObject containingVisual = InputElement.GetContainingVisual(dependencyObject);
					if (containingVisual != null)
					{
						PresentationSource presentationSource = PresentationSource.CriticalFromVisual(containingVisual);
						if (presentationSource != null)
						{
							IWin32Window win32Window = presentationSource as IWin32Window;
							if (win32Window != null)
							{
								result = win32Window.Handle;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x00113804 File Offset: 0x00111E04
		private UnsafeNativeMethods.ITfFunctionProvider GetFunctionPrvForCurrentKeyboardTIP(out UnsafeNativeMethods.TF_LANGUAGEPROFILE tf_profile)
		{
			tf_profile = this.GetCurrentKeybordTipProfile();
			if (tf_profile.clsid.Equals(UnsafeNativeMethods.Guid_Null))
			{
				return null;
			}
			UnsafeNativeMethods.ITfFunctionProvider result;
			TextServicesContext.DispatcherCurrent.ThreadManager.GetFunctionProvider(ref tf_profile.clsid, out result);
			return result;
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x0011384C File Offset: 0x00111E4C
		private UnsafeNativeMethods.TF_LANGUAGEPROFILE GetCurrentKeybordTipProfile()
		{
			UnsafeNativeMethods.ITfInputProcessorProfiles tfInputProcessorProfiles = InputProcessorProfilesLoader.Load();
			UnsafeNativeMethods.TF_LANGUAGEPROFILE result = default(UnsafeNativeMethods.TF_LANGUAGEPROFILE);
			if (tfInputProcessorProfiles != null)
			{
				CultureInfo currentInputLanguage = InputLanguageManager.Current.CurrentInputLanguage;
				UnsafeNativeMethods.IEnumTfLanguageProfiles enumTfLanguageProfiles;
				tfInputProcessorProfiles.EnumLanguageProfiles((short)currentInputLanguage.LCID, out enumTfLanguageProfiles);
				UnsafeNativeMethods.TF_LANGUAGEPROFILE[] array = new UnsafeNativeMethods.TF_LANGUAGEPROFILE[1];
				int num;
				while (enumTfLanguageProfiles.Next(1, array, out num) == 0)
				{
					if (array[0].fActive && array[0].catid.Equals(UnsafeNativeMethods.GUID_TFCAT_TIP_KEYBOARD))
					{
						result = array[0];
						break;
					}
				}
				Marshal.ReleaseComObject(enumTfLanguageProfiles);
			}
			return result;
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x001138D8 File Offset: 0x00111ED8
		private bool IsValidConversionMode(ImeConversionModeValues mode)
		{
			int num = -2147482625;
			return (mode & (ImeConversionModeValues)(~(ImeConversionModeValues)num)) == (ImeConversionModeValues)0;
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x001138F4 File Offset: 0x00111EF4
		private bool IsValidSentenceMode(ImeSentenceModeValues mode)
		{
			int num = -2147483617;
			return (mode & (ImeSentenceModeValues)(~(ImeSentenceModeValues)num)) == ImeSentenceModeValues.None;
		}

		// Token: 0x1400016F RID: 367
		// (add) Token: 0x060028C2 RID: 10434 RVA: 0x00113910 File Offset: 0x00111F10
		// (remove) Token: 0x060028C3 RID: 10435 RVA: 0x00113948 File Offset: 0x00111F48
		private event InputMethodStateChangedEventHandler _StateChanged;

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060028C4 RID: 10436 RVA: 0x00113980 File Offset: 0x00111F80
		private IntPtr DefaultImc
		{
			get
			{
				if (InputMethod._defaultImc == null)
				{
					IntPtr handle = UnsafeNativeMethods.ImmGetDefaultIMEWnd(new HandleRef(this, IntPtr.Zero));
					IntPtr intPtr = UnsafeNativeMethods.ImmGetContext(new HandleRef(this, handle));
					InputMethod._defaultImc = new SecurityCriticalDataClass<IntPtr>(intPtr);
					UnsafeNativeMethods.ImmReleaseContext(new HandleRef(this, handle), new HandleRef(this, intPtr));
				}
				return InputMethod._defaultImc.Value;
			}
		}

		// Token: 0x04001CC8 RID: 7368
		public static readonly DependencyProperty IsInputMethodEnabledProperty = DependencyProperty.RegisterAttached("IsInputMethodEnabled", typeof(bool), typeof(InputMethod), new PropertyMetadata(true, new PropertyChangedCallback(InputMethod.IsInputMethodEnabled_Changed)));

		// Token: 0x04001CC9 RID: 7369
		public static readonly DependencyProperty IsInputMethodSuspendedProperty = DependencyProperty.RegisterAttached("IsInputMethodSuspended", typeof(bool), typeof(InputMethod), new PropertyMetadata(false));

		// Token: 0x04001CCA RID: 7370
		public static readonly DependencyProperty PreferredImeStateProperty = DependencyProperty.RegisterAttached("PreferredImeState", typeof(InputMethodState), typeof(InputMethod), new PropertyMetadata(InputMethodState.DoNotCare));

		// Token: 0x04001CCB RID: 7371
		public static readonly DependencyProperty PreferredImeConversionModeProperty = DependencyProperty.RegisterAttached("PreferredImeConversionMode", typeof(ImeConversionModeValues), typeof(InputMethod), new PropertyMetadata(ImeConversionModeValues.DoNotCare));

		// Token: 0x04001CCC RID: 7372
		public static readonly DependencyProperty PreferredImeSentenceModeProperty = DependencyProperty.RegisterAttached("PreferredImeSentenceMode", typeof(ImeSentenceModeValues), typeof(InputMethod), new PropertyMetadata(ImeSentenceModeValues.DoNotCare));

		// Token: 0x04001CCD RID: 7373
		public static readonly DependencyProperty InputScopeProperty = DependencyProperty.RegisterAttached("InputScope", typeof(InputScope), typeof(InputMethod), new PropertyMetadata(null));

		// Token: 0x04001CCF RID: 7375
		private TextServicesCompartmentEventSink _sink;

		// Token: 0x04001CD0 RID: 7376
		private TextServicesContext _textservicesContext;

		// Token: 0x04001CD1 RID: 7377
		private TextServicesCompartmentContext _textservicesCompartmentContext;

		// Token: 0x04001CD2 RID: 7378
		private InputLanguageManager _inputlanguagemanager;

		// Token: 0x04001CD3 RID: 7379
		private DefaultTextStore _defaulttextstore;

		// Token: 0x04001CD4 RID: 7380
		private static bool _immEnabled = SafeSystemMetrics.IsImmEnabled;

		// Token: 0x04001CD5 RID: 7381
		[ThreadStatic]
		private static SecurityCriticalDataClass<IntPtr> _defaultImc;
	}
}
