using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using System.Windows.Media.Effects;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000415 RID: 1045
	[ContentProperty("Children")]
	public sealed class DrawingGroup : Drawing
	{
		// Token: 0x06002C22 RID: 11298 RVA: 0x0011D3FC File Offset: 0x0011B9FC
		public DrawingContext Open()
		{
			this.VerifyOpen();
			this._openedForAppend = false;
			return new DrawingGroupDrawingContext(this);
		}

		// Token: 0x06002C23 RID: 11299 RVA: 0x0011D411 File Offset: 0x0011BA11
		public DrawingContext Append()
		{
			this.VerifyOpen();
			this._openedForAppend = true;
			return new DrawingGroupDrawingContext(this);
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x0011D428 File Offset: 0x0011BA28
		internal void Close(DrawingCollection rootDrawingGroupChildren)
		{
			base.WritePreamble();
			if (!this._openedForAppend)
			{
				this.Children = rootDrawingGroupChildren;
			}
			else
			{
				DrawingCollection children = this.Children;
				if (children == null)
				{
					throw new InvalidOperationException(SR.Get("DrawingGroup_CannotAppendToNullCollection"));
				}
				if (children.IsFrozen)
				{
					throw new InvalidOperationException(SR.Get("DrawingGroup_CannotAppendToFrozenCollection"));
				}
				children.TransactionalAppend(rootDrawingGroupChildren);
			}
			this._open = false;
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x0011D48C File Offset: 0x0011BA8C
		internal override void WalkCurrentValue(DrawingContextWalker ctx)
		{
			int num = 0;
			if (!base.IsBaseValueDefault(DrawingGroup.TransformProperty) || AnimationStorage.GetStorage(this, DrawingGroup.TransformProperty) != null)
			{
				ctx.PushTransform(this.Transform);
				num++;
			}
			if (!base.IsBaseValueDefault(DrawingGroup.ClipGeometryProperty) || AnimationStorage.GetStorage(this, DrawingGroup.ClipGeometryProperty) != null)
			{
				ctx.PushClip(this.ClipGeometry);
				num++;
			}
			if (!base.IsBaseValueDefault(DrawingGroup.OpacityProperty) || AnimationStorage.GetStorage(this, DrawingGroup.OpacityProperty) != null)
			{
				ctx.PushOpacity(this.Opacity);
				num++;
			}
			if (this.OpacityMask != null)
			{
				ctx.PushOpacityMask(this.OpacityMask);
				num++;
			}
			if (this.BitmapEffect != null)
			{
				ctx.PushEffect(this.BitmapEffect, this.BitmapEffectInput);
				num++;
			}
			DrawingCollection children = this.Children;
			if (children != null)
			{
				for (int i = 0; i < children.Count; i++)
				{
					Drawing drawing = children.Internal_GetItem(i);
					if (drawing != null)
					{
						drawing.WalkCurrentValue(ctx);
						if (ctx.ShouldStopWalking)
						{
							break;
						}
					}
				}
			}
			for (int j = 0; j < num; j++)
			{
				ctx.Pop();
			}
		}

		// Token: 0x06002C26 RID: 11302 RVA: 0x0011D59A File Offset: 0x0011BB9A
		private void VerifyOpen()
		{
			base.WritePreamble();
			if (this._open)
			{
				throw new InvalidOperationException(SR.Get("DrawingGroup_AlreadyOpen"));
			}
			this._open = true;
		}

		// Token: 0x06002C27 RID: 11303 RVA: 0x0011D5C1 File Offset: 0x0011BBC1
		public new DrawingGroup Clone()
		{
			return (DrawingGroup)base.Clone();
		}

		// Token: 0x06002C28 RID: 11304 RVA: 0x0011D5CE File Offset: 0x0011BBCE
		public new DrawingGroup CloneCurrentValue()
		{
			return (DrawingGroup)base.CloneCurrentValue();
		}

		// Token: 0x06002C29 RID: 11305 RVA: 0x0011D5DC File Offset: 0x0011BBDC
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingGroup drawingGroup = (DrawingGroup)d;
			DrawingCollection drawingCollection = null;
			DrawingCollection drawingCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				drawingCollection = (DrawingCollection)e.OldValue;
				if (drawingCollection != null && !drawingCollection.IsFrozen)
				{
					drawingCollection.ItemRemoved -= drawingGroup.ChildrenItemRemoved;
					drawingCollection.ItemInserted -= drawingGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				drawingCollection2 = (DrawingCollection)e.NewValue;
				if (drawingCollection2 != null && !drawingCollection2.IsFrozen)
				{
					drawingCollection2.ItemInserted += drawingGroup.ChildrenItemInserted;
					drawingCollection2.ItemRemoved += drawingGroup.ChildrenItemRemoved;
				}
			}
			if (drawingCollection != drawingCollection2 && drawingGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = drawingGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (drawingCollection2 != null)
						{
							int count = drawingCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)drawingCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (drawingCollection != null)
						{
							int count2 = drawingCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)drawingCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			drawingGroup.PropertyChanged(DrawingGroup.ChildrenProperty);
		}

		// Token: 0x06002C2A RID: 11306 RVA: 0x0011D770 File Offset: 0x0011BD70
		private static void ClipGeometryPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingGroup drawingGroup = (DrawingGroup)d;
			Geometry resource = (Geometry)e.OldValue;
			Geometry resource2 = (Geometry)e.NewValue;
			if (drawingGroup.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingGroup;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingGroup.ReleaseResource(resource, channel);
						drawingGroup.AddRefResource(resource2, channel);
					}
				}
			}
			drawingGroup.PropertyChanged(DrawingGroup.ClipGeometryProperty);
		}

		// Token: 0x06002C2B RID: 11307 RVA: 0x0011D82C File Offset: 0x0011BE2C
		private static void OpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(DrawingGroup.OpacityProperty);
		}

		// Token: 0x06002C2C RID: 11308 RVA: 0x0011D840 File Offset: 0x0011BE40
		private static void OpacityMaskPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingGroup drawingGroup = (DrawingGroup)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (drawingGroup.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingGroup;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingGroup.ReleaseResource(resource, channel);
						drawingGroup.AddRefResource(resource2, channel);
					}
				}
			}
			drawingGroup.PropertyChanged(DrawingGroup.OpacityMaskProperty);
		}

		// Token: 0x06002C2D RID: 11309 RVA: 0x0011D8FC File Offset: 0x0011BEFC
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingGroup drawingGroup = (DrawingGroup)d;
			Transform resource = (Transform)e.OldValue;
			Transform resource2 = (Transform)e.NewValue;
			if (drawingGroup.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingGroup;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingGroup.ReleaseResource(resource, channel);
						drawingGroup.AddRefResource(resource2, channel);
					}
				}
			}
			drawingGroup.PropertyChanged(DrawingGroup.TransformProperty);
		}

		// Token: 0x06002C2E RID: 11310 RVA: 0x0011D9B8 File Offset: 0x0011BFB8
		private static void GuidelineSetPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			DrawingGroup drawingGroup = (DrawingGroup)d;
			GuidelineSet resource = (GuidelineSet)e.OldValue;
			GuidelineSet resource2 = (GuidelineSet)e.NewValue;
			if (drawingGroup.Dispatcher != null)
			{
				DUCE.IResource resource3 = drawingGroup;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						drawingGroup.ReleaseResource(resource, channel);
						drawingGroup.AddRefResource(resource2, channel);
					}
				}
			}
			drawingGroup.PropertyChanged(DrawingGroup.GuidelineSetProperty);
		}

		// Token: 0x06002C2F RID: 11311 RVA: 0x0011DA74 File Offset: 0x0011C074
		private static void EdgeModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(RenderOptions.EdgeModeProperty);
		}

		// Token: 0x06002C30 RID: 11312 RVA: 0x0011DA86 File Offset: 0x0011C086
		private static void BitmapEffectPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(DrawingGroup.BitmapEffectProperty);
		}

		// Token: 0x06002C31 RID: 11313 RVA: 0x0011DA98 File Offset: 0x0011C098
		private static void BitmapEffectInputPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(DrawingGroup.BitmapEffectInputProperty);
		}

		// Token: 0x06002C32 RID: 11314 RVA: 0x0011DAAA File Offset: 0x0011C0AA
		private static void BitmapScalingModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(RenderOptions.BitmapScalingModeProperty);
		}

		// Token: 0x06002C33 RID: 11315 RVA: 0x0011DABC File Offset: 0x0011C0BC
		private static void ClearTypeHintPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DrawingGroup)d).PropertyChanged(RenderOptions.ClearTypeHintProperty);
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x0011DACE File Offset: 0x0011C0CE
		// (set) Token: 0x06002C35 RID: 11317 RVA: 0x0011DAE0 File Offset: 0x0011C0E0
		public DrawingCollection Children
		{
			get
			{
				return (DrawingCollection)base.GetValue(DrawingGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x0011DAEE File Offset: 0x0011C0EE
		// (set) Token: 0x06002C37 RID: 11319 RVA: 0x0011DB00 File Offset: 0x0011C100
		public Geometry ClipGeometry
		{
			get
			{
				return (Geometry)base.GetValue(DrawingGroup.ClipGeometryProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.ClipGeometryProperty, value);
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x0011DB0E File Offset: 0x0011C10E
		// (set) Token: 0x06002C39 RID: 11321 RVA: 0x0011DB20 File Offset: 0x0011C120
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(DrawingGroup.OpacityProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.OpacityProperty, value);
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x0011DB33 File Offset: 0x0011C133
		// (set) Token: 0x06002C3B RID: 11323 RVA: 0x0011DB45 File Offset: 0x0011C145
		public Brush OpacityMask
		{
			get
			{
				return (Brush)base.GetValue(DrawingGroup.OpacityMaskProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.OpacityMaskProperty, value);
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x0011DB53 File Offset: 0x0011C153
		// (set) Token: 0x06002C3D RID: 11325 RVA: 0x0011DB65 File Offset: 0x0011C165
		public Transform Transform
		{
			get
			{
				return (Transform)base.GetValue(DrawingGroup.TransformProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.TransformProperty, value);
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x0011DB73 File Offset: 0x0011C173
		// (set) Token: 0x06002C3F RID: 11327 RVA: 0x0011DB85 File Offset: 0x0011C185
		public GuidelineSet GuidelineSet
		{
			get
			{
				return (GuidelineSet)base.GetValue(DrawingGroup.GuidelineSetProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.GuidelineSetProperty, value);
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002C40 RID: 11328 RVA: 0x0011DB93 File Offset: 0x0011C193
		// (set) Token: 0x06002C41 RID: 11329 RVA: 0x0011DBA5 File Offset: 0x0011C1A5
		public BitmapEffect BitmapEffect
		{
			get
			{
				return (BitmapEffect)base.GetValue(DrawingGroup.BitmapEffectProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.BitmapEffectProperty, value);
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x0011DBB3 File Offset: 0x0011C1B3
		// (set) Token: 0x06002C43 RID: 11331 RVA: 0x0011DBC5 File Offset: 0x0011C1C5
		public BitmapEffectInput BitmapEffectInput
		{
			get
			{
				return (BitmapEffectInput)base.GetValue(DrawingGroup.BitmapEffectInputProperty);
			}
			set
			{
				base.SetValueInternal(DrawingGroup.BitmapEffectInputProperty, value);
			}
		}

		// Token: 0x06002C44 RID: 11332 RVA: 0x0011DBD3 File Offset: 0x0011C1D3
		protected override Freezable CreateInstanceCore()
		{
			return new DrawingGroup();
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x0011DBDC File Offset: 0x0011C1DC
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DrawingCollection children = this.Children;
				Geometry clipGeometry = this.ClipGeometry;
				Brush opacityMask = this.OpacityMask;
				Transform transform = this.Transform;
				GuidelineSet guidelineSet = this.GuidelineSet;
				DUCE.ResourceHandle hClipGeometry = (clipGeometry != null) ? ((DUCE.IResource)clipGeometry).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hOpacityMask = (opacityMask != null) ? ((DUCE.IResource)opacityMask).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hGuidelineSet = (guidelineSet != null) ? ((DUCE.IResource)guidelineSet).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(DrawingGroup.OpacityProperty, channel);
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_DRAWINGGROUP milcmd_DRAWINGGROUP;
				milcmd_DRAWINGGROUP.Type = MILCMD.MilCmdDrawingGroup;
				milcmd_DRAWINGGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_DRAWINGGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				milcmd_DRAWINGGROUP.hClipGeometry = hClipGeometry;
				if (animationResourceHandle.IsNull)
				{
					milcmd_DRAWINGGROUP.Opacity = this.Opacity;
				}
				milcmd_DRAWINGGROUP.hOpacityAnimations = animationResourceHandle;
				milcmd_DRAWINGGROUP.hOpacityMask = hOpacityMask;
				milcmd_DRAWINGGROUP.hTransform = hTransform;
				milcmd_DRAWINGGROUP.hGuidelineSet = hGuidelineSet;
				milcmd_DRAWINGGROUP.EdgeMode = (EdgeMode)base.GetValue(RenderOptions.EdgeModeProperty);
				milcmd_DRAWINGGROUP.bitmapScalingMode = (BitmapScalingMode)base.GetValue(RenderOptions.BitmapScalingModeProperty);
				milcmd_DRAWINGGROUP.ClearTypeHint = (ClearTypeHint)base.GetValue(RenderOptions.ClearTypeHintProperty);
				channel.BeginCommand((byte*)(&milcmd_DRAWINGGROUP), sizeof(DUCE.MILCMD_DRAWINGGROUP), (int)milcmd_DRAWINGGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x0011DDA0 File Offset: 0x0011C3A0
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DRAWINGGROUP))
			{
				Geometry clipGeometry = this.ClipGeometry;
				if (clipGeometry != null)
				{
					((DUCE.IResource)clipGeometry).AddRefOnChannel(channel);
				}
				Brush opacityMask = this.OpacityMask;
				if (opacityMask != null)
				{
					((DUCE.IResource)opacityMask).AddRefOnChannel(channel);
				}
				Transform transform = this.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				GuidelineSet guidelineSet = this.GuidelineSet;
				if (guidelineSet != null)
				{
					((DUCE.IResource)guidelineSet).AddRefOnChannel(channel);
				}
				DrawingCollection children = this.Children;
				if (children != null)
				{
					int count = children.Count;
					for (int i = 0; i < count; i++)
					{
						((DUCE.IResource)children.Internal_GetItem(i)).AddRefOnChannel(channel);
					}
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x0011DE5C File Offset: 0x0011C45C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Geometry clipGeometry = this.ClipGeometry;
				if (clipGeometry != null)
				{
					((DUCE.IResource)clipGeometry).ReleaseOnChannel(channel);
				}
				Brush opacityMask = this.OpacityMask;
				if (opacityMask != null)
				{
					((DUCE.IResource)opacityMask).ReleaseOnChannel(channel);
				}
				Transform transform = this.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				GuidelineSet guidelineSet = this.GuidelineSet;
				if (guidelineSet != null)
				{
					((DUCE.IResource)guidelineSet).ReleaseOnChannel(channel);
				}
				DrawingCollection children = this.Children;
				if (children != null)
				{
					int count = children.Count;
					for (int i = 0; i < count; i++)
					{
						((DUCE.IResource)children.Internal_GetItem(i)).ReleaseOnChannel(channel);
					}
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x0011DEFA File Offset: 0x0011C4FA
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x0011DF08 File Offset: 0x0011C508
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06002C4A RID: 11338 RVA: 0x0011DF15 File Offset: 0x0011C515
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06002C4B RID: 11339 RVA: 0x00118EDC File Offset: 0x001174DC
		private void ChildrenItemInserted(object sender, object item)
		{
			if (base.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = ((DUCE.IResource)this).GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = ((DUCE.IResource)this).GetChannel(i);
						DUCE.IResource resource = item as DUCE.IResource;
						if (resource != null)
						{
							resource.AddRefOnChannel(channel);
						}
						this.UpdateResource(channel, true);
					}
				}
			}
		}

		// Token: 0x06002C4C RID: 11340 RVA: 0x00118F54 File Offset: 0x00117554
		private void ChildrenItemRemoved(object sender, object item)
		{
			if (base.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = ((DUCE.IResource)this).GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = ((DUCE.IResource)this).GetChannel(i);
						this.UpdateResource(channel, true);
						DUCE.IResource resource = item as DUCE.IResource;
						if (resource != null)
						{
							resource.ReleaseOnChannel(channel);
						}
					}
				}
			}
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x0011DF24 File Offset: 0x0011C524
		static DrawingGroup()
		{
			RenderOptions.EdgeModeProperty.OverrideMetadata(typeof(DrawingGroup), new UIPropertyMetadata(EdgeMode.Unspecified, new PropertyChangedCallback(DrawingGroup.EdgeModePropertyChanged)));
			RenderOptions.BitmapScalingModeProperty.OverrideMetadata(typeof(DrawingGroup), new UIPropertyMetadata(BitmapScalingMode.Unspecified, new PropertyChangedCallback(DrawingGroup.BitmapScalingModePropertyChanged)));
			RenderOptions.ClearTypeHintProperty.OverrideMetadata(typeof(DrawingGroup), new UIPropertyMetadata(ClearTypeHint.Auto, new PropertyChangedCallback(DrawingGroup.ClearTypeHintPropertyChanged)));
			Type typeFromHandle = typeof(DrawingGroup);
			DrawingGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(DrawingCollection), typeFromHandle, new FreezableDefaultValueFactory(DrawingCollection.Empty), new PropertyChangedCallback(DrawingGroup.ChildrenPropertyChanged), null, false, null);
			DrawingGroup.ClipGeometryProperty = Animatable.RegisterProperty("ClipGeometry", typeof(Geometry), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.ClipGeometryPropertyChanged), null, false, null);
			DrawingGroup.OpacityProperty = Animatable.RegisterProperty("Opacity", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(DrawingGroup.OpacityPropertyChanged), null, true, null);
			DrawingGroup.OpacityMaskProperty = Animatable.RegisterProperty("OpacityMask", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.OpacityMaskPropertyChanged), null, false, null);
			DrawingGroup.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.TransformPropertyChanged), null, false, null);
			DrawingGroup.GuidelineSetProperty = Animatable.RegisterProperty("GuidelineSet", typeof(GuidelineSet), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.GuidelineSetPropertyChanged), null, false, null);
			DrawingGroup.BitmapEffectProperty = Animatable.RegisterProperty("BitmapEffect", typeof(BitmapEffect), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.BitmapEffectPropertyChanged), null, false, null);
			DrawingGroup.BitmapEffectInputProperty = Animatable.RegisterProperty("BitmapEffectInput", typeof(BitmapEffectInput), typeFromHandle, null, new PropertyChangedCallback(DrawingGroup.BitmapEffectInputPropertyChanged), null, false, null);
		}

		// Token: 0x04001E08 RID: 7688
		private bool _openedForAppend;

		// Token: 0x04001E09 RID: 7689
		private bool _open;

		// Token: 0x04001E0A RID: 7690
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04001E0B RID: 7691
		public static readonly DependencyProperty ClipGeometryProperty;

		// Token: 0x04001E0C RID: 7692
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x04001E0D RID: 7693
		public static readonly DependencyProperty OpacityMaskProperty;

		// Token: 0x04001E0E RID: 7694
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04001E0F RID: 7695
		public static readonly DependencyProperty GuidelineSetProperty;

		// Token: 0x04001E10 RID: 7696
		public static readonly DependencyProperty BitmapEffectProperty;

		// Token: 0x04001E11 RID: 7697
		public static readonly DependencyProperty BitmapEffectInputProperty;

		// Token: 0x04001E12 RID: 7698
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001E13 RID: 7699
		internal static DrawingCollection s_Children = DrawingCollection.Empty;

		// Token: 0x04001E14 RID: 7700
		internal const double c_Opacity = 1.0;

		// Token: 0x04001E15 RID: 7701
		internal const EdgeMode c_EdgeMode = EdgeMode.Unspecified;

		// Token: 0x04001E16 RID: 7702
		internal const BitmapScalingMode c_BitmapScalingMode = BitmapScalingMode.Unspecified;

		// Token: 0x04001E17 RID: 7703
		internal const ClearTypeHint c_ClearTypeHint = ClearTypeHint.Auto;
	}
}
