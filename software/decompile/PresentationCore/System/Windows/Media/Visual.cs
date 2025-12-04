using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Diagnostics;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media.Composition;
using System.Windows.Media.Effects;
using System.Windows.Media.Media3D;
using MS.Internal;
using MS.Internal.Media;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020000B6 RID: 182
	public abstract class Visual : DependencyObject, DUCE.IResource
	{
		// Token: 0x06000263 RID: 611 RVA: 0x00088FAE File Offset: 0x000875AE
		internal Visual(DUCE.ResourceType resourceType)
		{
			if (resourceType != DUCE.ResourceType.TYPE_VISUAL && resourceType == DUCE.ResourceType.TYPE_VIEWPORT3DVISUAL)
			{
				this.SetFlags(true, VisualFlags.IsViewport3DVisual);
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00088FD7 File Offset: 0x000875D7
		protected Visual() : this(DUCE.ResourceType.TYPE_VISUAL)
		{
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00088FE1 File Offset: 0x000875E1
		internal bool IsOnChannel(DUCE.Channel channel)
		{
			return this._proxy.IsOnChannel(channel);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00088FEF File Offset: 0x000875EF
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			return this._proxy.GetHandle(channel);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00088FFD File Offset: 0x000875FD
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00089004 File Offset: 0x00087604
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			return this.AddRefOnChannelCore(channel);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00089010 File Offset: 0x00087610
		internal virtual DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			DUCE.ResourceType resourceType = DUCE.ResourceType.TYPE_VISUAL;
			if (this.CheckFlagsAnd(VisualFlags.IsViewport3DVisual))
			{
				resourceType = DUCE.ResourceType.TYPE_VIEWPORT3DVISUAL;
			}
			this._proxy.CreateOrAddRefOnChannel(this, channel, resourceType);
			return this._proxy.GetHandle(channel);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x0008904B File Offset: 0x0008764B
		internal virtual void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			this._proxy.ReleaseOnChannel(channel);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0008905A File Offset: 0x0008765A
		void DUCE.IResource.RemoveChildFromParent(DUCE.IResource parent, DUCE.Channel channel)
		{
			DUCE.CompositionNode.RemoveChild(parent.GetHandle(channel), this._proxy.GetHandle(channel), channel);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00089075 File Offset: 0x00087675
		int DUCE.IResource.GetChannelCount()
		{
			return this._proxy.Count;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00089082 File Offset: 0x00087682
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._proxy.GetChannel(index);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00089090 File Offset: 0x00087690
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0008909A File Offset: 0x0008769A
		internal bool IsVisualChildrenIterationInProgress
		{
			[FriendAccessAllowed]
			get
			{
				return this.CheckFlagsAnd(VisualFlags.IsVisualChildrenIterationInProgress);
			}
			[FriendAccessAllowed]
			set
			{
				this.SetFlags(value, VisualFlags.IsVisualChildrenIterationInProgress);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000270 RID: 624 RVA: 0x000890A5 File Offset: 0x000876A5
		// (set) Token: 0x06000271 RID: 625 RVA: 0x000890AE File Offset: 0x000876AE
		internal bool IsRootElement
		{
			get
			{
				return this.CheckFlagsAnd(VisualFlags.ShouldPostRender);
			}
			set
			{
				this.SetFlags(value, VisualFlags.ShouldPostRender);
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x000890B8 File Offset: 0x000876B8
		internal virtual Rect GetContentBounds()
		{
			return Rect.Empty;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void RenderContent(RenderContext ctx, bool isOnChannel)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void RenderClose(IDrawingContent newContent)
		{
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000275 RID: 629 RVA: 0x000890BF File Offset: 0x000876BF
		internal Rect VisualContentBounds
		{
			get
			{
				this.VerifyAPIReadWrite();
				return this.GetContentBounds();
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000276 RID: 630 RVA: 0x000890D0 File Offset: 0x000876D0
		internal Rect VisualDescendantBounds
		{
			get
			{
				this.VerifyAPIReadWrite();
				Rect rect = this.CalculateSubgraphBoundsInnerSpace();
				if (DoubleUtil.RectHasNaN(rect))
				{
					rect.X = double.NegativeInfinity;
					rect.Y = double.NegativeInfinity;
					rect.Width = double.PositiveInfinity;
					rect.Height = double.PositiveInfinity;
				}
				return rect;
			}
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00089133 File Offset: 0x00087733
		internal Rect CalculateSubgraphBoundsInnerSpace()
		{
			return this.CalculateSubgraphBoundsInnerSpace(false);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0008913C File Offset: 0x0008773C
		internal Rect CalculateSubgraphRenderBoundsInnerSpace()
		{
			return this.CalculateSubgraphBoundsInnerSpace(true);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00089148 File Offset: 0x00087748
		internal virtual Rect CalculateSubgraphBoundsInnerSpace(bool renderBounds)
		{
			Rect empty = Rect.Empty;
			int visualChildrenCount = this.VisualChildrenCount;
			for (int i = 0; i < visualChildrenCount; i++)
			{
				Visual visualChild = this.GetVisualChild(i);
				if (visualChild != null)
				{
					Rect rect = visualChild.CalculateSubgraphBoundsOuterSpace(renderBounds);
					empty.Union(rect);
				}
			}
			Rect rect2 = this.GetContentBounds();
			if (renderBounds && this.IsEmptyRenderBounds(ref rect2))
			{
				rect2 = Rect.Empty;
			}
			empty.Union(rect2);
			return empty;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x000891B1 File Offset: 0x000877B1
		internal Rect CalculateSubgraphBoundsOuterSpace()
		{
			return this.CalculateSubgraphBoundsOuterSpace(false);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000891BA File Offset: 0x000877BA
		internal Rect CalculateSubgraphRenderBoundsOuterSpace()
		{
			return this.CalculateSubgraphBoundsOuterSpace(true);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000891C4 File Offset: 0x000877C4
		private Rect CalculateSubgraphBoundsOuterSpace(bool renderBounds)
		{
			Rect rect = Rect.Empty;
			rect = this.CalculateSubgraphBoundsInnerSpace(renderBounds);
			if (this.CheckFlagsAnd(VisualFlags.NodeHasEffect))
			{
				Effect value = Visual.EffectField.GetValue(this);
				if (value != null)
				{
					Rect rect2 = new Rect(0.0, 0.0, 1.0, 1.0);
					Rect rect3 = Effect.UnitToWorld(value.EffectMapping.TransformBounds(rect2), rect);
					rect.Union(rect3);
				}
			}
			Geometry value2 = Visual.ClipField.GetValue(this);
			if (value2 != null)
			{
				rect.Intersect(value2.Bounds);
			}
			Transform value3 = Visual.TransformField.GetValue(this);
			if (value3 != null && !value3.IsIdentity)
			{
				Matrix value4 = value3.Value;
				MatrixUtil.TransformRect(ref rect, ref value4);
			}
			if (!rect.IsEmpty)
			{
				rect.X += this._offset.X;
				rect.Y += this._offset.Y;
			}
			Rect? value5 = Visual.ScrollableAreaClipField.GetValue(this);
			if (value5 != null)
			{
				rect.Intersect(value5.Value);
			}
			if (DoubleUtil.RectHasNaN(rect))
			{
				rect.X = double.NegativeInfinity;
				rect.Y = double.NegativeInfinity;
				rect.Width = double.PositiveInfinity;
				rect.Height = double.PositiveInfinity;
			}
			return rect;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00089332 File Offset: 0x00087932
		private bool IsEmptyRenderBounds(ref Rect bounds)
		{
			return bounds.Width <= 0.0 || bounds.Height <= 0.0;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void FreeContent(DUCE.Channel channel)
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0008935C File Offset: 0x0008795C
		private bool IsCyclicBrushRootOnChannel(DUCE.Channel channel)
		{
			bool result = false;
			Dictionary<DUCE.Channel, int> value = Visual.ChannelsToCyclicBrushMapField.GetValue(this);
			int num;
			if (value != null && value.TryGetValue(channel, out num))
			{
				result = (num > 0);
			}
			return result;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0008938C File Offset: 0x0008798C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			if (!this.IsOnChannel(channel) || this.CheckFlagsAnd(channel, VisualProxyFlags.IsDeleteResourceInProgress))
			{
				return;
			}
			this.SetFlags(channel, true, VisualProxyFlags.IsDeleteResourceInProgress);
			try
			{
				this.SetFlags(channel, false, VisualProxyFlags.IsConnectedToParent);
				if (!this.CheckFlagsOr(VisualFlags.NodeIsCyclicBrushRoot) || !channel.IsConnected || channel.IsSynchronous || !this.IsCyclicBrushRootOnChannel(channel))
				{
					this.FreeContent(channel);
					Transform value = Visual.TransformField.GetValue(this);
					if (value != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsTransformDirty))
					{
						((DUCE.IResource)value).ReleaseOnChannel(channel);
					}
					Effect value2 = Visual.EffectField.GetValue(this);
					if (value2 != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsEffectDirty))
					{
						((DUCE.IResource)value2).ReleaseOnChannel(channel);
					}
					Geometry value3 = Visual.ClipField.GetValue(this);
					if (value3 != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsClipDirty))
					{
						((DUCE.IResource)value3).ReleaseOnChannel(channel);
					}
					Brush value4 = Visual.OpacityMaskField.GetValue(this);
					if (value4 != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsOpacityMaskDirty))
					{
						((DUCE.IResource)value4).ReleaseOnChannel(channel);
					}
					CacheMode value5 = Visual.CacheModeField.GetValue(this);
					if (value5 != null && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsCacheModeDirty))
					{
						((DUCE.IResource)value5).ReleaseOnChannel(channel);
					}
					this.ReleaseOnChannelCore(channel);
					int visualChildrenCount = this.VisualChildrenCount;
					for (int i = 0; i < visualChildrenCount; i++)
					{
						Visual visualChild = this.GetVisualChild(i);
						if (visualChild != null)
						{
							((DUCE.IResource)visualChild).ReleaseOnChannel(channel);
						}
					}
				}
			}
			finally
			{
				if (this.IsOnChannel(channel))
				{
					this.SetFlags(channel, false, VisualProxyFlags.IsDeleteResourceInProgress);
				}
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00089514 File Offset: 0x00087B14
		internal virtual void AddRefOnChannelForCyclicBrush(ICyclicBrush cyclicBrush, DUCE.Channel channel)
		{
			Dictionary<DUCE.Channel, int> dictionary = Visual.ChannelsToCyclicBrushMapField.GetValue(this);
			if (dictionary == null)
			{
				dictionary = new Dictionary<DUCE.Channel, int>();
				Visual.ChannelsToCyclicBrushMapField.SetValue(this, dictionary);
			}
			if (!dictionary.ContainsKey(channel))
			{
				this.SetFlags(true, VisualFlags.NodeIsCyclicBrushRoot);
				dictionary[channel] = 1;
			}
			else
			{
				Dictionary<DUCE.Channel, int> dictionary2 = dictionary;
				dictionary2[channel]++;
			}
			Dictionary<ICyclicBrush, int> dictionary3 = Visual.CyclicBrushToChannelsMapField.GetValue(this);
			if (dictionary3 == null)
			{
				dictionary3 = new Dictionary<ICyclicBrush, int>();
				Visual.CyclicBrushToChannelsMapField.SetValue(this, dictionary3);
			}
			if (!dictionary3.ContainsKey(cyclicBrush))
			{
				dictionary3[cyclicBrush] = 1;
			}
			else
			{
				Dictionary<ICyclicBrush, int> dictionary4 = dictionary3;
				dictionary4[cyclicBrush]++;
			}
			cyclicBrush.RenderForCyclicBrush(channel, false);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000895CC File Offset: 0x00087BCC
		internal virtual void ReleaseOnChannelForCyclicBrush(ICyclicBrush cyclicBrush, DUCE.Channel channel)
		{
			Dictionary<ICyclicBrush, int> value = Visual.CyclicBrushToChannelsMapField.GetValue(this);
			if (value[cyclicBrush] == 1)
			{
				value.Remove(cyclicBrush);
			}
			else
			{
				value[cyclicBrush]--;
			}
			Dictionary<DUCE.Channel, int> value2 = Visual.ChannelsToCyclicBrushMapField.GetValue(this);
			value2[channel]--;
			if (value2[channel] == 0)
			{
				value2.Remove(channel);
				this.SetFlags(false, VisualFlags.NodeIsCyclicBrushRoot);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
				if ((this._parent == null || !this.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent)) && !this.IsRootElement)
				{
					((DUCE.IResource)this).ReleaseOnChannel(channel);
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0008966F File Offset: 0x00087C6F
		internal void VerifyAPIReadOnly()
		{
			base.VerifyAccess();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00089677 File Offset: 0x00087C77
		internal void VerifyAPIReadOnly(DependencyObject value)
		{
			this.VerifyAPIReadOnly();
			MediaSystem.AssertSameContext(this, value);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00089686 File Offset: 0x00087C86
		internal void VerifyAPIReadWrite()
		{
			this.VerifyAPIReadOnly();
			MediaContext.From(base.Dispatcher).VerifyWriteAccess();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0008969E File Offset: 0x00087C9E
		internal void VerifyAPIReadWrite(DependencyObject value)
		{
			this.VerifyAPIReadWrite();
			MediaSystem.AssertSameContext(this, value);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000896B0 File Offset: 0x00087CB0
		internal void Precompute()
		{
			if (this.CheckFlagsAnd(VisualFlags.IsSubtreeDirtyForPrecompute))
			{
				using (base.Dispatcher.DisableProcessing())
				{
					MediaContext mediaContext = MediaContext.From(base.Dispatcher);
					try
					{
						mediaContext.PushReadOnlyAccess();
						Rect rect;
						this.PrecomputeRecursive(out rect);
					}
					finally
					{
						mediaContext.PopReadOnlyAccess();
					}
				}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00089720 File Offset: 0x00087D20
		internal virtual void PrecomputeContent()
		{
			this._bboxSubgraph = this.GetHitTestBounds();
			if (DoubleUtil.RectHasNaN(this._bboxSubgraph))
			{
				this._bboxSubgraph.X = double.NegativeInfinity;
				this._bboxSubgraph.Y = double.NegativeInfinity;
				this._bboxSubgraph.Width = double.PositiveInfinity;
				this._bboxSubgraph.Height = double.PositiveInfinity;
			}
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00089798 File Offset: 0x00087D98
		internal void PrecomputeRecursive(out Rect bboxSubgraph)
		{
			if (this.Enter())
			{
				try
				{
					if (this.CheckFlagsAnd(VisualFlags.IsSubtreeDirtyForPrecompute))
					{
						this.PrecomputeContent();
						int visualChildrenCount = this.VisualChildrenCount;
						for (int i = 0; i < visualChildrenCount; i++)
						{
							Visual visualChild = this.GetVisualChild(i);
							if (visualChild != null)
							{
								Rect rect;
								visualChild.PrecomputeRecursive(out rect);
								this._bboxSubgraph.Union(rect);
							}
						}
						this.SetFlags(false, VisualFlags.IsSubtreeDirtyForPrecompute);
					}
					bboxSubgraph = this._bboxSubgraph;
					Geometry value = Visual.ClipField.GetValue(this);
					if (value != null)
					{
						bboxSubgraph.Intersect(value.Bounds);
					}
					Transform value2 = Visual.TransformField.GetValue(this);
					if (value2 != null && !value2.IsIdentity)
					{
						Matrix value3 = value2.Value;
						MatrixUtil.TransformRect(ref bboxSubgraph, ref value3);
					}
					if (!bboxSubgraph.IsEmpty)
					{
						bboxSubgraph.X += this._offset.X;
						bboxSubgraph.Y += this._offset.Y;
					}
					Rect? value4 = Visual.ScrollableAreaClipField.GetValue(this);
					if (value4 != null)
					{
						bboxSubgraph.Intersect(value4.Value);
					}
					if (DoubleUtil.RectHasNaN(bboxSubgraph))
					{
						bboxSubgraph.X = double.NegativeInfinity;
						bboxSubgraph.Y = double.NegativeInfinity;
						bboxSubgraph.Width = double.PositiveInfinity;
						bboxSubgraph.Height = double.PositiveInfinity;
					}
					return;
				}
				finally
				{
					this.Exit();
				}
			}
			bboxSubgraph = default(Rect);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00089920 File Offset: 0x00087F20
		internal void Render(RenderContext ctx, uint childIndex)
		{
			DUCE.Channel channel = ctx.Channel;
			if (this.CheckFlagsAnd(channel, VisualProxyFlags.IsSubtreeDirtyForRender) || !this.IsOnChannel(channel))
			{
				this.RenderRecursive(ctx);
			}
			if (this.IsOnChannel(channel) && !this.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent) && !ctx.Root.IsNull)
			{
				DUCE.CompositionNode.InsertChildAt(ctx.Root, this._proxy.GetHandle(channel), childIndex, channel);
				this.SetFlags(channel, true, VisualProxyFlags.IsConnectedToParent);
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0008999C File Offset: 0x00087F9C
		internal virtual void RenderRecursive(RenderContext ctx)
		{
			if (this.Enter())
			{
				try
				{
					DUCE.Channel channel = ctx.Channel;
					DUCE.ResourceHandle handle = DUCE.ResourceHandle.Null;
					bool flag = this.IsOnChannel(channel);
					VisualProxyFlags flags;
					if (flag)
					{
						handle = this._proxy.GetHandle(channel);
						flags = this._proxy.GetFlags(channel);
					}
					else
					{
						handle = ((DUCE.IResource)this).AddRefOnChannel(channel);
						this.SetFlags(channel, true, VisualProxyFlags.Viewport3DVisual_IsCameraDirty | VisualProxyFlags.Viewport3DVisual_IsViewportDirty);
						flags = (VisualProxyFlags.IsSubtreeDirtyForRender | VisualProxyFlags.IsTransformDirty | VisualProxyFlags.IsClipDirty | VisualProxyFlags.IsContentDirty | VisualProxyFlags.IsOpacityDirty | VisualProxyFlags.IsOpacityMaskDirty | VisualProxyFlags.IsOffsetDirty | VisualProxyFlags.IsClearTypeHintDirty | VisualProxyFlags.IsGuidelineCollectionDirty | VisualProxyFlags.IsEdgeModeDirty | VisualProxyFlags.IsBitmapScalingModeDirty | VisualProxyFlags.IsEffectDirty | VisualProxyFlags.IsCacheModeDirty | VisualProxyFlags.IsScrollableAreaClipDirty | VisualProxyFlags.IsTextRenderingModeDirty | VisualProxyFlags.IsTextHintingModeDirty);
					}
					this.UpdateCacheMode(channel, handle, flags, flag);
					this.UpdateTransform(channel, handle, flags, flag);
					this.UpdateClip(channel, handle, flags, flag);
					this.UpdateOffset(channel, handle, flags, flag);
					this.UpdateEffect(channel, handle, flags, flag);
					this.UpdateGuidelines(channel, handle, flags, flag);
					this.UpdateContent(ctx, flags, flag);
					this.UpdateOpacity(channel, handle, flags, flag);
					this.UpdateOpacityMask(channel, handle, flags, flag);
					this.UpdateRenderOptions(channel, handle, flags, flag);
					this.UpdateChildren(ctx, handle);
					this.UpdateScrollableAreaClip(channel, handle, flags, flag);
					this.SetFlags(channel, false, VisualProxyFlags.IsSubtreeDirtyForRender);
				}
				finally
				{
					this.Exit();
				}
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x00089A9C File Offset: 0x0008809C
		internal bool Enter()
		{
			if (this.CheckFlagsAnd(VisualFlags.ReentrancyFlag))
			{
				return false;
			}
			this.SetFlags(true, VisualFlags.ReentrancyFlag);
			return true;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00089ABA File Offset: 0x000880BA
		internal void Exit()
		{
			this.SetFlags(false, VisualFlags.ReentrancyFlag);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00089AC8 File Offset: 0x000880C8
		private void UpdateOpacity(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsOpacityDirty) != VisualProxyFlags.None)
			{
				double value = Visual.OpacityField.GetValue(this);
				if (isOnChannel || value < 1.0)
				{
					DUCE.CompositionNode.SetAlpha(handle, value, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsOpacityDirty);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00089B0C File Offset: 0x0008810C
		private void UpdateOpacityMask(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsOpacityMaskDirty) != VisualProxyFlags.None)
			{
				Brush value = Visual.OpacityMaskField.GetValue(this);
				if (value != null)
				{
					DUCE.CompositionNode.SetAlphaMask(handle, ((DUCE.IResource)value).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.CompositionNode.SetAlphaMask(handle, DUCE.ResourceHandle.Null, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsOpacityMaskDirty);
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00089B58 File Offset: 0x00088158
		private void UpdateTransform(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsTransformDirty) != VisualProxyFlags.None)
			{
				Transform value = Visual.TransformField.GetValue(this);
				if (value != null)
				{
					DUCE.CompositionNode.SetTransform(handle, ((DUCE.IResource)value).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.CompositionNode.SetTransform(handle, DUCE.ResourceHandle.Null, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsTransformDirty);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00089BA4 File Offset: 0x000881A4
		private void UpdateEffect(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsEffectDirty) != VisualProxyFlags.None)
			{
				Effect value = Visual.EffectField.GetValue(this);
				if (value != null)
				{
					DUCE.CompositionNode.SetEffect(handle, ((DUCE.IResource)value).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.CompositionNode.SetEffect(handle, DUCE.ResourceHandle.Null, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsEffectDirty);
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00089BF8 File Offset: 0x000881F8
		private void UpdateCacheMode(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsCacheModeDirty) != VisualProxyFlags.None)
			{
				CacheMode value = Visual.CacheModeField.GetValue(this);
				if (value != null)
				{
					DUCE.CompositionNode.SetCacheMode(handle, ((DUCE.IResource)value).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.CompositionNode.SetCacheMode(handle, DUCE.ResourceHandle.Null, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsCacheModeDirty);
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00089C4C File Offset: 0x0008824C
		private void UpdateClip(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsClipDirty) != VisualProxyFlags.None)
			{
				Geometry value = Visual.ClipField.GetValue(this);
				if (value != null)
				{
					DUCE.CompositionNode.SetClip(handle, ((DUCE.IResource)value).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.CompositionNode.SetClip(handle, DUCE.ResourceHandle.Null, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsClipDirty);
			}
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00089C98 File Offset: 0x00088298
		private void UpdateScrollableAreaClip(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsScrollableAreaClipDirty) != VisualProxyFlags.None)
			{
				Rect? value = Visual.ScrollableAreaClipField.GetValue(this);
				if (isOnChannel || value != null)
				{
					DUCE.CompositionNode.SetScrollableAreaClip(handle, value, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsScrollableAreaClipDirty);
			}
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00089CDC File Offset: 0x000882DC
		private void UpdateOffset(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsOffsetDirty) != VisualProxyFlags.None)
			{
				if (isOnChannel || this._offset != default(Vector))
				{
					DUCE.CompositionNode.SetOffset(handle, this._offset.X, this._offset.Y, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsOffsetDirty);
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00089D30 File Offset: 0x00088330
		private void UpdateGuidelines(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsGuidelineCollectionDirty) != VisualProxyFlags.None)
			{
				DoubleCollection value = Visual.GuidelinesXField.GetValue(this);
				DoubleCollection value2 = Visual.GuidelinesYField.GetValue(this);
				if (isOnChannel || value != null || value2 != null)
				{
					DUCE.CompositionNode.SetGuidelineCollection(handle, value, value2, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsGuidelineCollectionDirty);
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00089D80 File Offset: 0x00088380
		private void UpdateRenderOptions(DUCE.Channel channel, DUCE.ResourceHandle handle, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsEdgeModeDirty) != VisualProxyFlags.None || (flags & VisualProxyFlags.IsBitmapScalingModeDirty) != VisualProxyFlags.None || (flags & VisualProxyFlags.IsClearTypeHintDirty) != VisualProxyFlags.None || (flags & VisualProxyFlags.IsTextRenderingModeDirty) != VisualProxyFlags.None || (flags & VisualProxyFlags.IsTextHintingModeDirty) != VisualProxyFlags.None)
			{
				MilRenderOptions milRenderOptions = default(MilRenderOptions);
				EdgeMode value = Visual.EdgeModeField.GetValue(this);
				if (isOnChannel || value != EdgeMode.Unspecified)
				{
					milRenderOptions.Flags |= MilRenderOptionFlags.EdgeMode;
					milRenderOptions.EdgeMode = value;
				}
				BitmapScalingMode value2 = Visual.BitmapScalingModeField.GetValue(this);
				if (isOnChannel || value2 != BitmapScalingMode.Unspecified)
				{
					milRenderOptions.Flags |= MilRenderOptionFlags.BitmapScalingMode;
					milRenderOptions.BitmapScalingMode = value2;
				}
				ClearTypeHint value3 = Visual.ClearTypeHintField.GetValue(this);
				if (isOnChannel || value3 != ClearTypeHint.Auto)
				{
					milRenderOptions.Flags |= MilRenderOptionFlags.ClearTypeHint;
					milRenderOptions.ClearTypeHint = value3;
				}
				TextRenderingMode value4 = Visual.TextRenderingModeField.GetValue(this);
				if (isOnChannel || value4 != TextRenderingMode.Auto)
				{
					milRenderOptions.Flags |= MilRenderOptionFlags.TextRenderingMode;
					milRenderOptions.TextRenderingMode = value4;
				}
				TextHintingMode value5 = Visual.TextHintingModeField.GetValue(this);
				if (isOnChannel || value5 != TextHintingMode.Auto)
				{
					milRenderOptions.Flags |= MilRenderOptionFlags.TextHintingMode;
					milRenderOptions.TextHintingMode = value5;
				}
				if (milRenderOptions.Flags != (MilRenderOptionFlags)0)
				{
					DUCE.CompositionNode.SetRenderOptions(handle, milRenderOptions, channel);
				}
				this.SetFlags(channel, false, VisualProxyFlags.IsClearTypeHintDirty | VisualProxyFlags.IsEdgeModeDirty | VisualProxyFlags.IsBitmapScalingModeDirty | VisualProxyFlags.IsTextRenderingModeDirty | VisualProxyFlags.IsTextHintingModeDirty);
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00089EAD File Offset: 0x000884AD
		private void UpdateContent(RenderContext ctx, VisualProxyFlags flags, bool isOnChannel)
		{
			if ((flags & VisualProxyFlags.IsContentDirty) != VisualProxyFlags.None)
			{
				this.RenderContent(ctx, isOnChannel);
				this.SetFlags(ctx.Channel, false, VisualProxyFlags.IsContentDirty);
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00089ECC File Offset: 0x000884CC
		private void UpdateChildren(RenderContext ctx, DUCE.ResourceHandle handle)
		{
			DUCE.Channel channel = ctx.Channel;
			uint num = this.CheckFlagsAnd(channel, VisualProxyFlags.IsContentNodeConnected) ? 1U : 0U;
			bool flag = this.CheckFlagsAnd(channel, VisualProxyFlags.IsChildrenZOrderDirty);
			int visualChildrenCount = this.VisualChildrenCount;
			if (flag)
			{
				DUCE.CompositionNode.RemoveAllChildren(handle, channel);
			}
			for (int i = 0; i < visualChildrenCount; i++)
			{
				Visual visualChild = this.GetVisualChild(i);
				if (visualChild != null)
				{
					if (visualChild.CheckFlagsAnd(channel, VisualProxyFlags.IsSubtreeDirtyForRender) || !visualChild.IsOnChannel(channel))
					{
						visualChild.RenderRecursive(ctx);
					}
					if (visualChild.IsOnChannel(channel))
					{
						if (!visualChild.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent) || flag)
						{
							DUCE.CompositionNode.InsertChildAt(handle, ((DUCE.IResource)visualChild).GetHandle(channel), num, channel);
							visualChild.SetFlags(channel, true, VisualProxyFlags.IsConnectedToParent);
						}
						num += 1U;
					}
				}
			}
			this.SetFlags(channel, false, VisualProxyFlags.IsChildrenZOrderDirty);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00089F99 File Offset: 0x00088599
		internal void InvalidateHitTestBounds()
		{
			this.VerifyAPIReadWrite();
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.None);
		}

		// Token: 0x0600029B RID: 667 RVA: 0x00089FA9 File Offset: 0x000885A9
		internal virtual Rect GetHitTestBounds()
		{
			return this.GetContentBounds();
		}

		// Token: 0x0600029C RID: 668 RVA: 0x00089FB1 File Offset: 0x000885B1
		internal HitTestResult HitTest(Point point)
		{
			return this.HitTest(point, true);
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00089FBC File Offset: 0x000885BC
		internal HitTestResult HitTest(Point point, bool include2DOn3D)
		{
			Visual.TopMostHitResult topMostHitResult = new Visual.TopMostHitResult();
			VisualTreeHelper.HitTest(this, include2DOn3D ? null : new HitTestFilterCallback(topMostHitResult.NoNested2DFilter), new HitTestResultCallback(topMostHitResult.HitTestResult), new PointHitTestParameters(point));
			return topMostHitResult._hitResult;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0008A000 File Offset: 0x00088600
		internal void HitTest(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters hitTestParameters)
		{
			if (resultCallback == null)
			{
				throw new ArgumentNullException("resultCallback");
			}
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			this.VerifyAPIReadWrite();
			this.Precompute();
			PointHitTestParameters pointHitTestParameters = hitTestParameters as PointHitTestParameters;
			if (pointHitTestParameters != null)
			{
				Point hitPoint = pointHitTestParameters.HitPoint;
				try
				{
					this.HitTestPoint(filterCallback, resultCallback, pointHitTestParameters);
					return;
				}
				catch
				{
					pointHitTestParameters.SetHitPoint(hitPoint);
					throw;
				}
				finally
				{
				}
			}
			GeometryHitTestParameters geometryHitTestParameters = hitTestParameters as GeometryHitTestParameters;
			if (geometryHitTestParameters != null)
			{
				try
				{
					this.HitTestGeometry(filterCallback, resultCallback, geometryHitTestParameters);
					return;
				}
				catch
				{
					geometryHitTestParameters.EmergencyRestoreOriginalTransform();
					throw;
				}
			}
			Invariant.Assert(false, string.Format(CultureInfo.InvariantCulture, "'{0}' HitTestParameters are not supported on {1}.", hitTestParameters.GetType().Name, base.GetType().Name));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0008A0D0 File Offset: 0x000886D0
		internal HitTestResultBehavior HitTestPoint(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, PointHitTestParameters pointParams)
		{
			Geometry visualClip = this.VisualClip;
			if (this._bboxSubgraph.Contains(pointParams.HitPoint) && (visualClip == null || visualClip.FillContains(pointParams.HitPoint)))
			{
				HitTestFilterBehavior hitTestFilterBehavior = HitTestFilterBehavior.Continue;
				if (filterCallback != null)
				{
					hitTestFilterBehavior = filterCallback(this);
					if (hitTestFilterBehavior == HitTestFilterBehavior.ContinueSkipSelfAndChildren)
					{
						return HitTestResultBehavior.Continue;
					}
					if (hitTestFilterBehavior == HitTestFilterBehavior.Stop)
					{
						return HitTestResultBehavior.Stop;
					}
				}
				Point hitPoint = pointParams.HitPoint;
				Point point = hitPoint;
				if (this.CheckFlagsAnd(VisualFlags.NodeHasEffect))
				{
					Effect value = Visual.EffectField.GetValue(this);
					if (value != null)
					{
						GeneralTransform inverse = value.EffectMapping.Inverse;
						if (inverse != Transform.Identity)
						{
							bool flag = false;
							Point? point2 = Effect.WorldToUnit(hitPoint, this._bboxSubgraph);
							if (point2 != null)
							{
								Point unitPoint = default(Point);
								if (inverse.TryTransform(point2.Value, out unitPoint))
								{
									Point? point3 = Effect.UnitToWorld(unitPoint, this._bboxSubgraph);
									if (point3 != null)
									{
										point = point3.Value;
										flag = true;
									}
								}
							}
							if (!flag)
							{
								return HitTestResultBehavior.Continue;
							}
						}
					}
				}
				if (hitTestFilterBehavior != HitTestFilterBehavior.ContinueSkipChildren)
				{
					for (int i = this.VisualChildrenCount - 1; i >= 0; i--)
					{
						Visual visualChild = this.GetVisualChild(i);
						if (visualChild != null)
						{
							Rect? value2 = Visual.ScrollableAreaClipField.GetValue(visualChild);
							if (value2 == null || value2.Value.Contains(point))
							{
								Point point4 = point;
								point4 -= visualChild._offset;
								Transform value3 = Visual.TransformField.GetValue(visualChild);
								if (value3 != null)
								{
									Matrix value4 = value3.Value;
									if (!value4.HasInverse)
									{
										goto IL_19E;
									}
									value4.Invert();
									point4 *= value4;
								}
								pointParams.SetHitPoint(point4);
								bool flag2 = visualChild.HitTestPoint(filterCallback, resultCallback, pointParams) != HitTestResultBehavior.Stop;
								pointParams.SetHitPoint(hitPoint);
								if (!flag2)
								{
									return HitTestResultBehavior.Stop;
								}
							}
						}
						IL_19E:;
					}
				}
				if (hitTestFilterBehavior != HitTestFilterBehavior.ContinueSkipSelf)
				{
					pointParams.SetHitPoint(point);
					bool flag3 = this.HitTestPointInternal(filterCallback, resultCallback, pointParams) != HitTestResultBehavior.Stop;
					pointParams.SetHitPoint(hitPoint);
					if (!flag3)
					{
						return HitTestResultBehavior.Stop;
					}
				}
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0008A2AC File Offset: 0x000888AC
		internal GeneralTransform TransformToOuterSpace()
		{
			Matrix identity = Matrix.Identity;
			GeneralTransformGroup generalTransformGroup = null;
			if (this.CheckFlagsAnd(VisualFlags.NodeHasEffect))
			{
				Effect value = Visual.EffectField.GetValue(this);
				if (value != null)
				{
					GeneralTransform generalTransform = value.CoerceToUnitSpaceGeneralTransform(value.EffectMapping, this.VisualDescendantBounds);
					Transform affineTransform = generalTransform.AffineTransform;
					if (affineTransform != null)
					{
						Matrix value2 = affineTransform.Value;
						MatrixUtil.MultiplyMatrix(ref identity, ref value2);
					}
					else
					{
						generalTransformGroup = new GeneralTransformGroup();
						generalTransformGroup.Children.Add(generalTransform);
					}
				}
				else
				{
					Visual.BitmapEffectStateField.GetValue(this);
				}
			}
			Transform value3 = Visual.TransformField.GetValue(this);
			if (value3 != null)
			{
				Matrix value4 = value3.Value;
				MatrixUtil.MultiplyMatrix(ref identity, ref value4);
			}
			identity.Translate(this._offset.X, this._offset.Y);
			GeneralTransform generalTransform2;
			if (generalTransformGroup == null)
			{
				generalTransform2 = new MatrixTransform(identity);
			}
			else
			{
				generalTransformGroup.Children.Add(new MatrixTransform(identity));
				generalTransform2 = generalTransformGroup;
			}
			generalTransform2.Freeze();
			return generalTransform2;
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0008A39C File Offset: 0x0008899C
		internal HitTestResultBehavior HitTestGeometry(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, GeometryHitTestParameters geometryParams)
		{
			Geometry visualClip = this.VisualClip;
			if (visualClip != null && visualClip.FillContainsWithDetail(geometryParams.InternalHitGeometry) == IntersectionDetail.Empty)
			{
				return HitTestResultBehavior.Continue;
			}
			if (this._bboxSubgraph.IntersectsWith(geometryParams.Bounds))
			{
				HitTestFilterBehavior hitTestFilterBehavior = HitTestFilterBehavior.Continue;
				if (filterCallback != null)
				{
					hitTestFilterBehavior = filterCallback(this);
					if (hitTestFilterBehavior == HitTestFilterBehavior.ContinueSkipSelfAndChildren)
					{
						return HitTestResultBehavior.Continue;
					}
					if (hitTestFilterBehavior == HitTestFilterBehavior.Stop)
					{
						return HitTestResultBehavior.Stop;
					}
				}
				int visualChildrenCount = this.VisualChildrenCount;
				if (hitTestFilterBehavior != HitTestFilterBehavior.ContinueSkipChildren)
				{
					for (int i = visualChildrenCount - 1; i >= 0; i--)
					{
						Visual visualChild = this.GetVisualChild(i);
						if (visualChild != null)
						{
							Rect? value = Visual.ScrollableAreaClipField.GetValue(visualChild);
							if (value == null || new RectangleGeometry(value.Value).FillContainsWithDetail(geometryParams.InternalHitGeometry) != IntersectionDetail.Empty)
							{
								Matrix identity = Matrix.Identity;
								identity.Translate(-visualChild._offset.X, -visualChild._offset.Y);
								Transform value2 = Visual.TransformField.GetValue(visualChild);
								if (value2 != null)
								{
									Matrix value3 = value2.Value;
									if (!value3.HasInverse)
									{
										goto IL_119;
									}
									value3.Invert();
									MatrixUtil.MultiplyMatrix(ref identity, ref value3);
								}
								geometryParams.PushMatrix(ref identity);
								bool flag = visualChild.HitTestGeometry(filterCallback, resultCallback, geometryParams) != HitTestResultBehavior.Stop;
								geometryParams.PopMatrix();
								if (!flag)
								{
									return HitTestResultBehavior.Stop;
								}
							}
						}
						IL_119:;
					}
				}
				if (hitTestFilterBehavior != HitTestFilterBehavior.ContinueSkipSelf)
				{
					GeometryHitTestResult geometryHitTestResult = this.HitTestCore(geometryParams);
					if (geometryHitTestResult != null)
					{
						return resultCallback(geometryHitTestResult);
					}
				}
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0008A4E8 File Offset: 0x00088AE8
		internal virtual HitTestResultBehavior HitTestPointInternal(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, PointHitTestParameters hitTestParameters)
		{
			HitTestResult hitTestResult = this.HitTestCore(hitTestParameters);
			if (hitTestResult != null)
			{
				return resultCallback(hitTestResult);
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0008A50C File Offset: 0x00088B0C
		protected virtual HitTestResult HitTestCore(PointHitTestParameters hitTestParameters)
		{
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			if (this.GetHitTestBounds().Contains(hitTestParameters.HitPoint))
			{
				return new PointHitTestResult(this, hitTestParameters.HitPoint);
			}
			return null;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0008A54C File Offset: 0x00088B4C
		protected virtual GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			if (hitTestParameters == null)
			{
				throw new ArgumentNullException("hitTestParameters");
			}
			IntersectionDetail intersectionDetail = new RectangleGeometry(this.GetHitTestBounds()).FillContainsWithDetail(hitTestParameters.InternalHitGeometry);
			if (intersectionDetail != IntersectionDetail.Empty)
			{
				return new GeometryHitTestResult(this, intersectionDetail);
			}
			return null;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected virtual int VisualChildrenCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x0008A58B File Offset: 0x00088B8B
		internal int InternalVisualChildrenCount
		{
			get
			{
				return this.VisualChildrenCount;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0008A58B File Offset: 0x00088B8B
		internal virtual int InternalVisual2DOr3DChildrenCount
		{
			get
			{
				return this.VisualChildrenCount;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0008A593 File Offset: 0x00088B93
		internal bool HasVisualChildren
		{
			get
			{
				return (this._flags & VisualFlags.HasChildren) > VisualFlags.None;
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0008A5A4 File Offset: 0x00088BA4
		protected virtual Visual GetVisualChild(int index)
		{
			throw new ArgumentOutOfRangeException("index", index, SR.Get("Visual_ArgumentOutOfRange"));
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0008A5C0 File Offset: 0x00088BC0
		internal Visual InternalGetVisualChild(int index)
		{
			return this.GetVisualChild(index);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0008A5C0 File Offset: 0x00088BC0
		internal virtual DependencyObject InternalGet2DOr3DVisualChild(int index)
		{
			return this.GetVisualChild(index);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0008A5C9 File Offset: 0x00088BC9
		internal void InternalAddVisualChild(Visual child)
		{
			this.AddVisualChild(child);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0008A5D2 File Offset: 0x00088BD2
		internal void InternalRemoveVisualChild(Visual child)
		{
			this.RemoveVisualChild(child);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0008A5DC File Offset: 0x00088BDC
		protected void AddVisualChild(Visual child)
		{
			if (child == null)
			{
				return;
			}
			if (child._parent != null)
			{
				throw new ArgumentException(SR.Get("Visual_HasParent"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			this.SetFlags(true, VisualFlags.HasChildren);
			child._parent = this;
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			Visual.PropagateFlags(child, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			UIElement.PropagateResumeLayout(this, child);
			bool? isProcessPerMonitorDpiAware = HwndTarget.IsProcessPerMonitorDpiAware;
			bool flag = true;
			if ((isProcessPerMonitorDpiAware.GetValueOrDefault() == flag & isProcessPerMonitorDpiAware != null) && HwndTarget.IsPerMonitorDpiScalingEnabled)
			{
				bool flag2 = this.CheckFlagsAnd(VisualFlags.DpiScaleFlag1);
				bool flag3 = this.CheckFlagsAnd(VisualFlags.DpiScaleFlag2);
				int index = 0;
				if (flag2 && flag3)
				{
					index = Visual.DpiIndex.GetValue(this);
				}
				child.RecursiveSetDpiScaleVisualFlags(new DpiRecursiveChangeArgs(new DpiFlags(flag2, flag3, index), child.GetDpi(), this.GetDpi()));
			}
			this.OnVisualChildrenChanged(child, null);
			child.FireOnVisualParentChanged(null);
			VisualDiagnostics.OnVisualChildChanged(this, child, true);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0008A6BC File Offset: 0x00088CBC
		protected void RemoveVisualChild(Visual child)
		{
			if (child == null || child._parent == null)
			{
				return;
			}
			if (child._parent != this)
			{
				throw new ArgumentException(SR.Get("Visual_NotChild"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			VisualDiagnostics.OnVisualChildChanged(this, child, false);
			if (this.InternalVisual2DOr3DChildrenCount == 0)
			{
				this.SetFlags(false, VisualFlags.HasChildren);
			}
			for (int i = 0; i < this._proxy.Count; i++)
			{
				DUCE.Channel channel = this._proxy.GetChannel(i);
				if (child.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent))
				{
					child.SetFlags(channel, false, VisualProxyFlags.IsConnectedToParent);
					((DUCE.IResource)child).RemoveChildFromParent(this, channel);
					((DUCE.IResource)child).ReleaseOnChannel(channel);
				}
			}
			child._parent = null;
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			UIElement.PropagateSuspendLayout(child);
			child.FireOnVisualParentChanged(this);
			this.OnVisualChildrenChanged(null, child);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0008A781 File Offset: 0x00088D81
		[FriendAccessAllowed]
		internal void InvalidateZOrder()
		{
			if (this.VisualChildrenCount == 0)
			{
				return;
			}
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsChildrenZOrderDirty);
			InputManager.SafeCurrentNotifyHitTestInvalidated();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0008A7A5 File Offset: 0x00088DA5
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x0008A7B8 File Offset: 0x00088DB8
		internal uint TreeLevel
		{
			get
			{
				return (uint)((this._flags & ~(VisualFlags.IsSubtreeDirtyForPrecompute | VisualFlags.ShouldPostRender | VisualFlags.IsUIElement | VisualFlags.IsLayoutSuspended | VisualFlags.IsVisualChildrenIterationInProgress | VisualFlags.Are3DContentBoundsValid | VisualFlags.FindCommonAncestor | VisualFlags.IsLayoutIslandRoot | VisualFlags.UseLayoutRounding | VisualFlags.VisibilityCache_Visible | VisualFlags.VisibilityCache_TakesSpace | VisualFlags.RegisteredForAncestorChanged | VisualFlags.SubTreeHoldsAncestorChanged | VisualFlags.NodeIsCyclicBrushRoot | VisualFlags.NodeHasEffect | VisualFlags.IsViewport3DVisual | VisualFlags.ReentrancyFlag | VisualFlags.HasChildren | VisualFlags.BitmapEffectEmulationDisabled | VisualFlags.DpiScaleFlag1 | VisualFlags.DpiScaleFlag2)) >> 21);
			}
			set
			{
				if (value > 2047U)
				{
					throw new InvalidOperationException(SR.Get("LayoutManager_DeepRecursion", new object[]
					{
						2047U
					}));
				}
				this._flags = ((this._flags & ~(VisualFlags.TreeLevelBit0 | VisualFlags.TreeLevelBit1 | VisualFlags.TreeLevelBit2 | VisualFlags.TreeLevelBit3 | VisualFlags.TreeLevelBit4 | VisualFlags.TreeLevelBit5 | VisualFlags.TreeLevelBit6 | VisualFlags.TreeLevelBit7 | VisualFlags.TreeLevelBit8 | VisualFlags.TreeLevelBit9 | VisualFlags.TreeLevelBit10)) | (VisualFlags)(value << 21));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0008A807 File Offset: 0x00088E07
		protected DependencyObject VisualParent
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.InternalVisualParent;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0008A815 File Offset: 0x00088E15
		internal DependencyObject InternalVisualParent
		{
			get
			{
				return this._parent;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0008A81D File Offset: 0x00088E1D
		[FriendAccessAllowed]
		internal void InternalSetOffsetWorkaround(Vector offset)
		{
			this.VisualOffset = offset;
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0008A826 File Offset: 0x00088E26
		[FriendAccessAllowed]
		internal void InternalSetTransformWorkaround(Transform transform)
		{
			this.VisualTransform = transform;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0008A82F File Offset: 0x00088E2F
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x0008A844 File Offset: 0x00088E44
		protected internal Transform VisualTransform
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.TransformField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				Transform value2 = Visual.TransformField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.TransformChangedHandler;
				}
				if (value2 != null)
				{
					if (!value2.IsFrozen)
					{
						value2.Changed -= this.TransformChangedHandler;
					}
					this.DisconnectAttachedResource(VisualProxyFlags.IsTransformDirty, value2);
				}
				Visual.TransformField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsTransformDirty);
				this.TransformChanged(null, null);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0008A8BD File Offset: 0x00088EBD
		// (set) Token: 0x060002BA RID: 698 RVA: 0x0008A8CB File Offset: 0x00088ECB
		protected internal Effect VisualEffect
		{
			get
			{
				this.VerifyAPIReadOnly();
				return this.VisualEffectInternal;
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				if (Visual.UserProvidedBitmapEffectData.GetValue(this) == null)
				{
					this.VisualEffectInternal = value;
					return;
				}
				if (value != null)
				{
					throw new Exception(SR.Get("Effect_CombinedLegacyAndNew"));
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0008A8FC File Offset: 0x00088EFC
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0008A914 File Offset: 0x00088F14
		internal Effect VisualEffectInternal
		{
			get
			{
				if (this.NodeHasLegacyBitmapEffect)
				{
					return null;
				}
				return Visual.EffectField.GetValue(this);
			}
			set
			{
				Effect value2 = Visual.EffectField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.EffectChangedHandler;
				}
				if (value2 != null)
				{
					if (!value2.IsFrozen)
					{
						value2.Changed -= this.EffectChangedHandler;
					}
					this.DisconnectAttachedResource(VisualProxyFlags.IsEffectDirty, value2);
				}
				this.SetFlags(value != null, VisualFlags.NodeHasEffect);
				Visual.EffectField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsEffectDirty);
				this.EffectChanged(null, null);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0008A9A0 File Offset: 0x00088FA0
		// (set) Token: 0x060002BE RID: 702 RVA: 0x0008A9CC File Offset: 0x00088FCC
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected internal BitmapEffect VisualBitmapEffect
		{
			get
			{
				this.VerifyAPIReadOnly();
				BitmapEffectState value = Visual.UserProvidedBitmapEffectData.GetValue(this);
				if (value != null)
				{
					return value.BitmapEffect;
				}
				return null;
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				Effect value2 = Visual.EffectField.GetValue(this);
				BitmapEffectState bitmapEffectState = Visual.UserProvidedBitmapEffectData.GetValue(this);
				if (bitmapEffectState == null && value2 != null)
				{
					if (value != null)
					{
						throw new Exception(SR.Get("Effect_CombinedLegacyAndNew"));
					}
					return;
				}
				else
				{
					BitmapEffect bitmapEffect = (bitmapEffectState == null) ? null : bitmapEffectState.BitmapEffect;
					if (bitmapEffect == value)
					{
						return;
					}
					if (value == null)
					{
						Visual.UserProvidedBitmapEffectData.SetValue(this, null);
					}
					else
					{
						if (bitmapEffectState == null)
						{
							bitmapEffectState = new BitmapEffectState();
							Visual.UserProvidedBitmapEffectData.SetValue(this, bitmapEffectState);
						}
						bitmapEffectState.BitmapEffect = value;
					}
					if (value != null && !value.IsFrozen)
					{
						value.Changed += this.BitmapEffectEmulationChanged;
					}
					if (bitmapEffect != null && !bitmapEffect.IsFrozen)
					{
						bitmapEffect.Changed -= this.BitmapEffectEmulationChanged;
					}
					this.BitmapEffectEmulationChanged(null, null);
					return;
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0008AA98 File Offset: 0x00089098
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x0008AAC4 File Offset: 0x000890C4
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected internal BitmapEffectInput VisualBitmapEffectInput
		{
			get
			{
				this.VerifyAPIReadOnly();
				BitmapEffectState value = Visual.UserProvidedBitmapEffectData.GetValue(this);
				if (value != null)
				{
					return value.BitmapEffectInput;
				}
				return null;
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				Effect value2 = Visual.EffectField.GetValue(this);
				BitmapEffectState bitmapEffectState = Visual.UserProvidedBitmapEffectData.GetValue(this);
				if (bitmapEffectState == null && value2 != null)
				{
					if (value != null)
					{
						throw new Exception(SR.Get("Effect_CombinedLegacyAndNew"));
					}
					return;
				}
				else
				{
					BitmapEffectInput bitmapEffectInput = (bitmapEffectState == null) ? null : bitmapEffectState.BitmapEffectInput;
					if (bitmapEffectInput == value)
					{
						return;
					}
					if (bitmapEffectState == null)
					{
						bitmapEffectState = new BitmapEffectState();
						Visual.UserProvidedBitmapEffectData.SetValue(this, bitmapEffectState);
					}
					bitmapEffectState.BitmapEffectInput = value;
					if (value != null && !value.IsFrozen)
					{
						value.Changed += this.BitmapEffectEmulationChanged;
					}
					if (bitmapEffectInput != null && !bitmapEffectInput.IsFrozen)
					{
						bitmapEffectInput.Changed -= this.BitmapEffectEmulationChanged;
					}
					this.BitmapEffectEmulationChanged(null, null);
					return;
				}
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0008AB7C File Offset: 0x0008917C
		internal void BitmapEffectEmulationChanged(object sender, EventArgs e)
		{
			BitmapEffectState value = Visual.UserProvidedBitmapEffectData.GetValue(this);
			BitmapEffect bitmapEffect = (value == null) ? null : value.BitmapEffect;
			BitmapEffectInput bitmapEffectInput = (value == null) ? null : value.BitmapEffectInput;
			if (bitmapEffect == null)
			{
				this.VisualBitmapEffectInternal = null;
				this.VisualBitmapEffectInputInternal = null;
				this.VisualEffectInternal = null;
				return;
			}
			if (bitmapEffectInput != null)
			{
				this.VisualEffectInternal = null;
				this.VisualBitmapEffectInternal = bitmapEffect;
				this.VisualBitmapEffectInputInternal = bitmapEffectInput;
				return;
			}
			if (RenderCapability.IsShaderEffectSoftwareRenderingSupported && bitmapEffect.CanBeEmulatedUsingEffectPipeline() && !this.CheckFlagsAnd(VisualFlags.BitmapEffectEmulationDisabled))
			{
				this.VisualBitmapEffectInternal = null;
				this.VisualBitmapEffectInputInternal = null;
				Effect emulatingEffect = bitmapEffect.GetEmulatingEffect();
				this.VisualEffectInternal = emulatingEffect;
				return;
			}
			this.VisualEffectInternal = null;
			this.VisualBitmapEffectInputInternal = null;
			this.VisualBitmapEffectInternal = bitmapEffect;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0008AC2F File Offset: 0x0008922F
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0008AC3C File Offset: 0x0008923C
		internal bool BitmapEffectEmulationDisabled
		{
			get
			{
				return this.CheckFlagsAnd(VisualFlags.BitmapEffectEmulationDisabled);
			}
			set
			{
				if (value != this.CheckFlagsAnd(VisualFlags.BitmapEffectEmulationDisabled))
				{
					this.SetFlags(value, VisualFlags.BitmapEffectEmulationDisabled);
					this.BitmapEffectEmulationChanged(null, null);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0008AC60 File Offset: 0x00089260
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0008AC84 File Offset: 0x00089284
		internal BitmapEffect VisualBitmapEffectInternal
		{
			get
			{
				this.VerifyAPIReadOnly();
				if (this.NodeHasLegacyBitmapEffect)
				{
					return Visual.BitmapEffectStateField.GetValue(this).BitmapEffect;
				}
				return null;
			}
			set
			{
				BitmapEffectState bitmapEffectState = Visual.BitmapEffectStateField.GetValue(this);
				if (((bitmapEffectState == null) ? null : bitmapEffectState.BitmapEffect) == value)
				{
					return;
				}
				if (value == null)
				{
					Visual.BitmapEffectStateField.SetValue(this, null);
					return;
				}
				if (bitmapEffectState == null)
				{
					bitmapEffectState = new BitmapEffectState();
					Visual.BitmapEffectStateField.SetValue(this, bitmapEffectState);
				}
				bitmapEffectState.BitmapEffect = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0008ACDC File Offset: 0x000892DC
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0008AD08 File Offset: 0x00089308
		internal BitmapEffectInput VisualBitmapEffectInputInternal
		{
			get
			{
				this.VerifyAPIReadOnly();
				BitmapEffectState value = Visual.BitmapEffectStateField.GetValue(this);
				if (value != null)
				{
					return value.BitmapEffectInput;
				}
				return null;
			}
			set
			{
				this.VerifyAPIReadWrite();
				BitmapEffectState bitmapEffectState = Visual.BitmapEffectStateField.GetValue(this);
				if (((bitmapEffectState == null) ? null : bitmapEffectState.BitmapEffectInput) == value)
				{
					return;
				}
				if (bitmapEffectState == null)
				{
					bitmapEffectState = new BitmapEffectState();
					Visual.BitmapEffectStateField.SetValue(this, bitmapEffectState);
				}
				bitmapEffectState.BitmapEffectInput = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0008AD55 File Offset: 0x00089355
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0008AD68 File Offset: 0x00089368
		protected internal CacheMode VisualCacheMode
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.CacheModeField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				CacheMode value2 = Visual.CacheModeField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.CacheModeChangedHandler;
				}
				if (value2 != null)
				{
					if (!value2.IsFrozen)
					{
						value2.Changed -= this.CacheModeChangedHandler;
					}
					this.DisconnectAttachedResource(VisualProxyFlags.IsCacheModeDirty, value2);
				}
				Visual.CacheModeField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsCacheModeDirty);
				this.CacheModeChanged(null, null);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0008ADE9 File Offset: 0x000893E9
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0008ADFC File Offset: 0x000893FC
		protected internal Rect? VisualScrollableAreaClip
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.ScrollableAreaClipField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite();
				if (Visual.ScrollableAreaClipField.GetValue(this) != value)
				{
					Visual.ScrollableAreaClipField.SetValue(this, value);
					this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsScrollableAreaClipDirty);
					this.ScrollableAreaClipChanged(null, null);
				}
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0008AE71 File Offset: 0x00089471
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0008AE84 File Offset: 0x00089484
		protected internal Geometry VisualClip
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.ClipField.GetValue(this);
			}
			protected set
			{
				this.ChangeVisualClip(value, false);
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0008AE90 File Offset: 0x00089490
		internal void ChangeVisualClip(Geometry newClip, bool dontSetWhenClose)
		{
			this.VerifyAPIReadWrite(newClip);
			Geometry value = Visual.ClipField.GetValue(this);
			if (value == newClip || (dontSetWhenClose && value != null && newClip != null && value.AreClose(newClip)))
			{
				return;
			}
			if (newClip != null && !newClip.IsFrozen)
			{
				newClip.Changed += this.ClipChangedHandler;
			}
			if (value != null)
			{
				if (!value.IsFrozen)
				{
					value.Changed -= this.ClipChangedHandler;
				}
				this.DisconnectAttachedResource(VisualProxyFlags.IsClipDirty, value);
			}
			Visual.ClipField.SetValue(this, newClip);
			this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsClipDirty);
			this.ClipChanged(null, null);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0008AF19 File Offset: 0x00089519
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0008AF24 File Offset: 0x00089524
		protected internal Vector VisualOffset
		{
			get
			{
				return this._offset;
			}
			protected set
			{
				this.VerifyAPIReadWrite();
				if (value != this._offset)
				{
					this._offset = value;
					this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsOffsetDirty);
					VisualFlags flags = VisualFlags.IsSubtreeDirtyForPrecompute;
					Visual.PropagateFlags(this, flags, VisualProxyFlags.IsSubtreeDirtyForRender);
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x0008AF5F File Offset: 0x0008955F
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x0008AF72 File Offset: 0x00089572
		protected internal double VisualOpacity
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.OpacityField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite();
				if (Visual.OpacityField.GetValue(this) == value)
				{
					return;
				}
				Visual.OpacityField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsOpacityDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0008AFA6 File Offset: 0x000895A6
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x0008AFB9 File Offset: 0x000895B9
		protected internal EdgeMode VisualEdgeMode
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.EdgeModeField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite();
				if (Visual.EdgeModeField.GetValue(this) == value)
				{
					return;
				}
				Visual.EdgeModeField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsEdgeModeDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0008AFF0 File Offset: 0x000895F0
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0008B003 File Offset: 0x00089603
		protected internal BitmapScalingMode VisualBitmapScalingMode
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.BitmapScalingModeField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite();
				if (Visual.BitmapScalingModeField.GetValue(this) == value)
				{
					return;
				}
				Visual.BitmapScalingModeField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsBitmapScalingModeDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x0008B03A File Offset: 0x0008963A
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x0008B04D File Offset: 0x0008964D
		protected internal ClearTypeHint VisualClearTypeHint
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.ClearTypeHintField.GetValue(this);
			}
			set
			{
				this.VerifyAPIReadWrite();
				if (Visual.ClearTypeHintField.GetValue(this) == value)
				{
					return;
				}
				Visual.ClearTypeHintField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsClearTypeHintDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0008B084 File Offset: 0x00089684
		// (set) Token: 0x060002DA RID: 730 RVA: 0x0008B097 File Offset: 0x00089697
		protected internal TextRenderingMode VisualTextRenderingMode
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.TextRenderingModeField.GetValue(this);
			}
			set
			{
				this.VerifyAPIReadWrite();
				if (Visual.TextRenderingModeField.GetValue(this) == value)
				{
					return;
				}
				Visual.TextRenderingModeField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsTextRenderingModeDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0008B0CE File Offset: 0x000896CE
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0008B0E1 File Offset: 0x000896E1
		protected internal TextHintingMode VisualTextHintingMode
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.TextHintingModeField.GetValue(this);
			}
			set
			{
				this.VerifyAPIReadWrite();
				if (Visual.TextHintingModeField.GetValue(this) == value)
				{
					return;
				}
				Visual.TextHintingModeField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsTextHintingModeDirty);
				Visual.PropagateFlags(this, VisualFlags.None, VisualProxyFlags.IsSubtreeDirtyForRender);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0008B118 File Offset: 0x00089718
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0008B12C File Offset: 0x0008972C
		protected internal Brush VisualOpacityMask
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.OpacityMaskField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				Brush value2 = Visual.OpacityMaskField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.OpacityMaskChangedHandler;
				}
				if (value2 != null)
				{
					if (!value2.IsFrozen)
					{
						value2.Changed -= this.OpacityMaskChangedHandler;
					}
					this.DisconnectAttachedResource(VisualProxyFlags.IsOpacityMaskDirty, value2);
				}
				Visual.OpacityMaskField.SetValue(this, value);
				this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsOpacityMaskDirty);
				this.OpacityMaskChanged(null, null);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0008B1A7 File Offset: 0x000897A7
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0008B1BC File Offset: 0x000897BC
		protected internal DoubleCollection VisualXSnappingGuidelines
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.GuidelinesXField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				DoubleCollection value2 = Visual.GuidelinesXField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.GuidelinesChangedHandler;
				}
				if (value2 != null && !value2.IsFrozen)
				{
					value2.Changed -= this.GuidelinesChangedHandler;
				}
				Visual.GuidelinesXField.SetValue(this, value);
				this.GuidelinesChanged(null, null);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0008B225 File Offset: 0x00089825
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x0008B238 File Offset: 0x00089838
		protected internal DoubleCollection VisualYSnappingGuidelines
		{
			get
			{
				this.VerifyAPIReadOnly();
				return Visual.GuidelinesYField.GetValue(this);
			}
			protected set
			{
				this.VerifyAPIReadWrite(value);
				DoubleCollection value2 = Visual.GuidelinesYField.GetValue(this);
				if (value2 == value)
				{
					return;
				}
				if (value != null && !value.IsFrozen)
				{
					value.Changed += this.GuidelinesChangedHandler;
				}
				if (value2 != null && !value2.IsFrozen)
				{
					value2.Changed -= this.GuidelinesChangedHandler;
				}
				Visual.GuidelinesYField.SetValue(this, value);
				this.GuidelinesChanged(null, null);
			}
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0008B2A4 File Offset: 0x000898A4
		internal void DisconnectAttachedResource(VisualProxyFlags correspondingFlag, DUCE.IResource attachedResource)
		{
			bool flag = correspondingFlag == VisualProxyFlags.IsContentConnected;
			for (int i = 0; i < this._proxy.Count; i++)
			{
				DUCE.Channel channel = this._proxy.GetChannel(i);
				if ((this._proxy.GetFlags(i) & correspondingFlag) > VisualProxyFlags.None == flag)
				{
					this.SetFlags(channel, true, correspondingFlag);
					attachedResource.ReleaseOnChannel(channel);
					if (flag)
					{
						this._proxy.SetFlags(i, false, VisualProxyFlags.IsContentConnected);
					}
				}
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0008B316 File Offset: 0x00089916
		internal virtual DrawingGroup GetDrawing()
		{
			this.VerifyAPIReadOnly();
			return null;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0008B320 File Offset: 0x00089920
		internal virtual void FireOnVisualParentChanged(DependencyObject oldParent)
		{
			this.OnVisualParentChanged(oldParent);
			if (oldParent == null)
			{
				if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
				{
					Visual.SetTreeBits(this._parent, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
				}
			}
			else if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
			{
				Visual.ClearTreeBits(oldParent, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
			}
			AncestorChangedEventArgs args = new AncestorChangedEventArgs(this, oldParent);
			Visual.ProcessAncestorChangedNotificationRecursive(this, args);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnVisualParentChanged(DependencyObject oldParent)
		{
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00087B63 File Offset: 0x00086163
		protected internal virtual void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
		{
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
		{
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060002E9 RID: 745 RVA: 0x0008B388 File Offset: 0x00089988
		// (remove) Token: 0x060002EA RID: 746 RVA: 0x0008B3D4 File Offset: 0x000899D4
		internal event Visual.AncestorChangedEventHandler VisualAncestorChanged
		{
			add
			{
				Visual.AncestorChangedEventHandler ancestorChangedEventHandler = Visual.AncestorChangedEventField.GetValue(this);
				if (ancestorChangedEventHandler == null)
				{
					ancestorChangedEventHandler = value;
				}
				else
				{
					ancestorChangedEventHandler = (Visual.AncestorChangedEventHandler)Delegate.Combine(ancestorChangedEventHandler, value);
				}
				Visual.AncestorChangedEventField.SetValue(this, ancestorChangedEventHandler);
				Visual.SetTreeBits(this, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
			}
			remove
			{
				if (this.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
				{
					Visual.ClearTreeBits(this, VisualFlags.SubTreeHoldsAncestorChanged, VisualFlags.RegisteredForAncestorChanged);
				}
				Visual.AncestorChangedEventHandler ancestorChangedEventHandler = Visual.AncestorChangedEventField.GetValue(this);
				if (ancestorChangedEventHandler != null)
				{
					ancestorChangedEventHandler = (Visual.AncestorChangedEventHandler)Delegate.Remove(ancestorChangedEventHandler, value);
					if (ancestorChangedEventHandler == null)
					{
						Visual.AncestorChangedEventField.ClearValue(this);
						return;
					}
					Visual.AncestorChangedEventField.SetValue(this, ancestorChangedEventHandler);
				}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0008B438 File Offset: 0x00089A38
		internal static void ProcessAncestorChangedNotificationRecursive(DependencyObject e, AncestorChangedEventArgs args)
		{
			if (e is Visual3D)
			{
				Visual3D.ProcessAncestorChangedNotificationRecursive(e, args);
				return;
			}
			Visual visual = e as Visual;
			if (!visual.CheckFlagsAnd(VisualFlags.SubTreeHoldsAncestorChanged))
			{
				return;
			}
			Visual.AncestorChangedEventHandler value = Visual.AncestorChangedEventField.GetValue(visual);
			if (value != null)
			{
				value(visual, args);
			}
			int internalVisual2DOr3DChildrenCount = visual.InternalVisual2DOr3DChildrenCount;
			for (int i = 0; i < internalVisual2DOr3DChildrenCount; i++)
			{
				DependencyObject dependencyObject = visual.InternalGet2DOr3DVisualChild(i);
				if (dependencyObject != null)
				{
					Visual.ProcessAncestorChangedNotificationRecursive(dependencyObject, args);
				}
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0008B4AC File Offset: 0x00089AAC
		public bool IsAncestorOf(DependencyObject descendant)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(descendant, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.IsDescendantOf(this);
			}
			return visual.IsDescendantOf(this);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0008B4D8 File Offset: 0x00089AD8
		public bool IsDescendantOf(DependencyObject ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			VisualTreeUtils.EnsureVisual(ancestor);
			DependencyObject dependencyObject = this;
			while (dependencyObject != null && dependencyObject != ancestor)
			{
				Visual visual = dependencyObject as Visual;
				if (visual != null)
				{
					dependencyObject = visual._parent;
				}
				else
				{
					Visual3D visual3D = dependencyObject as Visual3D;
					if (visual3D != null)
					{
						dependencyObject = visual3D.InternalVisualParent;
					}
					else
					{
						dependencyObject = null;
					}
				}
			}
			return dependencyObject == ancestor;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0008B530 File Offset: 0x00089B30
		internal void SetFlagsToRoot(bool value, VisualFlags flag)
		{
			Visual visual = this;
			for (;;)
			{
				visual.SetFlags(value, flag);
				Visual visual2 = visual._parent as Visual;
				if (visual._parent != null && visual2 == null)
				{
					break;
				}
				visual = visual2;
				if (visual == null)
				{
					return;
				}
			}
			((Visual3D)visual._parent).SetFlagsToRoot(value, flag);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0008B578 File Offset: 0x00089B78
		internal DependencyObject FindFirstAncestorWithFlagsAnd(VisualFlags flag)
		{
			Visual visual = this;
			while (!visual.CheckFlagsAnd(flag))
			{
				DependencyObject parent = visual._parent;
				visual = (parent as Visual);
				if (visual == null)
				{
					Visual3D visual3D = parent as Visual3D;
					if (visual3D != null)
					{
						return visual3D.FindFirstAncestorWithFlagsAnd(flag);
					}
				}
				if (visual == null)
				{
					return null;
				}
			}
			return visual;
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0008B5B9 File Offset: 0x00089BB9
		public DependencyObject FindCommonVisualAncestor(DependencyObject otherVisual)
		{
			this.VerifyAPIReadOnly(otherVisual);
			if (otherVisual == null)
			{
				throw new ArgumentNullException("otherVisual");
			}
			this.SetFlagsToRoot(false, VisualFlags.FindCommonAncestor);
			VisualTreeUtils.SetFlagsToRoot(otherVisual, true, VisualFlags.FindCommonAncestor);
			return this.FindFirstAncestorWithFlagsAnd(VisualFlags.FindCommonAncestor);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0008B5EA File Offset: 0x00089BEA
		internal virtual void InvalidateForceInheritPropertyOnChildren(DependencyProperty property)
		{
			UIElement.InvalidateForceInheritPropertyOnChildren(this, property);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0008B5F3 File Offset: 0x00089BF3
		public GeneralTransform TransformToAncestor(Visual ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			this.VerifyAPIReadOnly(ancestor);
			return this.InternalTransformToAncestor(ancestor, false);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0008B612 File Offset: 0x00089C12
		public GeneralTransform2DTo3D TransformToAncestor(Visual3D ancestor)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			this.VerifyAPIReadOnly(ancestor);
			return this.InternalTransformToAncestor(ancestor, false);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0008B631 File Offset: 0x00089C31
		public GeneralTransform TransformToDescendant(Visual descendant)
		{
			if (descendant == null)
			{
				throw new ArgumentNullException("descendant");
			}
			this.VerifyAPIReadOnly(descendant);
			return descendant.InternalTransformToAncestor(this, true);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0008B650 File Offset: 0x00089C50
		public GeneralTransform TransformToVisual(Visual visual)
		{
			Visual visual2 = this.FindCommonVisualAncestor(visual) as Visual;
			if (visual2 == null)
			{
				throw new InvalidOperationException(SR.Get("Visual_NoCommonAncestor"));
			}
			GeneralTransform generalTransform;
			Matrix matrix;
			bool flag = this.TrySimpleTransformToAncestor(visual2, false, out generalTransform, out matrix);
			GeneralTransform generalTransform2;
			Matrix matrix2;
			bool flag2 = visual.TrySimpleTransformToAncestor(visual2, true, out generalTransform2, out matrix2);
			if (flag && flag2)
			{
				MatrixUtil.MultiplyMatrix(ref matrix, ref matrix2);
				MatrixTransform matrixTransform = new MatrixTransform(matrix);
				matrixTransform.Freeze();
				return matrixTransform;
			}
			if (flag)
			{
				generalTransform = new MatrixTransform(matrix);
				generalTransform.Freeze();
			}
			else if (flag2)
			{
				generalTransform2 = new MatrixTransform(matrix2);
				generalTransform2.Freeze();
			}
			if (generalTransform2 != null)
			{
				GeneralTransformGroup generalTransformGroup = new GeneralTransformGroup();
				generalTransformGroup.Children.Add(generalTransform);
				generalTransformGroup.Children.Add(generalTransform2);
				generalTransformGroup.Freeze();
				return generalTransformGroup;
			}
			return generalTransform;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0008B704 File Offset: 0x00089D04
		private GeneralTransform InternalTransformToAncestor(Visual ancestor, bool inverse)
		{
			GeneralTransform result;
			Matrix matrix;
			if (this.TrySimpleTransformToAncestor(ancestor, inverse, out result, out matrix))
			{
				MatrixTransform matrixTransform = new MatrixTransform(matrix);
				matrixTransform.Freeze();
				return matrixTransform;
			}
			return result;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0008B730 File Offset: 0x00089D30
		internal bool TrySimpleTransformToAncestor(Visual ancestor, bool inverse, out GeneralTransform generalTransform, out Matrix simpleTransform)
		{
			bool flag = false;
			DependencyObject dependencyObject = this;
			Matrix identity = Matrix.Identity;
			GeneralTransformGroup generalTransformGroup = null;
			while (VisualTreeHelper.GetParent(dependencyObject) != null && dependencyObject != ancestor)
			{
				Visual visual = dependencyObject as Visual;
				if (visual != null)
				{
					if (visual.CheckFlagsAnd(VisualFlags.NodeHasEffect))
					{
						Effect value = Visual.EffectField.GetValue(visual);
						if (value != null)
						{
							GeneralTransform generalTransform2 = value.CoerceToUnitSpaceGeneralTransform(value.EffectMapping, visual.VisualDescendantBounds);
							Transform affineTransform = generalTransform2.AffineTransform;
							if (affineTransform != null)
							{
								Matrix value2 = affineTransform.Value;
								MatrixUtil.MultiplyMatrix(ref identity, ref value2);
							}
							else
							{
								if (generalTransformGroup == null)
								{
									generalTransformGroup = new GeneralTransformGroup();
								}
								generalTransformGroup.Children.Add(new MatrixTransform(identity));
								identity = Matrix.Identity;
								generalTransformGroup.Children.Add(generalTransform2);
							}
						}
					}
					Transform value3 = Visual.TransformField.GetValue(visual);
					if (value3 != null)
					{
						Matrix value4 = value3.Value;
						MatrixUtil.MultiplyMatrix(ref identity, ref value4);
					}
					identity.Translate(visual._offset.X, visual._offset.Y);
					dependencyObject = visual._parent;
				}
				else
				{
					Viewport2DVisual3D viewport2DVisual3D = dependencyObject as Viewport2DVisual3D;
					if (generalTransformGroup == null)
					{
						generalTransformGroup = new GeneralTransformGroup();
					}
					generalTransformGroup.Children.Add(new MatrixTransform(identity));
					identity = Matrix.Identity;
					Visual fromVisual;
					if (flag)
					{
						fromVisual = viewport2DVisual3D.Visual;
					}
					else
					{
						fromVisual = this;
						flag = true;
					}
					generalTransformGroup.Children.Add(new GeneralTransform2DTo3DTo2D(viewport2DVisual3D, fromVisual));
					dependencyObject = VisualTreeHelper.GetContainingVisual2D(viewport2DVisual3D);
				}
			}
			if (dependencyObject != ancestor)
			{
				throw new InvalidOperationException(SR.Get(inverse ? "Visual_NotADescendant" : "Visual_NotAnAncestor"));
			}
			if (generalTransformGroup != null)
			{
				if (!identity.IsIdentity)
				{
					generalTransformGroup.Children.Add(new MatrixTransform(identity));
				}
				if (inverse)
				{
					generalTransformGroup = (GeneralTransformGroup)generalTransformGroup.Inverse;
				}
				if (generalTransformGroup != null)
				{
					generalTransformGroup.Freeze();
				}
				generalTransform = generalTransformGroup;
				simpleTransform = default(Matrix);
				return false;
			}
			generalTransform = null;
			if (inverse)
			{
				if (!identity.HasInverse)
				{
					simpleTransform = default(Matrix);
					return false;
				}
				identity.Invert();
			}
			simpleTransform = identity;
			return true;
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0008B924 File Offset: 0x00089F24
		private GeneralTransform2DTo3D InternalTransformToAncestor(Visual3D ancestor, bool inverse)
		{
			GeneralTransform2DTo3D generalTransform2DTo3D = null;
			if (this.TrySimpleTransformToAncestor(ancestor, out generalTransform2DTo3D))
			{
				generalTransform2DTo3D.Freeze();
				return generalTransform2DTo3D;
			}
			return null;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0008B948 File Offset: 0x00089F48
		internal bool TrySimpleTransformToAncestor(Visual3D ancestor, out GeneralTransform2DTo3D transformTo3D)
		{
			Viewport2DVisual3D viewport2DVisual3D = VisualTreeHelper.GetContainingVisual3D(this) as Viewport2DVisual3D;
			if (viewport2DVisual3D == null)
			{
				throw new InvalidOperationException(SR.Get("Visual_NotAnAncestor"));
			}
			GeneralTransform transform2D = this.TransformToAncestor(viewport2DVisual3D.Visual);
			GeneralTransform3D transform3D = viewport2DVisual3D.TransformToAncestor(ancestor);
			transformTo3D = new GeneralTransform2DTo3D(transform2D, viewport2DVisual3D, transform3D);
			return true;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0008B994 File Offset: 0x00089F94
		internal DpiScale GetDpi()
		{
			object dpiLock = UIElement.DpiLock;
			DpiScale result;
			lock (dpiLock)
			{
				if (UIElement.DpiScaleXValues.Count == 0)
				{
					return UIElement.EnsureDpiScale();
				}
				result = new DpiScale(UIElement.DpiScaleXValues[0], UIElement.DpiScaleYValues[0]);
				int num = 0;
				num = (this.CheckFlagsAnd(VisualFlags.DpiScaleFlag1) ? (num | 1) : num);
				num = (this.CheckFlagsAnd(VisualFlags.DpiScaleFlag2) ? (num | 2) : num);
				if (num < 3 && UIElement.DpiScaleXValues[num] != 0.0 && UIElement.DpiScaleYValues[num] != 0.0)
				{
					result = new DpiScale(UIElement.DpiScaleXValues[num], UIElement.DpiScaleYValues[num]);
				}
				else if (num >= 3)
				{
					int value = Visual.DpiIndex.GetValue(this);
					result = new DpiScale(UIElement.DpiScaleXValues[value], UIElement.DpiScaleYValues[value]);
				}
			}
			return result;
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0008BAAC File Offset: 0x0008A0AC
		public Point PointToScreen(Point point)
		{
			this.VerifyAPIReadOnly();
			PresentationSource presentationSource = PresentationSource.FromVisual(this);
			if (presentationSource == null)
			{
				throw new InvalidOperationException(SR.Get("Visual_NoPresentationSource"));
			}
			GeneralTransform generalTransform = this.TransformToAncestor(presentationSource.RootVisual);
			if (generalTransform == null || !generalTransform.TryTransform(point, out point))
			{
				throw new InvalidOperationException(SR.Get("Visual_CannotTransformPoint"));
			}
			point = PointUtil.RootToClient(point, presentationSource);
			point = PointUtil.ClientToScreen(point, presentationSource);
			return point;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0008BB18 File Offset: 0x0008A118
		public Point PointFromScreen(Point point)
		{
			this.VerifyAPIReadOnly();
			PresentationSource presentationSource = PresentationSource.FromVisual(this);
			if (presentationSource == null)
			{
				throw new InvalidOperationException(SR.Get("Visual_NoPresentationSource"));
			}
			point = PointUtil.ScreenToClient(point, presentationSource);
			point = PointUtil.ClientToRoot(point, presentationSource);
			GeneralTransform generalTransform = presentationSource.RootVisual.TransformToDescendant(this);
			if (generalTransform == null || !generalTransform.TryTransform(point, out point))
			{
				throw new InvalidOperationException(SR.Get("Visual_CannotTransformPoint"));
			}
			return point;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0008BB83 File Offset: 0x0008A183
		internal EventHandler ClipChangedHandler
		{
			get
			{
				return new EventHandler(this.ClipChanged);
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void ClipChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0008BB99 File Offset: 0x0008A199
		internal EventHandler ScrollableAreaClipChangedHandler
		{
			get
			{
				return new EventHandler(this.ScrollableAreaClipChanged);
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void ScrollableAreaClipChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0008BBA7 File Offset: 0x0008A1A7
		internal EventHandler TransformChangedHandler
		{
			get
			{
				return new EventHandler(this.TransformChanged);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void TransformChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0008BBB5 File Offset: 0x0008A1B5
		internal EventHandler EffectChangedHandler
		{
			get
			{
				return new EventHandler(this.EffectChanged);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void EffectChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0008BBB5 File Offset: 0x0008A1B5
		internal EventHandler CacheModeChangedHandler
		{
			get
			{
				return new EventHandler(this.EffectChanged);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void CacheModeChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0008BBC3 File Offset: 0x0008A1C3
		internal EventHandler GuidelinesChangedHandler
		{
			get
			{
				return new EventHandler(this.GuidelinesChanged);
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0008BBD1 File Offset: 0x0008A1D1
		internal void GuidelinesChanged(object sender, EventArgs e)
		{
			this.SetFlagsOnAllChannels(true, VisualProxyFlags.IsGuidelineCollectionDirty);
			this.PropagateChangedFlags();
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0008BBE5 File Offset: 0x0008A1E5
		internal EventHandler OpacityMaskChangedHandler
		{
			get
			{
				return new EventHandler(this.OpacityMaskChanged);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal void OpacityMaskChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0008BBF3 File Offset: 0x0008A1F3
		internal EventHandler ContentsChangedHandler
		{
			get
			{
				return new EventHandler(this.ContentsChanged);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0008BB91 File Offset: 0x0008A191
		internal virtual void ContentsChanged(object sender, EventArgs e)
		{
			this.PropagateChangedFlags();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0008BC02 File Offset: 0x0008A202
		internal void SetFlagsOnAllChannels(bool value, VisualProxyFlags flagsToChange)
		{
			this._proxy.SetFlagsOnAllChannels(value, flagsToChange);
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0008BC11 File Offset: 0x0008A211
		internal void SetFlags(DUCE.Channel channel, bool value, VisualProxyFlags flagsToChange)
		{
			this._proxy.SetFlags(channel, value, flagsToChange);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0008BC21 File Offset: 0x0008A221
		internal void SetFlags(bool value, VisualFlags flags)
		{
			this._flags = (value ? (this._flags | flags) : (this._flags & ~flags));
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0008BC40 File Offset: 0x0008A240
		internal void SetDpiScaleVisualFlags(DpiRecursiveChangeArgs args)
		{
			this._flags = (args.DpiScaleFlag1 ? (this._flags | VisualFlags.DpiScaleFlag1) : (this._flags & ~VisualFlags.DpiScaleFlag1));
			this._flags = (args.DpiScaleFlag2 ? (this._flags | VisualFlags.DpiScaleFlag2) : (this._flags & ~VisualFlags.DpiScaleFlag2));
			if (args.DpiScaleFlag1 && args.DpiScaleFlag2)
			{
				Visual.DpiIndex.SetValue(this, args.Index);
			}
			if (!args.OldDpiScale.Equals(args.NewDpiScale))
			{
				this.OnDpiChanged(args.OldDpiScale, args.NewDpiScale);
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0008BCF4 File Offset: 0x0008A2F4
		internal void RecursiveSetDpiScaleVisualFlags(DpiRecursiveChangeArgs args)
		{
			this.SetDpiScaleVisualFlags(args);
			int internalVisualChildrenCount = this.InternalVisualChildrenCount;
			for (int i = 0; i < internalVisualChildrenCount; i++)
			{
				Visual visual = this.InternalGetVisualChild(i);
				if (visual != null)
				{
					visual.RecursiveSetDpiScaleVisualFlags(args);
				}
			}
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0008BD2D File Offset: 0x0008A32D
		internal bool CheckFlagsOnAllChannels(VisualProxyFlags flagsToCheck)
		{
			return this._proxy.CheckFlagsOnAllChannels(flagsToCheck);
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0008BD3B File Offset: 0x0008A33B
		internal bool CheckFlagsAnd(DUCE.Channel channel, VisualProxyFlags flagsToCheck)
		{
			return (this._proxy.GetFlags(channel) & flagsToCheck) == flagsToCheck;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0008BD4E File Offset: 0x0008A34E
		internal bool CheckFlagsAnd(VisualFlags flags)
		{
			return (this._flags & flags) == flags;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0008BD5B File Offset: 0x0008A35B
		internal bool CheckFlagsOr(DUCE.Channel channel, VisualProxyFlags flagsToCheck)
		{
			return (this._proxy.GetFlags(channel) & flagsToCheck) > VisualProxyFlags.None;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0008BD6E File Offset: 0x0008A36E
		internal bool CheckFlagsOr(VisualFlags flags)
		{
			return flags == VisualFlags.None || (this._flags & flags) > VisualFlags.None;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0008BD80 File Offset: 0x0008A380
		internal static void SetTreeBits(DependencyObject e, VisualFlags treeFlag, VisualFlags nodeFlag)
		{
			if (e != null)
			{
				Visual visual = e as Visual;
				if (visual != null)
				{
					visual.SetFlags(true, nodeFlag);
				}
				else
				{
					((Visual3D)e).SetFlags(true, nodeFlag);
				}
			}
			while (e != null)
			{
				Visual visual = e as Visual;
				if (visual != null)
				{
					if (visual.CheckFlagsAnd(treeFlag))
					{
						return;
					}
					visual.SetFlags(true, treeFlag);
				}
				else
				{
					Visual3D visual3D = e as Visual3D;
					if (visual3D.CheckFlagsAnd(treeFlag))
					{
						return;
					}
					visual3D.SetFlags(true, treeFlag);
				}
				e = VisualTreeHelper.GetParent(e);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0008BDF8 File Offset: 0x0008A3F8
		internal static void ClearTreeBits(DependencyObject e, VisualFlags treeFlag, VisualFlags nodeFlag)
		{
			if (e != null)
			{
				Visual visual = e as Visual;
				if (visual != null)
				{
					visual.SetFlags(false, nodeFlag);
				}
				else
				{
					((Visual3D)e).SetFlags(false, nodeFlag);
				}
			}
			while (e != null)
			{
				Visual visual = e as Visual;
				if (visual != null)
				{
					if (visual.CheckFlagsAnd(nodeFlag))
					{
						return;
					}
					if (Visual.DoAnyChildrenHaveABitSet(visual, treeFlag))
					{
						return;
					}
					visual.SetFlags(false, treeFlag);
				}
				else
				{
					Visual3D visual3D = e as Visual3D;
					if (visual3D.CheckFlagsAnd(nodeFlag))
					{
						return;
					}
					if (Visual3D.DoAnyChildrenHaveABitSet(visual3D, treeFlag))
					{
						return;
					}
					visual3D.SetFlags(false, treeFlag);
				}
				e = VisualTreeHelper.GetParent(e);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0008BE84 File Offset: 0x0008A484
		private static bool DoAnyChildrenHaveABitSet(Visual pe, VisualFlags flag)
		{
			int visualChildrenCount = pe.VisualChildrenCount;
			for (int i = 0; i < visualChildrenCount; i++)
			{
				Visual visualChild = pe.GetVisualChild(i);
				if (visualChild != null && visualChild.CheckFlagsAnd(flag))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0008BEBC File Offset: 0x0008A4BC
		internal static void PropagateFlags(Visual e, VisualFlags flags, VisualProxyFlags proxyFlags)
		{
			while (e != null && (!e.CheckFlagsAnd(flags) || !e.CheckFlagsOnAllChannels(proxyFlags)))
			{
				if (e.CheckFlagsOr(VisualFlags.ShouldPostRender))
				{
					MediaContext mediaContext = MediaContext.From(e.Dispatcher);
					if (mediaContext.Channel != null)
					{
						mediaContext.PostRender();
					}
				}
				else if (e.CheckFlagsAnd(VisualFlags.NodeIsCyclicBrushRoot))
				{
					foreach (ICyclicBrush cyclicBrush in Visual.CyclicBrushToChannelsMapField.GetValue(e).Keys)
					{
						cyclicBrush.FireOnChanged();
					}
				}
				e.SetFlags(true, flags);
				e.SetFlagsOnAllChannels(true, proxyFlags);
				if (e._parent == null)
				{
					return;
				}
				Visual visual = e._parent as Visual;
				if (visual == null)
				{
					Visual3D.PropagateFlags((Visual3D)e._parent, flags, proxyFlags);
					return;
				}
				e = visual;
			}
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0008BFA8 File Offset: 0x0008A5A8
		internal void PropagateChangedFlags()
		{
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600031C RID: 796 RVA: 0x0008BFB2 File Offset: 0x0008A5B2
		private bool NodeHasLegacyBitmapEffect
		{
			get
			{
				return this.CheckFlagsAnd(VisualFlags.NodeHasEffect) && Visual.BitmapEffectStateField.GetValue(this) != null;
			}
		}

		// Token: 0x0400044A RID: 1098
		private const VisualProxyFlags c_ProxyFlagsDirtyMask = VisualProxyFlags.IsSubtreeDirtyForRender | VisualProxyFlags.IsTransformDirty | VisualProxyFlags.IsClipDirty | VisualProxyFlags.IsContentDirty | VisualProxyFlags.IsOpacityDirty | VisualProxyFlags.IsOpacityMaskDirty | VisualProxyFlags.IsOffsetDirty | VisualProxyFlags.IsClearTypeHintDirty | VisualProxyFlags.IsGuidelineCollectionDirty | VisualProxyFlags.IsEdgeModeDirty | VisualProxyFlags.IsBitmapScalingModeDirty | VisualProxyFlags.IsEffectDirty | VisualProxyFlags.IsCacheModeDirty | VisualProxyFlags.IsScrollableAreaClipDirty | VisualProxyFlags.IsTextRenderingModeDirty | VisualProxyFlags.IsTextHintingModeDirty;

		// Token: 0x0400044B RID: 1099
		private const VisualProxyFlags c_Viewport3DProxyFlagsDirtyMask = VisualProxyFlags.Viewport3DVisual_IsCameraDirty | VisualProxyFlags.Viewport3DVisual_IsViewportDirty;

		// Token: 0x0400044C RID: 1100
		internal static readonly UncommonField<BitmapEffectState> BitmapEffectStateField = new UncommonField<BitmapEffectState>();

		// Token: 0x0400044D RID: 1101
		internal int _parentIndex;

		// Token: 0x0400044E RID: 1102
		internal DependencyObject _parent;

		// Token: 0x0400044F RID: 1103
		internal VisualProxy _proxy;

		// Token: 0x04000450 RID: 1104
		private Rect _bboxSubgraph = Rect.Empty;

		// Token: 0x04000451 RID: 1105
		private static readonly UncommonField<Dictionary<ICyclicBrush, int>> CyclicBrushToChannelsMapField = new UncommonField<Dictionary<ICyclicBrush, int>>();

		// Token: 0x04000452 RID: 1106
		private static readonly UncommonField<Dictionary<DUCE.Channel, int>> ChannelsToCyclicBrushMapField = new UncommonField<Dictionary<DUCE.Channel, int>>();

		// Token: 0x04000453 RID: 1107
		internal static readonly UncommonField<int> DpiIndex = new UncommonField<int>();

		// Token: 0x04000454 RID: 1108
		private static readonly UncommonField<Geometry> ClipField = new UncommonField<Geometry>();

		// Token: 0x04000455 RID: 1109
		private static readonly UncommonField<double> OpacityField = new UncommonField<double>(1.0);

		// Token: 0x04000456 RID: 1110
		private static readonly UncommonField<Brush> OpacityMaskField = new UncommonField<Brush>();

		// Token: 0x04000457 RID: 1111
		private static readonly UncommonField<EdgeMode> EdgeModeField = new UncommonField<EdgeMode>();

		// Token: 0x04000458 RID: 1112
		private static readonly UncommonField<BitmapScalingMode> BitmapScalingModeField = new UncommonField<BitmapScalingMode>();

		// Token: 0x04000459 RID: 1113
		private static readonly UncommonField<ClearTypeHint> ClearTypeHintField = new UncommonField<ClearTypeHint>();

		// Token: 0x0400045A RID: 1114
		private static readonly UncommonField<Transform> TransformField = new UncommonField<Transform>();

		// Token: 0x0400045B RID: 1115
		private static readonly UncommonField<Effect> EffectField = new UncommonField<Effect>();

		// Token: 0x0400045C RID: 1116
		private static readonly UncommonField<CacheMode> CacheModeField = new UncommonField<CacheMode>();

		// Token: 0x0400045D RID: 1117
		private static readonly UncommonField<DoubleCollection> GuidelinesXField = new UncommonField<DoubleCollection>();

		// Token: 0x0400045E RID: 1118
		private static readonly UncommonField<DoubleCollection> GuidelinesYField = new UncommonField<DoubleCollection>();

		// Token: 0x0400045F RID: 1119
		private static readonly UncommonField<Visual.AncestorChangedEventHandler> AncestorChangedEventField = new UncommonField<Visual.AncestorChangedEventHandler>();

		// Token: 0x04000460 RID: 1120
		private static readonly UncommonField<BitmapEffectState> UserProvidedBitmapEffectData = new UncommonField<BitmapEffectState>();

		// Token: 0x04000461 RID: 1121
		private static readonly UncommonField<Rect?> ScrollableAreaClipField = new UncommonField<Rect?>(null);

		// Token: 0x04000462 RID: 1122
		private static readonly UncommonField<TextRenderingMode> TextRenderingModeField = new UncommonField<TextRenderingMode>();

		// Token: 0x04000463 RID: 1123
		private static readonly UncommonField<TextHintingMode> TextHintingModeField = new UncommonField<TextHintingMode>();

		// Token: 0x04000464 RID: 1124
		private Vector _offset;

		// Token: 0x04000465 RID: 1125
		private VisualFlags _flags;

		// Token: 0x04000466 RID: 1126
		private const uint TreeLevelLimit = 2047U;

		// Token: 0x020003FF RID: 1023
		// (Invoke) Token: 0x06002B7A RID: 11130
		internal delegate void AncestorChangedEventHandler(object sender, AncestorChangedEventArgs e);

		// Token: 0x020006E2 RID: 1762
		internal class TopMostHitResult
		{
			// Token: 0x06004449 RID: 17481 RVA: 0x0016D064 File Offset: 0x0016B664
			internal HitTestResultBehavior HitTestResult(HitTestResult result)
			{
				this._hitResult = result;
				return HitTestResultBehavior.Stop;
			}

			// Token: 0x0600444A RID: 17482 RVA: 0x0016D06E File Offset: 0x0016B66E
			internal HitTestFilterBehavior NoNested2DFilter(DependencyObject potentialHitTestTarget)
			{
				if (potentialHitTestTarget is Viewport2DVisual3D)
				{
					return HitTestFilterBehavior.ContinueSkipChildren;
				}
				return HitTestFilterBehavior.Continue;
			}

			// Token: 0x04002B68 RID: 11112
			internal HitTestResult _hitResult;
		}
	}
}
