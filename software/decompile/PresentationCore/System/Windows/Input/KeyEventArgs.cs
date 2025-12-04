using System;
using System.ComponentModel;

namespace System.Windows.Input
{
	// Token: 0x020003BB RID: 955
	public class KeyEventArgs : KeyboardEventArgs
	{
		// Token: 0x0600275A RID: 10074 RVA: 0x0010D2D8 File Offset: 0x0010B8D8
		public KeyEventArgs(KeyboardDevice keyboard, PresentationSource inputSource, int timestamp, Key key) : base(keyboard, timestamp)
		{
			if (inputSource == null)
			{
				throw new ArgumentNullException("inputSource");
			}
			if (!Keyboard.IsValidKey(key))
			{
				throw new InvalidEnumArgumentException("key", (int)key, typeof(Key));
			}
			this._inputSource = inputSource;
			this._realKey = key;
			this._isRepeat = false;
			this.MarkNormal();
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x0600275B RID: 10075 RVA: 0x0010D337 File Offset: 0x0010B937
		public PresentationSource InputSource
		{
			get
			{
				return this.UnsafeInputSource;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x0600275C RID: 10076 RVA: 0x0010D33F File Offset: 0x0010B93F
		public Key Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x0600275D RID: 10077 RVA: 0x0010D347 File Offset: 0x0010B947
		internal Key RealKey
		{
			get
			{
				return this._realKey;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x0010D34F File Offset: 0x0010B94F
		public Key ImeProcessedKey
		{
			get
			{
				if (this._key != Key.ImeProcessed)
				{
					return Key.None;
				}
				return this._realKey;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x0600275F RID: 10079 RVA: 0x0010D366 File Offset: 0x0010B966
		public Key SystemKey
		{
			get
			{
				if (this._key != Key.System)
				{
					return Key.None;
				}
				return this._realKey;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06002760 RID: 10080 RVA: 0x0010D37D File Offset: 0x0010B97D
		public Key DeadCharProcessedKey
		{
			get
			{
				if (this._key != Key.DeadCharProcessed)
				{
					return Key.None;
				}
				return this._realKey;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06002761 RID: 10081 RVA: 0x0010D394 File Offset: 0x0010B994
		public KeyStates KeyStates
		{
			get
			{
				return base.KeyboardDevice.GetKeyStates(this._realKey);
			}
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x06002762 RID: 10082 RVA: 0x0010D3A7 File Offset: 0x0010B9A7
		public bool IsRepeat
		{
			get
			{
				return this._isRepeat;
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x0010D3AF File Offset: 0x0010B9AF
		public bool IsDown
		{
			get
			{
				return base.KeyboardDevice.IsKeyDown(this._realKey);
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002764 RID: 10084 RVA: 0x0010D3C2 File Offset: 0x0010B9C2
		public bool IsUp
		{
			get
			{
				return base.KeyboardDevice.IsKeyUp(this._realKey);
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0010D3D5 File Offset: 0x0010B9D5
		public bool IsToggled
		{
			get
			{
				return base.KeyboardDevice.IsKeyToggled(this._realKey);
			}
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x0010D3E8 File Offset: 0x0010B9E8
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((KeyEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x06002767 RID: 10087 RVA: 0x0010D3F7 File Offset: 0x0010B9F7
		internal void SetRepeat(bool newRepeatState)
		{
			this._isRepeat = newRepeatState;
		}

		// Token: 0x06002768 RID: 10088 RVA: 0x0010D400 File Offset: 0x0010BA00
		internal void MarkNormal()
		{
			this._key = this._realKey;
		}

		// Token: 0x06002769 RID: 10089 RVA: 0x0010D40E File Offset: 0x0010BA0E
		internal void MarkSystem()
		{
			this._key = Key.System;
		}

		// Token: 0x0600276A RID: 10090 RVA: 0x0010D41B File Offset: 0x0010BA1B
		internal void MarkImeProcessed()
		{
			this._key = Key.ImeProcessed;
		}

		// Token: 0x0600276B RID: 10091 RVA: 0x0010D428 File Offset: 0x0010BA28
		internal void MarkDeadCharProcessed()
		{
			this._key = Key.DeadCharProcessed;
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x0600276C RID: 10092 RVA: 0x0010D435 File Offset: 0x0010BA35
		internal PresentationSource UnsafeInputSource
		{
			get
			{
				return this._inputSource;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600276D RID: 10093 RVA: 0x0010D43D File Offset: 0x0010BA3D
		// (set) Token: 0x0600276E RID: 10094 RVA: 0x0010D445 File Offset: 0x0010BA45
		internal int ScanCode
		{
			get
			{
				return this._scanCode;
			}
			set
			{
				this._scanCode = value;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600276F RID: 10095 RVA: 0x0010D44E File Offset: 0x0010BA4E
		// (set) Token: 0x06002770 RID: 10096 RVA: 0x0010D456 File Offset: 0x0010BA56
		internal bool IsExtendedKey
		{
			get
			{
				return this._isExtendedKey;
			}
			set
			{
				this._isExtendedKey = value;
			}
		}

		// Token: 0x04001C47 RID: 7239
		private Key _realKey;

		// Token: 0x04001C48 RID: 7240
		private Key _key;

		// Token: 0x04001C49 RID: 7241
		private PresentationSource _inputSource;

		// Token: 0x04001C4A RID: 7242
		private bool _isRepeat;

		// Token: 0x04001C4B RID: 7243
		private int _scanCode;

		// Token: 0x04001C4C RID: 7244
		private bool _isExtendedKey;
	}
}
