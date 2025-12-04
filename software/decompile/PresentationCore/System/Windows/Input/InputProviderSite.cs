using System;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200049B RID: 1179
	internal class InputProviderSite : IDisposable
	{
		// Token: 0x06003152 RID: 12626 RVA: 0x00130963 File Offset: 0x0012EF63
		internal InputProviderSite(InputManager inputManager, IInputProvider inputProvider)
		{
			this._inputManager = new SecurityCriticalDataClass<InputManager>(inputManager);
			this._inputProvider = new SecurityCriticalDataClass<IInputProvider>(inputProvider);
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06003153 RID: 12627 RVA: 0x00130983 File Offset: 0x0012EF83
		public InputManager InputManager
		{
			get
			{
				return this.CriticalInputManager;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06003154 RID: 12628 RVA: 0x0013098B File Offset: 0x0012EF8B
		internal InputManager CriticalInputManager
		{
			get
			{
				return this._inputManager.Value;
			}
		}

		// Token: 0x06003155 RID: 12629 RVA: 0x00130998 File Offset: 0x0012EF98
		public void Dispose()
		{
			GC.SuppressFinalize(this);
			if (!this._isDisposed)
			{
				this._isDisposed = true;
				if (this._inputManager != null && this._inputProvider != null)
				{
					this._inputManager.Value.UnregisterInputProvider(this._inputProvider.Value);
				}
				this._inputManager = null;
				this._inputProvider = null;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06003156 RID: 12630 RVA: 0x001309F3 File Offset: 0x0012EFF3
		public bool IsDisposed
		{
			get
			{
				return this._isDisposed;
			}
		}

		// Token: 0x06003157 RID: 12631 RVA: 0x001309FC File Offset: 0x0012EFFC
		public bool ReportInput(InputReport inputReport)
		{
			if (this.IsDisposed)
			{
				throw new ObjectDisposedException(SR.Get("InputProviderSiteDisposed"));
			}
			bool result = false;
			InputReportEventArgs inputReportEventArgs = new InputReportEventArgs(null, inputReport);
			inputReportEventArgs.RoutedEvent = InputManager.PreviewInputReportEvent;
			if (this._inputManager != null)
			{
				result = this._inputManager.Value.ProcessInput(inputReportEventArgs);
			}
			return result;
		}

		// Token: 0x04001FD1 RID: 8145
		private bool _isDisposed;

		// Token: 0x04001FD2 RID: 8146
		private SecurityCriticalDataClass<InputManager> _inputManager;

		// Token: 0x04001FD3 RID: 8147
		private SecurityCriticalDataClass<IInputProvider> _inputProvider;
	}
}
