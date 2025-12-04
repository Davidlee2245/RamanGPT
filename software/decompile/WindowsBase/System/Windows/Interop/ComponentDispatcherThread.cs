using System;

namespace System.Windows.Interop
{
	// Token: 0x02000174 RID: 372
	internal class ComponentDispatcherThread
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x00053ECA File Offset: 0x000524CA
		public bool IsThreadModal
		{
			get
			{
				return this._modalCount > 0;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x00053ED5 File Offset: 0x000524D5
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00053EDD File Offset: 0x000524DD
		public MSG CurrentKeyboardMessage
		{
			get
			{
				return this._currentKeyboardMSG;
			}
			set
			{
				this._currentKeyboardMSG = value;
			}
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00053EE6 File Offset: 0x000524E6
		public void PushModal()
		{
			this._modalCount++;
			if (1 == this._modalCount && this._enterThreadModal != null)
			{
				this._enterThreadModal(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00053F18 File Offset: 0x00052518
		public void PopModal()
		{
			this._modalCount--;
			if (this._modalCount == 0 && this._leaveThreadModal != null)
			{
				this._leaveThreadModal(null, EventArgs.Empty);
			}
			if (this._modalCount < 0)
			{
				this._modalCount = 0;
			}
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00053F64 File Offset: 0x00052564
		public void RaiseIdle()
		{
			if (this._threadIdle != null)
			{
				this._threadIdle(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x00053F80 File Offset: 0x00052580
		public bool RaiseThreadMessage(ref MSG msg)
		{
			bool flag = false;
			if (this._threadFilterMessage != null)
			{
				this._threadFilterMessage(ref msg, ref flag);
			}
			if (flag)
			{
				return flag;
			}
			if (this._threadPreprocessMessage != null)
			{
				this._threadPreprocessMessage(ref msg, ref flag);
			}
			return flag;
		}

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06000E68 RID: 3688 RVA: 0x00053FC1 File Offset: 0x000525C1
		// (remove) Token: 0x06000E69 RID: 3689 RVA: 0x00053FCA File Offset: 0x000525CA
		public event EventHandler ThreadIdle
		{
			add
			{
				this._threadIdle += value;
			}
			remove
			{
				this._threadIdle -= value;
			}
		}

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06000E6A RID: 3690 RVA: 0x00053FD4 File Offset: 0x000525D4
		// (remove) Token: 0x06000E6B RID: 3691 RVA: 0x0005400C File Offset: 0x0005260C
		private event EventHandler _threadIdle;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000E6C RID: 3692 RVA: 0x00054041 File Offset: 0x00052641
		// (remove) Token: 0x06000E6D RID: 3693 RVA: 0x0005404A File Offset: 0x0005264A
		public event ThreadMessageEventHandler ThreadFilterMessage
		{
			add
			{
				this._threadFilterMessage += value;
			}
			remove
			{
				this._threadFilterMessage -= value;
			}
		}

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000E6E RID: 3694 RVA: 0x00054054 File Offset: 0x00052654
		// (remove) Token: 0x06000E6F RID: 3695 RVA: 0x0005408C File Offset: 0x0005268C
		private event ThreadMessageEventHandler _threadFilterMessage;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000E70 RID: 3696 RVA: 0x000540C1 File Offset: 0x000526C1
		// (remove) Token: 0x06000E71 RID: 3697 RVA: 0x000540CA File Offset: 0x000526CA
		public event ThreadMessageEventHandler ThreadPreprocessMessage
		{
			add
			{
				this._threadPreprocessMessage += value;
			}
			remove
			{
				this._threadPreprocessMessage -= value;
			}
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000540D3 File Offset: 0x000526D3
		public void AddThreadPreprocessMessageHandlerFirst(ThreadMessageEventHandler handler)
		{
			this._threadPreprocessMessage = (ThreadMessageEventHandler)Delegate.Combine(handler, this._threadPreprocessMessage);
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000540EC File Offset: 0x000526EC
		public void RemoveThreadPreprocessMessageHandlerFirst(ThreadMessageEventHandler handler)
		{
			if (this._threadPreprocessMessage != null)
			{
				ThreadMessageEventHandler threadMessageEventHandler = null;
				foreach (ThreadMessageEventHandler threadMessageEventHandler2 in this._threadPreprocessMessage.GetInvocationList())
				{
					if (threadMessageEventHandler2 == handler)
					{
						handler = null;
					}
					else
					{
						threadMessageEventHandler = (ThreadMessageEventHandler)Delegate.Combine(threadMessageEventHandler, threadMessageEventHandler2);
					}
				}
				this._threadPreprocessMessage = threadMessageEventHandler;
			}
		}

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000E74 RID: 3700 RVA: 0x00054148 File Offset: 0x00052748
		// (remove) Token: 0x06000E75 RID: 3701 RVA: 0x00054180 File Offset: 0x00052780
		private event ThreadMessageEventHandler _threadPreprocessMessage;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000E76 RID: 3702 RVA: 0x000541B5 File Offset: 0x000527B5
		// (remove) Token: 0x06000E77 RID: 3703 RVA: 0x000541BE File Offset: 0x000527BE
		public event EventHandler EnterThreadModal
		{
			add
			{
				this._enterThreadModal += value;
			}
			remove
			{
				this._enterThreadModal -= value;
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000E78 RID: 3704 RVA: 0x000541C8 File Offset: 0x000527C8
		// (remove) Token: 0x06000E79 RID: 3705 RVA: 0x00054200 File Offset: 0x00052800
		private event EventHandler _enterThreadModal;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000E7A RID: 3706 RVA: 0x00054235 File Offset: 0x00052835
		// (remove) Token: 0x06000E7B RID: 3707 RVA: 0x0005423E File Offset: 0x0005283E
		public event EventHandler LeaveThreadModal
		{
			add
			{
				this._leaveThreadModal += value;
			}
			remove
			{
				this._leaveThreadModal -= value;
			}
		}

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06000E7C RID: 3708 RVA: 0x00054248 File Offset: 0x00052848
		// (remove) Token: 0x06000E7D RID: 3709 RVA: 0x00054280 File Offset: 0x00052880
		private event EventHandler _leaveThreadModal;

		// Token: 0x04001227 RID: 4647
		private int _modalCount;

		// Token: 0x04001228 RID: 4648
		private MSG _currentKeyboardMSG;
	}
}
