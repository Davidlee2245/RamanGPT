using System;

namespace System.Windows.Input
{
	// Token: 0x0200047C RID: 1148
	internal sealed class DeadCharTextComposition : TextComposition
	{
		// Token: 0x0600304C RID: 12364 RVA: 0x0012CE9F File Offset: 0x0012B49F
		internal DeadCharTextComposition(InputManager inputManager, IInputElement source, string text, TextCompositionAutoComplete autoComplete, InputDevice inputDevice) : base(inputManager, source, text, autoComplete, inputDevice)
		{
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x0012CEAE File Offset: 0x0012B4AE
		// (set) Token: 0x0600304E RID: 12366 RVA: 0x0012CEB6 File Offset: 0x0012B4B6
		internal bool Composed
		{
			get
			{
				return this._composed;
			}
			set
			{
				this._composed = value;
			}
		}

		// Token: 0x04001F6F RID: 8047
		private bool _composed;
	}
}
