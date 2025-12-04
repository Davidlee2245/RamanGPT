using System;
using System.ComponentModel;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200049D RID: 1181
	[FriendAccessAllowed]
	internal abstract class InputReport
	{
		// Token: 0x0600315B RID: 12635 RVA: 0x00130A94 File Offset: 0x0012F094
		protected InputReport(PresentationSource inputSource, InputType type, InputMode mode, int timestamp)
		{
			if (inputSource == null)
			{
				throw new ArgumentNullException("inputSource");
			}
			this.Validate_InputType(type);
			this.Validate_InputMode(mode);
			this._inputSource = new SecurityCriticalData<PresentationSource>(inputSource);
			this._type = type;
			this._mode = mode;
			this._timestamp = timestamp;
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x0600315C RID: 12636 RVA: 0x00130AE5 File Offset: 0x0012F0E5
		public PresentationSource InputSource
		{
			get
			{
				return this._inputSource.Value;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x0600315D RID: 12637 RVA: 0x00130AF2 File Offset: 0x0012F0F2
		public InputType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x0600315E RID: 12638 RVA: 0x00130AFA File Offset: 0x0012F0FA
		public InputMode Mode
		{
			get
			{
				return this._mode;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x0600315F RID: 12639 RVA: 0x00130B02 File Offset: 0x0012F102
		public int Timestamp
		{
			get
			{
				return this._timestamp;
			}
		}

		// Token: 0x06003160 RID: 12640 RVA: 0x00130B0A File Offset: 0x0012F10A
		private void Validate_InputMode(InputMode mode)
		{
			if (mode > InputMode.Sink)
			{
				throw new InvalidEnumArgumentException("mode", (int)mode, typeof(InputMode));
			}
		}

		// Token: 0x06003161 RID: 12641 RVA: 0x00130B26 File Offset: 0x0012F126
		private void Validate_InputType(InputType type)
		{
			if (type > InputType.Command)
			{
				throw new InvalidEnumArgumentException("type", (int)type, typeof(InputType));
			}
		}

		// Token: 0x04001FD5 RID: 8149
		private SecurityCriticalData<PresentationSource> _inputSource;

		// Token: 0x04001FD6 RID: 8150
		private InputType _type;

		// Token: 0x04001FD7 RID: 8151
		private InputMode _mode;

		// Token: 0x04001FD8 RID: 8152
		private int _timestamp;
	}
}
