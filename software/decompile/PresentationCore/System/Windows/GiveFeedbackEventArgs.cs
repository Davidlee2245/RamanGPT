using System;

namespace System.Windows
{
	// Token: 0x020003C3 RID: 963
	public sealed class GiveFeedbackEventArgs : RoutedEventArgs
	{
		// Token: 0x060027AB RID: 10155 RVA: 0x0010DA94 File Offset: 0x0010C094
		internal GiveFeedbackEventArgs(DragDropEffects effects, bool useDefaultCursors)
		{
			DragDrop.IsValidDragDropEffects(effects);
			this._effects = effects;
			this._useDefaultCursors = useDefaultCursors;
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x0010DAB1 File Offset: 0x0010C0B1
		public DragDropEffects Effects
		{
			get
			{
				return this._effects;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x060027AD RID: 10157 RVA: 0x0010DAB9 File Offset: 0x0010C0B9
		// (set) Token: 0x060027AE RID: 10158 RVA: 0x0010DAC1 File Offset: 0x0010C0C1
		public bool UseDefaultCursors
		{
			get
			{
				return this._useDefaultCursors;
			}
			set
			{
				this._useDefaultCursors = value;
			}
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x0010DACA File Offset: 0x0010C0CA
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((GiveFeedbackEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C60 RID: 7264
		private DragDropEffects _effects;

		// Token: 0x04001C61 RID: 7265
		private bool _useDefaultCursors;
	}
}
