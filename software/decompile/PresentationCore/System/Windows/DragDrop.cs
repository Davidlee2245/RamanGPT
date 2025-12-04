using System;
using System.Runtime.InteropServices;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020003C0 RID: 960
	public static class DragDrop
	{
		// Token: 0x06002781 RID: 10113 RVA: 0x0010D4FA File Offset: 0x0010BAFA
		public static void AddPreviewQueryContinueDragHandler(DependencyObject element, QueryContinueDragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewQueryContinueDragEvent, handler);
		}

		// Token: 0x06002782 RID: 10114 RVA: 0x0010D508 File Offset: 0x0010BB08
		public static void RemovePreviewQueryContinueDragHandler(DependencyObject element, QueryContinueDragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewQueryContinueDragEvent, handler);
		}

		// Token: 0x06002783 RID: 10115 RVA: 0x0010D516 File Offset: 0x0010BB16
		public static void AddQueryContinueDragHandler(DependencyObject element, QueryContinueDragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.QueryContinueDragEvent, handler);
		}

		// Token: 0x06002784 RID: 10116 RVA: 0x0010D524 File Offset: 0x0010BB24
		public static void RemoveQueryContinueDragHandler(DependencyObject element, QueryContinueDragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.QueryContinueDragEvent, handler);
		}

		// Token: 0x06002785 RID: 10117 RVA: 0x0010D532 File Offset: 0x0010BB32
		public static void AddPreviewGiveFeedbackHandler(DependencyObject element, GiveFeedbackEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewGiveFeedbackEvent, handler);
		}

		// Token: 0x06002786 RID: 10118 RVA: 0x0010D540 File Offset: 0x0010BB40
		public static void RemovePreviewGiveFeedbackHandler(DependencyObject element, GiveFeedbackEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewGiveFeedbackEvent, handler);
		}

		// Token: 0x06002787 RID: 10119 RVA: 0x0010D54E File Offset: 0x0010BB4E
		public static void AddGiveFeedbackHandler(DependencyObject element, GiveFeedbackEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.GiveFeedbackEvent, handler);
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0010D55C File Offset: 0x0010BB5C
		public static void RemoveGiveFeedbackHandler(DependencyObject element, GiveFeedbackEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.GiveFeedbackEvent, handler);
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x0010D56A File Offset: 0x0010BB6A
		public static void AddPreviewDragEnterHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewDragEnterEvent, handler);
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x0010D578 File Offset: 0x0010BB78
		public static void RemovePreviewDragEnterHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewDragEnterEvent, handler);
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x0010D586 File Offset: 0x0010BB86
		public static void AddDragEnterHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.DragEnterEvent, handler);
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x0010D594 File Offset: 0x0010BB94
		public static void RemoveDragEnterHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.DragEnterEvent, handler);
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x0010D5A2 File Offset: 0x0010BBA2
		public static void AddPreviewDragOverHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewDragOverEvent, handler);
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x0010D5B0 File Offset: 0x0010BBB0
		public static void RemovePreviewDragOverHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewDragOverEvent, handler);
		}

		// Token: 0x0600278F RID: 10127 RVA: 0x0010D5BE File Offset: 0x0010BBBE
		public static void AddDragOverHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.DragOverEvent, handler);
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x0010D5CC File Offset: 0x0010BBCC
		public static void RemoveDragOverHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.DragOverEvent, handler);
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x0010D5DA File Offset: 0x0010BBDA
		public static void AddPreviewDragLeaveHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewDragLeaveEvent, handler);
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x0010D5E8 File Offset: 0x0010BBE8
		public static void RemovePreviewDragLeaveHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewDragLeaveEvent, handler);
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x0010D5F6 File Offset: 0x0010BBF6
		public static void AddDragLeaveHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.DragLeaveEvent, handler);
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x0010D604 File Offset: 0x0010BC04
		public static void RemoveDragLeaveHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.DragLeaveEvent, handler);
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x0010D612 File Offset: 0x0010BC12
		public static void AddPreviewDropHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.PreviewDropEvent, handler);
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x0010D620 File Offset: 0x0010BC20
		public static void RemovePreviewDropHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.PreviewDropEvent, handler);
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x0010D62E File Offset: 0x0010BC2E
		public static void AddDropHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.AddHandler(element, DragDrop.DropEvent, handler);
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x0010D63C File Offset: 0x0010BC3C
		public static void RemoveDropHandler(DependencyObject element, DragEventHandler handler)
		{
			UIElement.RemoveHandler(element, DragDrop.DropEvent, handler);
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x0010D64C File Offset: 0x0010BC4C
		public static DragDropEffects DoDragDrop(DependencyObject dragSource, object data, DragDropEffects allowedEffects)
		{
			if (dragSource == null)
			{
				throw new ArgumentNullException("dragSource");
			}
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			RoutedEventArgs e = new RoutedEventArgs(DragDrop.DragDropStartedEvent, dragSource);
			if (dragSource is UIElement)
			{
				((UIElement)dragSource).RaiseEvent(e);
			}
			else if (dragSource is ContentElement)
			{
				((ContentElement)dragSource).RaiseEvent(e);
			}
			else
			{
				if (!(dragSource is UIElement3D))
				{
					throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "dragSource");
				}
				((UIElement3D)dragSource).RaiseEvent(e);
			}
			DataObject dataObject = data as DataObject;
			if (dataObject == null)
			{
				dataObject = new DataObject(data);
			}
			DragDropEffects result = DragDrop.OleDoDragDrop(dragSource, dataObject, allowedEffects);
			e = new RoutedEventArgs(DragDrop.DragDropCompletedEvent, dragSource);
			if (dragSource is UIElement)
			{
				((UIElement)dragSource).RaiseEvent(e);
				return result;
			}
			if (dragSource is ContentElement)
			{
				((ContentElement)dragSource).RaiseEvent(e);
				return result;
			}
			if (dragSource is UIElement3D)
			{
				((UIElement3D)dragSource).RaiseEvent(e);
				return result;
			}
			throw new ArgumentException(SR.Get("ScopeMustBeUIElementOrContent"), "dragSource");
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x0010D750 File Offset: 0x0010BD50
		internal static void RegisterDropTarget(IntPtr windowHandle)
		{
			if (windowHandle != IntPtr.Zero)
			{
				OleDropTarget dropTarget = new OleDropTarget(windowHandle);
				OleServicesContext.CurrentOleServicesContext.OleRegisterDragDrop(new HandleRef(null, windowHandle), dropTarget);
			}
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x0010D784 File Offset: 0x0010BD84
		internal static void RevokeDropTarget(IntPtr windowHandle)
		{
			if (windowHandle != IntPtr.Zero)
			{
				OleServicesContext.CurrentOleServicesContext.OleRevokeDragDrop(new HandleRef(null, windowHandle));
			}
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x0010D7A8 File Offset: 0x0010BDA8
		internal static bool IsValidDragDropEffects(DragDropEffects dragDropEffects)
		{
			int num = -2147483641;
			return (dragDropEffects & (DragDropEffects)(~(DragDropEffects)num)) == DragDropEffects.None;
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x0010D7C4 File Offset: 0x0010BDC4
		internal static bool IsValidDragAction(DragAction dragAction)
		{
			return dragAction == DragAction.Continue || dragAction == DragAction.Drop || dragAction == DragAction.Cancel;
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x0010D7D4 File Offset: 0x0010BDD4
		internal static bool IsValidDragDropKeyStates(DragDropKeyStates dragDropKeyStates)
		{
			int num = 63;
			return (dragDropKeyStates & (DragDropKeyStates)(~(DragDropKeyStates)num)) == DragDropKeyStates.None;
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x0010D7F0 File Offset: 0x0010BDF0
		private static DragDropEffects OleDoDragDrop(DependencyObject dragSource, DataObject dataObject, DragDropEffects allowedEffects)
		{
			int[] array = new int[1];
			OleDragSource dropSource = new OleDragSource(dragSource);
			OleServicesContext.CurrentOleServicesContext.OleDoDragDrop(dataObject, dropSource, (int)allowedEffects, array);
			return (DragDropEffects)array[0];
		}

		// Token: 0x04001C4F RID: 7247
		public static readonly RoutedEvent PreviewQueryContinueDragEvent = EventManager.RegisterRoutedEvent("PreviewQueryContinueDrag", RoutingStrategy.Tunnel, typeof(QueryContinueDragEventHandler), typeof(DragDrop));

		// Token: 0x04001C50 RID: 7248
		public static readonly RoutedEvent QueryContinueDragEvent = EventManager.RegisterRoutedEvent("QueryContinueDrag", RoutingStrategy.Bubble, typeof(QueryContinueDragEventHandler), typeof(DragDrop));

		// Token: 0x04001C51 RID: 7249
		public static readonly RoutedEvent PreviewGiveFeedbackEvent = EventManager.RegisterRoutedEvent("PreviewGiveFeedback", RoutingStrategy.Tunnel, typeof(GiveFeedbackEventHandler), typeof(DragDrop));

		// Token: 0x04001C52 RID: 7250
		public static readonly RoutedEvent GiveFeedbackEvent = EventManager.RegisterRoutedEvent("GiveFeedback", RoutingStrategy.Bubble, typeof(GiveFeedbackEventHandler), typeof(DragDrop));

		// Token: 0x04001C53 RID: 7251
		public static readonly RoutedEvent PreviewDragEnterEvent = EventManager.RegisterRoutedEvent("PreviewDragEnter", RoutingStrategy.Tunnel, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C54 RID: 7252
		public static readonly RoutedEvent DragEnterEvent = EventManager.RegisterRoutedEvent("DragEnter", RoutingStrategy.Bubble, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C55 RID: 7253
		public static readonly RoutedEvent PreviewDragOverEvent = EventManager.RegisterRoutedEvent("PreviewDragOver", RoutingStrategy.Tunnel, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C56 RID: 7254
		public static readonly RoutedEvent DragOverEvent = EventManager.RegisterRoutedEvent("DragOver", RoutingStrategy.Bubble, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C57 RID: 7255
		public static readonly RoutedEvent PreviewDragLeaveEvent = EventManager.RegisterRoutedEvent("PreviewDragLeave", RoutingStrategy.Tunnel, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C58 RID: 7256
		public static readonly RoutedEvent DragLeaveEvent = EventManager.RegisterRoutedEvent("DragLeave", RoutingStrategy.Bubble, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C59 RID: 7257
		public static readonly RoutedEvent PreviewDropEvent = EventManager.RegisterRoutedEvent("PreviewDrop", RoutingStrategy.Tunnel, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C5A RID: 7258
		public static readonly RoutedEvent DropEvent = EventManager.RegisterRoutedEvent("Drop", RoutingStrategy.Bubble, typeof(DragEventHandler), typeof(DragDrop));

		// Token: 0x04001C5B RID: 7259
		internal static readonly RoutedEvent DragDropStartedEvent = EventManager.RegisterRoutedEvent("DragDropStarted", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DragDrop));

		// Token: 0x04001C5C RID: 7260
		internal static readonly RoutedEvent DragDropCompletedEvent = EventManager.RegisterRoutedEvent("DragDropCompleted", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(DragDrop));
	}
}
