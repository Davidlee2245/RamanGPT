using System;
using System.Windows.Media.Composition;
using System.Windows.Threading;

namespace System.Windows.Media.Animation
{
	// Token: 0x020006A0 RID: 1696
	internal abstract class AnimationClockResource : DUCE.IResource
	{
		// Token: 0x06004354 RID: 17236 RVA: 0x0016AF8F File Offset: 0x0016958F
		protected AnimationClockResource(AnimationClock animationClock)
		{
			this._animationClock = animationClock;
			if (this._animationClock != null)
			{
				this._animationClock.CurrentTimeInvalidated += this.OnChanged;
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06004355 RID: 17237 RVA: 0x0016AFBD File Offset: 0x001695BD
		public AnimationClock AnimationClock
		{
			get
			{
				return this._animationClock;
			}
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x0016AFC8 File Offset: 0x001695C8
		protected void OnChanged(object sender, EventArgs args)
		{
			MediaContext mediaContext = MediaContext.From(((DispatcherObject)sender).Dispatcher);
			DUCE.Channel channel = mediaContext.Channel;
			if (!this.IsResourceInvalid && this._duceResource.IsOnAnyChannel)
			{
				mediaContext.ResourcesUpdated += this.UpdateResourceFromMediaContext;
				this.IsResourceInvalid = true;
			}
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x0016B01B File Offset: 0x0016961B
		internal virtual void PropagateChangedHandlersCore(EventHandler handler, bool adding)
		{
			if (this._animationClock != null)
			{
				if (adding)
				{
					this._animationClock.CurrentTimeInvalidated += handler;
					return;
				}
				this._animationClock.CurrentTimeInvalidated -= handler;
			}
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x0016B041 File Offset: 0x00169641
		private void UpdateResourceFromMediaContext(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (this.IsResourceInvalid && (skipOnChannelCheck || this._duceResource.IsOnChannel(channel)))
			{
				this.UpdateResource(this._duceResource.GetHandle(channel), channel);
				this.IsResourceInvalid = false;
			}
		}

		// Token: 0x06004359 RID: 17241
		protected abstract void UpdateResource(DUCE.ResourceHandle handle, DUCE.Channel channel);

		// Token: 0x0600435A RID: 17242 RVA: 0x0016B078 File Offset: 0x00169678
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, this.ResourceType))
				{
					this.UpdateResource(this._duceResource.GetHandle(channel), channel);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x0016B0E4 File Offset: 0x001696E4
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this._duceResource.ReleaseOnChannel(channel);
			}
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x0016B124 File Offset: 0x00169724
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x0016B168 File Offset: 0x00169768
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x0016B175 File Offset: 0x00169775
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x00088FFD File Offset: 0x000875FD
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x00088FFD File Offset: 0x000875FD
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06004361 RID: 17249 RVA: 0x0016B183 File Offset: 0x00169783
		// (set) Token: 0x06004362 RID: 17250 RVA: 0x0016B18B File Offset: 0x0016978B
		protected bool IsResourceInvalid
		{
			get
			{
				return this._isResourceInvalid;
			}
			set
			{
				this._isResourceInvalid = value;
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06004363 RID: 17251
		protected abstract DUCE.ResourceType ResourceType { get; }

		// Token: 0x04002AA2 RID: 10914
		private DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002AA3 RID: 10915
		private bool _isResourceInvalid;

		// Token: 0x04002AA4 RID: 10916
		protected AnimationClock _animationClock;
	}
}
