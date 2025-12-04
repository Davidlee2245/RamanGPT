using System;

namespace System.Windows.Input
{
	// Token: 0x02000474 RID: 1140
	public class AccessKeyPressedEventArgs : RoutedEventArgs
	{
		// Token: 0x06003009 RID: 12297 RVA: 0x0012C59A File Offset: 0x0012AB9A
		public AccessKeyPressedEventArgs()
		{
			base.RoutedEvent = AccessKeyManager.AccessKeyPressedEvent;
			this._key = null;
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x0012C5B4 File Offset: 0x0012ABB4
		public AccessKeyPressedEventArgs(string key) : this()
		{
			this._key = key;
		}

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x0600300B RID: 12299 RVA: 0x0012C5C3 File Offset: 0x0012ABC3
		// (set) Token: 0x0600300C RID: 12300 RVA: 0x0012C5CB File Offset: 0x0012ABCB
		public object Scope
		{
			get
			{
				return this._scope;
			}
			set
			{
				this._scope = value;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x0012C5D4 File Offset: 0x0012ABD4
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x0012C5DC File Offset: 0x0012ABDC
		public UIElement Target
		{
			get
			{
				return this._target;
			}
			set
			{
				this._target = value;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x0012C5E5 File Offset: 0x0012ABE5
		public string Key
		{
			get
			{
				return this._key;
			}
		}

		// Token: 0x06003010 RID: 12304 RVA: 0x0012C5ED File Offset: 0x0012ABED
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((AccessKeyPressedEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001F42 RID: 8002
		private object _scope;

		// Token: 0x04001F43 RID: 8003
		private UIElement _target;

		// Token: 0x04001F44 RID: 8004
		private string _key;
	}
}
