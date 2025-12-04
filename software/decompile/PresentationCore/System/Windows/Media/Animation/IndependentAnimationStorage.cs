using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000752 RID: 1874
	internal abstract class IndependentAnimationStorage : AnimationStorage, DUCE.IResource
	{
		// Token: 0x0600486D RID: 18541
		protected abstract void UpdateResourceCore(DUCE.Channel channel);

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x0600486E RID: 18542
		protected abstract DUCE.ResourceType ResourceType { get; }

		// Token: 0x0600486F RID: 18543 RVA: 0x001785DC File Offset: 0x00176BDC
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, this.ResourceType))
				{
					this._updateResourceHandler = new MediaContext.ResourcesUpdatedHandler(this.UpdateResource);
					this.UpdateResourceCore(channel);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06004870 RID: 18544 RVA: 0x0017864C File Offset: 0x00176C4C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this._duceResource.ReleaseOnChannel(channel);
				if (!this._duceResource.IsOnAnyChannel)
				{
					DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
					if (!this._isValid)
					{
						MediaContext.From(dependencyObject.Dispatcher).ResourcesUpdated -= this._updateResourceHandler;
						this._isValid = true;
					}
					this._updateResourceHandler = null;
				}
			}
		}

		// Token: 0x06004871 RID: 18545 RVA: 0x001786D8 File Offset: 0x00176CD8
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06004872 RID: 18546 RVA: 0x0017871C File Offset: 0x00176D1C
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004873 RID: 18547 RVA: 0x00178729 File Offset: 0x00176D29
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004874 RID: 18548 RVA: 0x00088FFD File Offset: 0x000875FD
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004875 RID: 18549 RVA: 0x00088FFD File Offset: 0x000875FD
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004876 RID: 18550 RVA: 0x00178737 File Offset: 0x00176D37
		private void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				this.UpdateResourceCore(channel);
				this._isValid = true;
			}
		}

		// Token: 0x06004877 RID: 18551 RVA: 0x00178758 File Offset: 0x00176D58
		internal void InvalidateResource()
		{
			if (this._isValid && this._updateResourceHandler != null)
			{
				DependencyObject dependencyObject = (DependencyObject)this._dependencyObject.Target;
				this._isValid = false;
				MediaContext.CurrentMediaContext.ResourcesUpdated += this._updateResourceHandler;
			}
		}

		// Token: 0x06004878 RID: 18552 RVA: 0x00178794 File Offset: 0x00176D94
		internal static DUCE.ResourceHandle GetResourceHandle(DependencyObject d, DependencyProperty dp, DUCE.Channel channel)
		{
			IndependentAnimationStorage independentAnimationStorage = AnimationStorage.GetStorage(d, dp) as IndependentAnimationStorage;
			if (independentAnimationStorage == null)
			{
				return DUCE.ResourceHandle.Null;
			}
			return ((DUCE.IResource)independentAnimationStorage).GetHandle(channel);
		}

		// Token: 0x04002D2B RID: 11563
		protected MediaContext.ResourcesUpdatedHandler _updateResourceHandler;

		// Token: 0x04002D2C RID: 11564
		protected DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002D2D RID: 11565
		private bool _isValid = true;
	}
}
