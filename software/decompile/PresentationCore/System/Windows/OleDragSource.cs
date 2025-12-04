using System;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows
{
	// Token: 0x02000446 RID: 1094
	internal class OleDragSource : UnsafeNativeMethods.IOleDropSource
	{
		// Token: 0x06002EB3 RID: 11955 RVA: 0x00128667 File Offset: 0x00126C67
		public OleDragSource(DependencyObject dragSource)
		{
			this._dragSource = dragSource;
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x00128678 File Offset: 0x00126C78
		int UnsafeNativeMethods.IOleDropSource.OleQueryContinueDrag(int escapeKey, int grfkeyState)
		{
			bool escapePressed = false;
			if (escapeKey != 0)
			{
				escapePressed = true;
			}
			QueryContinueDragEventArgs queryContinueDragEventArgs = new QueryContinueDragEventArgs(escapePressed, (DragDropKeyStates)grfkeyState);
			this.RaiseQueryContinueDragEvent(queryContinueDragEventArgs);
			if (queryContinueDragEventArgs.Action == DragAction.Continue)
			{
				return 0;
			}
			if (queryContinueDragEventArgs.Action == DragAction.Drop)
			{
				return 262400;
			}
			if (queryContinueDragEventArgs.Action == DragAction.Cancel)
			{
				return 262401;
			}
			return 0;
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x001286C4 File Offset: 0x00126CC4
		int UnsafeNativeMethods.IOleDropSource.OleGiveFeedback(int effect)
		{
			GiveFeedbackEventArgs giveFeedbackEventArgs = new GiveFeedbackEventArgs((DragDropEffects)effect, false);
			this.RaiseGiveFeedbackEvent(giveFeedbackEventArgs);
			if (giveFeedbackEventArgs.UseDefaultCursors)
			{
				return 262402;
			}
			return 0;
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x001286F0 File Offset: 0x00126CF0
		private void RaiseQueryContinueDragEvent(QueryContinueDragEventArgs args)
		{
			args.RoutedEvent = DragDrop.PreviewQueryContinueDragEvent;
			if (this._dragSource is UIElement)
			{
				((UIElement)this._dragSource).RaiseEvent(args);
			}
			else if (this._dragSource is ContentElement)
			{
				((ContentElement)this._dragSource).RaiseEvent(args);
			}
			else
			{
				if (!(this._dragSource is UIElement3D))
				{
					throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "scope");
				}
				((UIElement3D)this._dragSource).RaiseEvent(args);
			}
			args.RoutedEvent = DragDrop.QueryContinueDragEvent;
			if (!args.Handled)
			{
				if (this._dragSource is UIElement)
				{
					((UIElement)this._dragSource).RaiseEvent(args);
				}
				else if (this._dragSource is ContentElement)
				{
					((ContentElement)this._dragSource).RaiseEvent(args);
				}
				else
				{
					if (!(this._dragSource is UIElement3D))
					{
						throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "scope");
					}
					((UIElement3D)this._dragSource).RaiseEvent(args);
				}
			}
			if (!args.Handled)
			{
				this.OnDefaultQueryContinueDrag(args);
			}
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x00128814 File Offset: 0x00126E14
		private void RaiseGiveFeedbackEvent(GiveFeedbackEventArgs args)
		{
			args.RoutedEvent = DragDrop.PreviewGiveFeedbackEvent;
			if (this._dragSource is UIElement)
			{
				((UIElement)this._dragSource).RaiseEvent(args);
			}
			else if (this._dragSource is ContentElement)
			{
				((ContentElement)this._dragSource).RaiseEvent(args);
			}
			else
			{
				if (!(this._dragSource is UIElement3D))
				{
					throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "scope");
				}
				((UIElement3D)this._dragSource).RaiseEvent(args);
			}
			args.RoutedEvent = DragDrop.GiveFeedbackEvent;
			if (!args.Handled)
			{
				if (this._dragSource is UIElement)
				{
					((UIElement)this._dragSource).RaiseEvent(args);
				}
				else if (this._dragSource is ContentElement)
				{
					((ContentElement)this._dragSource).RaiseEvent(args);
				}
				else
				{
					if (!(this._dragSource is UIElement3D))
					{
						throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "scope");
					}
					((UIElement3D)this._dragSource).RaiseEvent(args);
				}
			}
			if (!args.Handled)
			{
				this.OnDefaultGiveFeedback(args);
			}
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x00128938 File Offset: 0x00126F38
		private void OnDefaultQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			int num = 0;
			if ((e.KeyStates & DragDropKeyStates.LeftMouseButton) == DragDropKeyStates.LeftMouseButton)
			{
				num++;
			}
			if ((e.KeyStates & DragDropKeyStates.MiddleMouseButton) == DragDropKeyStates.MiddleMouseButton)
			{
				num++;
			}
			if ((e.KeyStates & DragDropKeyStates.RightMouseButton) == DragDropKeyStates.RightMouseButton)
			{
				num++;
			}
			e.Action = DragAction.Continue;
			if (e.EscapePressed || num >= 2)
			{
				e.Action = DragAction.Cancel;
				return;
			}
			if (num == 0)
			{
				e.Action = DragAction.Drop;
			}
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x0012899B File Offset: 0x00126F9B
		private void OnDefaultGiveFeedback(GiveFeedbackEventArgs e)
		{
			e.UseDefaultCursors = true;
		}

		// Token: 0x04001EDC RID: 7900
		private DependencyObject _dragSource;
	}
}
