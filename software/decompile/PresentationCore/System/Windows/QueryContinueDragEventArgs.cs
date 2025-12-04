using System;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020003C1 RID: 961
	public sealed class QueryContinueDragEventArgs : RoutedEventArgs
	{
		// Token: 0x060027A1 RID: 10145 RVA: 0x0010DA21 File Offset: 0x0010C021
		internal QueryContinueDragEventArgs(bool escapePressed, DragDropKeyStates dragDropKeyStates)
		{
			DragDrop.IsValidDragDropKeyStates(dragDropKeyStates);
			this._escapePressed = escapePressed;
			this._dragDropKeyStates = dragDropKeyStates;
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x060027A2 RID: 10146 RVA: 0x0010DA3E File Offset: 0x0010C03E
		public bool EscapePressed
		{
			get
			{
				return this._escapePressed;
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x0010DA46 File Offset: 0x0010C046
		public DragDropKeyStates KeyStates
		{
			get
			{
				return this._dragDropKeyStates;
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x060027A4 RID: 10148 RVA: 0x0010DA4E File Offset: 0x0010C04E
		// (set) Token: 0x060027A5 RID: 10149 RVA: 0x0010DA56 File Offset: 0x0010C056
		public DragAction Action
		{
			get
			{
				return this._action;
			}
			set
			{
				if (!DragDrop.IsValidDragAction(value))
				{
					throw new ArgumentException(SR.Get("DragDrop_DragActionInvalid", new object[]
					{
						"value"
					}));
				}
				this._action = value;
			}
		}

		// Token: 0x060027A6 RID: 10150 RVA: 0x0010DA85 File Offset: 0x0010C085
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((QueryContinueDragEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C5D RID: 7261
		private bool _escapePressed;

		// Token: 0x04001C5E RID: 7262
		private DragDropKeyStates _dragDropKeyStates;

		// Token: 0x04001C5F RID: 7263
		private DragAction _action;
	}
}
