using System;
using System.Windows.Input;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020003C5 RID: 965
	public sealed class DragEventArgs : RoutedEventArgs
	{
		// Token: 0x060027B4 RID: 10164 RVA: 0x0010DADC File Offset: 0x0010C0DC
		internal DragEventArgs(IDataObject data, DragDropKeyStates dragDropKeyStates, DragDropEffects allowedEffects, DependencyObject target, Point point)
		{
			DragDrop.IsValidDragDropKeyStates(dragDropKeyStates);
			DragDrop.IsValidDragDropEffects(allowedEffects);
			this._data = data;
			this._dragDropKeyStates = dragDropKeyStates;
			this._allowedEffects = allowedEffects;
			this._target = target;
			this._dropPoint = point;
			this._effects = allowedEffects;
		}

		// Token: 0x060027B5 RID: 10165 RVA: 0x0010DB2C File Offset: 0x0010C12C
		public Point GetPosition(IInputElement relativeTo)
		{
			if (relativeTo == null)
			{
				throw new ArgumentNullException("relativeTo");
			}
			Point result = new Point(0.0, 0.0);
			if (this._target != null)
			{
				result = InputElement.TranslatePoint(this._dropPoint, this._target, (DependencyObject)relativeTo);
			}
			return result;
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x060027B6 RID: 10166 RVA: 0x0010DB81 File Offset: 0x0010C181
		public IDataObject Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x0010DB89 File Offset: 0x0010C189
		public DragDropKeyStates KeyStates
		{
			get
			{
				return this._dragDropKeyStates;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x060027B8 RID: 10168 RVA: 0x0010DB91 File Offset: 0x0010C191
		public DragDropEffects AllowedEffects
		{
			get
			{
				return this._allowedEffects;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x0010DB99 File Offset: 0x0010C199
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x0010DBA1 File Offset: 0x0010C1A1
		public DragDropEffects Effects
		{
			get
			{
				return this._effects;
			}
			set
			{
				if (!DragDrop.IsValidDragDropEffects(value))
				{
					throw new ArgumentException(SR.Get("DragDrop_DragDropEffectsInvalid", new object[]
					{
						"value"
					}));
				}
				this._effects = value;
			}
		}

		// Token: 0x060027BB RID: 10171 RVA: 0x0010DBD0 File Offset: 0x0010C1D0
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((DragEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C62 RID: 7266
		private IDataObject _data;

		// Token: 0x04001C63 RID: 7267
		private DragDropKeyStates _dragDropKeyStates;

		// Token: 0x04001C64 RID: 7268
		private DragDropEffects _allowedEffects;

		// Token: 0x04001C65 RID: 7269
		private DragDropEffects _effects;

		// Token: 0x04001C66 RID: 7270
		private DependencyObject _target;

		// Token: 0x04001C67 RID: 7271
		private Point _dropPoint;
	}
}
