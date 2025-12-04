using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200046F RID: 1135
	public class ProcessInputEventArgs : NotifyInputEventArgs
	{
		// Token: 0x06002FF1 RID: 12273 RVA: 0x0012C438 File Offset: 0x0012AA38
		internal ProcessInputEventArgs()
		{
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x0012C440 File Offset: 0x0012AA40
		internal override void Reset(StagingAreaInputItem input, InputManager inputManager)
		{
			this._allowAccessToStagingArea = true;
			base.Reset(input, inputManager);
		}

		// Token: 0x06002FF3 RID: 12275 RVA: 0x0012C451 File Offset: 0x0012AA51
		public StagingAreaInputItem PushInput(InputEventArgs input, StagingAreaInputItem promote)
		{
			if (!this._allowAccessToStagingArea)
			{
				throw new InvalidOperationException(SR.Get("NotAllowedToAccessStagingArea"));
			}
			return base.UnsecureInputManager.PushInput(input, promote);
		}

		// Token: 0x06002FF4 RID: 12276 RVA: 0x0012C478 File Offset: 0x0012AA78
		public StagingAreaInputItem PushInput(StagingAreaInputItem input)
		{
			if (!this._allowAccessToStagingArea)
			{
				throw new InvalidOperationException(SR.Get("NotAllowedToAccessStagingArea"));
			}
			return base.UnsecureInputManager.PushInput(input);
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x0012C49E File Offset: 0x0012AA9E
		public StagingAreaInputItem PopInput()
		{
			if (!this._allowAccessToStagingArea)
			{
				throw new InvalidOperationException(SR.Get("NotAllowedToAccessStagingArea"));
			}
			return base.UnsecureInputManager.PopInput();
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x0012C4C3 File Offset: 0x0012AAC3
		public StagingAreaInputItem PeekInput()
		{
			if (!this._allowAccessToStagingArea)
			{
				throw new InvalidOperationException(SR.Get("NotAllowedToAccessStagingArea"));
			}
			return base.UnsecureInputManager.PeekInput();
		}

		// Token: 0x04001F3C RID: 7996
		private bool _allowAccessToStagingArea;
	}
}
