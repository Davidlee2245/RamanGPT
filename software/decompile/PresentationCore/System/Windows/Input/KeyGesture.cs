using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x020004E4 RID: 1252
	[ValueSerializer(typeof(KeyGestureValueSerializer))]
	[TypeConverter(typeof(KeyGestureConverter))]
	public class KeyGesture : InputGesture
	{
		// Token: 0x06003336 RID: 13110 RVA: 0x0013536F File Offset: 0x0013396F
		public KeyGesture(Key key) : this(key, ModifierKeys.None)
		{
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x00135379 File Offset: 0x00133979
		public KeyGesture(Key key, ModifierKeys modifiers) : this(key, modifiers, string.Empty, true)
		{
		}

		// Token: 0x06003338 RID: 13112 RVA: 0x00135389 File Offset: 0x00133989
		public KeyGesture(Key key, ModifierKeys modifiers, string displayString) : this(key, modifiers, displayString, true)
		{
		}

		// Token: 0x06003339 RID: 13113 RVA: 0x00135395 File Offset: 0x00133995
		internal KeyGesture(Key key, ModifierKeys modifiers, bool validateGesture) : this(key, modifiers, string.Empty, validateGesture)
		{
		}

		// Token: 0x0600333A RID: 13114 RVA: 0x001353A8 File Offset: 0x001339A8
		private KeyGesture(Key key, ModifierKeys modifiers, string displayString, bool validateGesture)
		{
			if (!ModifierKeysConverter.IsDefinedModifierKeys(modifiers))
			{
				throw new InvalidEnumArgumentException("modifiers", (int)modifiers, typeof(ModifierKeys));
			}
			if (!KeyGesture.IsDefinedKey(key))
			{
				throw new InvalidEnumArgumentException("key", (int)key, typeof(Key));
			}
			if (displayString == null)
			{
				throw new ArgumentNullException("displayString");
			}
			if (validateGesture && !KeyGesture.IsValid(key, modifiers))
			{
				throw new NotSupportedException(SR.Get("KeyGesture_Invalid", new object[]
				{
					modifiers,
					key
				}));
			}
			this._modifiers = modifiers;
			this._key = key;
			this._displayString = displayString;
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x0600333B RID: 13115 RVA: 0x0013544F File Offset: 0x00133A4F
		public ModifierKeys Modifiers
		{
			get
			{
				return this._modifiers;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x0600333C RID: 13116 RVA: 0x00135457 File Offset: 0x00133A57
		public Key Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x0600333D RID: 13117 RVA: 0x0013545F File Offset: 0x00133A5F
		public string DisplayString
		{
			get
			{
				return this._displayString;
			}
		}

		// Token: 0x0600333E RID: 13118 RVA: 0x00135467 File Offset: 0x00133A67
		public string GetDisplayStringForCulture(CultureInfo culture)
		{
			if (!string.IsNullOrEmpty(this._displayString))
			{
				return this._displayString;
			}
			return (string)KeyGesture._keyGestureConverter.ConvertTo(null, culture, this, typeof(string));
		}

		// Token: 0x0600333F RID: 13119 RVA: 0x0013549C File Offset: 0x00133A9C
		public override bool Matches(object targetElement, InputEventArgs inputEventArgs)
		{
			KeyEventArgs keyEventArgs = inputEventArgs as KeyEventArgs;
			return keyEventArgs != null && KeyGesture.IsDefinedKey(keyEventArgs.Key) && this.Key == keyEventArgs.RealKey && this.Modifiers == Keyboard.Modifiers;
		}

		// Token: 0x06003340 RID: 13120 RVA: 0x0009F045 File Offset: 0x0009D645
		internal static bool IsDefinedKey(Key key)
		{
			return key >= Key.None && key <= Key.OemClear;
		}

		// Token: 0x06003341 RID: 13121 RVA: 0x001354E0 File Offset: 0x00133AE0
		internal static bool IsValid(Key key, ModifierKeys modifiers)
		{
			if ((key < Key.F1 || key > Key.F24) && (key < Key.NumPad0 || key > Key.Divide))
			{
				if ((modifiers & (ModifierKeys.Alt | ModifierKeys.Control | ModifierKeys.Windows)) != ModifierKeys.None)
				{
					return key - Key.LWin > 1 && key - Key.LeftCtrl > 3;
				}
				if ((key >= Key.D0 && key <= Key.D9) || (key >= Key.A && key <= Key.Z))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003342 RID: 13122 RVA: 0x00135530 File Offset: 0x00133B30
		internal static void AddGesturesFromResourceStrings(string keyGestures, string displayStrings, InputGestureCollection gestures)
		{
			while (!string.IsNullOrEmpty(keyGestures))
			{
				int num = keyGestures.IndexOf(";", StringComparison.Ordinal);
				string keyGestureToken;
				if (num >= 0)
				{
					keyGestureToken = keyGestures.Substring(0, num);
					keyGestures = keyGestures.Substring(num + 1);
				}
				else
				{
					keyGestureToken = keyGestures;
					keyGestures = string.Empty;
				}
				num = displayStrings.IndexOf(";", StringComparison.Ordinal);
				string keyDisplayString;
				if (num >= 0)
				{
					keyDisplayString = displayStrings.Substring(0, num);
					displayStrings = displayStrings.Substring(num + 1);
				}
				else
				{
					keyDisplayString = displayStrings;
					displayStrings = string.Empty;
				}
				KeyGesture keyGesture = KeyGesture.CreateFromResourceStrings(keyGestureToken, keyDisplayString);
				if (keyGesture != null)
				{
					gestures.Add(keyGesture);
				}
			}
		}

		// Token: 0x06003343 RID: 13123 RVA: 0x001355BA File Offset: 0x00133BBA
		internal static KeyGesture CreateFromResourceStrings(string keyGestureToken, string keyDisplayString)
		{
			if (!string.IsNullOrEmpty(keyDisplayString))
			{
				keyGestureToken = keyGestureToken + "," + keyDisplayString;
			}
			return KeyGesture._keyGestureConverter.ConvertFromInvariantString(keyGestureToken) as KeyGesture;
		}

		// Token: 0x04002158 RID: 8536
		private ModifierKeys _modifiers;

		// Token: 0x04002159 RID: 8537
		private Key _key;

		// Token: 0x0400215A RID: 8538
		private string _displayString;

		// Token: 0x0400215B RID: 8539
		private const string MULTIPLEGESTURE_DELIMITER = ";";

		// Token: 0x0400215C RID: 8540
		private static TypeConverter _keyGestureConverter = new KeyGestureConverter();
	}
}
