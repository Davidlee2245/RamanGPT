using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Provider;
using MS.Internal.PresentationCore;

namespace MS.Internal.Automation
{
	// Token: 0x02000304 RID: 772
	internal class SynchronizedInputAdaptor : ISynchronizedInputProvider
	{
		// Token: 0x0600204D RID: 8269 RVA: 0x000E9470 File Offset: 0x000E7A70
		internal SynchronizedInputAdaptor(DependencyObject owner)
		{
			Invariant.Assert(owner != null);
			this._owner = owner;
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000E9488 File Offset: 0x000E7A88
		void ISynchronizedInputProvider.StartListening(SynchronizedInputType inputType)
		{
			if (inputType != SynchronizedInputType.KeyDown && inputType != SynchronizedInputType.KeyUp && inputType != SynchronizedInputType.MouseLeftButtonDown && inputType != SynchronizedInputType.MouseLeftButtonUp && inputType != SynchronizedInputType.MouseRightButtonDown && inputType != SynchronizedInputType.MouseRightButtonUp)
			{
				throw new ArgumentException(SR.Get("Automation_InvalidSynchronizedInputType", new object[]
				{
					inputType
				}));
			}
			UIElement uielement = this._owner as UIElement;
			if (uielement != null)
			{
				if (!uielement.StartListeningSynchronizedInput(inputType))
				{
					throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
				}
			}
			else
			{
				ContentElement contentElement = this._owner as ContentElement;
				if (contentElement != null)
				{
					if (!contentElement.StartListeningSynchronizedInput(inputType))
					{
						throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
					}
				}
				else if (!((UIElement3D)this._owner).StartListeningSynchronizedInput(inputType))
				{
					throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
				}
			}
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000E9544 File Offset: 0x000E7B44
		void ISynchronizedInputProvider.Cancel()
		{
			UIElement uielement = this._owner as UIElement;
			if (uielement != null)
			{
				uielement.CancelSynchronizedInput();
				return;
			}
			ContentElement contentElement = this._owner as ContentElement;
			if (contentElement != null)
			{
				contentElement.CancelSynchronizedInput();
				return;
			}
			((UIElement3D)this._owner).CancelSynchronizedInput();
		}

		// Token: 0x0400155F RID: 5471
		private readonly DependencyObject _owner;
	}
}
