using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x02000647 RID: 1607
	[ContentProperty("Children")]
	public sealed class GeometryGroup : Geometry
	{
		// Token: 0x06003FCD RID: 16333 RVA: 0x00160259 File Offset: 0x0015E859
		internal override Geometry.PathGeometryData GetPathGeometryData()
		{
			return this.GetAsPathGeometry().GetPathGeometryData();
		}

		// Token: 0x06003FCE RID: 16334 RVA: 0x00160266 File Offset: 0x0015E866
		internal override PathGeometry GetAsPathGeometry()
		{
			PathGeometry pathGeometry = new PathGeometry();
			pathGeometry.AddGeometry(this);
			pathGeometry.FillRule = this.FillRule;
			return pathGeometry;
		}

		// Token: 0x06003FCF RID: 16335 RVA: 0x00160280 File Offset: 0x0015E880
		internal override PathFigureCollection GetTransformedFigureCollection(Transform transform)
		{
			Transform transform2 = new MatrixTransform(base.GetCombinedMatrix(transform));
			PathFigureCollection pathFigureCollection = new PathFigureCollection();
			GeometryCollection children = this.Children;
			if (children != null)
			{
				for (int i = 0; i < children.Count; i++)
				{
					PathFigureCollection transformedFigureCollection = children.Internal_GetItem(i).GetTransformedFigureCollection(transform2);
					if (transformedFigureCollection != null)
					{
						int count = transformedFigureCollection.Count;
						for (int j = 0; j < count; j++)
						{
							pathFigureCollection.Add(transformedFigureCollection[j]);
						}
					}
				}
			}
			return pathFigureCollection;
		}

		// Token: 0x06003FD0 RID: 16336 RVA: 0x001602F8 File Offset: 0x0015E8F8
		public override bool IsEmpty()
		{
			GeometryCollection children = this.Children;
			if (children == null)
			{
				return true;
			}
			for (int i = 0; i < children.Count; i++)
			{
				if (!children[i].IsEmpty())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003FD1 RID: 16337 RVA: 0x00160334 File Offset: 0x0015E934
		internal override bool IsObviouslyEmpty()
		{
			GeometryCollection children = this.Children;
			return children == null || children.Count == 0;
		}

		// Token: 0x06003FD2 RID: 16338 RVA: 0x00160358 File Offset: 0x0015E958
		public override bool MayHaveCurves()
		{
			GeometryCollection children = this.Children;
			if (children == null)
			{
				return false;
			}
			for (int i = 0; i < children.Count; i++)
			{
				if (children[i].MayHaveCurves())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003FD3 RID: 16339 RVA: 0x00160393 File Offset: 0x0015E993
		public new GeometryGroup Clone()
		{
			return (GeometryGroup)base.Clone();
		}

		// Token: 0x06003FD4 RID: 16340 RVA: 0x001603A0 File Offset: 0x0015E9A0
		public new GeometryGroup CloneCurrentValue()
		{
			return (GeometryGroup)base.CloneCurrentValue();
		}

		// Token: 0x06003FD5 RID: 16341 RVA: 0x001603AD File Offset: 0x0015E9AD
		private static void FillRulePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GeometryGroup)d).PropertyChanged(GeometryGroup.FillRuleProperty);
		}

		// Token: 0x06003FD6 RID: 16342 RVA: 0x001603C0 File Offset: 0x0015E9C0
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			GeometryGroup geometryGroup = (GeometryGroup)d;
			GeometryCollection geometryCollection = null;
			GeometryCollection geometryCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				geometryCollection = (GeometryCollection)e.OldValue;
				if (geometryCollection != null && !geometryCollection.IsFrozen)
				{
					geometryCollection.ItemRemoved -= geometryGroup.ChildrenItemRemoved;
					geometryCollection.ItemInserted -= geometryGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				geometryCollection2 = (GeometryCollection)e.NewValue;
				if (geometryCollection2 != null && !geometryCollection2.IsFrozen)
				{
					geometryCollection2.ItemInserted += geometryGroup.ChildrenItemInserted;
					geometryCollection2.ItemRemoved += geometryGroup.ChildrenItemRemoved;
				}
			}
			if (geometryCollection != geometryCollection2 && geometryGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = geometryGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (geometryCollection2 != null)
						{
							int count = geometryCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)geometryCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (geometryCollection != null)
						{
							int count2 = geometryCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)geometryCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			geometryGroup.PropertyChanged(GeometryGroup.ChildrenProperty);
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003FD7 RID: 16343 RVA: 0x00160554 File Offset: 0x0015EB54
		// (set) Token: 0x06003FD8 RID: 16344 RVA: 0x00160566 File Offset: 0x0015EB66
		public FillRule FillRule
		{
			get
			{
				return (FillRule)base.GetValue(GeometryGroup.FillRuleProperty);
			}
			set
			{
				base.SetValueInternal(GeometryGroup.FillRuleProperty, FillRuleBoxes.Box(value));
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003FD9 RID: 16345 RVA: 0x00160579 File Offset: 0x0015EB79
		// (set) Token: 0x06003FDA RID: 16346 RVA: 0x0016058B File Offset: 0x0015EB8B
		public GeometryCollection Children
		{
			get
			{
				return (GeometryCollection)base.GetValue(GeometryGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(GeometryGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x06003FDB RID: 16347 RVA: 0x00160599 File Offset: 0x0015EB99
		protected override Freezable CreateInstanceCore()
		{
			return new GeometryGroup();
		}

		// Token: 0x06003FDC RID: 16348 RVA: 0x001605A0 File Offset: 0x0015EBA0
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform transform = base.Transform;
				GeometryCollection children = this.Children;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_GEOMETRYGROUP milcmd_GEOMETRYGROUP;
				milcmd_GEOMETRYGROUP.Type = MILCMD.MilCmdGeometryGroup;
				milcmd_GEOMETRYGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_GEOMETRYGROUP.hTransform = hTransform;
				milcmd_GEOMETRYGROUP.FillRule = this.FillRule;
				milcmd_GEOMETRYGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				channel.BeginCommand((byte*)(&milcmd_GEOMETRYGROUP), sizeof(DUCE.MILCMD_GEOMETRYGROUP), (int)milcmd_GEOMETRYGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06003FDD RID: 16349 RVA: 0x0016068C File Offset: 0x0015EC8C
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GEOMETRYGROUP))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				GeometryCollection children = this.Children;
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

		// Token: 0x06003FDE RID: 16350 RVA: 0x00160704 File Offset: 0x0015ED04
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				GeometryCollection children = this.Children;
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

		// Token: 0x06003FDF RID: 16351 RVA: 0x00160761 File Offset: 0x0015ED61
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06003FE0 RID: 16352 RVA: 0x0016076F File Offset: 0x0015ED6F
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003FE1 RID: 16353 RVA: 0x0016077C File Offset: 0x0015ED7C
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003FE2 RID: 16354 RVA: 0x00118EDC File Offset: 0x001174DC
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

		// Token: 0x06003FE3 RID: 16355 RVA: 0x00118F54 File Offset: 0x00117554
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

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003FE4 RID: 16356 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003FE5 RID: 16357 RVA: 0x0016078C File Offset: 0x0015ED8C
		static GeometryGroup()
		{
			Type typeFromHandle = typeof(GeometryGroup);
			GeometryGroup.FillRuleProperty = Animatable.RegisterProperty("FillRule", typeof(FillRule), typeFromHandle, FillRule.EvenOdd, new PropertyChangedCallback(GeometryGroup.FillRulePropertyChanged), new ValidateValueCallback(ValidateEnums.IsFillRuleValid), false, null);
			GeometryGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(GeometryCollection), typeFromHandle, new FreezableDefaultValueFactory(GeometryCollection.Empty), new PropertyChangedCallback(GeometryGroup.ChildrenPropertyChanged), null, false, null);
		}

		// Token: 0x040028CA RID: 10442
		public static readonly DependencyProperty FillRuleProperty;

		// Token: 0x040028CB RID: 10443
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x040028CC RID: 10444
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040028CD RID: 10445
		internal const FillRule c_FillRule = FillRule.EvenOdd;

		// Token: 0x040028CE RID: 10446
		internal static GeometryCollection s_Children = GeometryCollection.Empty;
	}
}
