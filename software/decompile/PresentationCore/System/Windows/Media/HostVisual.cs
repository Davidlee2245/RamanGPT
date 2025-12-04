using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200054F RID: 1359
	public class HostVisual : ContainerVisual
	{
		// Token: 0x06003756 RID: 14166 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
		{
			return null;
		}

		// Token: 0x06003757 RID: 14167 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			return null;
		}

		// Token: 0x06003758 RID: 14168 RVA: 0x000890B8 File Offset: 0x000876B8
		internal override Rect GetContentBounds()
		{
			return Rect.Empty;
		}

		// Token: 0x06003759 RID: 14169 RVA: 0x001478F7 File Offset: 0x00145EF7
		internal override void RenderContent(RenderContext ctx, bool isOnChannel)
		{
			this.EnsureHostedVisualConnected(ctx.Channel);
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x00147908 File Offset: 0x00145F08
		internal override void FreeContent(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				if (!this.DoPendingDisconnect(channel))
				{
					this.DisconnectHostedVisual(channel, true);
				}
			}
			base.FreeContent(channel);
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x00147954 File Offset: 0x00145F54
		internal void BeginHosting(VisualTarget target)
		{
			using (CompositionEngineLock.Acquire())
			{
				if (this._target != null)
				{
					throw new InvalidOperationException(SR.Get("VisualTarget_AnotherTargetAlreadyConnected"));
				}
				this._target = target;
				if (base.CheckAccess())
				{
					this.Invalidate();
				}
				else
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(delegate(object args)
					{
						this.Invalidate();
						return null;
					}), null);
				}
			}
		}

		// Token: 0x0600375C RID: 14172 RVA: 0x001479D4 File Offset: 0x00145FD4
		internal void EndHosting()
		{
			using (CompositionEngineLock.Acquire())
			{
				this.DisconnectHostedVisualOnAllChannels();
				this._target = null;
			}
		}

		// Token: 0x0600375D RID: 14173 RVA: 0x00147A14 File Offset: 0x00146014
		internal object DoHandleDuplication(object channel)
		{
			DUCE.ResourceHandle resourceHandle = DUCE.ResourceHandle.Null;
			using (CompositionEngineLock.Acquire())
			{
				resourceHandle = this._target._contentRoot.DuplicateHandle(this._target.OutOfBandChannel, (DUCE.Channel)channel);
				this._target.OutOfBandChannel.CloseBatch();
				this._target.OutOfBandChannel.Commit();
			}
			return resourceHandle;
		}

		// Token: 0x0600375E RID: 14174 RVA: 0x00147A98 File Offset: 0x00146098
		private void EnsureHostedVisualConnected(DUCE.Channel channel)
		{
			if (!channel.IsSynchronous && this._target != null && !this._connectedChannels.ContainsKey(channel))
			{
				DUCE.ResourceHandle hChild = DUCE.ResourceHandle.Null;
				bool flag = true;
				if (this._target.CheckAccess())
				{
					this._target._contentRoot.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VISUAL);
					hChild = this._target._contentRoot.GetHandle(channel);
				}
				else
				{
					object obj = this._target.Dispatcher.Invoke(DispatcherPriority.Normal, TimeSpan.FromMilliseconds(1000.0), new DispatcherOperationCallback(this.DoHandleDuplication), channel);
					if (obj != null)
					{
						hChild = (DUCE.ResourceHandle)obj;
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					if (!hChild.IsNull)
					{
						using (CompositionEngineLock.Acquire())
						{
							DUCE.CompositionNode.InsertChildAt(this._proxy.GetHandle(channel), hChild, 0U, channel);
						}
						Dispatcher value = Dispatcher.FromThread(Thread.CurrentThread);
						this._connectedChannels.Add(channel, value);
						base.SetFlags(channel, true, VisualProxyFlags.IsContentNodeConnected);
						return;
					}
				}
				else
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(delegate(object args)
					{
						this.Invalidate();
						return null;
					}), null);
				}
			}
		}

		// Token: 0x0600375F RID: 14175 RVA: 0x00147BD0 File Offset: 0x001461D0
		private void DisconnectHostedVisualOnAllChannels()
		{
			IDictionaryEnumerator dictionaryEnumerator = this._connectedChannels.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				this.DisconnectHostedVisual((DUCE.Channel)dictionaryEnumerator.Key, false);
			}
			this._connectedChannels.Clear();
		}

		// Token: 0x06003760 RID: 14176 RVA: 0x00147C18 File Offset: 0x00146218
		private void DisconnectHostedVisual(DUCE.Channel channel, bool removeChannelFromCollection)
		{
			Dispatcher dispatcher;
			if (this._target != null && this._connectedChannels.TryGetValue(channel, out dispatcher))
			{
				if (dispatcher != null && dispatcher.CheckAccess())
				{
					this.Disconnect(channel, dispatcher, this._proxy.GetHandle(channel), this._target._contentRoot.GetHandle(channel), this._target._contentRoot);
				}
				else if (dispatcher != null)
				{
					HostVisual._disconnectData = new HostVisual.DisconnectData(dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(this.DoDisconnectHostedVisual), channel), channel, dispatcher, this, this._proxy.GetHandle(channel), this._target._contentRoot.GetHandle(channel), this._target._contentRoot, HostVisual._disconnectData);
				}
				if (removeChannelFromCollection)
				{
					this._connectedChannels.Remove(channel);
				}
			}
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x00147CE4 File Offset: 0x001462E4
		private object DoDisconnectHostedVisual(object arg)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.DoPendingDisconnect((DUCE.Channel)arg);
			}
			return null;
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x00147D28 File Offset: 0x00146328
		private bool DoPendingDisconnect(DUCE.Channel channel)
		{
			HostVisual.DisconnectData disconnectData = HostVisual._disconnectData;
			HostVisual.DisconnectData disconnectData2 = null;
			while (disconnectData != null && (disconnectData.HostVisual != this || disconnectData.Channel != channel))
			{
				disconnectData2 = disconnectData;
				disconnectData = disconnectData.Next;
			}
			if (disconnectData == null)
			{
				return false;
			}
			if (disconnectData2 == null)
			{
				HostVisual._disconnectData = disconnectData.Next;
			}
			else
			{
				disconnectData2.Next = disconnectData.Next;
			}
			disconnectData.DispatcherOperation.Abort();
			this.Disconnect(disconnectData.Channel, disconnectData.ChannelDispatcher, disconnectData.HostHandle, disconnectData.TargetHandle, disconnectData.ContentRoot);
			return true;
		}

		// Token: 0x06003763 RID: 14179 RVA: 0x00147DAF File Offset: 0x001463AF
		private void Disconnect(DUCE.Channel channel, Dispatcher channelDispatcher, DUCE.ResourceHandle hostHandle, DUCE.ResourceHandle targetHandle, DUCE.MultiChannelResource contentRoot)
		{
			channelDispatcher.VerifyAccess();
			DUCE.CompositionNode.RemoveChild(hostHandle, targetHandle, channel);
			contentRoot.ReleaseOnChannel(channel);
			base.SetFlags(channel, false, VisualProxyFlags.IsContentNodeConnected);
		}

		// Token: 0x06003764 RID: 14180 RVA: 0x00147DD6 File Offset: 0x001463D6
		private void Invalidate()
		{
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			base.PropagateChangedFlags();
		}

		// Token: 0x04002402 RID: 9218
		private VisualTarget _target;

		// Token: 0x04002403 RID: 9219
		private Dictionary<DUCE.Channel, Dispatcher> _connectedChannels = new Dictionary<DUCE.Channel, Dispatcher>();

		// Token: 0x04002404 RID: 9220
		private static HostVisual.DisconnectData _disconnectData;

		// Token: 0x02000668 RID: 1640
		private class DisconnectData
		{
			// Token: 0x17000E23 RID: 3619
			// (get) Token: 0x060040F5 RID: 16629 RVA: 0x0016379A File Offset: 0x00161D9A
			// (set) Token: 0x060040F6 RID: 16630 RVA: 0x001637A2 File Offset: 0x00161DA2
			public DispatcherOperation DispatcherOperation { get; private set; }

			// Token: 0x17000E24 RID: 3620
			// (get) Token: 0x060040F7 RID: 16631 RVA: 0x001637AB File Offset: 0x00161DAB
			// (set) Token: 0x060040F8 RID: 16632 RVA: 0x001637B3 File Offset: 0x00161DB3
			public DUCE.Channel Channel { get; private set; }

			// Token: 0x17000E25 RID: 3621
			// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001637BC File Offset: 0x00161DBC
			// (set) Token: 0x060040FA RID: 16634 RVA: 0x001637C4 File Offset: 0x00161DC4
			public Dispatcher ChannelDispatcher { get; private set; }

			// Token: 0x17000E26 RID: 3622
			// (get) Token: 0x060040FB RID: 16635 RVA: 0x001637CD File Offset: 0x00161DCD
			// (set) Token: 0x060040FC RID: 16636 RVA: 0x001637D5 File Offset: 0x00161DD5
			public HostVisual HostVisual { get; private set; }

			// Token: 0x17000E27 RID: 3623
			// (get) Token: 0x060040FD RID: 16637 RVA: 0x001637DE File Offset: 0x00161DDE
			// (set) Token: 0x060040FE RID: 16638 RVA: 0x001637E6 File Offset: 0x00161DE6
			public DUCE.ResourceHandle HostHandle { get; private set; }

			// Token: 0x17000E28 RID: 3624
			// (get) Token: 0x060040FF RID: 16639 RVA: 0x001637EF File Offset: 0x00161DEF
			// (set) Token: 0x06004100 RID: 16640 RVA: 0x001637F7 File Offset: 0x00161DF7
			public DUCE.ResourceHandle TargetHandle { get; private set; }

			// Token: 0x17000E29 RID: 3625
			// (get) Token: 0x06004101 RID: 16641 RVA: 0x00163800 File Offset: 0x00161E00
			// (set) Token: 0x06004102 RID: 16642 RVA: 0x00163808 File Offset: 0x00161E08
			public DUCE.MultiChannelResource ContentRoot { get; private set; }

			// Token: 0x17000E2A RID: 3626
			// (get) Token: 0x06004103 RID: 16643 RVA: 0x00163811 File Offset: 0x00161E11
			// (set) Token: 0x06004104 RID: 16644 RVA: 0x00163819 File Offset: 0x00161E19
			public HostVisual.DisconnectData Next { get; set; }

			// Token: 0x06004105 RID: 16645 RVA: 0x00163824 File Offset: 0x00161E24
			public DisconnectData(DispatcherOperation op, DUCE.Channel channel, Dispatcher dispatcher, HostVisual hostVisual, DUCE.ResourceHandle hostHandle, DUCE.ResourceHandle targetHandle, DUCE.MultiChannelResource contentRoot, HostVisual.DisconnectData next)
			{
				this.DispatcherOperation = op;
				this.Channel = channel;
				this.ChannelDispatcher = dispatcher;
				this.HostVisual = hostVisual;
				this.HostHandle = hostHandle;
				this.TargetHandle = targetHandle;
				this.ContentRoot = contentRoot;
				this.Next = next;
			}
		}
	}
}
