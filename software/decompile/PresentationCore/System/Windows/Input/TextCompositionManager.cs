using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Threading;
using Microsoft.Win32;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020000F7 RID: 247
	public sealed class TextCompositionManager : DispatcherObject
	{
		// Token: 0x06000B98 RID: 2968 RVA: 0x0009F255 File Offset: 0x0009D855
		public static void AddPreviewTextInputStartHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.PreviewTextInputStartEvent, handler);
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x0009F271 File Offset: 0x0009D871
		public static void RemovePreviewTextInputStartHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.PreviewTextInputStartEvent, handler);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x0009F28D File Offset: 0x0009D88D
		public static void AddTextInputStartHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.TextInputStartEvent, handler);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x0009F2A9 File Offset: 0x0009D8A9
		public static void RemoveTextInputStartHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.TextInputStartEvent, handler);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0009F2C5 File Offset: 0x0009D8C5
		public static void AddPreviewTextInputUpdateHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.PreviewTextInputUpdateEvent, handler);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x0009F2E1 File Offset: 0x0009D8E1
		public static void RemovePreviewTextInputUpdateHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.PreviewTextInputUpdateEvent, handler);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x0009F2FD File Offset: 0x0009D8FD
		public static void AddTextInputUpdateHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.TextInputUpdateEvent, handler);
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0009F319 File Offset: 0x0009D919
		public static void RemoveTextInputUpdateHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.TextInputUpdateEvent, handler);
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x0009F335 File Offset: 0x0009D935
		public static void AddPreviewTextInputHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.PreviewTextInputEvent, handler);
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x0009F351 File Offset: 0x0009D951
		public static void RemovePreviewTextInputHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.PreviewTextInputEvent, handler);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x0009F36D File Offset: 0x0009D96D
		public static void AddTextInputHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.AddHandler(element, TextCompositionManager.TextInputEvent, handler);
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x0009F389 File Offset: 0x0009D989
		public static void RemoveTextInputHandler(DependencyObject element, TextCompositionEventHandler handler)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			UIElement.RemoveHandler(element, TextCompositionManager.TextInputEvent, handler);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x0009F3A5 File Offset: 0x0009D9A5
		internal TextCompositionManager(InputManager inputManager)
		{
			this._inputManager = inputManager;
			this._inputManager.PreProcessInput += this.PreProcessInput;
			this._inputManager.PostProcessInput += this.PostProcessInput;
		}

		// Token: 0x06000BA5 RID: 2981 RVA: 0x0009F3E2 File Offset: 0x0009D9E2
		public static bool StartComposition(TextComposition composition)
		{
			return TextCompositionManager.UnsafeStartComposition(composition);
		}

		// Token: 0x06000BA6 RID: 2982 RVA: 0x0009F3EA File Offset: 0x0009D9EA
		public static bool UpdateComposition(TextComposition composition)
		{
			return TextCompositionManager.UnsafeUpdateComposition(composition);
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x0009F3F2 File Offset: 0x0009D9F2
		public static bool CompleteComposition(TextComposition composition)
		{
			return TextCompositionManager.UnsafeCompleteComposition(composition);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x0009F3FC File Offset: 0x0009D9FC
		private static bool UnsafeStartComposition(TextComposition composition)
		{
			if (composition == null)
			{
				throw new ArgumentNullException("composition");
			}
			if (composition._InputManager == null)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_NoInputManager", new object[]
				{
					"composition"
				}));
			}
			if (composition.Stage != TextCompositionStage.None)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_TextCompositionHasStarted", new object[]
				{
					"composition"
				}));
			}
			composition.Stage = TextCompositionStage.Started;
			TextCompositionEventArgs textCompositionEventArgs = new TextCompositionEventArgs(composition._InputDevice, composition);
			textCompositionEventArgs.RoutedEvent = TextCompositionManager.PreviewTextInputStartEvent;
			textCompositionEventArgs.Source = composition.Source;
			return composition._InputManager.ProcessInput(textCompositionEventArgs);
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x0009F49C File Offset: 0x0009DA9C
		private static bool UnsafeUpdateComposition(TextComposition composition)
		{
			if (composition == null)
			{
				throw new ArgumentNullException("composition");
			}
			if (composition._InputManager == null)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_NoInputManager", new object[]
				{
					"composition"
				}));
			}
			if (composition.Stage == TextCompositionStage.None)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_TextCompositionNotStarted", new object[]
				{
					"composition"
				}));
			}
			if (composition.Stage == TextCompositionStage.Done)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_TextCompositionHasDone", new object[]
				{
					"composition"
				}));
			}
			TextCompositionEventArgs textCompositionEventArgs = new TextCompositionEventArgs(composition._InputDevice, composition);
			textCompositionEventArgs.RoutedEvent = TextCompositionManager.PreviewTextInputUpdateEvent;
			textCompositionEventArgs.Source = composition.Source;
			return composition._InputManager.ProcessInput(textCompositionEventArgs);
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x0009F55C File Offset: 0x0009DB5C
		private static bool UnsafeCompleteComposition(TextComposition composition)
		{
			if (composition == null)
			{
				throw new ArgumentNullException("composition");
			}
			if (composition._InputManager == null)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_NoInputManager", new object[]
				{
					"composition"
				}));
			}
			if (composition.Stage == TextCompositionStage.None)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_TextCompositionNotStarted", new object[]
				{
					"composition"
				}));
			}
			if (composition.Stage == TextCompositionStage.Done)
			{
				throw new ArgumentException(SR.Get("TextCompositionManager_TextCompositionHasDone", new object[]
				{
					"composition"
				}));
			}
			composition.Stage = TextCompositionStage.Done;
			TextCompositionEventArgs textCompositionEventArgs = new TextCompositionEventArgs(composition._InputDevice, composition);
			textCompositionEventArgs.RoutedEvent = TextCompositionManager.PreviewTextInputEvent;
			textCompositionEventArgs.Source = composition.Source;
			return composition._InputManager.ProcessInput(textCompositionEventArgs);
		}

		// Token: 0x06000BAB RID: 2987 RVA: 0x0009F621 File Offset: 0x0009DC21
		private static string GetCurrentOEMCPEncoding(int code)
		{
			return TextCompositionManager.CharacterEncoding(UnsafeNativeMethods.GetOEMCP(), code);
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x0009F630 File Offset: 0x0009DC30
		private static string CharacterEncoding(int cp, int code)
		{
			byte[] array = TextCompositionManager.ConvertCodeToByteArray(code);
			StringBuilder stringBuilder = new StringBuilder(4);
			int num = UnsafeNativeMethods.MultiByteToWideChar(cp, 5, array, array.Length, stringBuilder, 4);
			if (num == 0)
			{
				throw new Win32Exception(Marshal.GetLastWin32Error());
			}
			stringBuilder.Length = num;
			return stringBuilder.ToString();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0009F674 File Offset: 0x0009DC74
		private void PreProcessInput(object sender, PreProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == Keyboard.KeyDownEvent)
			{
				KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
				if (!keyEventArgs.Handled)
				{
					if (!this._altNumpadEntryMode)
					{
						this.EnterAltNumpadEntryMode(keyEventArgs.RealKey);
					}
					else if (this.HandleAltNumpadEntry(keyEventArgs.RealKey, keyEventArgs.ScanCode, keyEventArgs.IsExtendedKey))
					{
						if (this._altNumpadcomposition == null)
						{
							this._altNumpadcomposition = new TextComposition(this._inputManager, (IInputElement)keyEventArgs.Source, "", TextCompositionAutoComplete.Off, keyEventArgs.Device);
							keyEventArgs.Handled = TextCompositionManager.UnsafeStartComposition(this._altNumpadcomposition);
						}
						else
						{
							this._altNumpadcomposition.ClearTexts();
							keyEventArgs.Handled = TextCompositionManager.UnsafeUpdateComposition(this._altNumpadcomposition);
						}
						e.Cancel();
					}
					else if (this._altNumpadcomposition != null)
					{
						this._altNumpadcomposition.ClearTexts();
						this._altNumpadcomposition.Complete();
						this.ClearAltnumpadComposition();
					}
				}
			}
			if (e.StagingItem.Input.RoutedEvent == Keyboard.PreviewKeyDownEvent)
			{
				KeyEventArgs keyEventArgs2 = (KeyEventArgs)e.StagingItem.Input;
				if (!keyEventArgs2.Handled && this._deadCharTextComposition != null && this._deadCharTextComposition.Stage == TextCompositionStage.Started)
				{
					keyEventArgs2.MarkDeadCharProcessed();
				}
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0009F7C4 File Offset: 0x0009DDC4
		private void PostProcessInput(object sender, ProcessInputEventArgs e)
		{
			if (e.StagingItem.Input.RoutedEvent == Keyboard.KeyUpEvent)
			{
				KeyEventArgs keyEventArgs = (KeyEventArgs)e.StagingItem.Input;
				if (!keyEventArgs.Handled)
				{
					if ((keyEventArgs.RealKey == Key.LeftAlt || keyEventArgs.RealKey == Key.RightAlt) && (keyEventArgs.KeyboardDevice.Modifiers & ModifierKeys.Alt) == ModifierKeys.None && this._altNumpadEntryMode)
					{
						this._altNumpadEntryMode = false;
						if (this._altNumpadEntry != 0)
						{
							this._altNumpadcomposition.ClearTexts();
							if (this._altNumpadConversionMode == AltNumpadConversionMode.OEMCodePage)
							{
								this._altNumpadcomposition.SetText(TextCompositionManager.GetCurrentOEMCPEncoding(this._altNumpadEntry));
							}
							else if (this._altNumpadConversionMode == AltNumpadConversionMode.DefaultCodePage || this._altNumpadConversionMode == AltNumpadConversionMode.HexDefaultCodePage)
							{
								this._altNumpadcomposition.SetText(TextCompositionManager.CharacterEncoding(InputLanguageManager.Current.CurrentInputLanguage.TextInfo.ANSICodePage, this._altNumpadEntry));
							}
							else if (this._altNumpadConversionMode == AltNumpadConversionMode.HexUnicode)
							{
								char[] value = new char[]
								{
									(char)this._altNumpadEntry
								};
								this._altNumpadcomposition.SetText(new string(value));
							}
						}
					}
				}
				else
				{
					this._altNumpadEntryMode = false;
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.PreviewTextInputStartEvent)
			{
				TextCompositionEventArgs textCompositionEventArgs = (TextCompositionEventArgs)e.StagingItem.Input;
				if (!textCompositionEventArgs.Handled)
				{
					e.PushInput(new TextCompositionEventArgs(textCompositionEventArgs.Device, textCompositionEventArgs.TextComposition)
					{
						RoutedEvent = TextCompositionManager.TextInputStartEvent,
						Source = textCompositionEventArgs.TextComposition.Source
					}, e.StagingItem);
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.PreviewTextInputUpdateEvent)
			{
				TextCompositionEventArgs textCompositionEventArgs2 = (TextCompositionEventArgs)e.StagingItem.Input;
				if (!textCompositionEventArgs2.Handled)
				{
					e.PushInput(new TextCompositionEventArgs(textCompositionEventArgs2.Device, textCompositionEventArgs2.TextComposition)
					{
						RoutedEvent = TextCompositionManager.TextInputUpdateEvent,
						Source = textCompositionEventArgs2.TextComposition.Source
					}, e.StagingItem);
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.PreviewTextInputEvent)
			{
				TextCompositionEventArgs textCompositionEventArgs3 = (TextCompositionEventArgs)e.StagingItem.Input;
				if (!textCompositionEventArgs3.Handled)
				{
					e.PushInput(new TextCompositionEventArgs(textCompositionEventArgs3.Device, textCompositionEventArgs3.TextComposition)
					{
						RoutedEvent = TextCompositionManager.TextInputEvent,
						Source = textCompositionEventArgs3.TextComposition.Source
					}, e.StagingItem);
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.TextInputStartEvent)
			{
				TextCompositionEventArgs textCompositionEventArgs4 = (TextCompositionEventArgs)e.StagingItem.Input;
				if (!textCompositionEventArgs4.Handled && textCompositionEventArgs4.TextComposition.AutoComplete == TextCompositionAutoComplete.On)
				{
					textCompositionEventArgs4.Handled = TextCompositionManager.UnsafeCompleteComposition(textCompositionEventArgs4.TextComposition);
				}
			}
			else if (e.StagingItem.Input.RoutedEvent == TextCompositionManager.TextInputUpdateEvent)
			{
				TextCompositionEventArgs textCompositionEventArgs5 = (TextCompositionEventArgs)e.StagingItem.Input;
				if (!textCompositionEventArgs5.Handled && textCompositionEventArgs5.TextComposition == this._deadCharTextComposition && this._deadCharTextComposition.Composed)
				{
					DeadCharTextComposition deadCharTextComposition = this._deadCharTextComposition;
					this._deadCharTextComposition = null;
					textCompositionEventArgs5.Handled = TextCompositionManager.UnsafeCompleteComposition(deadCharTextComposition);
				}
			}
			InputReportEventArgs inputReportEventArgs = e.StagingItem.Input as InputReportEventArgs;
			if (inputReportEventArgs != null && inputReportEventArgs.Report.Type == InputType.Text && inputReportEventArgs.RoutedEvent == InputManager.InputReportEvent)
			{
				RawTextInputReport rawTextInputReport = (RawTextInputReport)inputReportEventArgs.Report;
				string text = new string(rawTextInputReport.CharacterCode, 1);
				bool flag = false;
				if (this._altNumpadcomposition != null)
				{
					if (text.Equals(this._altNumpadcomposition.Text))
					{
						flag = true;
					}
					else
					{
						this._altNumpadcomposition.ClearTexts();
					}
					this._altNumpadcomposition.Complete();
					this.ClearAltnumpadComposition();
				}
				if (!flag)
				{
					if (rawTextInputReport.IsDeadCharacter)
					{
						this._deadCharTextComposition = new DeadCharTextComposition(this._inputManager, null, text, TextCompositionAutoComplete.Off, InputManager.Current.PrimaryKeyboardDevice);
						if (rawTextInputReport.IsSystemCharacter)
						{
							this._deadCharTextComposition.MakeSystem();
						}
						else if (rawTextInputReport.IsControlCharacter)
						{
							this._deadCharTextComposition.MakeControl();
						}
						inputReportEventArgs.Handled = TextCompositionManager.UnsafeStartComposition(this._deadCharTextComposition);
						return;
					}
					if (this._deadCharTextComposition != null)
					{
						inputReportEventArgs.Handled = this.CompleteDeadCharComposition(text, rawTextInputReport.IsSystemCharacter, rawTextInputReport.IsControlCharacter);
						return;
					}
					TextComposition textComposition = new TextComposition(this._inputManager, (IInputElement)e.StagingItem.Input.Source, text, TextCompositionAutoComplete.On, InputManager.Current.PrimaryKeyboardDevice);
					if (rawTextInputReport.IsSystemCharacter)
					{
						textComposition.MakeSystem();
					}
					else if (rawTextInputReport.IsControlCharacter)
					{
						textComposition.MakeControl();
					}
					inputReportEventArgs.Handled = TextCompositionManager.UnsafeStartComposition(textComposition);
				}
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0009FCC4 File Offset: 0x0009E2C4
		internal void CompleteDeadCharComposition()
		{
			this.CompleteDeadCharComposition(string.Empty, false, false);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0009FCD4 File Offset: 0x0009E2D4
		private bool CompleteDeadCharComposition(string inputText, bool isSystemCharacter, bool isControlCharacter)
		{
			if (this._deadCharTextComposition != null)
			{
				this._deadCharTextComposition.ClearTexts();
				this._deadCharTextComposition.SetText(inputText);
				this._deadCharTextComposition.Composed = true;
				if (isSystemCharacter)
				{
					this._deadCharTextComposition.MakeSystem();
				}
				else if (isControlCharacter)
				{
					this._deadCharTextComposition.MakeControl();
				}
				return TextCompositionManager.UnsafeUpdateComposition(this._deadCharTextComposition);
			}
			return false;
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0009FD38 File Offset: 0x0009E338
		private bool EnterAltNumpadEntryMode(Key key)
		{
			bool result = false;
			if ((key == Key.LeftAlt || key == Key.RightAlt) && !this._altNumpadEntryMode)
			{
				this._altNumpadEntryMode = true;
				this._altNumpadEntry = 0;
				this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
				result = true;
			}
			return result;
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0009FD74 File Offset: 0x0009E374
		private bool HandleAltNumpadEntry(Key key, int scanCode, bool isExtendedKey)
		{
			bool result = false;
			if (isExtendedKey)
			{
				return result;
			}
			if (!Keyboard.IsKeyDown(Key.LeftAlt) && !Keyboard.IsKeyDown(Key.RightAlt))
			{
				return false;
			}
			if (scanCode == 83)
			{
				if (TextCompositionManager.IsHexNumpadEnabled)
				{
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.HexDefaultCodePage;
					result = true;
				}
				else
				{
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
					result = false;
				}
			}
			else if (scanCode == 78)
			{
				if (TextCompositionManager.IsHexNumpadEnabled)
				{
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.HexUnicode;
					result = true;
				}
				else
				{
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
					result = false;
				}
			}
			else
			{
				int newEntry = this.GetNewEntry(key, scanCode);
				if (newEntry == -1)
				{
					this._altNumpadEntry = 0;
					this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
					result = false;
				}
				else
				{
					if (this._altNumpadEntry == 0 && newEntry == 0)
					{
						this._altNumpadConversionMode = AltNumpadConversionMode.DefaultCodePage;
					}
					if (this.HexConversionMode)
					{
						this._altNumpadEntry = this._altNumpadEntry * 16 + newEntry;
					}
					else
					{
						this._altNumpadEntry = this._altNumpadEntry * 10 + newEntry;
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0009FE64 File Offset: 0x0009E464
		private int GetNewEntry(Key key, int scanCode)
		{
			if (this.HexConversionMode)
			{
				switch (key)
				{
				case Key.D0:
					return 0;
				case Key.D1:
					return 1;
				case Key.D2:
					return 2;
				case Key.D3:
					return 3;
				case Key.D4:
					return 4;
				case Key.D5:
					return 5;
				case Key.D6:
					return 6;
				case Key.D7:
					return 7;
				case Key.D8:
					return 8;
				case Key.D9:
					return 9;
				case Key.A:
					return 10;
				case Key.B:
					return 11;
				case Key.C:
					return 12;
				case Key.D:
					return 13;
				case Key.E:
					return 14;
				case Key.F:
					return 15;
				}
			}
			return TextCompositionManager.NumpadScanCode.DigitFromScanCode(scanCode);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0009FEF4 File Offset: 0x0009E4F4
		private static byte[] ConvertCodeToByteArray(int codeEntry)
		{
			byte[] result;
			if (codeEntry > 255)
			{
				result = new byte[]
				{
					(byte)(codeEntry >> 8),
					(byte)codeEntry
				};
			}
			else
			{
				result = new byte[]
				{
					(byte)codeEntry
				};
			}
			return result;
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0009FF2B File Offset: 0x0009E52B
		private void ClearAltnumpadComposition()
		{
			this._altNumpadcomposition = null;
			this._altNumpadConversionMode = AltNumpadConversionMode.OEMCodePage;
			this._altNumpadEntry = 0;
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0009FF42 File Offset: 0x0009E542
		private bool HexConversionMode
		{
			get
			{
				return this._altNumpadConversionMode == AltNumpadConversionMode.HexDefaultCodePage || this._altNumpadConversionMode == AltNumpadConversionMode.HexUnicode;
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000BB7 RID: 2999 RVA: 0x0009FF5C File Offset: 0x0009E55C
		private static bool IsHexNumpadEnabled
		{
			get
			{
				if (!TextCompositionManager._isHexNumpadRegistryChecked)
				{
					RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Control Panel\\Input Method");
					if (registryKey != null)
					{
						object value = registryKey.GetValue("EnableHexNumpad");
						if (value is string && (string)value != "0")
						{
							TextCompositionManager._isHexNumpadEnabled = true;
						}
					}
					TextCompositionManager._isHexNumpadRegistryChecked = true;
				}
				return TextCompositionManager._isHexNumpadEnabled;
			}
		}

		// Token: 0x0400072B RID: 1835
		public static readonly RoutedEvent PreviewTextInputStartEvent = EventManager.RegisterRoutedEvent("PreviewTextInputStart", RoutingStrategy.Tunnel, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x0400072C RID: 1836
		public static readonly RoutedEvent TextInputStartEvent = EventManager.RegisterRoutedEvent("TextInputStart", RoutingStrategy.Bubble, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x0400072D RID: 1837
		public static readonly RoutedEvent PreviewTextInputUpdateEvent = EventManager.RegisterRoutedEvent("PreviewTextInputUpdate", RoutingStrategy.Tunnel, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x0400072E RID: 1838
		public static readonly RoutedEvent TextInputUpdateEvent = EventManager.RegisterRoutedEvent("TextInputUpdate", RoutingStrategy.Bubble, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x0400072F RID: 1839
		public static readonly RoutedEvent PreviewTextInputEvent = EventManager.RegisterRoutedEvent("PreviewTextInput", RoutingStrategy.Tunnel, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x04000730 RID: 1840
		public static readonly RoutedEvent TextInputEvent = EventManager.RegisterRoutedEvent("TextInput", RoutingStrategy.Bubble, typeof(TextCompositionEventHandler), typeof(TextCompositionManager));

		// Token: 0x04000731 RID: 1841
		private readonly InputManager _inputManager;

		// Token: 0x04000732 RID: 1842
		private DeadCharTextComposition _deadCharTextComposition;

		// Token: 0x04000733 RID: 1843
		private bool _altNumpadEntryMode;

		// Token: 0x04000734 RID: 1844
		private int _altNumpadEntry;

		// Token: 0x04000735 RID: 1845
		private AltNumpadConversionMode _altNumpadConversionMode;

		// Token: 0x04000736 RID: 1846
		private TextComposition _altNumpadcomposition;

		// Token: 0x04000737 RID: 1847
		private static bool _isHexNumpadRegistryChecked = false;

		// Token: 0x04000738 RID: 1848
		private static bool _isHexNumpadEnabled = false;

		// Token: 0x04000739 RID: 1849
		private const int EncodingBufferLen = 4;

		// Token: 0x020004D5 RID: 1237
		internal static class NumpadScanCode
		{
			// Token: 0x060032BC RID: 12988 RVA: 0x00134220 File Offset: 0x00132820
			internal static int DigitFromScanCode(int scanCode)
			{
				switch (scanCode)
				{
				case 71:
					return 7;
				case 72:
					return 8;
				case 73:
					return 9;
				case 75:
					return 4;
				case 76:
					return 5;
				case 77:
					return 6;
				case 79:
					return 1;
				case 80:
					return 2;
				case 81:
					return 3;
				case 82:
					return 0;
				}
				return -1;
			}

			// Token: 0x040020F8 RID: 8440
			internal const int NumpadDot = 83;

			// Token: 0x040020F9 RID: 8441
			internal const int NumpadPlus = 78;

			// Token: 0x040020FA RID: 8442
			internal const int Numpad0 = 82;

			// Token: 0x040020FB RID: 8443
			internal const int Numpad1 = 79;

			// Token: 0x040020FC RID: 8444
			internal const int Numpad2 = 80;

			// Token: 0x040020FD RID: 8445
			internal const int Numpad3 = 81;

			// Token: 0x040020FE RID: 8446
			internal const int Numpad4 = 75;

			// Token: 0x040020FF RID: 8447
			internal const int Numpad5 = 76;

			// Token: 0x04002100 RID: 8448
			internal const int Numpad6 = 77;

			// Token: 0x04002101 RID: 8449
			internal const int Numpad7 = 71;

			// Token: 0x04002102 RID: 8450
			internal const int Numpad8 = 72;

			// Token: 0x04002103 RID: 8451
			internal const int Numpad9 = 73;
		}
	}
}
