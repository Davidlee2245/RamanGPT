using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002EE RID: 750
	internal sealed class PresenterMouseProcessor : IMouseProcessor2, IMouseProcessor
	{
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x0006556B File Offset: 0x0006376B
		private IMouseProcessor MouseProcessor
		{
			get
			{
				IIntellisenseSession topSession = this.intellisenseSessionStack.TopSession;
				return ((topSession != null) ? topSession.Presenter : null) as IMouseProcessor;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x00065589 File Offset: 0x00063789
		private IMouseProcessor2 MouseProcessor2
		{
			get
			{
				IIntellisenseSession topSession = this.intellisenseSessionStack.TopSession;
				return ((topSession != null) ? topSession.Presenter : null) as IMouseProcessor2;
			}
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x000655A7 File Offset: 0x000637A7
		public PresenterMouseProcessor(IIntellisenseSessionStack intellisenseSessionStack)
		{
			if (intellisenseSessionStack == null)
			{
				throw new ArgumentNullException("intellisenseSessionStack");
			}
			this.intellisenseSessionStack = intellisenseSessionStack;
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000655C5 File Offset: 0x000637C5
		void IMouseProcessor.PreprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			this.intellisenseSessionStack.CollapseAllSessions();
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x000655D2 File Offset: 0x000637D2
		void IMouseProcessor.PostprocessMouseLeftButtonDown(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseLeftButtonDown(e);
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x000655E5 File Offset: 0x000637E5
		void IMouseProcessor.PreprocessMouseRightButtonDown(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseRightButtonDown(e);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x000655F8 File Offset: 0x000637F8
		void IMouseProcessor.PostprocessMouseRightButtonDown(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseRightButtonDown(e);
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x0006560B File Offset: 0x0006380B
		void IMouseProcessor.PreprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseLeftButtonUp(e);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x0006561E File Offset: 0x0006381E
		void IMouseProcessor.PostprocessMouseLeftButtonUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseLeftButtonUp(e);
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x00065631 File Offset: 0x00063831
		void IMouseProcessor.PreprocessMouseRightButtonUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseRightButtonUp(e);
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x00065644 File Offset: 0x00063844
		void IMouseProcessor.PostprocessMouseRightButtonUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseRightButtonUp(e);
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x00065657 File Offset: 0x00063857
		void IMouseProcessor.PreprocessMouseUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseUp(e);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x0006566A File Offset: 0x0006386A
		void IMouseProcessor.PostprocessMouseUp(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseUp(e);
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x0006567D File Offset: 0x0006387D
		void IMouseProcessor.PreprocessMouseDown(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseDown(e);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x00065690 File Offset: 0x00063890
		void IMouseProcessor.PostprocessMouseDown(MouseButtonEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseDown(e);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000656A3 File Offset: 0x000638A3
		void IMouseProcessor.PreprocessMouseMove(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseMove(e);
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000656B6 File Offset: 0x000638B6
		void IMouseProcessor.PostprocessMouseMove(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseMove(e);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000656C9 File Offset: 0x000638C9
		void IMouseProcessor.PreprocessMouseWheel(MouseWheelEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseWheel(e);
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x000656DC File Offset: 0x000638DC
		void IMouseProcessor.PostprocessMouseWheel(MouseWheelEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseWheel(e);
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000656EF File Offset: 0x000638EF
		void IMouseProcessor.PreprocessMouseEnter(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseEnter(e);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00065702 File Offset: 0x00063902
		void IMouseProcessor.PostprocessMouseEnter(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseEnter(e);
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00065715 File Offset: 0x00063915
		void IMouseProcessor.PreprocessMouseLeave(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessMouseLeave(e);
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x00065728 File Offset: 0x00063928
		void IMouseProcessor.PostprocessMouseLeave(MouseEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessMouseLeave(e);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0006573B File Offset: 0x0006393B
		void IMouseProcessor.PreprocessDragLeave(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessDragLeave(e);
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x0006574E File Offset: 0x0006394E
		void IMouseProcessor.PostprocessDragLeave(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessDragLeave(e);
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x00065761 File Offset: 0x00063961
		void IMouseProcessor.PreprocessDragOver(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessDragOver(e);
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x00065774 File Offset: 0x00063974
		void IMouseProcessor.PostprocessDragOver(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessDragOver(e);
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00065787 File Offset: 0x00063987
		void IMouseProcessor.PreprocessDragEnter(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessDragEnter(e);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x0006579A File Offset: 0x0006399A
		void IMouseProcessor.PostprocessDragEnter(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessDragEnter(e);
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x000657AD File Offset: 0x000639AD
		void IMouseProcessor.PreprocessDrop(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessDrop(e);
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000657C0 File Offset: 0x000639C0
		void IMouseProcessor.PostprocessDrop(DragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessDrop(e);
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x000657D3 File Offset: 0x000639D3
		void IMouseProcessor.PreprocessQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessQueryContinueDrag(e);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x000657E6 File Offset: 0x000639E6
		void IMouseProcessor.PostprocessQueryContinueDrag(QueryContinueDragEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessQueryContinueDrag(e);
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x000657F9 File Offset: 0x000639F9
		void IMouseProcessor.PreprocessGiveFeedback(GiveFeedbackEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessGiveFeedback(e);
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0006580C File Offset: 0x00063A0C
		void IMouseProcessor.PostprocessGiveFeedback(GiveFeedbackEventArgs e)
		{
			IMouseProcessor mouseProcessor = this.MouseProcessor;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessGiveFeedback(e);
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0006581F File Offset: 0x00063A1F
		void IMouseProcessor2.PreprocessTouchDown(TouchEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessTouchDown(e);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00065832 File Offset: 0x00063A32
		void IMouseProcessor2.PostprocessTouchDown(TouchEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessTouchDown(e);
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00065845 File Offset: 0x00063A45
		void IMouseProcessor2.PreprocessTouchUp(TouchEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessTouchUp(e);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00065858 File Offset: 0x00063A58
		void IMouseProcessor2.PostprocessTouchUp(TouchEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessTouchUp(e);
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x0006586B File Offset: 0x00063A6B
		void IMouseProcessor2.PreprocessStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessStylusSystemGesture(e);
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0006587E File Offset: 0x00063A7E
		void IMouseProcessor2.PostprocessStylusSystemGesture(StylusSystemGestureEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessStylusSystemGesture(e);
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x00065891 File Offset: 0x00063A91
		void IMouseProcessor2.PreprocessManipulationInertiaStarting(ManipulationInertiaStartingEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessManipulationInertiaStarting(e);
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x000658A4 File Offset: 0x00063AA4
		void IMouseProcessor2.PostprocessManipulationInertiaStarting(ManipulationInertiaStartingEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessManipulationInertiaStarting(e);
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x000658B7 File Offset: 0x00063AB7
		void IMouseProcessor2.PreprocessManipulationStarting(ManipulationStartingEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessManipulationStarting(e);
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x000658CA File Offset: 0x00063ACA
		void IMouseProcessor2.PostprocessManipulationStarting(ManipulationStartingEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessManipulationStarting(e);
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x000658DD File Offset: 0x00063ADD
		void IMouseProcessor2.PreprocessManipulationDelta(ManipulationDeltaEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessManipulationDelta(e);
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x000658F0 File Offset: 0x00063AF0
		void IMouseProcessor2.PostprocessManipulationDelta(ManipulationDeltaEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessManipulationDelta(e);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x00065903 File Offset: 0x00063B03
		void IMouseProcessor2.PreprocessManipulationCompleted(ManipulationCompletedEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PreprocessManipulationCompleted(e);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x00065916 File Offset: 0x00063B16
		void IMouseProcessor2.PostprocessManipulationCompleted(ManipulationCompletedEventArgs e)
		{
			IMouseProcessor2 mouseProcessor = this.MouseProcessor2;
			if (mouseProcessor == null)
			{
				return;
			}
			mouseProcessor.PostprocessManipulationCompleted(e);
		}

		// Token: 0x040009A9 RID: 2473
		private readonly IIntellisenseSessionStack intellisenseSessionStack;
	}
}
