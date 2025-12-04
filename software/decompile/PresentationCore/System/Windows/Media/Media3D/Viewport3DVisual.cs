using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Diagnostics;
using System.Windows.Markup;
using System.Windows.Media.Composition;
using System.Windows.Media.Effects;
using MS.Internal;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C7 RID: 455
	[ContentProperty("Children")]
	public sealed class Viewport3DVisual : Visual, DUCE.IResource, IVisual3DContainer
	{
		// Token: 0x060015BA RID: 5562 RVA: 0x000C4BD2 File Offset: 0x000C31D2
		public Viewport3DVisual() : base(DUCE.ResourceType.TYPE_VIEWPORT3DVISUAL)
		{
			this._children = new Visual3DCollection(this);
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x000C4BE8 File Offset: 0x000C31E8
		public DependencyObject Parent
		{
			get
			{
				return base.VisualParent;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000C4BF0 File Offset: 0x000C31F0
		// (set) Token: 0x060015BD RID: 5565 RVA: 0x000C4BF8 File Offset: 0x000C31F8
		public Geometry Clip
		{
			get
			{
				return base.VisualClip;
			}
			set
			{
				base.VisualClip = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060015BE RID: 5566 RVA: 0x000C4C01 File Offset: 0x000C3201
		// (set) Token: 0x060015BF RID: 5567 RVA: 0x000C4C09 File Offset: 0x000C3209
		public double Opacity
		{
			get
			{
				return base.VisualOpacity;
			}
			set
			{
				base.VisualOpacity = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x000C4C12 File Offset: 0x000C3212
		// (set) Token: 0x060015C1 RID: 5569 RVA: 0x000C4C1A File Offset: 0x000C321A
		public Brush OpacityMask
		{
			get
			{
				return base.VisualOpacityMask;
			}
			set
			{
				base.VisualOpacityMask = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060015C2 RID: 5570 RVA: 0x000C4C23 File Offset: 0x000C3223
		// (set) Token: 0x060015C3 RID: 5571 RVA: 0x000C4C2B File Offset: 0x000C322B
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffect BitmapEffect
		{
			get
			{
				return base.VisualBitmapEffect;
			}
			set
			{
				base.VisualBitmapEffect = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060015C4 RID: 5572 RVA: 0x000C4C34 File Offset: 0x000C3234
		// (set) Token: 0x060015C5 RID: 5573 RVA: 0x0009A160 File Offset: 0x00098760
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffectInput BitmapEffectInput
		{
			get
			{
				return base.VisualBitmapEffectInput;
			}
			set
			{
				base.VisualBitmapEffectInput = value;
			}
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x000C4C3C File Offset: 0x000C323C
		public new HitTestResult HitTest(Point point)
		{
			return base.HitTest(point);
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x000C4C45 File Offset: 0x000C3245
		public new void HitTest(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters hitTestParameters)
		{
			base.HitTest(filterCallback, resultCallback, hitTestParameters);
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x000C4C50 File Offset: 0x000C3250
		public Rect ContentBounds
		{
			get
			{
				return base.VisualContentBounds;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x000C4C58 File Offset: 0x000C3258
		// (set) Token: 0x060015CA RID: 5578 RVA: 0x0008A826 File Offset: 0x00088E26
		public Transform Transform
		{
			get
			{
				return base.VisualTransform;
			}
			set
			{
				base.VisualTransform = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x000C4C60 File Offset: 0x000C3260
		// (set) Token: 0x060015CC RID: 5580 RVA: 0x0008A81D File Offset: 0x00088E1D
		public Vector Offset
		{
			get
			{
				return base.VisualOffset;
			}
			set
			{
				base.VisualOffset = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x000C4C68 File Offset: 0x000C3268
		public Rect DescendantBounds
		{
			get
			{
				return base.VisualDescendantBounds;
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000C4C70 File Offset: 0x000C3270
		private static void CameraPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Viewport3DVisual viewport3DVisual = (Viewport3DVisual)d;
			if (!e.IsASubPropertyChange)
			{
				if (e.OldValue != null)
				{
					viewport3DVisual.DisconnectAttachedResource(VisualProxyFlags.Viewport3DVisual_IsCameraDirty, (DUCE.IResource)e.OldValue);
				}
				viewport3DVisual.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty | VisualProxyFlags.Viewport3DVisual_IsCameraDirty);
			}
			viewport3DVisual.ContentsChanged(viewport3DVisual, EventArgs.Empty);
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000C4CC5 File Offset: 0x000C32C5
		// (set) Token: 0x060015D0 RID: 5584 RVA: 0x000C4CD7 File Offset: 0x000C32D7
		public Camera Camera
		{
			get
			{
				return (Camera)base.GetValue(Viewport3DVisual.CameraProperty);
			}
			set
			{
				base.SetValue(Viewport3DVisual.CameraProperty, value);
			}
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000C4CE5 File Offset: 0x000C32E5
		private static void ViewportPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			Viewport3DVisual viewport3DVisual = (Viewport3DVisual)d;
			viewport3DVisual.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty | VisualProxyFlags.Viewport3DVisual_IsViewportDirty);
			viewport3DVisual.ContentsChanged(viewport3DVisual, EventArgs.Empty);
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x000C4D04 File Offset: 0x000C3304
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x000C4D16 File Offset: 0x000C3316
		public Rect Viewport
		{
			get
			{
				return (Rect)base.GetValue(Viewport3DVisual.ViewportProperty);
			}
			set
			{
				base.SetValue(Viewport3DVisual.ViewportProperty, value);
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x000C4D29 File Offset: 0x000C3329
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public Visual3DCollection Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000C4D31 File Offset: 0x000C3331
		void IVisual3DContainer.VerifyAPIReadOnly()
		{
			base.VerifyAPIReadOnly();
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000C4D39 File Offset: 0x000C3339
		void IVisual3DContainer.VerifyAPIReadOnly(DependencyObject other)
		{
			base.VerifyAPIReadOnly(other);
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000C4D42 File Offset: 0x000C3342
		void IVisual3DContainer.VerifyAPIReadWrite()
		{
			base.VerifyAPIReadWrite();
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x000C4D4A File Offset: 0x000C334A
		void IVisual3DContainer.VerifyAPIReadWrite(DependencyObject other)
		{
			base.VerifyAPIReadWrite(other);
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x000C4D54 File Offset: 0x000C3354
		void IVisual3DContainer.AddChild(Visual3D child)
		{
			if (base.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			child.SetParent(this);
			if (this._inheritanceContextForChildren != null)
			{
				this._inheritanceContextForChildren.ProvideSelfAsInheritanceContext(child, null);
			}
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			Visual3D.PropagateFlags(child, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			this.OnVisualChildrenChanged(child, null);
			child.FireOnVisualParentChanged(null);
			VisualDiagnostics.OnVisualChildChanged(this, child, true);
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x000C4DCC File Offset: 0x000C33CC
		void IVisual3DContainer.RemoveChild(Visual3D child)
		{
			int parentIndex = child.ParentIndex;
			if (base.IsVisualChildrenIterationInProgress)
			{
				throw new InvalidOperationException(SR.Get("CannotModifyVisualChildrenDuringTreeWalk"));
			}
			VisualDiagnostics.VerifyVisualTreeChange(this);
			VisualDiagnostics.OnVisualChildChanged(this, child, false);
			child.SetParent(null);
			if (this._inheritanceContextForChildren != null)
			{
				this._inheritanceContextForChildren.RemoveSelfAsInheritanceContext(child, null);
			}
			int i = 0;
			int count = this._proxy3D.Count;
			while (i < count)
			{
				DUCE.Channel channel = this._proxy3D.GetChannel(i);
				if (child.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent))
				{
					child.SetFlags(channel, false, VisualProxyFlags.IsConnectedToParent);
					((DUCE.IResource)child).RemoveChildFromParent(this, channel);
					((DUCE.IResource)child).ReleaseOnChannel(channel);
				}
				i++;
			}
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			Visual.PropagateFlags(this, VisualFlags.IsSubtreeDirtyForPrecompute, VisualProxyFlags.IsSubtreeDirtyForRender);
			child.FireOnVisualParentChanged(this);
			this.OnVisualChildrenChanged(null, child);
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x000C4E91 File Offset: 0x000C3491
		int IVisual3DContainer.GetChildrenCount()
		{
			return this.InternalVisual2DOr3DChildrenCount;
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x000C4E99 File Offset: 0x000C3499
		Visual3D IVisual3DContainer.GetChild(int index)
		{
			return (Visual3D)this.InternalGet2DOr3DVisualChild(index);
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x000C4EA7 File Offset: 0x000C34A7
		internal override int InternalVisual2DOr3DChildrenCount
		{
			get
			{
				return this.Children.Count;
			}
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x000C4EB4 File Offset: 0x000C34B4
		internal override DependencyObject InternalGet2DOr3DVisualChild(int index)
		{
			return this.Children[index];
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000C4EC4 File Offset: 0x000C34C4
		internal override HitTestResultBehavior HitTestPointInternal(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, PointHitTestParameters hitTestParameters)
		{
			if (this._children.Count != 0)
			{
				double distanceAdjustment;
				RayHitTestParameters rayHitTestParameters = this.Camera.RayFromViewportPoint(hitTestParameters.HitPoint, this.Viewport.Size, this.BBoxSubgraph, out distanceAdjustment);
				HitTestResultBehavior lastResult = Visual3D.HitTestChildren(filterCallback, rayHitTestParameters, this);
				return rayHitTestParameters.RaiseCallback(resultCallback, filterCallback, lastResult, distanceAdjustment);
			}
			return HitTestResultBehavior.Continue;
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000C4F1B File Offset: 0x000C351B
		protected override GeometryHitTestResult HitTestCore(GeometryHitTestParameters hitTestParameters)
		{
			throw new NotSupportedException(SR.Get("HitTest_Invalid", new object[]
			{
				typeof(GeometryHitTestParameters).Name,
				base.GetType().Name
			}));
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000C4F54 File Offset: 0x000C3554
		internal Point WorldToViewport(Point4D point)
		{
			double aspectRatio = M3DUtil.GetAspectRatio(this.Viewport.Size);
			Camera camera = this.Camera;
			if (camera != null)
			{
				Matrix3D matrix = camera.GetViewMatrix() * camera.GetProjectionMatrix(aspectRatio);
				point *= matrix;
				return new Point(point.X / point.W, point.Y / point.W) * M3DUtil.GetHomogeneousToViewportTransform(this.Viewport);
			}
			return new Point(0.0, 0.0);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000C4FE6 File Offset: 0x000C35E6
		internal override Rect GetHitTestBounds()
		{
			return base.CalculateSubgraphBoundsInnerSpace();
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x000C4FF0 File Offset: 0x000C35F0
		internal override Rect CalculateSubgraphBoundsInnerSpace(bool renderBounds)
		{
			Camera camera = this.Camera;
			if (camera == null)
			{
				return Rect.Empty;
			}
			this._bboxChildrenSubgraph3D = this.ComputeSubgraphBounds3D();
			if (this._bboxChildrenSubgraph3D.IsEmpty)
			{
				return Rect.Empty;
			}
			Rect viewport = this.Viewport;
			if (viewport.IsEmpty)
			{
				return Rect.Empty;
			}
			double aspectRatio = M3DUtil.GetAspectRatio(viewport.Size);
			Matrix3D matrix3D = camera.GetViewMatrix() * camera.GetProjectionMatrix(aspectRatio);
			Rect result = MILUtilities.ProjectBounds(ref matrix3D, ref this._bboxChildrenSubgraph3D);
			Matrix homogeneousToViewportTransform = M3DUtil.GetHomogeneousToViewportTransform(viewport);
			MatrixUtil.TransformRect(ref result, ref homogeneousToViewportTransform);
			return result;
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x000C5084 File Offset: 0x000C3684
		private Rect3D BBoxSubgraph
		{
			get
			{
				return this._bboxChildrenSubgraph3D;
			}
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x000C508C File Offset: 0x000C368C
		internal Rect3D ComputeSubgraphBounds3D()
		{
			Rect3D empty = Rect3D.Empty;
			int i = 0;
			int internalCount = this._children.InternalCount;
			while (i < internalCount)
			{
				Visual3D visual3D = this._children.InternalGetItem(i);
				empty.Union(visual3D.CalculateSubgraphBoundsOuterSpace());
				i++;
			}
			return empty;
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x000C50D4 File Offset: 0x000C36D4
		[Conditional("DEBUG")]
		private void Debug_VerifyCachedSubgraphBounds()
		{
			Rect3D rect3D = Rect3D.Empty;
			rect3D = this.ComputeSubgraphBounds3D();
			Rect3D bboxChildrenSubgraph3D = this._bboxChildrenSubgraph3D;
			if (bboxChildrenSubgraph3D.X >= rect3D.X && bboxChildrenSubgraph3D.X <= rect3D.X && bboxChildrenSubgraph3D.Y >= rect3D.Y && bboxChildrenSubgraph3D.Y <= rect3D.Y && bboxChildrenSubgraph3D.Z >= rect3D.Z && bboxChildrenSubgraph3D.Z <= rect3D.Z && bboxChildrenSubgraph3D.SizeX >= rect3D.SizeX && bboxChildrenSubgraph3D.SizeX <= rect3D.SizeX && bboxChildrenSubgraph3D.SizeY >= rect3D.SizeY && bboxChildrenSubgraph3D.SizeY <= rect3D.SizeY)
			{
				if (bboxChildrenSubgraph3D.SizeZ >= rect3D.SizeZ)
				{
					bool flag = bboxChildrenSubgraph3D.SizeZ <= rect3D.SizeZ;
				}
			}
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000C51CC File Offset: 0x000C37CC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			DUCE.ResourceHandle resourceHandle = base.AddRefOnChannelCore(channel);
			if (this._proxy3D.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VISUAL3D))
			{
				DUCE.Viewport3DVisualNode.Set3DChild(resourceHandle, this._proxy3D.GetHandle(channel), channel);
			}
			return resourceHandle;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x000C5206 File Offset: 0x000C3806
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			base.ReleaseOnChannelCore(channel);
			this._proxy3D.ReleaseOnChannel(channel);
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x00089075 File Offset: 0x00087675
		int DUCE.IResource.GetChannelCount()
		{
			return this._proxy.Count;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x00089082 File Offset: 0x00087682
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._proxy.GetChannel(index);
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000C521C File Offset: 0x000C381C
		internal override void PrecomputeContent()
		{
			base.PrecomputeContent();
			if (this._children != null)
			{
				int i = 0;
				int internalCount = this._children.InternalCount;
				while (i < internalCount)
				{
					Visual3D visual3D = this._children.InternalGetItem(i);
					if (visual3D != null)
					{
						Rect3D rect3D;
						visual3D.PrecomputeRecursive(out rect3D);
					}
					i++;
				}
			}
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000C5268 File Offset: 0x000C3868
		internal override void RenderContent(RenderContext ctx, bool isOnChannel)
		{
			DUCE.Channel channel = ctx.Channel;
			VisualProxyFlags flags = this._proxy.GetFlags(channel);
			if ((flags & VisualProxyFlags.Viewport3DVisual_IsCameraDirty) != VisualProxyFlags.None)
			{
				Camera camera = this.Camera;
				if (camera != null)
				{
					DUCE.Viewport3DVisualNode.SetCamera(((DUCE.IResource)this).GetHandle(channel), ((DUCE.IResource)camera).AddRefOnChannel(channel), channel);
				}
				else if (isOnChannel)
				{
					DUCE.Viewport3DVisualNode.SetCamera(((DUCE.IResource)this).GetHandle(channel), DUCE.ResourceHandle.Null, channel);
				}
				base.SetFlags(channel, false, VisualProxyFlags.Viewport3DVisual_IsCameraDirty);
			}
			if ((flags & VisualProxyFlags.Viewport3DVisual_IsViewportDirty) != VisualProxyFlags.None)
			{
				DUCE.Viewport3DVisualNode.SetViewport(((DUCE.IResource)this).GetHandle(channel), this.Viewport, channel);
				base.SetFlags(channel, false, VisualProxyFlags.Viewport3DVisual_IsViewportDirty);
			}
			if (this._children != null)
			{
				uint num = 0U;
				while ((ulong)num < (ulong)((long)this._children.InternalCount))
				{
					Visual3D visual3D = this._children.InternalGetItem((int)num);
					if (visual3D != null)
					{
						if (visual3D.CheckFlagsAnd(channel, VisualProxyFlags.IsSubtreeDirtyForRender) || !visual3D.IsOnChannel(channel))
						{
							visual3D.RenderRecursive(ctx);
						}
						if (visual3D.IsOnChannel(channel) && !visual3D.CheckFlagsAnd(channel, VisualProxyFlags.IsConnectedToParent))
						{
							DUCE.Visual3DNode.InsertChildAt(this._proxy3D.GetHandle(channel), ((DUCE.IResource)visual3D).GetHandle(channel), num, channel);
							visual3D.SetFlags(channel, true, VisualProxyFlags.IsConnectedToParent);
						}
					}
					num += 1U;
				}
			}
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000C5388 File Offset: 0x000C3988
		internal override void FreeContent(DUCE.Channel channel)
		{
			Camera camera = this.Camera;
			if (camera != null && !base.CheckFlagsAnd(channel, VisualProxyFlags.Viewport3DVisual_IsCameraDirty))
			{
				((DUCE.IResource)camera).ReleaseOnChannel(channel);
				base.SetFlagsOnAllChannels(true, VisualProxyFlags.Viewport3DVisual_IsCameraDirty);
			}
			if (this._children != null)
			{
				for (int i = 0; i < this._children.InternalCount; i++)
				{
					((DUCE.IResource)this._children.InternalGetItem(i)).ReleaseOnChannel(channel);
				}
			}
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			base.FreeContent(channel);
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000C53FF File Offset: 0x000C39FF
		internal void Visual3DTreeChanged()
		{
			base.SetFlagsOnAllChannels(true, VisualProxyFlags.IsContentDirty);
			this.ContentsChanged(this, EventArgs.Empty);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x000C5415 File Offset: 0x000C3A15
		DUCE.ResourceHandle DUCE.IResource.Get3DHandle(DUCE.Channel channel)
		{
			return this._proxy3D.GetHandle(channel);
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000C5423 File Offset: 0x000C3A23
		[FriendAccessAllowed]
		internal void SetInheritanceContextForChildren(DependencyObject inheritanceContextForChildren)
		{
			this._inheritanceContextForChildren = inheritanceContextForChildren;
		}

		// Token: 0x04000E2F RID: 3631
		public static readonly DependencyProperty CameraProperty = DependencyProperty.Register("Camera", typeof(Camera), typeof(Viewport3DVisual), new PropertyMetadata(FreezableOperations.GetAsFrozen(new PerspectiveCamera()), new PropertyChangedCallback(Viewport3DVisual.CameraPropertyChanged)), (object <p0>) => MediaContext.CurrentMediaContext.WriteAccessEnabled);

		// Token: 0x04000E30 RID: 3632
		public static readonly DependencyProperty ViewportProperty = DependencyProperty.Register("Viewport", typeof(Rect), typeof(Viewport3DVisual), new PropertyMetadata(Rect.Empty, new PropertyChangedCallback(Viewport3DVisual.ViewportPropertyChanged)), (object <p0>) => MediaContext.CurrentMediaContext.WriteAccessEnabled);

		// Token: 0x04000E31 RID: 3633
		private VisualProxy _proxy3D;

		// Token: 0x04000E32 RID: 3634
		private Rect3D _bboxChildrenSubgraph3D;

		// Token: 0x04000E33 RID: 3635
		private readonly Visual3DCollection _children;

		// Token: 0x04000E34 RID: 3636
		private DependencyObject _inheritanceContextForChildren;
	}
}
