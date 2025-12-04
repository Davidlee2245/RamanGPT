using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004A9 RID: 1193
	internal class InputMethodEventTypeInfo
	{
		// Token: 0x06003182 RID: 12674 RVA: 0x00130EF5 File Offset: 0x0012F4F5
		internal InputMethodEventTypeInfo(InputMethodStateType type, Guid guid, CompartmentScope scope)
		{
			this._inputmethodstatetype = type;
			this._guid = guid;
			this._scope = scope;
		}

		// Token: 0x06003183 RID: 12675 RVA: 0x00130F14 File Offset: 0x0012F514
		internal static InputMethodStateType ToType(ref Guid rguid)
		{
			for (int i = 0; i < InputMethodEventTypeInfo._iminfo.Length; i++)
			{
				InputMethodEventTypeInfo inputMethodEventTypeInfo = InputMethodEventTypeInfo._iminfo[i];
				if (rguid == inputMethodEventTypeInfo._guid)
				{
					return inputMethodEventTypeInfo._inputmethodstatetype;
				}
			}
			return InputMethodStateType.Invalid;
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06003184 RID: 12676 RVA: 0x00130F56 File Offset: 0x0012F556
		internal InputMethodStateType Type
		{
			get
			{
				return this._inputmethodstatetype;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06003185 RID: 12677 RVA: 0x00130F5E File Offset: 0x0012F55E
		internal Guid Guid
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06003186 RID: 12678 RVA: 0x00130F66 File Offset: 0x0012F566
		internal CompartmentScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06003187 RID: 12679 RVA: 0x00130F6E File Offset: 0x0012F56E
		internal static InputMethodEventTypeInfo[] InfoList
		{
			get
			{
				return InputMethodEventTypeInfo._iminfo;
			}
		}

		// Token: 0x04002008 RID: 8200
		private static readonly InputMethodEventTypeInfo _iminfoImeState = new InputMethodEventTypeInfo(InputMethodStateType.ImeState, UnsafeNativeMethods.GUID_COMPARTMENT_KEYBOARD_OPENCLOSE, CompartmentScope.Thread);

		// Token: 0x04002009 RID: 8201
		private static readonly InputMethodEventTypeInfo _iminfoHandwritingState = new InputMethodEventTypeInfo(InputMethodStateType.HandwritingState, UnsafeNativeMethods.GUID_COMPARTMENT_HANDWRITING_OPENCLOSE, CompartmentScope.Thread);

		// Token: 0x0400200A RID: 8202
		private static readonly InputMethodEventTypeInfo _iminfoMicrophoneState = new InputMethodEventTypeInfo(InputMethodStateType.MicrophoneState, UnsafeNativeMethods.GUID_COMPARTMENT_SPEECH_OPENCLOSE, CompartmentScope.Global);

		// Token: 0x0400200B RID: 8203
		private static readonly InputMethodEventTypeInfo _iminfoSpeechMode = new InputMethodEventTypeInfo(InputMethodStateType.SpeechMode, UnsafeNativeMethods.GUID_COMPARTMENT_SPEECH_GLOBALSTATE, CompartmentScope.Global);

		// Token: 0x0400200C RID: 8204
		private static readonly InputMethodEventTypeInfo _iminfoImeConversionMode = new InputMethodEventTypeInfo(InputMethodStateType.ImeConversionModeValues, UnsafeNativeMethods.GUID_COMPARTMENT_KEYBOARD_INPUTMODE_CONVERSION, CompartmentScope.Thread);

		// Token: 0x0400200D RID: 8205
		private static readonly InputMethodEventTypeInfo _iminfoImeSentenceMode = new InputMethodEventTypeInfo(InputMethodStateType.ImeSentenceModeValues, UnsafeNativeMethods.GUID_COMPARTMENT_KEYBOARD_INPUTMODE_SENTENCE, CompartmentScope.Thread);

		// Token: 0x0400200E RID: 8206
		private static readonly InputMethodEventTypeInfo[] _iminfo = new InputMethodEventTypeInfo[]
		{
			InputMethodEventTypeInfo._iminfoImeState,
			InputMethodEventTypeInfo._iminfoHandwritingState,
			InputMethodEventTypeInfo._iminfoMicrophoneState,
			InputMethodEventTypeInfo._iminfoSpeechMode,
			InputMethodEventTypeInfo._iminfoImeConversionMode,
			InputMethodEventTypeInfo._iminfoImeSentenceMode
		};

		// Token: 0x0400200F RID: 8207
		private InputMethodStateType _inputmethodstatetype;

		// Token: 0x04002010 RID: 8208
		private Guid _guid;

		// Token: 0x04002011 RID: 8209
		private CompartmentScope _scope;
	}
}
