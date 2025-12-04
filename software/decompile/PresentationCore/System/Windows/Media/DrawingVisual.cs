using System;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000557 RID: 1367
	public class DrawingVisual : ContainerVisual
	{
		// Token: 0x060037A8 RID: 14248 RVA: 0x00148C50 File Offset: 0x00147250
		protected override HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
		{
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			if (this._content != null && this._content.HitTestPoint(hitTestParameters.HitPoint))
			{
				return new PointHitTestResult(this, hitTestParameters.HitPoint);
			}
			return null;
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x00148C8C File Offset: 0x0014728C
		protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			if (this._content != null && this.GetHitTestBounds().IntersectsWith(hitTestParameters.Bounds))
			{
				IntersectionDetail intersectionDetail = this._content.HitTestGeometry(hitTestParameters.InternalHitGeometry);
				if (intersectionDetail != IntersectionDetail.Empty)
				{
					return new GeometryHitTestResult(this, intersectionDetail);
				}
			}
			return null;
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x00148CE4 File Offset: 0x001472E4
		public DrawingContext RenderOpen()
		{
			base.VerifyAPIReadWrite();
			return new VisualDrawingContext(this);
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x00148CF4 File Offset: 0x001472F4
		internal override void RenderClose(IDrawingContent newContent)
		{
			IDrawingContent content = this._content;
			this._content = null;
			if (content != null)
			{
				content.PropagateChangedHandler(base.ContentsChangedHandler, false);
				base.DisconnectAttachedResource(VisualProxyFlags.IsContentConnected, content);
			}
			if (newContent != null)
			{
				newContent.PropagateChangedHandler(base.ContentsChangedHandler, true);
			}
			this._content = newContent;
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x00148D54 File Offset: 0x00147354
		internal override void FreeContent(DUCE.Channel channel)
		{
			if (this._content != null && base.CheckFlagsAnd(channel, VisualProxyFlags.IsContentConnected))
			{
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), DUCE.ResourceHandle.Null, channel);
				base.SetFlags(channel, false, VisualProxyFlags.IsContentConnected);
				this._content.ReleaseOnChannel(channel);
			}
			base.FreeContent(channel);
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x00148DB0 File Offset: 0x001473B0
		internal override Rect GetContentBounds()
		{
			if (this._content != null)
			{
				Rect empty = Rect.Empty;
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				BoundsDrawingContextWalker ctx = mediaContext.AcquireBoundsDrawingContextWalker();
				Rect contentBounds = this._content.GetContentBounds(ctx);
				mediaContext.ReleaseBoundsDrawingContextWalker(ctx);
				return contentBounds;
			}
			return Rect.Empty;
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x00148DF7 File Offset: 0x001473F7
		internal void WalkContent(DrawingContextWalker walker)
		{
			base.VerifyAPIReadOnly();
			if (this._content != null)
			{
				this._content.WalkContent(walker);
			}
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x00148E14 File Offset: 0x00147414
		internal override void RenderContent(RenderContext ctx, bool isOnChannel)
		{
			DUCE.Channel channel = ctx.Channel;
			if (this._content != null)
			{
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), this._content.AddRefOnChannel(channel), channel);
				base.SetFlags(channel, true, VisualProxyFlags.IsContentConnected);
				return;
			}
			if (isOnChannel)
			{
				DUCE.CompositionNode.SetContent(this._proxy.GetHandle(channel), DUCE.ResourceHandle.Null, channel);
			}
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x00148E78 File Offset: 0x00147478
		internal override DrawingGroup GetDrawing()
		{
			base.VerifyAPIReadOnly();
			DrawingGroup result = null;
			if (this._content != null)
			{
				result = DrawingServices.DrawingGroupFromRenderData((RenderData)this._content);
			}
			return result;
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x060037B1 RID: 14257 RVA: 0x00148EA7 File Offset: 0x001474A7
		public DrawingGroup Drawing
		{
			get
			{
				return this.GetDrawing();
			}
		}

		// Token: 0x0400241B RID: 9243
		private IDrawingContent _content;
	}
}
