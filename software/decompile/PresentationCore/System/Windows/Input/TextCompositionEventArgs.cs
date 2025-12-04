using System;

namespace System.Windows.Input
{
	// Token: 0x02000101 RID: 257
	public class TextCompositionEventArgs : InputEventArgs
	{
		// Token: 0x06000C59 RID: 3161 RVA: 0x000A1D2D File Offset: 0x000A032D
		public TextCompositionEventArgs(InputDevice inputDevice, TextComposition composition) : base(inputDevice, Environment.TickCount)
		{
			if (composition == null)
			{
				throw new ArgumentNullException("composition");
			}
			this._composition = composition;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x000A1D50 File Offset: 0x000A0350
		public TextComposition TextComposition
		{
			get
			{
				return this._composition;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x000A1D58 File Offset: 0x000A0358
		public string Text
		{
			get
			{
				return this._composition.Text;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x000A1D65 File Offset: 0x000A0365
		public string SystemText
		{
			get
			{
				return this._composition.SystemText;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x000A1D72 File Offset: 0x000A0372
		public string ControlText
		{
			get
			{
				return this._composition.ControlText;
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x000A1D7F File Offset: 0x000A037F
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((TextCompositionEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x0400077E RID: 1918
		private TextComposition _composition;
	}
}
