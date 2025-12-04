using System;

namespace System.Windows.Input
{
	// Token: 0x02000496 RID: 1174
	public sealed class PreProcessInputEventArgs : ProcessInputEventArgs
	{
		// Token: 0x06003142 RID: 12610 RVA: 0x00130893 File Offset: 0x0012EE93
		internal PreProcessInputEventArgs()
		{
		}

		// Token: 0x06003143 RID: 12611 RVA: 0x0013089B File Offset: 0x0012EE9B
		internal override void Reset(StagingAreaInputItem input, InputManager inputManager)
		{
			this._canceled = false;
			base.Reset(input, inputManager);
		}

		// Token: 0x06003144 RID: 12612 RVA: 0x001308AC File Offset: 0x0012EEAC
		public void Cancel()
		{
			this._canceled = true;
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x001308B5 File Offset: 0x0012EEB5
		public bool Canceled
		{
			get
			{
				return this._canceled;
			}
		}

		// Token: 0x04001FD0 RID: 8144
		private bool _canceled;
	}
}
