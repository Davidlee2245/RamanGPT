using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000715 RID: 1813
	[ContentProperty("Children")]
	public sealed class Model3DGroup : Model3D
	{
		// Token: 0x06004635 RID: 17973 RVA: 0x001722F8 File Offset: 0x001708F8
		internal override void RayHitTestCore(RayHitTestParameters rayParams)
		{
			Model3DCollection children = this.Children;
			if (children == null)
			{
				return;
			}
			for (int i = children.Count - 1; i >= 0; i--)
			{
				children.Internal_GetItem(i).RayHitTest(rayParams);
			}
		}

		// Token: 0x06004636 RID: 17974 RVA: 0x00172330 File Offset: 0x00170930
		internal override Rect3D CalculateSubgraphBoundsInnerSpace()
		{
			Model3DCollection children = this.Children;
			if (children == null)
			{
				return Rect3D.Empty;
			}
			Rect3D empty = Rect3D.Empty;
			int i = 0;
			int count = children.Count;
			while (i < count)
			{
				Model3D model3D = children.Internal_GetItem(i);
				empty.Union(model3D.CalculateSubgraphBoundsOuterSpace());
				i++;
			}
			return empty;
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06004637 RID: 17975 RVA: 0x0017237E File Offset: 0x0017097E
		internal static Model3DGroup EmptyGroup
		{
			get
			{
				if (Model3DGroup.s_empty == null)
				{
					Model3DGroup.s_empty = new Model3DGroup();
					Model3DGroup.s_empty.Freeze();
				}
				return Model3DGroup.s_empty;
			}
		}

		// Token: 0x06004638 RID: 17976 RVA: 0x001723A0 File Offset: 0x001709A0
		public new Model3DGroup Clone()
		{
			return (Model3DGroup)base.Clone();
		}

		// Token: 0x06004639 RID: 17977 RVA: 0x001723AD File Offset: 0x001709AD
		public new Model3DGroup CloneCurrentValue()
		{
			return (Model3DGroup)base.CloneCurrentValue();
		}

		// Token: 0x0600463A RID: 17978 RVA: 0x001723BC File Offset: 0x001709BC
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Model3DGroup model3DGroup = (Model3DGroup)d;
			Model3DCollection model3DCollection = null;
			Model3DCollection model3DCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				model3DCollection = (Model3DCollection)e.OldValue;
				if (model3DCollection != null && !model3DCollection.IsFrozen)
				{
					model3DCollection.ItemRemoved -= model3DGroup.ChildrenItemRemoved;
					model3DCollection.ItemInserted -= model3DGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				model3DCollection2 = (Model3DCollection)e.NewValue;
				if (model3DCollection2 != null && !model3DCollection2.IsFrozen)
				{
					model3DCollection2.ItemInserted += model3DGroup.ChildrenItemInserted;
					model3DCollection2.ItemRemoved += model3DGroup.ChildrenItemRemoved;
				}
			}
			if (model3DCollection != model3DCollection2 && model3DGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = model3DGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (model3DCollection2 != null)
						{
							int count = model3DCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)model3DCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (model3DCollection != null)
						{
							int count2 = model3DCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)model3DCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			model3DGroup.PropertyChanged(Model3DGroup.ChildrenProperty);
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x0600463B RID: 17979 RVA: 0x00172550 File Offset: 0x00170B50
		// (set) Token: 0x0600463C RID: 17980 RVA: 0x00172562 File Offset: 0x00170B62
		public Model3DCollection Children
		{
			get
			{
				return (Model3DCollection)base.GetValue(Model3DGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(Model3DGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x0600463D RID: 17981 RVA: 0x00172570 File Offset: 0x00170B70
		protected override Freezable CreateInstanceCore()
		{
			return new Model3DGroup();
		}

		// Token: 0x0600463E RID: 17982 RVA: 0x00172578 File Offset: 0x00170B78
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform3D transform = base.Transform;
				Model3DCollection children = this.Children;
				DUCE.ResourceHandle htransform;
				if (transform == null || transform == Transform3D.Identity)
				{
					htransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					htransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_MODEL3DGROUP milcmd_MODEL3DGROUP;
				milcmd_MODEL3DGROUP.Type = MILCMD.MilCmdModel3DGroup;
				milcmd_MODEL3DGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_MODEL3DGROUP.htransform = htransform;
				milcmd_MODEL3DGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				channel.BeginCommand((byte*)(&milcmd_MODEL3DGROUP), sizeof(DUCE.MILCMD_MODEL3DGROUP), (int)milcmd_MODEL3DGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x0600463F RID: 17983 RVA: 0x00172658 File Offset: 0x00170C58
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MODEL3DGROUP))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Model3DCollection children = this.Children;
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

		// Token: 0x06004640 RID: 17984 RVA: 0x001726D0 File Offset: 0x00170CD0
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform3D transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Model3DCollection children = this.Children;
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

		// Token: 0x06004641 RID: 17985 RVA: 0x0017272D File Offset: 0x00170D2D
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x0017273B File Offset: 0x00170D3B
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x00172748 File Offset: 0x00170D48
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x00118EDC File Offset: 0x001174DC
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

		// Token: 0x06004645 RID: 17989 RVA: 0x00118F54 File Offset: 0x00117554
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

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004647 RID: 17991 RVA: 0x00172758 File Offset: 0x00170D58
		static Model3DGroup()
		{
			Type typeFromHandle = typeof(Model3DGroup);
			Model3DGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(Model3DCollection), typeFromHandle, new FreezableDefaultValueFactory(Model3DCollection.Empty), new PropertyChangedCallback(Model3DGroup.ChildrenPropertyChanged), null, false, null);
		}

		// Token: 0x04002C24 RID: 11300
		private static Model3DGroup s_empty;

		// Token: 0x04002C25 RID: 11301
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04002C26 RID: 11302
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C27 RID: 11303
		internal static Model3DCollection s_Children = Model3DCollection.Empty;
	}
}
