using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x020006E6 RID: 1766
	public sealed class VisualBrush : TileBrush, ICyclicBrush
	{
		// Token: 0x06004451 RID: 17489 RVA: 0x0016D09D File Offset: 0x0016B69D
		public VisualBrush()
		{
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x0016D0B7 File Offset: 0x0016B6B7
		public VisualBrush(Visual visual)
		{
			if (base.Dispatcher != null)
			{
				MediaSystem.AssertSameContext(this, visual);
				this.Visual = visual;
			}
		}

		// Token: 0x06004453 RID: 17491 RVA: 0x0016D0E8 File Offset: 0x0016B6E8
		void ICyclicBrush.FireOnChanged()
		{
			if (this.Enter())
			{
				try
				{
					this._isCacheDirty = true;
					base.FireChanged();
					this.RegisterForAsyncRenderForCyclicBrush();
				}
				finally
				{
					this.Exit();
				}
			}
		}

		// Token: 0x06004454 RID: 17492 RVA: 0x0016D12C File Offset: 0x0016B72C
		private void RegisterForAsyncRenderForCyclicBrush()
		{
			if (this != null && base.Dispatcher != null && !this._isAsyncRenderRegistered)
			{
				MediaContext mediaContext = MediaContext.From(base.Dispatcher);
				if (!((DUCE.IResource)this).GetHandle(mediaContext.Channel).IsNull)
				{
					mediaContext.ResourcesUpdated += this.RenderForCyclicBrush;
					this._isAsyncRenderRegistered = true;
				}
			}
		}

		// Token: 0x06004455 RID: 17493 RVA: 0x0016D18C File Offset: 0x0016B78C
		void ICyclicBrush.RenderForCyclicBrush(DUCE.Channel channel, bool skipChannelCheck)
		{
			Visual visual = this.Visual;
			if (visual != null && visual.CheckFlagsAnd(VisualFlags.NodeIsCyclicBrushRoot))
			{
				visual.Precompute();
				RenderContext renderContext = new RenderContext();
				renderContext.Initialize(channel, DUCE.ResourceHandle.Null);
				if (channel.IsConnected)
				{
					visual.Render(renderContext, 0U);
				}
				else
				{
					((DUCE.IResource)visual).ReleaseOnChannel(channel);
				}
			}
			this._isAsyncRenderRegistered = false;
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x00154C18 File Offset: 0x00153218
		internal void AddRefResource(Visual visual, DUCE.Channel channel)
		{
			if (visual != null)
			{
				visual.AddRefOnChannelForCyclicBrush(this, channel);
			}
		}

		// Token: 0x06004457 RID: 17495 RVA: 0x00154C25 File Offset: 0x00153225
		internal void ReleaseResource(Visual visual, DUCE.Channel channel)
		{
			if (visual != null)
			{
				visual.ReleaseOnChannelForCyclicBrush(this, channel);
			}
		}

		// Token: 0x06004458 RID: 17496 RVA: 0x0016D1E8 File Offset: 0x0016B7E8
		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);
			if ((e.IsAValueChange || e.IsASubPropertyChange) && (e.Property == VisualBrush.VisualProperty || e.Property == VisualBrush.AutoLayoutContentProperty) && this.AutoLayoutContent)
			{
				UIElement uielement = this.Visual as UIElement;
				if (uielement != null && ((VisualTreeHelper.GetParent(uielement) == null && !uielement.IsRootElement) || VisualTreeHelper.GetParent(uielement) is Visual3D))
				{
					uielement.LayoutUpdated += this.OnLayoutUpdated;
					this._DispatcherLayoutResult = base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(this.LayoutCallback), uielement);
					this._pendingLayout = true;
				}
			}
		}

		// Token: 0x06004459 RID: 17497 RVA: 0x0016D29C File Offset: 0x0016B89C
		private void DoLayout(UIElement element)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(element);
			if (!element.IsRootElement && (parent == null || parent is Visual3D))
			{
				UIElement.PropagateResumeLayout(null, element);
				element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				element.Arrange(new Rect(element.DesiredSize));
			}
		}

		// Token: 0x0600445A RID: 17498 RVA: 0x0016D2F8 File Offset: 0x0016B8F8
		private void OnLayoutUpdated(object sender, EventArgs args)
		{
			UIElement uielement = (UIElement)this.Visual;
			uielement.LayoutUpdated -= this.OnLayoutUpdated;
			this._pendingLayout = false;
			this._DispatcherLayoutResult.Abort();
			this.DoLayout(uielement);
		}

		// Token: 0x0600445B RID: 17499 RVA: 0x0016D340 File Offset: 0x0016B940
		private object LayoutCallback(object arg)
		{
			UIElement uielement = arg as UIElement;
			uielement.LayoutUpdated -= this.OnLayoutUpdated;
			this._pendingLayout = false;
			this.DoLayout(uielement);
			return null;
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x0016D375 File Offset: 0x0016B975
		internal bool Enter()
		{
			if (this._reentrancyFlag)
			{
				return false;
			}
			this._reentrancyFlag = true;
			return true;
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x0016D389 File Offset: 0x0016B989
		internal void Exit()
		{
			this._reentrancyFlag = false;
		}

		// Token: 0x0600445E RID: 17502 RVA: 0x0016D392 File Offset: 0x0016B992
		protected override void GetContentBounds(out Rect contentBounds)
		{
			if (this._isCacheDirty)
			{
				this._bbox = this.Visual.CalculateSubgraphBoundsOuterSpace();
				this._isCacheDirty = false;
			}
			contentBounds = this._bbox;
		}

		// Token: 0x0600445F RID: 17503 RVA: 0x0016D3C0 File Offset: 0x0016B9C0
		public new VisualBrush Clone()
		{
			return (VisualBrush)base.Clone();
		}

		// Token: 0x06004460 RID: 17504 RVA: 0x0016D3CD File Offset: 0x0016B9CD
		public new VisualBrush CloneCurrentValue()
		{
			return (VisualBrush)base.CloneCurrentValue();
		}

		// Token: 0x06004461 RID: 17505 RVA: 0x0016D3DC File Offset: 0x0016B9DC
		private static void VisualPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			VisualBrush visualBrush = (VisualBrush)d;
			Visual visual = (Visual)e.OldValue;
			if (visualBrush._pendingLayout)
			{
				((UIElement)visual).LayoutUpdated -= visualBrush.OnLayoutUpdated;
				visualBrush._DispatcherLayoutResult.Abort();
				visualBrush._pendingLayout = false;
			}
			Visual visual2 = (Visual)e.NewValue;
			if (visualBrush.Dispatcher != null)
			{
				DUCE.IResource resource = visualBrush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						visualBrush.ReleaseResource(visual, channel);
						visualBrush.AddRefResource(visual2, channel);
					}
				}
			}
			visualBrush.PropertyChanged(VisualBrush.VisualProperty);
		}

		// Token: 0x06004462 RID: 17506 RVA: 0x0016D4B0 File Offset: 0x0016BAB0
		private static void AutoLayoutContentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((VisualBrush)d).PropertyChanged(VisualBrush.AutoLayoutContentProperty);
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06004463 RID: 17507 RVA: 0x0016D4C2 File Offset: 0x0016BAC2
		// (set) Token: 0x06004464 RID: 17508 RVA: 0x0016D4D4 File Offset: 0x0016BAD4
		public Visual Visual
		{
			get
			{
				return (Visual)base.GetValue(VisualBrush.VisualProperty);
			}
			set
			{
				base.SetValueInternal(VisualBrush.VisualProperty, value);
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06004465 RID: 17509 RVA: 0x0016D4E2 File Offset: 0x0016BAE2
		// (set) Token: 0x06004466 RID: 17510 RVA: 0x0016D4F4 File Offset: 0x0016BAF4
		public bool AutoLayoutContent
		{
			get
			{
				return (bool)base.GetValue(VisualBrush.AutoLayoutContentProperty);
			}
			set
			{
				base.SetValueInternal(VisualBrush.AutoLayoutContentProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06004467 RID: 17511 RVA: 0x0016D507 File Offset: 0x0016BB07
		protected override Freezable CreateInstanceCore()
		{
			return new VisualBrush();
		}

		// Token: 0x06004468 RID: 17512 RVA: 0x0016D510 File Offset: 0x0016BB10
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				Visual visual = this.Visual;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hRelativeTransform;
				if (relativeTransform == null || relativeTransform == Transform.Identity)
				{
					hRelativeTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hRelativeTransform = ((DUCE.IResource)relativeTransform).GetHandle(channel);
				}
				DUCE.ResourceHandle hVisual = (visual != null) ? ((DUCE.IResource)visual).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(TileBrush.ViewportProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(TileBrush.ViewboxProperty, channel);
				DUCE.MILCMD_VISUALBRUSH milcmd_VISUALBRUSH;
				milcmd_VISUALBRUSH.Type = MILCMD.MilCmdVisualBrush;
				milcmd_VISUALBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_VISUALBRUSH.Opacity = base.Opacity;
				}
				milcmd_VISUALBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_VISUALBRUSH.hTransform = hTransform;
				milcmd_VISUALBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_VISUALBRUSH.ViewportUnits = base.ViewportUnits;
				milcmd_VISUALBRUSH.ViewboxUnits = base.ViewboxUnits;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_VISUALBRUSH.Viewport = base.Viewport;
				}
				milcmd_VISUALBRUSH.hViewportAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_VISUALBRUSH.Viewbox = base.Viewbox;
				}
				milcmd_VISUALBRUSH.hViewboxAnimations = animationResourceHandle3;
				milcmd_VISUALBRUSH.Stretch = base.Stretch;
				milcmd_VISUALBRUSH.TileMode = base.TileMode;
				milcmd_VISUALBRUSH.AlignmentX = base.AlignmentX;
				milcmd_VISUALBRUSH.AlignmentY = base.AlignmentY;
				milcmd_VISUALBRUSH.CachingHint = (CachingHint)base.GetValue(RenderOptions.CachingHintProperty);
				milcmd_VISUALBRUSH.CacheInvalidationThresholdMinimum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMinimumProperty);
				milcmd_VISUALBRUSH.CacheInvalidationThresholdMaximum = (double)base.GetValue(RenderOptions.CacheInvalidationThresholdMaximumProperty);
				milcmd_VISUALBRUSH.hVisual = hVisual;
				channel.SendCommand((byte*)(&milcmd_VISUALBRUSH), sizeof(DUCE.MILCMD_VISUALBRUSH));
			}
		}

		// Token: 0x06004469 RID: 17513 RVA: 0x0016D6FC File Offset: 0x0016BCFC
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_VISUALBRUSH))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).AddRefOnChannel(channel);
				}
				Visual visual = this.Visual;
				if (visual != null)
				{
					visual.AddRefOnChannelForCyclicBrush(this, channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600446A RID: 17514 RVA: 0x0016D76C File Offset: 0x0016BD6C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).ReleaseOnChannel(channel);
				}
				Visual visual = this.Visual;
				if (visual != null)
				{
					visual.ReleaseOnChannelForCyclicBrush(this, channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x0600446B RID: 17515 RVA: 0x0016D7C2 File Offset: 0x0016BDC2
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600446C RID: 17516 RVA: 0x0016D7D0 File Offset: 0x0016BDD0
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600446D RID: 17517 RVA: 0x0016D7DD File Offset: 0x0016BDDD
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600446F RID: 17519 RVA: 0x0016D7EC File Offset: 0x0016BDEC
		static VisualBrush()
		{
			Type typeFromHandle = typeof(VisualBrush);
			VisualBrush.VisualProperty = Animatable.RegisterProperty("Visual", typeof(Visual), typeFromHandle, null, new PropertyChangedCallback(VisualBrush.VisualPropertyChanged), null, false, null);
			VisualBrush.AutoLayoutContentProperty = Animatable.RegisterProperty("AutoLayoutContent", typeof(bool), typeFromHandle, true, new PropertyChangedCallback(VisualBrush.AutoLayoutContentPropertyChanged), null, false, null);
		}

		// Token: 0x04002B7B RID: 11131
		private DispatcherOperation _DispatcherLayoutResult;

		// Token: 0x04002B7C RID: 11132
		private bool _pendingLayout;

		// Token: 0x04002B7D RID: 11133
		private bool _reentrancyFlag;

		// Token: 0x04002B7E RID: 11134
		private bool _isAsyncRenderRegistered;

		// Token: 0x04002B7F RID: 11135
		private bool _isCacheDirty = true;

		// Token: 0x04002B80 RID: 11136
		private Rect _bbox = Rect.Empty;

		// Token: 0x04002B81 RID: 11137
		public static readonly DependencyProperty VisualProperty;

		// Token: 0x04002B82 RID: 11138
		public static readonly DependencyProperty AutoLayoutContentProperty;

		// Token: 0x04002B83 RID: 11139
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002B84 RID: 11140
		internal const bool c_AutoLayoutContent = true;
	}
}
