using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000731 RID: 1841
	[ContentProperty("Children")]
	public sealed class Transform3DGroup : Transform3D
	{
		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x0017561C File Offset: 0x00173C1C
		public override Matrix3D Value
		{
			get
			{
				base.ReadPreamble();
				Matrix3D result = default(Matrix3D);
				this.Append(ref result);
				return result;
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06004781 RID: 18305 RVA: 0x001763DC File Offset: 0x001749DC
		public override bool IsAffine
		{
			get
			{
				base.ReadPreamble();
				Transform3DCollection children = this.Children;
				if (children != null)
				{
					int i = 0;
					int count = children.Count;
					while (i < count)
					{
						if (!children.Internal_GetItem(i).IsAffine)
						{
							return false;
						}
						i++;
					}
				}
				return true;
			}
		}

		// Token: 0x06004782 RID: 18306 RVA: 0x00176420 File Offset: 0x00174A20
		internal override void Append(ref Matrix3D matrix)
		{
			Transform3DCollection children = this.Children;
			if (children != null)
			{
				int i = 0;
				int count = children.Count;
				while (i < count)
				{
					children.Internal_GetItem(i).Append(ref matrix);
					i++;
				}
			}
		}

		// Token: 0x06004783 RID: 18307 RVA: 0x00176457 File Offset: 0x00174A57
		public new Transform3DGroup Clone()
		{
			return (Transform3DGroup)base.Clone();
		}

		// Token: 0x06004784 RID: 18308 RVA: 0x00176464 File Offset: 0x00174A64
		public new Transform3DGroup CloneCurrentValue()
		{
			return (Transform3DGroup)base.CloneCurrentValue();
		}

		// Token: 0x06004785 RID: 18309 RVA: 0x00176474 File Offset: 0x00174A74
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Transform3DGroup transform3DGroup = (Transform3DGroup)d;
			Transform3DCollection transform3DCollection = null;
			Transform3DCollection transform3DCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				transform3DCollection = (Transform3DCollection)e.OldValue;
				if (transform3DCollection != null && !transform3DCollection.IsFrozen)
				{
					transform3DCollection.ItemRemoved -= transform3DGroup.ChildrenItemRemoved;
					transform3DCollection.ItemInserted -= transform3DGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				transform3DCollection2 = (Transform3DCollection)e.NewValue;
				if (transform3DCollection2 != null && !transform3DCollection2.IsFrozen)
				{
					transform3DCollection2.ItemInserted += transform3DGroup.ChildrenItemInserted;
					transform3DCollection2.ItemRemoved += transform3DGroup.ChildrenItemRemoved;
				}
			}
			if (transform3DCollection != transform3DCollection2 && transform3DGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = transform3DGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (transform3DCollection2 != null)
						{
							int count = transform3DCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)transform3DCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (transform3DCollection != null)
						{
							int count2 = transform3DCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)transform3DCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			transform3DGroup.PropertyChanged(Transform3DGroup.ChildrenProperty);
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x00176608 File Offset: 0x00174C08
		// (set) Token: 0x06004787 RID: 18311 RVA: 0x0017661A File Offset: 0x00174C1A
		public Transform3DCollection Children
		{
			get
			{
				return (Transform3DCollection)base.GetValue(Transform3DGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(Transform3DGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x06004788 RID: 18312 RVA: 0x00176628 File Offset: 0x00174C28
		protected override Freezable CreateInstanceCore()
		{
			return new Transform3DGroup();
		}

		// Token: 0x06004789 RID: 18313 RVA: 0x00176630 File Offset: 0x00174C30
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Transform3DCollection children = this.Children;
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_TRANSFORM3DGROUP milcmd_TRANSFORM3DGROUP;
				milcmd_TRANSFORM3DGROUP.Type = MILCMD.MilCmdTransform3DGroup;
				milcmd_TRANSFORM3DGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_TRANSFORM3DGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				channel.BeginCommand((byte*)(&milcmd_TRANSFORM3DGROUP), sizeof(DUCE.MILCMD_TRANSFORM3DGROUP), (int)milcmd_TRANSFORM3DGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x0600478A RID: 18314 RVA: 0x001766E0 File Offset: 0x00174CE0
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_TRANSFORM3DGROUP))
			{
				Transform3DCollection children = this.Children;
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

		// Token: 0x0600478B RID: 18315 RVA: 0x00176744 File Offset: 0x00174D44
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform3DCollection children = this.Children;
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

		// Token: 0x0600478C RID: 18316 RVA: 0x00176790 File Offset: 0x00174D90
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x0600478D RID: 18317 RVA: 0x0017679E File Offset: 0x00174D9E
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x0600478E RID: 18318 RVA: 0x001767AB File Offset: 0x00174DAB
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x0600478F RID: 18319 RVA: 0x00118EDC File Offset: 0x001174DC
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

		// Token: 0x06004790 RID: 18320 RVA: 0x00118F54 File Offset: 0x00117554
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

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06004791 RID: 18321 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004792 RID: 18322 RVA: 0x001767BC File Offset: 0x00174DBC
		static Transform3DGroup()
		{
			Type typeFromHandle = typeof(Transform3DGroup);
			Transform3DGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(Transform3DCollection), typeFromHandle, new FreezableDefaultValueFactory(Transform3DCollection.Empty), new PropertyChangedCallback(Transform3DGroup.ChildrenPropertyChanged), null, false, null);
		}

		// Token: 0x04002CF5 RID: 11509
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04002CF6 RID: 11510
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002CF7 RID: 11511
		internal static Transform3DCollection s_Children = Transform3DCollection.Empty;
	}
}
