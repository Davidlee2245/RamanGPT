using System;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000441 RID: 1089
	internal sealed class HexMouseProcessorCollection : IDisposable
	{
		// Token: 0x06002476 RID: 9334 RVA: 0x00098D38 File Offset: 0x00096F38
		public HexMouseProcessorCollection(UIElement mouseElement, UIElement manipulationElement, DefaultHexMouseProcessor defaultMouseProcessor, HexMouseProcessor[] mouseProcessors, Func<MouseEventArgs, bool> allowEvent)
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
			this.allowEvent = (allowEvent ?? HexMouseProcessorCollection.defaultAllowEvent);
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

		// Token: 0x06002477 RID: 9335 RVA: 0x00098FD4 File Offset: 0x000971D4
		private void MouseElement_DragEnter(object sender, DragEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragEnter(e);
			}
		}

		// Token: 0x06002478 RID: 9336 RVA: 0x0009903C File Offset: 0x0009723C
		private void MouseElement_DragLeave(object sender, DragEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragLeave(e);
			}
		}

		// Token: 0x06002479 RID: 9337 RVA: 0x000990A4 File Offset: 0x000972A4
		private void MouseElement_DragOver(object sender, DragEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDragOver(e);
			}
		}

		// Token: 0x0600247A RID: 9338 RVA: 0x0009910C File Offset: 0x0009730C
		private void MouseElement_Drop(object sender, DragEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessDrop(e);
			}
		}

		// Token: 0x0600247B RID: 9339 RVA: 0x00099174 File Offset: 0x00097374
		private void MouseElement_GiveFeedback(object sender, GiveFeedbackEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessGiveFeedback(e);
			}
		}

		// Token: 0x0600247C RID: 9340 RVA: 0x000991DC File Offset: 0x000973DC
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

		// Token: 0x0600247D RID: 9341 RVA: 0x0009920C File Offset: 0x0009740C
		private void MouseElement_MouseDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = e.ChangedButton != MouseButton.Left && e.ChangedButton != MouseButton.Right && this.TryFocusMouseElement(e.Handled);
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x000992B4 File Offset: 0x000974B4
		private void MouseElement_MouseEnter(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseEnter(e);
			}
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x0009932C File Offset: 0x0009752C
		private void MouseElement_MouseLeave(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeave(e);
			}
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000993A4 File Offset: 0x000975A4
		private void MouseElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = this.TryFocusMouseElement(e.Handled);
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeftButtonDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x00099438 File Offset: 0x00097638
		private void MouseElement_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessMouseLeftButtonUp(e);
			}
			this.defaultMouseProcessor.OnMouseLeftButtonUp(sender, e);
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseLeftButtonUp(e);
			}
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x000994A8 File Offset: 0x000976A8
		private void MouseElement_MouseMove(object sender, MouseEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseMove(e);
			}
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x00099520 File Offset: 0x00097720
		private void MouseElement_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			bool focused = this.TryFocusMouseElement(e.Handled);
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseRightButtonDown(e);
			}
			e.Handled = (e.Handled || focused);
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x000995B4 File Offset: 0x000977B4
		private void MouseElement_MouseRightButtonUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseRightButtonUp(e);
			}
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x0009962C File Offset: 0x0009782C
		private void MouseElement_MouseUp(object sender, MouseButtonEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseUp(e);
			}
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x000996A4 File Offset: 0x000978A4
		private void MouseElement_MouseWheel(object sender, MouseWheelEventArgs e)
		{
			if (!this.allowEvent(e))
			{
				return;
			}
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessMouseWheel(e);
			}
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x0009971C File Offset: 0x0009791C
		private void MouseElement_QueryContinueDrag(object sender, QueryContinueDragEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessQueryContinueDrag(e);
			}
		}

		// Token: 0x06002488 RID: 9352 RVA: 0x00099784 File Offset: 0x00097984
		private void ManipulationElement_ManipulationCompleted(object sender, ManipulationCompletedEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessManipulationCompleted(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationCompleted(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessManipulationCompleted(e);
			}
		}

		// Token: 0x06002489 RID: 9353 RVA: 0x000997EC File Offset: 0x000979EC
		private void ManipulationElement_ManipulationDelta(object sender, ManipulationDeltaEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessManipulationDelta(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationDelta(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessManipulationDelta(e);
			}
		}

		// Token: 0x0600248A RID: 9354 RVA: 0x00099854 File Offset: 0x00097A54
		private void ManipulationElement_ManipulationInertiaStarting(object sender, ManipulationInertiaStartingEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessManipulationInertiaStarting(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationInertiaStarting(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessManipulationInertiaStarting(e);
			}
		}

		// Token: 0x0600248B RID: 9355 RVA: 0x000998BC File Offset: 0x00097ABC
		private void ManipulationElement_ManipulationStarting(object sender, ManipulationStartingEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessManipulationStarting(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnManipulationStarting(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessManipulationStarting(e);
			}
		}

		// Token: 0x0600248C RID: 9356 RVA: 0x00099924 File Offset: 0x00097B24
		private void ManipulationElement_StylusSystemGesture(object sender, StylusSystemGestureEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessStylusSystemGesture(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnStylusSystemGesture(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessStylusSystemGesture(e);
			}
		}

		// Token: 0x0600248D RID: 9357 RVA: 0x0009998C File Offset: 0x00097B8C
		private void ManipulationElement_TouchDown(object sender, TouchEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessTouchDown(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnTouchDown(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessTouchDown(e);
			}
		}

		// Token: 0x0600248E RID: 9358 RVA: 0x000999F4 File Offset: 0x00097BF4
		private void ManipulationElement_TouchUp(object sender, TouchEventArgs e)
		{
			foreach (HexMouseProcessor i in this.mouseProcessors)
			{
				if (e.Handled)
				{
					break;
				}
				i.PreprocessTouchUp(e);
			}
			if (!e.Handled)
			{
				this.defaultMouseProcessor.OnTouchUp(sender, e);
			}
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int j = 0; j < array.Length; j++)
			{
				array[j].PostprocessTouchUp(e);
			}
		}

		// Token: 0x0600248F RID: 9359 RVA: 0x00099A5C File Offset: 0x00097C5C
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
			HexMouseProcessor[] array = this.mouseProcessors;
			for (int i = 0; i < array.Length; i++)
			{
				IDisposable disposable = array[i] as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x04000E33 RID: 3635
		private readonly UIElement mouseElement;

		// Token: 0x04000E34 RID: 3636
		private readonly UIElement manipulationElement;

		// Token: 0x04000E35 RID: 3637
		private readonly DefaultHexMouseProcessor defaultMouseProcessor;

		// Token: 0x04000E36 RID: 3638
		private readonly HexMouseProcessor[] mouseProcessors;

		// Token: 0x04000E37 RID: 3639
		private readonly Func<MouseEventArgs, bool> allowEvent;

		// Token: 0x04000E38 RID: 3640
		private static readonly Func<MouseEventArgs, bool> defaultAllowEvent = (MouseEventArgs a) => true;
	}
}
