using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020006FD RID: 1789
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Model3D : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x06004505 RID: 17669 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Model3D()
		{
		}

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06004506 RID: 17670 RVA: 0x0016EFD1 File Offset: 0x0016D5D1
		public Rect3D Bounds
		{
			get
			{
				base.ReadPreamble();
				return this.CalculateSubgraphBoundsOuterSpace();
			}
		}

		// Token: 0x06004507 RID: 17671 RVA: 0x0016EFE0 File Offset: 0x0016D5E0
		internal void RayHitTest(RayHitTestParameters rayParams)
		{
			Transform3D transform = this.Transform;
			rayParams.PushModelTransform(transform);
			this.RayHitTestCore(rayParams);
			rayParams.PopTransform(transform);
		}

		// Token: 0x06004508 RID: 17672
		internal abstract void RayHitTestCore(RayHitTestParameters rayParams);

		// Token: 0x06004509 RID: 17673 RVA: 0x0016F00C File Offset: 0x0016D60C
		internal Rect3D CalculateSubgraphBoundsOuterSpace()
		{
			Rect3D rect3D = this.CalculateSubgraphBoundsInnerSpace();
			return M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref rect3D, this.Transform);
		}

		// Token: 0x0600450A RID: 17674
		internal abstract Rect3D CalculateSubgraphBoundsInnerSpace();

		// Token: 0x0600450B RID: 17675 RVA: 0x0016F02D File Offset: 0x0016D62D
		public new Model3D Clone()
		{
			return (Model3D)base.Clone();
		}

		// Token: 0x0600450C RID: 17676 RVA: 0x0016F03A File Offset: 0x0016D63A
		public new Model3D CloneCurrentValue()
		{
			return (Model3D)base.CloneCurrentValue();
		}

		// Token: 0x0600450D RID: 17677 RVA: 0x0016F048 File Offset: 0x0016D648
		private static void TransformPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Model3D model3D = (Model3D)d;
			Transform3D resource = (Transform3D)e.OldValue;
			Transform3D resource2 = (Transform3D)e.NewValue;
			if (model3D.Dispatcher != null)
			{
				DUCE.IResource resource3 = model3D;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						model3D.ReleaseResource(resource, channel);
						model3D.AddRefResource(resource2, channel);
					}
				}
			}
			model3D.PropertyChanged(Model3D.TransformProperty);
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x0600450E RID: 17678 RVA: 0x0016F104 File Offset: 0x0016D704
		// (set) Token: 0x0600450F RID: 17679 RVA: 0x0016F116 File Offset: 0x0016D716
		public Transform3D Transform
		{
			get
			{
				return (Transform3D)base.GetValue(Model3D.TransformProperty);
			}
			set
			{
				base.SetValueInternal(Model3D.TransformProperty, value);
			}
		}

		// Token: 0x06004510 RID: 17680
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x06004511 RID: 17681 RVA: 0x0016F124 File Offset: 0x0016D724
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06004512 RID: 17682
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06004513 RID: 17683 RVA: 0x0016F160 File Offset: 0x0016D760
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06004514 RID: 17684
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06004515 RID: 17685 RVA: 0x0016F19C File Offset: 0x0016D79C
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06004516 RID: 17686
		internal abstract int GetChannelCountCore();

		// Token: 0x06004517 RID: 17687 RVA: 0x0016F1D8 File Offset: 0x0016D7D8
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06004518 RID: 17688
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06004519 RID: 17689 RVA: 0x0016F1E0 File Offset: 0x0016D7E0
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x0016F1E9 File Offset: 0x0016D7E9
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x0600451B RID: 17691 RVA: 0x0016F1F9 File Offset: 0x0016D7F9
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x0600451C RID: 17692 RVA: 0x0016F209 File Offset: 0x0016D809
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x0600451D RID: 17693 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x0016F21C File Offset: 0x0016D81C
		static Model3D()
		{
			Type typeFromHandle = typeof(Model3D);
			Model3D.TransformProperty = Animatable.RegisterProperty("Transform", typeof(Transform3D), typeFromHandle, Transform3D.Identity, new PropertyChangedCallback(Model3D.TransformPropertyChanged), null, false, null);
		}

		// Token: 0x04002BC4 RID: 11204
		public static readonly DependencyProperty TransformProperty;

		// Token: 0x04002BC5 RID: 11205
		internal static Transform3D s_Transform = Transform3D.Identity;
	}
}
