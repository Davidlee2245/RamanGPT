using System;

namespace System.Windows.Input
{
	// Token: 0x02000472 RID: 1138
	public class NotifyInputEventArgs : EventArgs
	{
		// Token: 0x06003001 RID: 12289 RVA: 0x0009EB34 File Offset: 0x0009D134
		internal NotifyInputEventArgs()
		{
		}

		// Token: 0x06003002 RID: 12290 RVA: 0x0012C57A File Offset: 0x0012AB7A
		internal virtual void Reset(StagingAreaInputItem input, InputManager inputManager)
		{
			this._input = input;
			this._inputManager = inputManager;
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06003003 RID: 12291 RVA: 0x0012C58A File Offset: 0x0012AB8A
		public StagingAreaInputItem StagingItem
		{
			get
			{
				return this._input;
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x0012C592 File Offset: 0x0012AB92
		public InputManager InputManager
		{
			get
			{
				return this._inputManager;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06003005 RID: 12293 RVA: 0x0012C592 File Offset: 0x0012AB92
		internal InputManager UnsecureInputManager
		{
			get
			{
				return this._inputManager;
			}
		}

		// Token: 0x04001F40 RID: 8000
		private StagingAreaInputItem _input;

		// Token: 0x04001F41 RID: 8001
		private InputManager _inputManager;
	}
}
