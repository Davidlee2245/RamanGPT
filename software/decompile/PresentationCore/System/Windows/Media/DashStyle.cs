using System;
using System.Collections.Generic;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000619 RID: 1561
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class DashStyle : Animatable, DUCE.IResource
	{
		// Token: 0x06003D8B RID: 15755 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public DashStyle()
		{
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x00159184 File Offset: 0x00157784
		public DashStyle(IEnumerable<double> dashes, double offset)
		{
			this.Offset = offset;
			if (dashes != null)
			{
				this.Dashes = new DoubleCollection(dashes);
			}
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x001591A4 File Offset: 0x001577A4
		internal unsafe void GetDashData(MIL_PEN_DATA* pData, out double[] dashArray)
		{
			DoubleCollection dashes = this.Dashes;
			int num = 0;
			if (dashes != null)
			{
				num = dashes.Count;
			}
			pData->DashArraySize = (uint)(num * 8);
			pData->DashOffset = this.Offset;
			if (num > 0)
			{
				dashArray = dashes._collection.ToArray();
				return;
			}
			dashArray = null;
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x001591EE File Offset: 0x001577EE
		public new DashStyle Clone()
		{
			return (DashStyle)base.Clone();
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x001591FB File Offset: 0x001577FB
		public new DashStyle CloneCurrentValue()
		{
			return (DashStyle)base.CloneCurrentValue();
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x00159208 File Offset: 0x00157808
		private static void OffsetPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DashStyle)d).PropertyChanged(DashStyle.OffsetProperty);
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x0015921A File Offset: 0x0015781A
		private static void DashesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DashStyle)d).PropertyChanged(DashStyle.DashesProperty);
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06003D92 RID: 15762 RVA: 0x0015922C File Offset: 0x0015782C
		// (set) Token: 0x06003D93 RID: 15763 RVA: 0x0015923E File Offset: 0x0015783E
		public double Offset
		{
			get
			{
				return (double)base.GetValue(DashStyle.OffsetProperty);
			}
			set
			{
				base.SetValueInternal(DashStyle.OffsetProperty, value);
			}
		}

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06003D94 RID: 15764 RVA: 0x00159251 File Offset: 0x00157851
		// (set) Token: 0x06003D95 RID: 15765 RVA: 0x00159263 File Offset: 0x00157863
		public DoubleCollection Dashes
		{
			get
			{
				return (DoubleCollection)base.GetValue(DashStyle.DashesProperty);
			}
			set
			{
				base.SetValueInternal(DashStyle.DashesProperty, value);
			}
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x00159271 File Offset: 0x00157871
		protected override Freezable CreateInstanceCore()
		{
			return new DashStyle();
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x00159278 File Offset: 0x00157878
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DoubleCollection dashes = this.Dashes;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(DashStyle.OffsetProperty, channel);
				int num = (dashes == null) ? 0 : dashes.Count;
				DUCE.MILCMD_DASHSTYLE milcmd_DASHSTYLE;
				milcmd_DASHSTYLE.Type = MILCMD.MilCmdDashStyle;
				milcmd_DASHSTYLE.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_DASHSTYLE.Offset = this.Offset;
				}
				milcmd_DASHSTYLE.hOffsetAnimations = animationResourceHandle;
				milcmd_DASHSTYLE.DashesSize = (uint)(8 * num);
				channel.BeginCommand((byte*)(&milcmd_DASHSTYLE), sizeof(DUCE.MILCMD_DASHSTYLE), (int)milcmd_DASHSTYLE.DashesSize);
				for (int i = 0; i < num; i++)
				{
					double num2 = dashes.Internal_GetItem(i);
					channel.AppendCommandData((byte*)(&num2), 8);
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x00159348 File Offset: 0x00157948
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_DASHSTYLE))
				{
					this.AddRefOnChannelAnimations(channel);
					this.UpdateResource(channel, true);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x001593AC File Offset: 0x001579AC
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.ReleaseOnChannel(channel))
				{
					this.ReleaseOnChannelAnimations(channel);
				}
			}
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x001593F4 File Offset: 0x001579F4
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x00159438 File Offset: 0x00157A38
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x00159445 File Offset: 0x00157A45
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06003D9D RID: 15773 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x00159454 File Offset: 0x00157A54
		static DashStyle()
		{
			Type typeFromHandle = typeof(DashStyle);
			DashStyle.OffsetProperty = Animatable.RegisterProperty("Offset", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(DashStyle.OffsetPropertyChanged), null, true, null);
			DashStyle.DashesProperty = Animatable.RegisterProperty("Dashes", typeof(DoubleCollection), typeFromHandle, new FreezableDefaultValueFactory(DoubleCollection.Empty), new PropertyChangedCallback(DashStyle.DashesPropertyChanged), null, false, null);
		}

		// Token: 0x0400280C RID: 10252
		public static readonly DependencyProperty OffsetProperty;

		// Token: 0x0400280D RID: 10253
		public static readonly DependencyProperty DashesProperty;

		// Token: 0x0400280E RID: 10254
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x0400280F RID: 10255
		internal const double c_Offset = 0.0;

		// Token: 0x04002810 RID: 10256
		internal static DoubleCollection s_Dashes = DoubleCollection.Empty;
	}
}
