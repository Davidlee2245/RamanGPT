using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000550 RID: 1360
	public class VisualTarget : CompositionTarget
	{
		// Token: 0x06003767 RID: 14183 RVA: 0x00147DEF File Offset: 0x001463EF
		public VisualTarget(HostVisual hostVisual)
		{
			if (hostVisual == null)
			{
				throw new ArgumentNullException("hostVisual");
			}
			this._hostVisual = hostVisual;
			this._connected = false;
			MediaContext.RegisterICompositionTarget(base.Dispatcher, this);
		}

		// Token: 0x06003768 RID: 14184 RVA: 0x00147E20 File Offset: 0x00146420
		private void BeginHosting()
		{
			try
			{
				this._hostVisual.BeginHosting(this);
				this._connected = true;
			}
			catch
			{
				MediaContext.UnregisterICompositionTarget(base.Dispatcher, this);
				throw;
			}
		}

		// Token: 0x06003769 RID: 14185 RVA: 0x00147E64 File Offset: 0x00146464
		internal override void CreateUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			this._outOfBandChannel = outOfBandChannel;
			base.CreateUCEResources(channel, outOfBandChannel);
			base.StateChangedCallback(new object[]
			{
				CompositionTarget.HostStateFlags.None
			});
			this._contentRoot.CreateOrAddRefOnChannel(this, outOfBandChannel, DUCE.ResourceType.TYPE_VISUAL);
			this._contentRoot.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VISUAL);
			this.BeginHosting();
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x0600376A RID: 14186 RVA: 0x00147EBC File Offset: 0x001464BC
		public override Matrix TransformToDevice
		{
			get
			{
				base.VerifyAPIReadOnly();
				Matrix worldTransform = base.WorldTransform;
				worldTransform.Invert();
				return worldTransform;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x0600376B RID: 14187 RVA: 0x00147EDE File Offset: 0x001464DE
		public override Matrix TransformFromDevice
		{
			get
			{
				base.VerifyAPIReadOnly();
				return base.WorldTransform;
			}
		}

		// Token: 0x0600376C RID: 14188 RVA: 0x00147EEC File Offset: 0x001464EC
		public override void Dispose()
		{
			try
			{
				base.VerifyAccess();
				if (!base.IsDisposed && this._hostVisual != null && this._connected)
				{
					this.RootVisual = null;
					MediaContext.UnregisterICompositionTarget(base.Dispatcher, this);
				}
			}
			finally
			{
				base.Dispose();
			}
		}

		// Token: 0x0600376D RID: 14189 RVA: 0x00147F44 File Offset: 0x00146544
		private void EndHosting()
		{
			this._hostVisual.EndHosting();
			this._connected = false;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x00147F58 File Offset: 0x00146558
		internal override void ReleaseUCEResources(DUCE.Channel channel, DUCE.Channel outOfBandChannel)
		{
			this.EndHosting();
			this._contentRoot.ReleaseOnChannel(channel);
			if (this._contentRoot.IsOnChannel(outOfBandChannel))
			{
				this._contentRoot.ReleaseOnChannel(outOfBandChannel);
			}
			base.ReleaseUCEResources(channel, outOfBandChannel);
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x0600376F RID: 14191 RVA: 0x00147F90 File Offset: 0x00146590
		internal DUCE.Channel OutOfBandChannel
		{
			get
			{
				return this._outOfBandChannel;
			}
		}

		// Token: 0x04002405 RID: 9221
		private DUCE.Channel _outOfBandChannel;

		// Token: 0x04002406 RID: 9222
		private HostVisual _hostVisual;

		// Token: 0x04002407 RID: 9223
		private bool _connected;
	}
}
