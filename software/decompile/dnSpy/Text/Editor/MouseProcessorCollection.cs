using System;
using System.Windows;
using System.Windows.Input;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012F RID: 303
	internal sealed class MouseProcessorCollection : IDisposable
	{
		// Token: 0x060009C1 RID: 2497 RVA: 0x0002CBAC File Offset: 0x0002ADAC
		public MouseProcessorCollection(UIElement mouseElement, UIElement manipulationElement, DefaultMouseProcessor defaultMouseProcessor, IMouseProcessor[] mouseProcessors, Func<MouseEventArgs, bool> allowEvent)
		{
			if (mouseElement == null)
			{
				throw new ArgumentNullException("mouseElement");
			}
			this.mouseElement = mouseElement;
			this.manipulationElement = manipulationElement;
			if (defaultMouseProcessor == null)
			{
				throw new ArgumentNullException("defaultMouseProcessor");
			}
			this.defaultMouseProcessor = defaultMouseProcessor;
			if (mouseProcessors == null)
			{
				throw new ArgumentNullException("mouseProcessors");
			}
			this.mouseProcessors = mouseProcessors;
			this.allowEvent = (allowEvent ?? MouseProcessorCollection.defaultAllowEvent);
			mouseElement.AddHandler(UIElement.QueryContinueDragEvent, new QueryContinueDragEventHandler(this.MouseElement_QueryContinueDrag), true);
			mouseElement.AddHandler(UIElement.MouseWheelEvent, new MouseWheelEventHandler(this.MouseElement_MouseWheel), true);
			mouseElement.AddHandler(UIElement.MouseUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseUp), true);
			mouseElement.AddHandler(UIElement.MouseRightButtonUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseRightButtonUp), true);
			mouseElement.AddHandler(UIElement.MouseRightButtonDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseRightButtonDown), true);
			mouseElement.AddHandler(UIElement.MouseMoveEvent, new MouseEventHandler(this.MouseElement_MouseMove), true);
			mouseElement.AddHandler(UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseLeftButtonUp), true);
			mouseElement.AddHandler(UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseLeftButtonDown), true);
			mouseElement.AddHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.MouseElement_MouseLeave), true);
			mouseElement.AddHandler(UIElement.MouseEnterEvent, new MouseEventHandler(this.MouseElement_MouseEnter), true);
			mouseElement.AddHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseDown), true);
			mouseElement.AddHandler(UIElement.GiveFeedbackEvent, new GiveFeedbackEventHandler(this.MouseElement_GiveFeedback), true);
			mouseElement.AddHandler(UIElement.DropEvent, new DragEventHandler(this.MouseElement_Drop), true);
			mouseElement.AddHandler(UIElement.DragOverEvent, new DragEventHandler(this.MouseElement_DragOver), true);
			mouseElement.AddHandler(UIElement.DragLeaveEvent, new DragEventHandler(this.MouseElement_DragLeave), true);
			mouseElement.AddHandler(UIElement.DragEnterEvent, new DragEventHandler(this.MouseElement_DragEnter), true);
			if (manipulationElement != null)
			{
				manipulationElement.AddHandler(UIElement.TouchUpEvent, new EventHandler<TouchEventArgs>(this.ManipulationElement_TouchUp), true);
				manipulationElement.AddHandler(UIElement.TouchDownEvent, new EventHandler<TouchEventArgs>(this.ManipulationElement_TouchDown), true);
				manipulationElement.AddHandler(UIElement.StylusSystemGestureEvent, new StylusSystemGestureEventHandler(this.ManipulationElement_StylusSystemGesture), true);
				manipulationElement.AddHandler(UIElement.ManipulationStartingEvent, new EventHandler<ManipulationStartingEventArgs>(this.ManipulationElement_ManipulationStarting), true);
				manipulationElement.AddHandler(UIElement.ManipulationInertiaStartingEvent, new EventHandler<ManipulationInertiaStartingEventArgs>(this.ManipulationElement_ManipulationInertiaStarting), true);
				manipulationElement.AddHandler(UIElement.ManipulationDeltaEvent, new EventHandler<ManipulationDeltaEventArgs>(this.ManipulationElement_ManipulationDelta), true);
				manipulationElement.AddHandler(UIElement.ManipulationCompletedEvent, new EventHandler<ManipulationCompletedEventArgs>(this.ManipulationElement_ManipulationCompleted), true);
			}
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x0002CE48 File Offset: 0x0002B048
		private void MouseElement_DragEnter(object sender, DragEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessDragEnter(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnDragEnter(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragEnter(e);
			}
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x0002CEB0 File Offset: 0x0002B0B0
		private void MouseElement_DragLeave(object sender, DragEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessDragLeave(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnDragLeave(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragLeave(e);
			}
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0002CF18 File Offset: 0x0002B118
		private void MouseElement_DragOver(object sender, DragEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessDragOver(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnDragOver(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragOver(e);
			}
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x0002CF80 File Offset: 0x0002B180
		private void MouseElement_Drop(object sender, DragEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessDrop(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnDrop(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDrop(e);
			}
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x0002CFE8 File Offset: 0x0002B1E8
		private void MouseElement_GiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessGiveFeedback(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnGiveFeedback(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessGiveFeedback(e);
			}
		}

		// Token: 0x060009C7 RID: 2503 RVA: 0x0002D050 File Offset: 0x0002B250
		private bool TryFocusMouseElement(bool handled)
		{
			if (!this.mouseElement.Focusable)
			{
				return false;
			}
			if (!handled || !this.mouseElement.IsKeyboardFocusWithin)
			{
				this.mouseElement.Focus();
				return true;
			}
			return false;
		}

		// Token: 0x060009C8 RID: 2504 RVA: 0x0002D080 File Offset: 0x0002B280
		private void MouseElement_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = e.ChangedButton != MouseButton.Left && e.ChangedButton != MouseButton.Right && this.TryFocusMouseElement(e.Handled);
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseDown(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseDown(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x060009C9 RID: 2505 RVA: 0x0002D128 File Offset: 0x0002B328
		private void MouseElement_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseEnter(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseEnter(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseEnter(e);
			}
		}

		// Token: 0x060009CA RID: 2506 RVA: 0x0002D1A0 File Offset: 0x0002B3A0
		private void MouseElement_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseLeave(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseLeave(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeave(e);
			}
		}

		// Token: 0x060009CB RID: 2507 RVA: 0x0002D218 File Offset: 0x0002B418
		private void MouseElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = this.TryFocusMouseElement(e.Handled);
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseLeftButtonDown(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseLeftButtonDown(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeftButtonDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x060009CC RID: 2508 RVA: 0x0002D2AC File Offset: 0x0002B4AC
		private void MouseElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseLeftButtonUp(e);
			}
			this.defaultMouseProcessor.OnMouseLeftButtonUp(sender, e);
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeftButtonUp(e);
			}
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0002D31C File Offset: 0x0002B51C
		private void MouseElement_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseMove(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseMove(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseMove(e);
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x0002D394 File Offset: 0x0002B594
		private void MouseElement_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = this.TryFocusMouseElement(e.Handled);
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseRightButtonDown(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseRightButtonDown(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseRightButtonDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002D428 File Offset: 0x0002B628
		private void MouseElement_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseRightButtonUp(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseRightButtonUp(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseRightButtonUp(e);
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x0002D4A0 File Offset: 0x0002B6A0
		private void MouseElement_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseUp(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseUp(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseUp(e);
			}
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0002D518 File Offset: 0x0002B718
		private void MouseElement_MouseWheel(object sender, MouseWheelEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseWheel(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnMouseWheel(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseWheel(e);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x0002D590 File Offset: 0x0002B790
		private void MouseElement_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessQueryContinueDrag(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnQueryContinueDrag(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessQueryContinueDrag(e);
			}
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x0002D5F8 File Offset: 0x0002B7F8
		private void ManipulationElement_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessManipulationCompleted(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationCompleted(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessManipulationCompleted(e);
				}
			}
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x0002D678 File Offset: 0x0002B878
		private void ManipulationElement_ManipulationDelta(object sender, ManipulationDeltaEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessManipulationDelta(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationDelta(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessManipulationDelta(e);
				}
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0002D6F8 File Offset: 0x0002B8F8
		private void ManipulationElement_ManipulationInertiaStarting(object sender, ManipulationInertiaStartingEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessManipulationInertiaStarting(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationInertiaStarting(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessManipulationInertiaStarting(e);
				}
			}
		}

		// Token: 0x060009D6 RID: 2518 RVA: 0x0002D778 File Offset: 0x0002B978
		private void ManipulationElement_ManipulationStarting(object sender, ManipulationStartingEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessManipulationStarting(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationStarting(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessManipulationStarting(e);
				}
			}
		}

		// Token: 0x060009D7 RID: 2519 RVA: 0x0002D7F8 File Offset: 0x0002B9F8
		private void ManipulationElement_StylusSystemGesture(object sender, StylusSystemGestureEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessStylusSystemGesture(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnStylusSystemGesture(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessStylusSystemGesture(e);
				}
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0002D878 File Offset: 0x0002BA78
		private void ManipulationElement_TouchDown(object sender, TouchEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessTouchDown(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnTouchDown(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessTouchDown(e);
				}
			}
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0002D8F8 File Offset: 0x0002BAF8
		private void ManipulationElement_TouchUp(object sender, TouchEventArgs e)
		{
			foreach (IMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				IMouseProcessor2 mouseProcessor = i as IMouseProcessor2;
				if (mouseProcessor != null)
				{
					mouseProcessor.PreprocessTouchUp(e);
				}
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnTouchUp(sender, e);
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				IMouseProcessor2 mouseProcessor2 = array[j] as IMouseProcessor2;
				if (mouseProcessor2 != null)
				{
					mouseProcessor2.PostprocessTouchUp(e);
				}
			}
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0002D978 File Offset: 0x0002BB78
		public void Dispose()
		{
			this.mouseElement.RemoveHandler(UIElement.QueryContinueDragEvent, new QueryContinueDragEventHandler(this.MouseElement_QueryContinueDrag));
			this.mouseElement.RemoveHandler(UIElement.MouseWheelEvent, new MouseWheelEventHandler(this.MouseElement_MouseWheel));
			this.mouseElement.RemoveHandler(UIElement.MouseUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseUp));
			this.mouseElement.RemoveHandler(UIElement.MouseRightButtonUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseRightButtonUp));
			this.mouseElement.RemoveHandler(UIElement.MouseRightButtonDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseRightButtonDown));
			this.mouseElement.RemoveHandler(UIElement.MouseMoveEvent, new MouseEventHandler(this.MouseElement_MouseMove));
			this.mouseElement.RemoveHandler(UIElement.MouseLeftButtonUpEvent, new MouseButtonEventHandler(this.MouseElement_MouseLeftButtonUp));
			this.mouseElement.RemoveHandler(UIElement.MouseLeftButtonDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseLeftButtonDown));
			this.mouseElement.RemoveHandler(UIElement.MouseLeaveEvent, new MouseEventHandler(this.MouseElement_MouseLeave));
			this.mouseElement.RemoveHandler(UIElement.MouseEnterEvent, new MouseEventHandler(this.MouseElement_MouseEnter));
			this.mouseElement.RemoveHandler(UIElement.MouseDownEvent, new MouseButtonEventHandler(this.MouseElement_MouseDown));
			this.mouseElement.RemoveHandler(UIElement.GiveFeedbackEvent, new GiveFeedbackEventHandler(this.MouseElement_GiveFeedback));
			this.mouseElement.RemoveHandler(UIElement.DropEvent, new DragEventHandler(this.MouseElement_Drop));
			this.mouseElement.RemoveHandler(UIElement.DragOverEvent, new DragEventHandler(this.MouseElement_DragOver));
			this.mouseElement.RemoveHandler(UIElement.DragLeaveEvent, new DragEventHandler(this.MouseElement_DragLeave));
			this.mouseElement.RemoveHandler(UIElement.DragEnterEvent, new DragEventHandler(this.MouseElement_DragEnter));
			if (this.manipulationElement != null)
			{
				this.manipulationElement.RemoveHandler(UIElement.TouchUpEvent, new EventHandler<TouchEventArgs>(this.ManipulationElement_TouchUp));
				this.manipulationElement.RemoveHandler(UIElement.TouchDownEvent, new EventHandler<TouchEventArgs>(this.ManipulationElement_TouchDown));
				this.manipulationElement.RemoveHandler(UIElement.StylusSystemGestureEvent, new StylusSystemGestureEventHandler(this.ManipulationElement_StylusSystemGesture));
				this.manipulationElement.RemoveHandler(UIElement.ManipulationStartingEvent, new EventHandler<ManipulationStartingEventArgs>(this.ManipulationElement_ManipulationStarting));
				this.manipulationElement.RemoveHandler(UIElement.ManipulationInertiaStartingEvent, new EventHandler<ManipulationInertiaStartingEventArgs>(this.ManipulationElement_ManipulationInertiaStarting));
				this.manipulationElement.RemoveHandler(UIElement.ManipulationDeltaEvent, new EventHandler<ManipulationDeltaEventArgs>(this.ManipulationElement_ManipulationDelta));
				this.manipulationElement.RemoveHandler(UIElement.ManipulationCompletedEvent, new EventHandler<ManipulationCompletedEventArgs>(this.ManipulationElement_ManipulationCompleted));
			}
			IMouseProcessor[] array = this.mouseProcessors;
			for (int i = 0; i < array.Length; i++)
			{
				IDisposable disposable = array[i] as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x04000348 RID: 840
		private readonly UIElement mouseElement;

		// Token: 0x04000349 RID: 841
		private readonly UIElement manipulationElement;

		// Token: 0x0400034A RID: 842
		private readonly DefaultMouseProcessor defaultMouseProcessor;

		// Token: 0x0400034B RID: 843
		private readonly IMouseProcessor[] mouseProcessors;

		// Token: 0x0400034C RID: 844
		private readonly Func<MouseEventArgs, bool> allowEvent;

		// Token: 0x0400034D RID: 845
		private static readonly Func<MouseEventArgs, bool> defaultAllowEvent = (MouseEventArgs a) => true;
	}
}
