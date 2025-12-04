using System;
using System.Threading;
using MS.Internal.WindowsBase;

namespace System.Windows.Interop
{
	// Token: 0x02000173 RID: 371
	public static class ComponentDispatcher
	{
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00053D94 File Offset: 0x00052394
		private static ComponentDispatcherThread CurrentThreadData
		{
			get
			{
				object data = Thread.GetData(ComponentDispatcher._threadSlot);
				ComponentDispatcherThread componentDispatcherThread;
				if (data == null)
				{
					componentDispatcherThread = new ComponentDispatcherThread();
					Thread.SetData(ComponentDispatcher._threadSlot, componentDispatcherThread);
				}
				else
				{
					componentDispatcherThread = (ComponentDispatcherThread)data;
				}
				return componentDispatcherThread;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00053DCA File Offset: 0x000523CA
		public static bool IsThreadModal
		{
			get
			{
				return ComponentDispatcher.CurrentThreadData.IsThreadModal;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00053DD6 File Offset: 0x000523D6
		public static MSG CurrentKeyboardMessage
		{
			get
			{
				return ComponentDispatcher.CurrentThreadData.CurrentKeyboardMessage;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00053DD6 File Offset: 0x000523D6
		// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00053DE2 File Offset: 0x000523E2
		internal static MSG UnsecureCurrentKeyboardMessage
		{
			[FriendAccessAllowed]
			get
			{
				return ComponentDispatcher.CurrentThreadData.CurrentKeyboardMessage;
			}
			[FriendAccessAllowed]
			set
			{
				ComponentDispatcher.CurrentThreadData.CurrentKeyboardMessage = value;
			}
		}

		// Token: 0x06000E4F RID: 3663 RVA: 0x00053DEF File Offset: 0x000523EF
		public static void PushModal()
		{
			ComponentDispatcher.CriticalPushModal();
		}

		// Token: 0x06000E50 RID: 3664 RVA: 0x00053DF6 File Offset: 0x000523F6
		internal static void CriticalPushModal()
		{
			ComponentDispatcher.CurrentThreadData.PushModal();
		}

		// Token: 0x06000E51 RID: 3665 RVA: 0x00053E02 File Offset: 0x00052402
		public static void PopModal()
		{
			ComponentDispatcher.CriticalPopModal();
		}

		// Token: 0x06000E52 RID: 3666 RVA: 0x00053E09 File Offset: 0x00052409
		internal static void CriticalPopModal()
		{
			ComponentDispatcher.CurrentThreadData.PopModal();
		}

		// Token: 0x06000E53 RID: 3667 RVA: 0x00053E15 File Offset: 0x00052415
		public static void RaiseIdle()
		{
			ComponentDispatcher.CurrentThreadData.RaiseIdle();
		}

		// Token: 0x06000E54 RID: 3668 RVA: 0x00053E21 File Offset: 0x00052421
		public static bool RaiseThreadMessage(ref MSG msg)
		{
			return ComponentDispatcher.CurrentThreadData.RaiseThreadMessage(ref msg);
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000E55 RID: 3669 RVA: 0x00053E2E File Offset: 0x0005242E
		// (remove) Token: 0x06000E56 RID: 3670 RVA: 0x00053E3B File Offset: 0x0005243B
		public static event EventHandler ThreadIdle
		{
			add
			{
				ComponentDispatcher.CurrentThreadData.ThreadIdle += value;
			}
			remove
			{
				ComponentDispatcher.CurrentThreadData.ThreadIdle -= value;
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000E57 RID: 3671 RVA: 0x00053E48 File Offset: 0x00052448
		// (remove) Token: 0x06000E58 RID: 3672 RVA: 0x00053E55 File Offset: 0x00052455
		public static event ThreadMessageEventHandler ThreadFilterMessage
		{
			add
			{
				ComponentDispatcher.CurrentThreadData.ThreadFilterMessage += value;
			}
			remove
			{
				ComponentDispatcher.CurrentThreadData.ThreadFilterMessage -= value;
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06000E59 RID: 3673 RVA: 0x00053E62 File Offset: 0x00052462
		// (remove) Token: 0x06000E5A RID: 3674 RVA: 0x00053E6F File Offset: 0x0005246F
		public static event ThreadMessageEventHandler ThreadPreprocessMessage
		{
			add
			{
				ComponentDispatcher.CurrentThreadData.ThreadPreprocessMessage += value;
			}
			remove
			{
				ComponentDispatcher.CurrentThreadData.ThreadPreprocessMessage -= value;
			}
		}

		// Token: 0x06000E5B RID: 3675 RVA: 0x00053E7C File Offset: 0x0005247C
		internal static void CriticalAddThreadPreprocessMessageHandlerFirst(ThreadMessageEventHandler handler)
		{
			ComponentDispatcher.CurrentThreadData.AddThreadPreprocessMessageHandlerFirst(handler);
		}

		// Token: 0x06000E5C RID: 3676 RVA: 0x00053E89 File Offset: 0x00052489
		internal static void CriticalRemoveThreadPreprocessMessageHandlerFirst(ThreadMessageEventHandler handler)
		{
			ComponentDispatcher.CurrentThreadData.RemoveThreadPreprocessMessageHandlerFirst(handler);
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000E5D RID: 3677 RVA: 0x00053E96 File Offset: 0x00052496
		// (remove) Token: 0x06000E5E RID: 3678 RVA: 0x00053EA3 File Offset: 0x000524A3
		public static event EventHandler EnterThreadModal
		{
			add
			{
				ComponentDispatcher.CurrentThreadData.EnterThreadModal += value;
			}
			remove
			{
				ComponentDispatcher.CurrentThreadData.EnterThreadModal -= value;
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06000E5F RID: 3679 RVA: 0x00053EB0 File Offset: 0x000524B0
		// (remove) Token: 0x06000E60 RID: 3680 RVA: 0x00053EBD File Offset: 0x000524BD
		public static event EventHandler LeaveThreadModal
		{
			add
			{
				ComponentDispatcher.CurrentThreadData.LeaveThreadModal += value;
			}
			remove
			{
				ComponentDispatcher.CurrentThreadData.LeaveThreadModal -= value;
			}
		}

		// Token: 0x04001221 RID: 4641
		private static LocalDataStoreSlot _threadSlot = Thread.AllocateDataSlot();
	}
}
