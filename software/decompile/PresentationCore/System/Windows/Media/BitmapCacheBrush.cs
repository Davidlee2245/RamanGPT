using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Media3D;
using System.Windows.Threading;
using MS.Internal.KnownBoxes;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020005D7 RID: 1495
	public sealed class BitmapCacheBrush : Brush, ICyclicBrush
	{
		// Token: 0x06003C03 RID: 15363 RVA: 0x000A9AC3 File Offset: 0x000A80C3
		public BitmapCacheBrush()
		{
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x00154AE5 File Offset: 0x001530E5
		public BitmapCacheBrush(Visual visual)
		{
			if (base.Dispatcher != null)
			{
				MediaSystem.AssertSameContext(this, visual);
				this.Target = visual;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x00154B03 File Offset: 0x00153103
		private ContainerVisual AutoWrapVisual
		{
			get
			{
				if (this._dummyVisual == null)
				{
					this._dummyVisual = new ContainerVisual();
				}
				return this._dummyVisual;
			}
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x00154B20 File Offset: 0x00153120
		void ICyclicBrush.FireOnChanged()
		{
			if (this.Enter())
			{
				try
				{
					base.FireChanged();
					this.RegisterForAsyncRenderForCyclicBrush();
				}
				finally
				{
					this.Exit();
				}
			}
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x00154B5C File Offset: 0x0015315C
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

		// Token: 0x06003C08 RID: 15368 RVA: 0x00154BBC File Offset: 0x001531BC
		void ICyclicBrush.RenderForCyclicBrush(DUCE.Channel channel, bool skipChannelCheck)
		{
			Visual internalTarget = this.InternalTarget;
			if (internalTarget != null && internalTarget.CheckFlagsAnd(VisualFlags.NodeIsCyclicBrushRoot))
			{
				internalTarget.Precompute();
				RenderContext renderContext = new RenderContext();
				renderContext.Initialize(channel, DUCE.ResourceHandle.Null);
				if (channel.IsConnected)
				{
					internalTarget.Render(renderContext, 0U);
				}
				else
				{
					((DUCE.IResource)internalTarget).ReleaseOnChannel(channel);
				}
			}
			this._isAsyncRenderRegistered = false;
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x00154C18 File Offset: 0x00153218
		internal void AddRefResource(Visual visual, DUCE.Channel channel)
		{
			if (visual != null)
			{
				visual.AddRefOnChannelForCyclicBrush(this, channel);
			}
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x00154C25 File Offset: 0x00153225
		internal void ReleaseResource(Visual visual, DUCE.Channel channel)
		{
			if (visual != null)
			{
				visual.ReleaseOnChannelForCyclicBrush(this, channel);
			}
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x00154C34 File Offset: 0x00153234
		protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
		{
			base.OnPropertyChanged(e);
			if (e.IsAValueChange || e.IsASubPropertyChange)
			{
				if (e.Property == BitmapCacheBrush.TargetProperty || e.Property == BitmapCacheBrush.AutoLayoutContentProperty)
				{
					if (e.Property == BitmapCacheBrush.TargetProperty && e.IsAValueChange)
					{
						if (this.AutoWrapTarget)
						{
							this.AutoWrapVisual.Children.Remove((Visual)e.OldValue);
							this.AutoWrapVisual.Children.Add((Visual)e.NewValue);
						}
						else
						{
							this.InternalTarget = this.Target;
						}
					}
					if (this.AutoLayoutContent)
					{
						UIElement uielement = this.Target as UIElement;
						if (uielement != null && ((VisualTreeHelper.GetParent(uielement) == null && !uielement.IsRootElement) || VisualTreeHelper.GetParent(uielement) is Visual3D || VisualTreeHelper.GetParent(uielement) == this.InternalTarget))
						{
							uielement.LayoutUpdated += this.OnLayoutUpdated;
							this._DispatcherLayoutResult = base.Dispatcher.BeginInvoke(DispatcherPriority.Normal, new DispatcherOperationCallback(this.LayoutCallback), uielement);
							this._pendingLayout = true;
							return;
						}
					}
				}
				else if (e.Property == BitmapCacheBrush.AutoWrapTargetProperty)
				{
					if (this.AutoWrapTarget)
					{
						this.InternalTarget = this.AutoWrapVisual;
						this.AutoWrapVisual.Children.Add(this.Target);
						return;
					}
					this.AutoWrapVisual.Children.Remove(this.Target);
					this.InternalTarget = this.Target;
				}
			}
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x00154DC4 File Offset: 0x001533C4
		private void DoLayout(UIElement element)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(element);
			if (!element.IsRootElement && (parent == null || parent is Visual3D || parent == this.InternalTarget))
			{
				UIElement.PropagateResumeLayout(null, element);
				element.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				element.Arrange(new Rect(element.DesiredSize));
			}
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x00154E2C File Offset: 0x0015342C
		private void OnLayoutUpdated(object sender, EventArgs args)
		{
			UIElement uielement = (UIElement)this.Target;
			uielement.LayoutUpdated -= this.OnLayoutUpdated;
			this._pendingLayout = false;
			this._DispatcherLayoutResult.Abort();
			this.DoLayout(uielement);
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x00154E74 File Offset: 0x00153474
		private object LayoutCallback(object arg)
		{
			UIElement uielement = arg as UIElement;
			uielement.LayoutUpdated -= this.OnLayoutUpdated;
			this._pendingLayout = false;
			this.DoLayout(uielement);
			return null;
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x00154EA9 File Offset: 0x001534A9
		internal bool Enter()
		{
			if (this._reentrancyFlag)
			{
				return false;
			}
			this._reentrancyFlag = true;
			return true;
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x00154EBD File Offset: 0x001534BD
		internal void Exit()
		{
			this._reentrancyFlag = false;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x00154EC8 File Offset: 0x001534C8
		private static object CoerceOpacity(DependencyObject d, object value)
		{
			if ((double)value != (double)Brush.OpacityProperty.GetDefaultValue(typeof(BitmapCacheBrush)))
			{
				throw new InvalidOperationException(SR.Get("BitmapCacheBrush_OpacityChanged"));
			}
			return 1.0;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x00154F14 File Offset: 0x00153514
		private static object CoerceTransform(DependencyObject d, object value)
		{
			if ((Transform)value != (Transform)Brush.TransformProperty.GetDefaultValue(typeof(BitmapCacheBrush)))
			{
				throw new InvalidOperationException(SR.Get("BitmapCacheBrush_TransformChanged"));
			}
			return null;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x00154F48 File Offset: 0x00153548
		private static object CoerceRelativeTransform(DependencyObject d, object value)
		{
			if ((Transform)value != (Transform)Brush.RelativeTransformProperty.GetDefaultValue(typeof(BitmapCacheBrush)))
			{
				throw new InvalidOperationException(SR.Get("BitmapCacheBrush_RelativeTransformChanged"));
			}
			return null;
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x00154F7C File Offset: 0x0015357C
		private static void StaticInitialize(Type typeofThis)
		{
			Brush.OpacityProperty.OverrideMetadata(typeofThis, new IndependentlyAnimatedPropertyMetadata(1.0, null, new CoerceValueCallback(BitmapCacheBrush.CoerceOpacity)));
			Brush.TransformProperty.OverrideMetadata(typeofThis, new UIPropertyMetadata(null, null, new CoerceValueCallback(BitmapCacheBrush.CoerceTransform)));
			Brush.RelativeTransformProperty.OverrideMetadata(typeofThis, new UIPropertyMetadata(null, null, new CoerceValueCallback(BitmapCacheBrush.CoerceRelativeTransform)));
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x00154FF0 File Offset: 0x001535F0
		public new BitmapCacheBrush Clone()
		{
			return (BitmapCacheBrush)base.Clone();
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x00154FFD File Offset: 0x001535FD
		public new BitmapCacheBrush CloneCurrentValue()
		{
			return (BitmapCacheBrush)base.CloneCurrentValue();
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x0015500A File Offset: 0x0015360A
		private static void TargetPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCacheBrush)d).PropertyChanged(BitmapCacheBrush.TargetProperty);
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x0015501C File Offset: 0x0015361C
		private static void BitmapCachePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			BitmapCacheBrush bitmapCacheBrush = (BitmapCacheBrush)d;
			BitmapCache resource = (BitmapCache)e.OldValue;
			BitmapCache resource2 = (BitmapCache)e.NewValue;
			if (bitmapCacheBrush.Dispatcher != null)
			{
				DUCE.IResource resource3 = bitmapCacheBrush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						bitmapCacheBrush.ReleaseResource(resource, channel);
						bitmapCacheBrush.AddRefResource(resource2, channel);
					}
				}
			}
			bitmapCacheBrush.PropertyChanged(BitmapCacheBrush.BitmapCacheProperty);
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x001550D8 File Offset: 0x001536D8
		private static void AutoLayoutContentPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCacheBrush)d).PropertyChanged(BitmapCacheBrush.AutoLayoutContentProperty);
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x001550EC File Offset: 0x001536EC
		private static void InternalTargetPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			BitmapCacheBrush bitmapCacheBrush = (BitmapCacheBrush)d;
			Visual visual = (Visual)e.OldValue;
			if (bitmapCacheBrush._pendingLayout)
			{
				((UIElement)visual).LayoutUpdated -= bitmapCacheBrush.OnLayoutUpdated;
				bitmapCacheBrush._DispatcherLayoutResult.Abort();
				bitmapCacheBrush._pendingLayout = false;
			}
			Visual visual2 = (Visual)e.NewValue;
			if (bitmapCacheBrush.Dispatcher != null)
			{
				DUCE.IResource resource = bitmapCacheBrush;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						bitmapCacheBrush.ReleaseResource(visual, channel);
						bitmapCacheBrush.AddRefResource(visual2, channel);
					}
				}
			}
			bitmapCacheBrush.PropertyChanged(BitmapCacheBrush.InternalTargetProperty);
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x001551C0 File Offset: 0x001537C0
		private static void AutoWrapTargetPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BitmapCacheBrush)d).PropertyChanged(BitmapCacheBrush.AutoWrapTargetProperty);
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003C1C RID: 15388 RVA: 0x001551D2 File Offset: 0x001537D2
		// (set) Token: 0x06003C1D RID: 15389 RVA: 0x001551E4 File Offset: 0x001537E4
		public Visual Target
		{
			get
			{
				return (Visual)base.GetValue(BitmapCacheBrush.TargetProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCacheBrush.TargetProperty, value);
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06003C1E RID: 15390 RVA: 0x001551F2 File Offset: 0x001537F2
		// (set) Token: 0x06003C1F RID: 15391 RVA: 0x00155204 File Offset: 0x00153804
		public BitmapCache BitmapCache
		{
			get
			{
				return (BitmapCache)base.GetValue(BitmapCacheBrush.BitmapCacheProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCacheBrush.BitmapCacheProperty, value);
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003C20 RID: 15392 RVA: 0x00155212 File Offset: 0x00153812
		// (set) Token: 0x06003C21 RID: 15393 RVA: 0x00155224 File Offset: 0x00153824
		public bool AutoLayoutContent
		{
			get
			{
				return (bool)base.GetValue(BitmapCacheBrush.AutoLayoutContentProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCacheBrush.AutoLayoutContentProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06003C22 RID: 15394 RVA: 0x00155237 File Offset: 0x00153837
		// (set) Token: 0x06003C23 RID: 15395 RVA: 0x00155249 File Offset: 0x00153849
		internal Visual InternalTarget
		{
			get
			{
				return (Visual)base.GetValue(BitmapCacheBrush.InternalTargetProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCacheBrush.InternalTargetProperty, value);
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x00155257 File Offset: 0x00153857
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x00155269 File Offset: 0x00153869
		internal bool AutoWrapTarget
		{
			get
			{
				return (bool)base.GetValue(BitmapCacheBrush.AutoWrapTargetProperty);
			}
			set
			{
				base.SetValueInternal(BitmapCacheBrush.AutoWrapTargetProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x0015527C File Offset: 0x0015387C
		protected override Freezable CreateInstanceCore()
		{
			return new BitmapCacheBrush();
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x00155284 File Offset: 0x00153884
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				BitmapCache bitmapCache = this.BitmapCache;
				Visual internalTarget = this.InternalTarget;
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
				DUCE.ResourceHandle hBitmapCache = (bitmapCache != null) ? ((DUCE.IResource)bitmapCache).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hInternalTarget = (internalTarget != null) ? ((DUCE.IResource)internalTarget).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.MILCMD_BITMAPCACHEBRUSH milcmd_BITMAPCACHEBRUSH;
				milcmd_BITMAPCACHEBRUSH.Type = MILCMD.MilCmdBitmapCacheBrush;
				milcmd_BITMAPCACHEBRUSH.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_BITMAPCACHEBRUSH.Opacity = base.Opacity;
				}
				milcmd_BITMAPCACHEBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_BITMAPCACHEBRUSH.hTransform = hTransform;
				milcmd_BITMAPCACHEBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_BITMAPCACHEBRUSH.hBitmapCache = hBitmapCache;
				milcmd_BITMAPCACHEBRUSH.hInternalTarget = hInternalTarget;
				channel.SendCommand((byte*)(&milcmd_BITMAPCACHEBRUSH), sizeof(DUCE.MILCMD_BITMAPCACHEBRUSH));
			}
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x001553A8 File Offset: 0x001539A8
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_BITMAPCACHEBRUSH))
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
				BitmapCache bitmapCache = this.BitmapCache;
				if (bitmapCache != null)
				{
					((DUCE.IResource)bitmapCache).AddRefOnChannel(channel);
				}
				Visual internalTarget = this.InternalTarget;
				if (internalTarget != null)
				{
					internalTarget.AddRefOnChannelForCyclicBrush(this, channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x0015542C File Offset: 0x00153A2C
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
				BitmapCache bitmapCache = this.BitmapCache;
				if (bitmapCache != null)
				{
					((DUCE.IResource)bitmapCache).ReleaseOnChannel(channel);
				}
				Visual internalTarget = this.InternalTarget;
				if (internalTarget != null)
				{
					internalTarget.ReleaseOnChannelForCyclicBrush(this, channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x00155493 File Offset: 0x00153A93
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x001554A1 File Offset: 0x00153AA1
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x001554AE File Offset: 0x00153AAE
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06003C2D RID: 15405 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x001554BC File Offset: 0x00153ABC
		static BitmapCacheBrush()
		{
			Type typeFromHandle = typeof(BitmapCacheBrush);
			BitmapCacheBrush.StaticInitialize(typeFromHandle);
			BitmapCacheBrush.TargetProperty = Animatable.RegisterProperty("Target", typeof(Visual), typeFromHandle, null, new PropertyChangedCallback(BitmapCacheBrush.TargetPropertyChanged), null, false, null);
			BitmapCacheBrush.BitmapCacheProperty = Animatable.RegisterProperty("BitmapCache", typeof(BitmapCache), typeFromHandle, null, new PropertyChangedCallback(BitmapCacheBrush.BitmapCachePropertyChanged), null, false, null);
			BitmapCacheBrush.AutoLayoutContentProperty = Animatable.RegisterProperty("AutoLayoutContent", typeof(bool), typeFromHandle, true, new PropertyChangedCallback(BitmapCacheBrush.AutoLayoutContentPropertyChanged), null, false, null);
			BitmapCacheBrush.InternalTargetProperty = Animatable.RegisterProperty("InternalTarget", typeof(Visual), typeFromHandle, null, new PropertyChangedCallback(BitmapCacheBrush.InternalTargetPropertyChanged), null, false, null);
			BitmapCacheBrush.AutoWrapTargetProperty = Animatable.RegisterProperty("AutoWrapTarget", typeof(bool), typeFromHandle, false, new PropertyChangedCallback(BitmapCacheBrush.AutoWrapTargetPropertyChanged), null, false, null);
		}

		// Token: 0x040026E0 RID: 9952
		private ContainerVisual _dummyVisual;

		// Token: 0x040026E1 RID: 9953
		private DispatcherOperation _DispatcherLayoutResult;

		// Token: 0x040026E2 RID: 9954
		private bool _pendingLayout;

		// Token: 0x040026E3 RID: 9955
		private bool _reentrancyFlag;

		// Token: 0x040026E4 RID: 9956
		private bool _isAsyncRenderRegistered;

		// Token: 0x040026E5 RID: 9957
		public static readonly DependencyProperty TargetProperty;

		// Token: 0x040026E6 RID: 9958
		public static readonly DependencyProperty BitmapCacheProperty;

		// Token: 0x040026E7 RID: 9959
		public static readonly DependencyProperty AutoLayoutContentProperty;

		// Token: 0x040026E8 RID: 9960
		internal static readonly DependencyProperty InternalTargetProperty;

		// Token: 0x040026E9 RID: 9961
		internal static readonly DependencyProperty AutoWrapTargetProperty;

		// Token: 0x040026EA RID: 9962
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040026EB RID: 9963
		internal const bool c_AutoLayoutContent = true;

		// Token: 0x040026EC RID: 9964
		internal const bool c_AutoWrapTarget = false;
	}
}
