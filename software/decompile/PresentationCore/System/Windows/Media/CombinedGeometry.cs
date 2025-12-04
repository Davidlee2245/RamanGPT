using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000408 RID: 1032
	public sealed class CombinedGeometry : Geometry
	{
		// Token: 0x06002B8B RID: 11147 RVA: 0x000ABB6E File Offset: 0x000AA16E
		public CombinedGeometry()
		{
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x0011BB39 File Offset: 0x0011A139
		public CombinedGeometry(Geometry geometry1, Geometry geometry2)
		{
			this.Geometry1 = geometry1;
			this.Geometry2 = geometry2;
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x0011BB4F File Offset: 0x0011A14F
		public CombinedGeometry(GeometryCombineMode geometryCombineMode, Geometry geometry1, Geometry geometry2)
		{
			this.GeometryCombineMode = geometryCombineMode;
			this.Geometry1 = geometry1;
			this.Geometry2 = geometry2;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x0011BB6C File Offset: 0x0011A16C
		public CombinedGeometry(GeometryCombineMode geometryCombineMode, Geometry geometry1, Geometry geometry2, Transform transform)
		{
			this.GeometryCombineMode = geometryCombineMode;
			this.Geometry1 = geometry1;
			this.Geometry2 = geometry2;
			base.Transform = transform;
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002B8F RID: 11151 RVA: 0x0011BB91 File Offset: 0x0011A191
		public override Rect Bounds
		{
			get
			{
				base.ReadPreamble();
				return this.GetAsPathGeometry().Bounds;
			}
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x0011BBA4 File Offset: 0x0011A1A4
		internal override Rect GetBoundsInternal(Pen pen, Matrix matrix, double tolerance, ToleranceType type)
		{
			if (this.IsObviouslyEmpty())
			{
				return Rect.Empty;
			}
			return this.GetAsPathGeometry().GetBoundsInternal(pen, matrix, tolerance, type);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x0011BBC4 File Offset: 0x0011A1C4
		internal override bool ContainsInternal(Pen pen, Point hitPoint, double tolerance, ToleranceType type)
		{
			if (pen != null)
			{
				return base.ContainsInternal(pen, hitPoint, tolerance, type);
			}
			base.ReadPreamble();
			bool flag = false;
			bool flag2 = false;
			Transform transform = base.Transform;
			if (transform != null && !transform.IsIdentity)
			{
				Matrix value = transform.Value;
				if (!value.HasInverse)
				{
					return false;
				}
				value.Invert();
				hitPoint *= value;
			}
			Geometry geometry = this.Geometry1;
			Geometry geometry2 = this.Geometry2;
			if (geometry != null)
			{
				flag = geometry.ContainsInternal(pen, hitPoint, tolerance, type);
			}
			if (geometry2 != null)
			{
				flag2 = geometry2.ContainsInternal(pen, hitPoint, tolerance, type);
			}
			switch (this.GeometryCombineMode)
			{
			case GeometryCombineMode.Union:
				return flag || flag2;
			case GeometryCombineMode.Intersect:
				return flag && flag2;
			case GeometryCombineMode.Xor:
				return flag != flag2;
			case GeometryCombineMode.Exclude:
				return flag && !flag2;
			default:
				return false;
			}
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x0011BC90 File Offset: 0x0011A290
		public override double GetArea(double tolerance, ToleranceType type)
		{
			base.ReadPreamble();
			return this.GetAsPathGeometry().GetArea(tolerance, type);
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x0011BCA5 File Offset: 0x0011A2A5
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			return this.GetAsPathGeometry().GetTransformedFigureCollection(transform);
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x0011BCB3 File Offset: 0x0011A2B3
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			if (this.IsObviouslyEmpty())
			{
				return Geometry.GetEmptyPathGeometryData();
			}
			return this.GetAsPathGeometry().GetPathGeometryData();
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x0011BCD0 File Offset: 0x0011A2D0
		internal override PathGeometry GetAsPathGeometry()
		{
			Geometry geometry = this.Geometry1;
			Geometry geometry2 = this.Geometry2;
			Geometry geometry3 = (geometry == null) ? new PathGeometry() : geometry.GetAsPathGeometry();
			Geometry geometry4 = (geometry2 == null) ? new PathGeometry() : geometry2.GetAsPathGeometry();
			return Geometry.Combine(geometry3, geometry4, this.GeometryCombineMode, base.Transform);
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x0011BD1E File Offset: 0x0011A31E
		public override bool IsEmpty()
		{
			return this.GetAsPathGeometry().IsEmpty();
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x0011BD2C File Offset: 0x0011A32C
		internal override bool IsObviouslyEmpty()
		{
			Geometry geometry = this.Geometry1;
			Geometry geometry2 = this.Geometry2;
			bool flag = geometry == null || geometry.IsObviouslyEmpty();
			bool flag2 = geometry2 == null || geometry2.IsObviouslyEmpty();
			if (this.GeometryCombineMode == GeometryCombineMode.Intersect)
			{
				return flag || flag2;
			}
			if (this.GeometryCombineMode == GeometryCombineMode.Exclude)
			{
				return flag;
			}
			return flag && flag2;
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x0011BD7C File Offset: 0x0011A37C
		public override bool MayHaveCurves()
		{
			Geometry geometry = this.Geometry1;
			Geometry geometry2 = this.Geometry2;
			return (geometry != null && geometry.MayHaveCurves()) || (geometry2 != null && geometry2.MayHaveCurves());
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x0011BDAF File Offset: 0x0011A3AF
		public new CombinedGeometry Clone()
		{
			return (CombinedGeometry)base.Clone();
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x0011BDBC File Offset: 0x0011A3BC
		public new CombinedGeometry CloneCurrentValue()
		{
			return (CombinedGeometry)base.CloneCurrentValue();
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x0011BDC9 File Offset: 0x0011A3C9
		private static void GeometryCombineModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((CombinedGeometry)d).PropertyChanged(CombinedGeometry.GeometryCombineModeProperty);
		}

		// Token: 0x06002B9C RID: 11164 RVA: 0x0011BDDC File Offset: 0x0011A3DC
		private static void Geometry1PropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			CombinedGeometry combinedGeometry = (CombinedGeometry)d;
			Geometry resource = (Geometry)e.OldValue;
			Geometry resource2 = (Geometry)e.NewValue;
			if (combinedGeometry.Dispatcher != null)
			{
				DUCE.IResource resource3 = combinedGeometry;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						combinedGeometry.ReleaseResource(resource, channel);
						combinedGeometry.AddRefResource(resource2, channel);
					}
				}
			}
			combinedGeometry.PropertyChanged(CombinedGeometry.Geometry1Property);
		}

		// Token: 0x06002B9D RID: 11165 RVA: 0x0011BE98 File Offset: 0x0011A498
		private static void Geometry2PropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			CombinedGeometry combinedGeometry = (CombinedGeometry)d;
			Geometry resource = (Geometry)e.OldValue;
			Geometry resource2 = (Geometry)e.NewValue;
			if (combinedGeometry.Dispatcher != null)
			{
				DUCE.IResource resource3 = combinedGeometry;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						combinedGeometry.ReleaseResource(resource, channel);
						combinedGeometry.AddRefResource(resource2, channel);
					}
				}
			}
			combinedGeometry.PropertyChanged(CombinedGeometry.Geometry2Property);
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06002B9E RID: 11166 RVA: 0x0011BF54 File Offset: 0x0011A554
		// (set) Token: 0x06002B9F RID: 11167 RVA: 0x0011BF66 File Offset: 0x0011A566
		public GeometryCombineMode GeometryCombineMode
		{
			get
			{
				return (GeometryCombineMode)base.GetValue(CombinedGeometry.GeometryCombineModeProperty);
			}
			set
			{
				base.SetValueInternal(CombinedGeometry.GeometryCombineModeProperty, value);
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06002BA0 RID: 11168 RVA: 0x0011BF79 File Offset: 0x0011A579
		// (set) Token: 0x06002BA1 RID: 11169 RVA: 0x0011BF8B File Offset: 0x0011A58B
		public Geometry Geometry1
		{
			get
			{
				return (Geometry)base.GetValue(CombinedGeometry.Geometry1Property);
			}
			set
			{
				base.SetValueInternal(CombinedGeometry.Geometry1Property, value);
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06002BA2 RID: 11170 RVA: 0x0011BF99 File Offset: 0x0011A599
		// (set) Token: 0x06002BA3 RID: 11171 RVA: 0x0011BFAB File Offset: 0x0011A5AB
		public Geometry Geometry2
		{
			get
			{
				return (Geometry)base.GetValue(CombinedGeometry.Geometry2Property);
			}
			set
			{
				base.SetValueInternal(CombinedGeometry.Geometry2Property, value);
			}
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x0011BFB9 File Offset: 0x0011A5B9
		protected override Freezable CreateInstanceCore()
		{
			return new CombinedGeometry();
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x0011BFC0 File Offset: 0x0011A5C0
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				Geometry geometry = this.Geometry1;
				Geometry geometry2 = this.Geometry2;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hGeometry = (geometry != null) ? ((DUCE.IResource)geometry).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hGeometry2 = (geometry2 != null) ? ((DUCE.IResource)geometry2).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.MILCMD_COMBINEDGEOMETRY milcmd_COMBINEDGEOMETRY;
				milcmd_COMBINEDGEOMETRY.Type = MILCMD.MilCmdCombinedGeometry;
				milcmd_COMBINEDGEOMETRY.Handle = this._duceResource.GetHandle(channel);
				milcmd_COMBINEDGEOMETRY.hTransform = hTransform;
				milcmd_COMBINEDGEOMETRY.GeometryCombineMode = this.GeometryCombineMode;
				milcmd_COMBINEDGEOMETRY.hGeometry1 = hGeometry;
				milcmd_COMBINEDGEOMETRY.hGeometry2 = hGeometry2;
				channel.SendCommand((byte*)(&milcmd_COMBINEDGEOMETRY), sizeof(DUCE.MILCMD_COMBINEDGEOMETRY));
			}
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x0011C094 File Offset: 0x0011A694
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_COMBINEDGEOMETRY))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Geometry geometry = this.Geometry1;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).AddRefOnChannel(channel);
				}
				Geometry geometry2 = this.Geometry2;
				if (geometry2 != null)
				{
					((DUCE.IResource)geometry2).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x0011C104 File Offset: 0x0011A704
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Geometry geometry = this.Geometry1;
				if (geometry != null)
				{
					((DUCE.IResource)geometry).ReleaseOnChannel(channel);
				}
				Geometry geometry2 = this.Geometry2;
				if (geometry2 != null)
				{
					((DUCE.IResource)geometry2).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x0011C159 File Offset: 0x0011A759
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x0011C167 File Offset: 0x0011A767
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x0011C174 File Offset: 0x0011A774
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06002BAB RID: 11179 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x0011C184 File Offset: 0x0011A784
		static CombinedGeometry()
		{
			Type typeFromHandle = typeof(CombinedGeometry);
			CombinedGeometry.GeometryCombineModeProperty = Animatable.RegisterProperty("GeometryCombineMode", typeof(GeometryCombineMode), typeFromHandle, GeometryCombineMode.Union, new PropertyChangedCallback(CombinedGeometry.GeometryCombineModePropertyChanged), new ValidateValueCallback(ValidateEnums.IsGeometryCombineModeValid), false, null);
			CombinedGeometry.Geometry1Property = Animatable.RegisterProperty("Geometry1", typeof(Geometry), typeFromHandle, Geometry.Empty, new PropertyChangedCallback(CombinedGeometry.Geometry1PropertyChanged), null, false, null);
			CombinedGeometry.Geometry2Property = Animatable.RegisterProperty("Geometry2", typeof(Geometry), typeFromHandle, Geometry.Empty, new PropertyChangedCallback(CombinedGeometry.Geometry2PropertyChanged), null, false, null);
		}

		// Token: 0x04001DE5 RID: 7653
		public static readonly DependencyProperty GeometryCombineModeProperty;

		// Token: 0x04001DE6 RID: 7654
		public static readonly DependencyProperty Geometry1Property;

		// Token: 0x04001DE7 RID: 7655
		public static readonly DependencyProperty Geometry2Property;

		// Token: 0x04001DE8 RID: 7656
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001DE9 RID: 7657
		internal const GeometryCombineMode c_GeometryCombineMode = GeometryCombineMode.Union;

		// Token: 0x04001DEA RID: 7658
		internal static Geometry s_Geometry1 = Geometry.Empty;

		// Token: 0x04001DEB RID: 7659
		internal static Geometry s_Geometry2 = Geometry.Empty;
	}
}
