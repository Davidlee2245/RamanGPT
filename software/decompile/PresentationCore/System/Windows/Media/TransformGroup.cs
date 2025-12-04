using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x020003FA RID: 1018
	[ContentProperty("Children")]
	public sealed class TransformGroup : Transform
	{
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06002AB1 RID: 10929 RVA: 0x00118AD0 File Offset: 0x001170D0
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				TransformCollection children = this.Children;
				if (children == null || children.Count == 0)
				{
					return default(Matrix);
				}
				Matrix matrix = children.Internal_GetItem(0).Value;
				for (int i = 1; i < children.Count; i++)
				{
					matrix *= children.Internal_GetItem(i).Value;
				}
				return matrix;
			}
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x00118B34 File Offset: 0x00117134
		internal override bool IsIdentity
		{
			get
			{
				TransformCollection children = this.Children;
				if (children == null || children.Count == 0)
				{
					return true;
				}
				for (int i = 0; i < children.Count; i++)
				{
					if (!children.Internal_GetItem(i).IsIdentity)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal override bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x00118B77 File Offset: 0x00117177
		public new TransformGroup Clone()
		{
			return (TransformGroup)base.Clone();
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x00118B84 File Offset: 0x00117184
		public new TransformGroup CloneCurrentValue()
		{
			return (TransformGroup)base.CloneCurrentValue();
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x00118B94 File Offset: 0x00117194
		private static void ChildrenPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			TransformGroup transformGroup = (TransformGroup)d;
			TransformCollection transformCollection = null;
			TransformCollection transformCollection2 = null;
			if (e.OldValueSource != BaseValueSourceInternal.Default || e.IsOldValueModified)
			{
				transformCollection = (TransformCollection)e.OldValue;
				if (transformCollection != null && !transformCollection.IsFrozen)
				{
					transformCollection.ItemRemoved -= transformGroup.ChildrenItemRemoved;
					transformCollection.ItemInserted -= transformGroup.ChildrenItemInserted;
				}
			}
			if (e.NewValueSource != BaseValueSourceInternal.Default || e.IsNewValueModified)
			{
				transformCollection2 = (TransformCollection)e.NewValue;
				if (transformCollection2 != null && !transformCollection2.IsFrozen)
				{
					transformCollection2.ItemInserted += transformGroup.ChildrenItemInserted;
					transformCollection2.ItemRemoved += transformGroup.ChildrenItemRemoved;
				}
			}
			if (transformCollection != transformCollection2 && transformGroup.Dispatcher != null)
			{
				using (CompositionEngineLock.Acquire())
				{
					DUCE.IResource resource = transformGroup;
					int channelCount = resource.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource.GetChannel(i);
						if (transformCollection2 != null)
						{
							int count = transformCollection2.Count;
							for (int j = 0; j < count; j++)
							{
								((DUCE.IResource)transformCollection2.Internal_GetItem(j)).AddRefOnChannel(channel);
							}
						}
						if (transformCollection != null)
						{
							int count2 = transformCollection.Count;
							for (int k = 0; k < count2; k++)
							{
								((DUCE.IResource)transformCollection.Internal_GetItem(k)).ReleaseOnChannel(channel);
							}
						}
					}
				}
			}
			transformGroup.PropertyChanged(TransformGroup.ChildrenProperty);
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x00118D28 File Offset: 0x00117328
		// (set) Token: 0x06002AB8 RID: 10936 RVA: 0x00118D3A File Offset: 0x0011733A
		public TransformCollection Children
		{
			get
			{
				return (TransformCollection)base.GetValue(TransformGroup.ChildrenProperty);
			}
			set
			{
				base.SetValueInternal(TransformGroup.ChildrenProperty, value);
			}
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x00118D48 File Offset: 0x00117348
		protected override Freezable CreateInstanceCore()
		{
			return new TransformGroup();
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x00118D50 File Offset: 0x00117350
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				TransformCollection children = this.Children;
				int num = (children == null) ? 0 : children.Count;
				DUCE.MILCMD_TRANSFORMGROUP milcmd_TRANSFORMGROUP;
				milcmd_TRANSFORMGROUP.Type = MILCMD.MilCmdTransformGroup;
				milcmd_TRANSFORMGROUP.Handle = this._duceResource.GetHandle(channel);
				milcmd_TRANSFORMGROUP.ChildrenSize = (uint)(sizeof(DUCE.ResourceHandle) * num);
				channel.BeginCommand((byte*)(&milcmd_TRANSFORMGROUP), sizeof(DUCE.MILCMD_TRANSFORMGROUP), (int)milcmd_TRANSFORMGROUP.ChildrenSize);
				for (int i = 0; i < num; i++)
				{
					DUCE.ResourceHandle handle = ((DUCE.IResource)children.Internal_GetItem(i)).GetHandle(channel);
					channel.AppendCommandData((byte*)(&handle), sizeof(DUCE.ResourceHandle));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x00118E00 File Offset: 0x00117400
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_TRANSFORMGROUP))
			{
				TransformCollection children = this.Children;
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

		// Token: 0x06002ABC RID: 10940 RVA: 0x00118E64 File Offset: 0x00117464
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				TransformCollection children = this.Children;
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

		// Token: 0x06002ABD RID: 10941 RVA: 0x00118EB0 File Offset: 0x001174B0
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x00118EBE File Offset: 0x001174BE
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x00118ECB File Offset: 0x001174CB
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x00118EDC File Offset: 0x001174DC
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

		// Token: 0x06002AC1 RID: 10945 RVA: 0x00118F54 File Offset: 0x00117554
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

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002AC2 RID: 10946 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x00118FCC File Offset: 0x001175CC
		static TransformGroup()
		{
			Type typeFromHandle = typeof(TransformGroup);
			TransformGroup.ChildrenProperty = Animatable.RegisterProperty("Children", typeof(TransformCollection), typeFromHandle, new FreezableDefaultValueFactory(TransformCollection.Empty), new PropertyChangedCallback(TransformGroup.ChildrenPropertyChanged), null, false, null);
		}

		// Token: 0x04001D85 RID: 7557
		public static readonly DependencyProperty ChildrenProperty;

		// Token: 0x04001D86 RID: 7558
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04001D87 RID: 7559
		internal static TransformCollection s_Children = TransformCollection.Empty;
	}
}
