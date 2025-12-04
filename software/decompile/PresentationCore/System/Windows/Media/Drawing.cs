using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x0200061C RID: 1564
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Drawing : Animatable, IDrawingContent, DUCE.IResource
	{
		// Token: 0x06003DA4 RID: 15780 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Drawing()
		{
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06003DA5 RID: 15781 RVA: 0x001595F9 File Offset: 0x00157BF9
		public Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				return this.GetBounds();
			}
		}

		// Token: 0x06003DA6 RID: 15782
		internal abstract void WalkCurrentValue(DrawingContextWalker ctx);

		// Token: 0x06003DA7 RID: 15783 RVA: 0x00159607 File Offset: 0x00157C07
		Rect IDrawingContent.GetContentBounds(BoundsDrawingContextWalker ctx)
		{
			this.WalkCurrentValue(ctx);
			return ctx.Bounds;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x00159616 File Offset: 0x00157C16
		void IDrawingContent.WalkContent(DrawingContextWalker ctx)
		{
			this.WalkCurrentValue(ctx);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x0015961F File Offset: 0x00157C1F
		bool IDrawingContent.HitTestPoint(Point point)
		{
			return DrawingServices.HitTestPoint(this, point);
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x00159628 File Offset: 0x00157C28
		IntersectionDetail IDrawingContent.HitTestGeometry(PathGeometry geometry)
		{
			return DrawingServices.HitTestGeometry(this, geometry);
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x00159631 File Offset: 0x00157C31
		void IDrawingContent.PropagateChangedHandler(EventHandler handler, bool adding)
		{
			if (!base.IsFrozen)
			{
				if (adding)
				{
					this.Changed += handler;
					return;
				}
				this.Changed -= handler;
			}
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x00159650 File Offset: 0x00157C50
		internal Rect GetBounds()
		{
			BoundsDrawingContextWalker boundsDrawingContextWalker = new BoundsDrawingContextWalker();
			this.WalkCurrentValue(boundsDrawingContextWalker);
			return boundsDrawingContextWalker.Bounds;
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x00159670 File Offset: 0x00157C70
		public new Drawing Clone()
		{
			return (Drawing)base.Clone();
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x0015967D File Offset: 0x00157C7D
		public new Drawing CloneCurrentValue()
		{
			return (Drawing)base.CloneCurrentValue();
		}

		// Token: 0x06003DAF RID: 15791
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06003DB0 RID: 15792 RVA: 0x0015968C File Offset: 0x00157C8C
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06003DB1 RID: 15793
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06003DB2 RID: 15794 RVA: 0x001596C8 File Offset: 0x00157CC8
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06003DB3 RID: 15795
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06003DB4 RID: 15796 RVA: 0x00159704 File Offset: 0x00157D04
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06003DB5 RID: 15797
		internal abstract int GetChannelCountCore();

		// Token: 0x06003DB6 RID: 15798 RVA: 0x00159740 File Offset: 0x00157D40
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06003DB7 RID: 15799
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06003DB8 RID: 15800 RVA: 0x00159748 File Offset: 0x00157D48
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}
	}
}
