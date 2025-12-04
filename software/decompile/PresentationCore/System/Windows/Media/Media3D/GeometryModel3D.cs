using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200070B RID: 1803
	public sealed class GeometryModel3D : Model3D
	{
		// Token: 0x060045BA RID: 17850 RVA: 0x0016EF1C File Offset: 0x0016D51C
		public GeometryModel3D()
		{
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x00170A54 File Offset: 0x0016F054
		public GeometryModel3D(Geometry3D geometry, Material material)
		{
			this.Geometry = geometry;
			this.Material = material;
		}

		// Token: 0x060045BC RID: 17852 RVA: 0x00170A6C File Offset: 0x0016F06C
		internal override Rect3D CalculateSubgraphBoundsInnerSpace()
		{
			Geometry3D geometry = this.Geometry;
			if (geometry == null)
			{
				return Rect3D.Empty;
			}
			return geometry.Bounds;
		}

		// Token: 0x060045BD RID: 17853 RVA: 0x00170A90 File Offset: 0x0016F090
		internal override void RayHitTestCore(RayHitTestParameters rayParams)
		{
			Geometry3D geometry = this.Geometry;
			if (geometry != null)
			{
				rayParams.CurrentModel = this;
				FaceType faceType = FaceType.None;
				if (this.Material != null)
				{
					faceType |= FaceType.Front;
				}
				if (this.BackMaterial != null)
				{
					faceType |= FaceType.Back;
				}
				if (faceType != FaceType.None)
				{
					geometry.RayHitTest(rayParams, faceType);
				}
			}
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x00087B63 File Offset: 0x00086163
		internal void MaterialPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
		}

		// Token: 0x060045BF RID: 17855 RVA: 0x00170AD3 File Offset: 0x0016F0D3
		internal void BackMaterialPropertyChangedHook(DependencyPropertyChangedEventArgs e)
		{
			this.MaterialPropertyChangedHook(e);
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x00170ADC File Offset: 0x0016F0DC
		public new GeometryModel3D Clone()
		{
			return (GeometryModel3D)base.Clone();
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x00170AE9 File Offset: 0x0016F0E9
		public new GeometryModel3D CloneCurrentValue()
		{
			return (GeometryModel3D)base.CloneCurrentValue();
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x00170AF8 File Offset: 0x0016F0F8
		private static void GeometryPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GeometryModel3D geometryModel3D = (GeometryModel3D)d;
			Geometry3D resource = (Geometry3D)e.OldValue;
			Geometry3D resource2 = (Geometry3D)e.NewValue;
			if (geometryModel3D.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryModel3D;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryModel3D.ReleaseResource(resource, channel);
						geometryModel3D.AddRefResource(resource2, channel);
					}
				}
			}
			geometryModel3D.PropertyChanged(GeometryModel3D.GeometryProperty);
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x00170BB4 File Offset: 0x0016F1B4
		private static void MaterialPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			GeometryModel3D geometryModel3D = (GeometryModel3D)d;
			geometryModel3D.MaterialPropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Material resource = (Material)e.OldValue;
			Material resource2 = (Material)e.NewValue;
			if (geometryModel3D.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryModel3D;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryModel3D.ReleaseResource(resource, channel);
						geometryModel3D.AddRefResource(resource2, channel);
					}
				}
			}
			geometryModel3D.PropertyChanged(GeometryModel3D.MaterialProperty);
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x00170C74 File Offset: 0x0016F274
		private static void BackMaterialPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			GeometryModel3D geometryModel3D = (GeometryModel3D)d;
			geometryModel3D.BackMaterialPropertyChangedHook(e);
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Material resource = (Material)e.OldValue;
			Material resource2 = (Material)e.NewValue;
			if (geometryModel3D.Dispatcher != null)
			{
				DUCE.IResource resource3 = geometryModel3D;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						geometryModel3D.ReleaseResource(resource, channel);
						geometryModel3D.AddRefResource(resource2, channel);
					}
				}
			}
			geometryModel3D.PropertyChanged(GeometryModel3D.BackMaterialProperty);
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x060045C5 RID: 17861 RVA: 0x00170D34 File Offset: 0x0016F334
		// (set) Token: 0x060045C6 RID: 17862 RVA: 0x00170D46 File Offset: 0x0016F346
		public Geometry3D Geometry
		{
			get
			{
				return (Geometry3D)base.GetValue(GeometryModel3D.GeometryProperty);
			}
			set
			{
				base.SetValueInternal(GeometryModel3D.GeometryProperty, value);
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060045C7 RID: 17863 RVA: 0x00170D54 File Offset: 0x0016F354
		// (set) Token: 0x060045C8 RID: 17864 RVA: 0x00170D66 File Offset: 0x0016F366
		public Material Material
		{
			get
			{
				return (Material)base.GetValue(GeometryModel3D.MaterialProperty);
			}
			set
			{
				base.SetValueInternal(GeometryModel3D.MaterialProperty, value);
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060045C9 RID: 17865 RVA: 0x00170D74 File Offset: 0x0016F374
		// (set) Token: 0x060045CA RID: 17866 RVA: 0x00170D86 File Offset: 0x0016F386
		public Material BackMaterial
		{
			get
			{
				return (Material)base.GetValue(GeometryModel3D.BackMaterialProperty);
			}
			set
			{
				base.SetValueInternal(GeometryModel3D.BackMaterialProperty, value);
			}
		}

		// Token: 0x060045CB RID: 17867 RVA: 0x00170D94 File Offset: 0x0016F394
		protected override Freezable CreateInstanceCore()
		{
			return new GeometryModel3D();
		}

		// Token: 0x060045CC RID: 17868 RVA: 0x00170D9C File Offset: 0x0016F39C
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform3D transform = base.Transform;
				Geometry3D geometry = this.Geometry;
				Material material = this.Material;
				Material backMaterial = this.BackMaterial;
				DUCE.ResourceHandle htransform;
				if (transform == null || transform == Transform3D.Identity)
				{
					htransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					htransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hgeometry = (geometry != null) ? ((DUCE.IResource)geometry).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hmaterial = (material != null) ? ((DUCE.IResource)material).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hbackMaterial = (backMaterial != null) ? ((DUCE.IResource)backMaterial).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_GEOMETRYMODEL3D milcmd_GEOMETRYMODEL3D;
				milcmd_GEOMETRYMODEL3D.Type = MILCMD.MilCmdGeometryModel3D;
				milcmd_GEOMETRYMODEL3D.Handle = this._duceResource.GetHandle(channel);
				milcmd_GEOMETRYMODEL3D.htransform = htransform;
				milcmd_GEOMETRYMODEL3D.hgeometry = hgeometry;
				milcmd_GEOMETRYMODEL3D.hmaterial = hmaterial;
				milcmd_GEOMETRYMODEL3D.hbackMaterial = hbackMaterial;
				channel.SendCommand((byte*)(&milcmd_GEOMETRYMODEL3D), sizeof(DUCE.MILCMD_GEOMETRYMODEL3D));
			}
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x00170E88 File Offset: 0x0016F488
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GEOMETRYMODEL3D))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Geometry3D geometry = this.Geometry;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).AddRefOnChannel(channel);
				}
				Material material = this.Material;
				if (material != null)
				{
					((DUCE.IResource)material).AddRefOnChannel(channel);
				}
				Material backMaterial = this.BackMaterial;
				if (backMaterial != null)
				{
					((DUCE.IResource)backMaterial).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060045CE RID: 17870 RVA: 0x00170F0C File Offset: 0x0016F50C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Geometry3D geometry = this.Geometry;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).ReleaseOnChannel(channel);
				}
				Material material = this.Material;
				if (material != null)
				{
					((DUCE.IResource)material).ReleaseOnChannel(channel);
				}
				Material backMaterial = this.BackMaterial;
				if (backMaterial != null)
				{
					((DUCE.IResource)backMaterial).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060045CF RID: 17871 RVA: 0x00170F72 File Offset: 0x0016F572
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060045D0 RID: 17872 RVA: 0x00170F80 File Offset: 0x0016F580
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060045D1 RID: 17873 RVA: 0x00170F8D File Offset: 0x0016F58D
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060045D2 RID: 17874 RVA: 0x00170F9C File Offset: 0x0016F59C
		static GeometryModel3D()
		{
			Type typeFromHandle = typeof(GeometryModel3D);
			GeometryModel3D.GeometryProperty = Animatable.RegisterProperty("Geometry", typeof(Geometry3D), typeFromHandle, null, new PropertyChangedCallback(GeometryModel3D.GeometryPropertyChanged), null, false, null);
			GeometryModel3D.MaterialProperty = Animatable.RegisterProperty("Material", typeof(Material), typeFromHandle, null, new PropertyChangedCallback(GeometryModel3D.MaterialPropertyChanged), null, false, null);
			GeometryModel3D.BackMaterialProperty = Animatable.RegisterProperty("BackMaterial", typeof(Material), typeFromHandle, null, new PropertyChangedCallback(GeometryModel3D.BackMaterialPropertyChanged), null, false, null);
		}

		// Token: 0x04002BFB RID: 11259
		public static readonly DependencyProperty GeometryProperty;

		// Token: 0x04002BFC RID: 11260
		public static readonly DependencyProperty MaterialProperty;

		// Token: 0x04002BFD RID: 11261
		public static readonly DependencyProperty BackMaterialProperty;

		// Token: 0x04002BFE RID: 11262
		internal DUCE.MultiChannelResource _duceResource;
	}
}
