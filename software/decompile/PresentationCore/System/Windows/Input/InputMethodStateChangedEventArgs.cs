using System;

namespace System.Windows.Input
{
	// Token: 0x020004AA RID: 1194
	public class InputMethodStateChangedEventArgs : EventArgs
	{
		// Token: 0x06003189 RID: 12681 RVA: 0x00131026 File Offset: 0x0012F626
		internal InputMethodStateChangedEventArgs(InputMethodStateType statetype)
		{
			this._statetype = statetype;
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x0600318A RID: 12682 RVA: 0x00131035 File Offset: 0x0012F635
		public bool IsImeStateChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.ImeState;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x0600318B RID: 12683 RVA: 0x00131040 File Offset: 0x0012F640
		public bool IsMicrophoneStateChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.MicrophoneState;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600318C RID: 12684 RVA: 0x0013104B File Offset: 0x0012F64B
		public bool IsHandwritingStateChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.HandwritingState;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600318D RID: 12685 RVA: 0x00131056 File Offset: 0x0012F656
		public bool IsSpeechModeChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.SpeechMode;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600318E RID: 12686 RVA: 0x00131061 File Offset: 0x0012F661
		public bool IsImeConversionModeChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.ImeConversionModeValues;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600318F RID: 12687 RVA: 0x0013106C File Offset: 0x0012F66C
		public bool IsImeSentenceModeChanged
		{
			get
			{
				return this._statetype == InputMethodStateType.ImeSentenceModeValues;
			}
		}

		// Token: 0x04002012 RID: 8210
		private InputMethodStateType _statetype;
	}
}
