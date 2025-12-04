using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x0200030B RID: 779
	internal class TransformProviderWrapper : MarshalByRefObject, ITransformProvider
	{
		// Token: 0x060020B0 RID: 8368 RVA: 0x000EA24C File Offset: 0x000E884C
		private TransformProviderWrapper(AutomationPeer peer, ITransformProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x060020B1 RID: 8369 RVA: 0x000EA262 File Offset: 0x000E8862
		public void Move(double x, double y)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Move), new double[]
			{
				x,
				y
			});
		}

		// Token: 0x060020B2 RID: 8370 RVA: 0x000EA28A File Offset: 0x000E888A
		public void Resize(double width, double height)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Resize), new double[]
			{
				width,
				height
			});
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x000EA2B2 File Offset: 0x000E88B2
		public void Rotate(double degrees)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Rotate), degrees);
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x060020B4 RID: 8372 RVA: 0x000EA2D2 File Offset: 0x000E88D2
		public bool CanMove
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetCanMove), null);
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x060020B5 RID: 8373 RVA: 0x000EA2F1 File Offset: 0x000E88F1
		public bool CanResize
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetCanResize), null);
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x060020B6 RID: 8374 RVA: 0x000EA310 File Offset: 0x000E8910
		public bool CanRotate
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetCanRotate), null);
			}
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x000EA32F File Offset: 0x000E892F
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new TransformProviderWrapper(peer, (ITransformProvider)iface);
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x000EA340 File Offset: 0x000E8940
		private object Move(object arg)
		{
			double[] array = (double[])arg;
			this._iface.Move(array[0], array[1]);
			return null;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x000EA368 File Offset: 0x000E8968
		private object Resize(object arg)
		{
			double[] array = (double[])arg;
			this._iface.Resize(array[0], array[1]);
			return null;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000EA38E File Offset: 0x000E898E
		private object Rotate(object arg)
		{
			this._iface.Rotate((double)arg);
			return null;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000EA3A2 File Offset: 0x000E89A2
		private object GetCanMove(object unused)
		{
			return this._iface.CanMove;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000EA3B4 File Offset: 0x000E89B4
		private object GetCanResize(object unused)
		{
			return this._iface.CanResize;
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000EA3C6 File Offset: 0x000E89C6
		private object GetCanRotate(object unused)
		{
			return this._iface.CanRotate;
		}

		// Token: 0x0400156C RID: 5484
		private AutomationPeer _peer;

		// Token: 0x0400156D RID: 5485
		private ITransformProvider _iface;
	}
}
