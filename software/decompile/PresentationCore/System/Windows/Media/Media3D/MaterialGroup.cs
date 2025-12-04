using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media.Media3D
{
	// Token: 0x0200070E RID: 1806
	[ContentProperty("Children")]
	public sealed class MaterialGroup : Material
	{
		// Token: 0x060045DB RID: 17883 RVA: 0x001710D2 File Offset: 0x0016F6D2
		public new MaterialGroup Clone()
		{
			return (MaterialGroup)base.Clone();
		}

		// Token: 0x060045DC RID: 17884 RVA: 0x001710DF File Offset: 0x0016F6DF
		public new MaterialGroup CloneCurrentValue()
		{
			return (MaterialGroup)base.CloneCurrentValue();
		}

		// Token: 0x060045DD RID: 17885 RVA: 0x001710EC File Offset: 0x0016F6EC
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			MaterialGroup materialGroup = (MaterialGroup)d;
			MaterialCollection materialCollection = null;
			MaterialCollection materialCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				materialCollection = (MaterialCollection)e.OldValue;
				if (materialCollection != null && !materialCollection.IsFrozen)
				{
					materialCollection.ItemRemoved -= materialGroup.ChildrenItemRemoved;
					materialCollection.ItemInserted -= materialGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				materialCollection2 = (MaterialCollection)e.NewValue;
				if (materialCollection2 != null && !materialCollection2.IsFrozen)
				{
					materialCollection2.ItemInserted += materialGroup.ChildrenItemInserted;
					materialCollection2.ItemRemoved += materialGroup.ChildrenItemRemoved;
				}
			}
			if (materialCollection != materialCollection2 && materialGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = materialGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (materialCollection2 != null)
						{
							int count = materialCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)materialCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (materialCollection != null)
						{
							int count2 = materialCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)materialCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			materialGroup.PropertyChanged(MaterialGroup.ChildrenProperty);
		}

		// Token: 0x17000F02 RID: 3842
		// (get) Token: 0x060045DE RID: 17886 RVA: 0x00171280 File Offset: 0x0016F880
		// (set) Token: 0x060045DF RID: 17887 RVA: 0x00171292 File Offset: 0x0016F892
		public MaterialCollection Children
		{
			get
			{
				return (MaterialCollection)base.GetValue(MaterialGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(MaterialGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x060045E0 RID: 17888 RVA: 0x001712A0 File Offset: 0x0016F8A0
		protected override Freezable CreateInstanceCore()
		{
			return new MaterialGroup();
		}

		// Token: 0x060045E1 RID: 17889 RVA: 0x001712A8 File Offset: 0x0016F8A8
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				MaterialCollection children = this.Children;
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_MATERIALGROUP milcmd_MATERIALGROUP;
				milcmd_MATERIALGROUP.Type = MILCMD.MilCmdMaterialGroup;
				milcmd_MATERIALGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_MATERIALGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				channel.BeginCommand((byte*)(&milcmd_MATERIALGROUP), sizeof(DUCE.MILCMD_MATERIALGROUP), (int)milcmd_MATERIALGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x060045E2 RID: 17890 RVA: 0x00171358 File Offset: 0x0016F958
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MATERIALGROUP))
			{
				MaterialCollection children = this.Children;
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

		// Token: 0x060045E3 RID: 17891 RVA: 0x001713BC File Offset: 0x0016F9BC
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				MaterialCollection children = this.Children;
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

		// Token: 0x060045E4 RID: 17892 RVA: 0x00171408 File Offset: 0x0016FA08
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060045E5 RID: 17893 RVA: 0x00171416 File Offset: 0x0016FA16
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060045E6 RID: 17894 RVA: 0x00171423 File Offset: 0x0016FA23
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x060045E7 RID: 17895 RVA: 0x00118EDC File Offset: 0x001174DC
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

		// Token: 0x060045E8 RID: 17896 RVA: 0x00118F54 File Offset: 0x00117554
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

		// Token: 0x17000F03 RID: 3843
		// (get) Token: 0x060045E9 RID: 17897 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060045EA RID: 17898 RVA: 0x00171434 File Offset: 0x0016FA34
		static MaterialGroup()
		{
			Type typeFromHandle = typeof(MaterialGroup);
			MaterialGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(MaterialCollection), typeFromHandle, new FreezableDefaultValueFactory(MaterialCollection.Empty), new PropertyChangedCallback(MaterialGroup.ChildrenPropertyChanged), null, false, null);
		}

		// Token: 0x04002C06 RID: 11270
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04002C07 RID: 11271
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002C08 RID: 11272
		internal static MaterialCollection s_Children = MaterialCollection.Empty;
	}
}
