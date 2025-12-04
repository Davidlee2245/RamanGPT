using System;
using System.Windows.Media.Composition;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows.Media
{
	// Token: 0x020000B5 RID: 181
	public abstract class CompositionTarget : DispatcherObject, IDisposable, ICompositionTarget
	{
		// Token: 0x0600024D RID: 589 RVA: 0x00088B58 File Offset: 0x00087158
		internal CompositionTarget()
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00088BA5 File Offset: 0x000871A5
		internal virtual void CreateUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			this._contentRoot.CreateOrAddRefOnChannel(this, outOfBandChannel, DUCE.ResourceType.TYPE_VISUAL);
			this._contentRoot.DuplicateHandle(outOfBandChannel, channel);
			outOfBandChannel.CloseBatch();
			outOfBandChannel.Commit();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00088BD4 File Offset: 0x000871D4
		internal virtual void ReleaseUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			if (this._rootVisual.Value != null)
			{
				((DUCE.IResource)this._rootVisual.Value).ReleaseOnChannel(channel);
			}
			if (this._contentRoot.IsOnChannel(channel))
			{
				this._contentRoot.ReleaseOnChannel(channel);
			}
			if (this._contentRoot.IsOnChannel(outOfBandChannel))
			{
				this._contentRoot.ReleaseOnChannel(outOfBandChannel);
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00088C35 File Offset: 0x00087235
		public virtual void Dispose()
		{
			base.VerifyAccess();
			if (!this._isDisposed)
			{
				this._isDisposed = true;
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00088C52 File Offset: 0x00087252
		internal bool IsDisposed
		{
			get
			{
				return this._isDisposed;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00088C5A File Offset: 0x0008725A
		// (set) Token: 0x06000253 RID: 595 RVA: 0x00088C6D File Offset: 0x0008726D
		public virtual Visual RootVisual
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this._rootVisual.Value;
			}
			set
			{
				this.VerifyAPIReadWrite();
				if (this._rootVisual.Value != value)
				{
					this.SetRootVisual(value);
					MediaContext.From(base.Dispatcher).PostRender();
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000254 RID: 596
		public abstract Matrix TransformToDevice { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000255 RID: 597
		public abstract Matrix TransformFromDevice { get; }

		// Token: 0x06000256 RID: 598 RVA: 0x00088C9C File Offset: 0x0008729C
		internal object StateChangedCallback(object arg)
		{
			object[] array = arg as object[];
			CompositionTarget.HostStateFlags hostStateFlags = (CompositionTarget.HostStateFlags)array[0];
			if ((hostStateFlags & CompositionTarget.HostStateFlags.WorldTransform) != CompositionTarget.HostStateFlags.None)
			{
				this._worldTransform = (Matrix)array[1];
			}
			if ((hostStateFlags & CompositionTarget.HostStateFlags.ClipBounds) != CompositionTarget.HostStateFlags.None)
			{
				this._worldClipBounds = (Rect)array[2];
			}
			if (this._rootVisual.Value != null)
			{
				Visual.PropagateFlags(this._rootVisual.Value, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
			return null;
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00088CFD File Offset: 0x000872FD
		void ICompositionTarget.AddRefOnChannel(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			this.CreateUCEResources(channel, outOfBandChannel);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00088D07 File Offset: 0x00087307
		void ICompositionTarget.ReleaseOnChannel(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			this.ReleaseUCEResources(channel, outOfBandChannel);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00088D14 File Offset: 0x00087314
		void ICompositionTarget.Render(bool inResize, DUCE.Channel channel)
		{
			if (this._rootVisual.Value != null)
			{
				bool flag = false;
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordGeneral | EventTrace.Keyword.KeywordPerf, EventTrace.Level.Info))
				{
					flag = true;
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientPrecomputeSceneBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, PerfService.GetPerfElementID(this));
				}
				this._rootVisual.Value.Precompute();
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientPrecomputeSceneEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info);
				}
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientCompileSceneBegin, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info, PerfService.GetPerfElementID(this));
				}
				this.Compile(channel);
				if (flag)
				{
					EventTrace.EventProvider.TraceEvent(EventTrace.Event.WClientCompileSceneEnd, EventTrace.Keyword.KeywordPerf | EventTrace.Keyword.KeywordGraphics, EventTrace.Level.Info);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00088DCC File Offset: 0x000873CC
		internal Matrix WorldTransform
		{
			get
			{
				return this._worldTransform;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00088DD4 File Offset: 0x000873D4
		internal Rect WorldClipBounds
		{
			get
			{
				return this._worldClipBounds;
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00088DDC File Offset: 0x000873DC
		private void Compile(DUCE.Channel channel)
		{
			MediaContext mediaContext = MediaContext.From(base.Dispatcher);
			Invariant.Assert(this._rootVisual.Value != null);
			Invariant.Assert(channel != null);
			RenderContext renderContext;
			if (this._cachedRenderContext != null)
			{
				renderContext = this._cachedRenderContext;
				this._cachedRenderContext = null;
			}
			else
			{
				renderContext = new RenderContext();
			}
			renderContext.Initialize(channel, this._contentRoot.GetHandle(channel));
			if (mediaContext.IsConnected)
			{
				this._rootVisual.Value.Render(renderContext, 0U);
			}
			this._cachedRenderContext = renderContext;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00088E64 File Offset: 0x00087464
		private void SetRootVisual(Visual visual)
		{
			if (visual != null && (visual._parent != null || visual.IsRootElement))
			{
				throw new ArgumentException(SR.Get("CompositionTarget_RootVisual_HasParent"));
			}
			DUCE.Channel channel = MediaContext.From(base.Dispatcher).GetChannels().Channel;
			if (this._rootVisual.Value != null && this._contentRoot.IsOnChannel(channel))
			{
				this.ClearRootNode(channel);
				((DUCE.IResource)this._rootVisual.Value).ReleaseOnChannel(channel);
				this._rootVisual.Value.IsRootElement = false;
			}
			this._rootVisual.Value = visual;
			if (this._rootVisual.Value != null)
			{
				this._rootVisual.Value.IsRootElement = true;
				this._rootVisual.Value.SetFlagsOnAllChannels(true, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00088F2A File Offset: 0x0008752A
		private void ClearRootNode(DUCE.Channel channel)
		{
			DUCE.CompositionNode.RemoveAllChildren(this._contentRoot.GetHandle(channel), channel);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x00088F3E File Offset: 0x0008753E
		internal void VerifyAPIReadOnly()
		{
			base.VerifyAccess();
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("CompositionTarget");
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00088F59 File Offset: 0x00087559
		internal void VerifyAPIReadWrite()
		{
			base.VerifyAccess();
			if (this._isDisposed)
			{
				throw new ObjectDisposedException("CompositionTarget");
			}
			MediaContext.From(base.Dispatcher).VerifyWriteAccess();
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000261 RID: 609 RVA: 0x00088F84 File Offset: 0x00087584
		// (remove) Token: 0x06000262 RID: 610 RVA: 0x00088F9C File Offset: 0x0008759C
		public static event EventHandler Rendering
		{
			add
			{
				MediaContext mediaContext = MediaContext.From(Dispatcher.CurrentDispatcher);
				mediaContext.Rendering += value;
				mediaContext.PostRender();
			}
			remove
			{
				MediaContext.From(Dispatcher.CurrentDispatcher).Rendering -= value;
			}
		}

		// Token: 0x04000443 RID: 1091
		internal DUCE.MultiChannelResource _contentRoot;

		// Token: 0x04000444 RID: 1092
		internal const DUCE.ResourceType s_contentRootType = DUCE.ResourceType.TYPE_VISUAL;

		// Token: 0x04000445 RID: 1093
		private bool _isDisposed;

		// Token: 0x04000446 RID: 1094
		private SecurityCriticalDataForSet<Visual> _rootVisual;

		// Token: 0x04000447 RID: 1095
		private RenderContext _cachedRenderContext;

		// Token: 0x04000448 RID: 1096
		private Matrix _worldTransform = Matrix.Identity;

		// Token: 0x04000449 RID: 1097
		private Rect _worldClipBounds = new Rect(-8.988465674311579E+307, -8.988465674311579E+307, double.MaxValue, double.MaxValue);

		// Token: 0x020005A8 RID: 1448
		internal enum HostStateFlags : uint
		{
			// Token: 0x04002631 RID: 9777
			None,
			// Token: 0x04002632 RID: 9778
			WorldTransform,
			// Token: 0x04002633 RID: 9779
			ClipBounds
		}
	}
}
