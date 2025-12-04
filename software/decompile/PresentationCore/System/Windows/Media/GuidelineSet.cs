using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;
using MS.Internal.KnownBoxes;

namespace System.Windows.Media
{
	// Token: 0x020005E2 RID: 1506
	public sealed class GuidelineSet : Animatable, DUCE.IResource
	{
		// Token: 0x06003CC1 RID: 15553 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public GuidelineSet()
		{
		}

		// Token: 0x06003CC2 RID: 15554 RVA: 0x00156CA1 File Offset: 0x001552A1
		internal GuidelineSet(double[] guidelinesX, double[] guidelinesY, bool isDynamic)
		{
			if (guidelinesX != null)
			{
				this.GuidelinesX = new DoubleCollection(guidelinesX);
			}
			if (guidelinesY != null)
			{
				this.GuidelinesY = new DoubleCollection(guidelinesY);
			}
			this.IsDynamic = isDynamic;
		}

		// Token: 0x06003CC3 RID: 15555 RVA: 0x00156CCE File Offset: 0x001552CE
		public GuidelineSet(double[] guidelinesX, double[] guidelinesY)
		{
			if (guidelinesX != null)
			{
				this.GuidelinesX = new DoubleCollection(guidelinesX);
			}
			if (guidelinesY != null)
			{
				this.GuidelinesY = new DoubleCollection(guidelinesY);
			}
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x00156CF4 File Offset: 0x001552F4
		public new GuidelineSet Clone()
		{
			return (GuidelineSet)base.Clone();
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x00156D01 File Offset: 0x00155301
		public new GuidelineSet CloneCurrentValue()
		{
			return (GuidelineSet)base.CloneCurrentValue();
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x00156D0E File Offset: 0x0015530E
		private static void GuidelinesXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GuidelineSet)d).PropertyChanged(GuidelineSet.GuidelinesXProperty);
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x00156D20 File Offset: 0x00155320
		private static void GuidelinesYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GuidelineSet)d).PropertyChanged(GuidelineSet.GuidelinesYProperty);
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x00156D32 File Offset: 0x00155332
		private static void IsDynamicPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GuidelineSet)d).PropertyChanged(GuidelineSet.IsDynamicProperty);
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x00156D44 File Offset: 0x00155344
		// (set) Token: 0x06003CCA RID: 15562 RVA: 0x00156D56 File Offset: 0x00155356
		public DoubleCollection GuidelinesX
		{
			get
			{
				return (DoubleCollection)base.GetValue(GuidelineSet.GuidelinesXProperty);
			}
			set
			{
				base.SetValueInternal(GuidelineSet.GuidelinesXProperty, value);
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06003CCB RID: 15563 RVA: 0x00156D64 File Offset: 0x00155364
		// (set) Token: 0x06003CCC RID: 15564 RVA: 0x00156D76 File Offset: 0x00155376
		public DoubleCollection GuidelinesY
		{
			get
			{
				return (DoubleCollection)base.GetValue(GuidelineSet.GuidelinesYProperty);
			}
			set
			{
				base.SetValueInternal(GuidelineSet.GuidelinesYProperty, value);
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003CCD RID: 15565 RVA: 0x00156D84 File Offset: 0x00155384
		// (set) Token: 0x06003CCE RID: 15566 RVA: 0x00156D96 File Offset: 0x00155396
		internal bool IsDynamic
		{
			get
			{
				return (bool)base.GetValue(GuidelineSet.IsDynamicProperty);
			}
			set
			{
				base.SetValueInternal(GuidelineSet.IsDynamicProperty, BooleanBoxes.Box(value));
			}
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x00156DA9 File Offset: 0x001553A9
		protected override Freezable CreateInstanceCore()
		{
			return new GuidelineSet();
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x00156DB0 File Offset: 0x001553B0
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DoubleCollection guidelinesX = this.GuidelinesX;
				DoubleCollection guidelinesY = this.GuidelinesY;
				int num = (guidelinesX == null) ? 0 : guidelinesX.Count;
				int num2 = (guidelinesY == null) ? 0 : guidelinesY.Count;
				DUCE.MILCMD_GUIDELINESET milcmd_GUIDELINESET;
				milcmd_GUIDELINESET.Type = MILCMD.MilCmdGuidelineSet;
				milcmd_GUIDELINESET.Handle = this._duceResource.GetHandle(channel);
				milcmd_GUIDELINESET.GuidelinesXSize = (uint)(8 * num);
				milcmd_GUIDELINESET.GuidelinesYSize = (uint)(8 * num2);
				milcmd_GUIDELINESET.IsDynamic = CompositionResourceManager.BooleanToUInt32(this.IsDynamic);
				channel.BeginCommand((byte*)(&milcmd_GUIDELINESET), sizeof(DUCE.MILCMD_GUIDELINESET), (int)(milcmd_GUIDELINESET.GuidelinesXSize + milcmd_GUIDELINESET.GuidelinesYSize));
				for (int i = 0; i < num; i++)
				{
					double num3 = guidelinesX.Internal_GetItem(i);
					channel.AppendCommandData((byte*)(&num3), 8);
				}
				for (int j = 0; j < num2; j++)
				{
					double num4 = guidelinesY.Internal_GetItem(j);
					channel.AppendCommandData((byte*)(&num4), 8);
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x00156EB4 File Offset: 0x001554B4
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_GUIDELINESET))
				{
					this.AddRefOnChannelAnimations(channel);
					this.UpdateResource(channel, true);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x00156F18 File Offset: 0x00155518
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

		// Token: 0x06003CD3 RID: 15571 RVA: 0x00156F60 File Offset: 0x00155560
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x00156FA4 File Offset: 0x001555A4
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x00156FB1 File Offset: 0x001555B1
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x00156FC0 File Offset: 0x001555C0
		static GuidelineSet()
		{
			Type typeFromHandle = typeof(GuidelineSet);
			GuidelineSet.GuidelinesXProperty = Animatable.RegisterProperty("GuidelinesX", typeof(DoubleCollection), typeFromHandle, new FreezableDefaultValueFactory(DoubleCollection.Empty), new PropertyChangedCallback(GuidelineSet.GuidelinesXPropertyChanged), null, false, null);
			GuidelineSet.GuidelinesYProperty = Animatable.RegisterProperty("GuidelinesY", typeof(DoubleCollection), typeFromHandle, new FreezableDefaultValueFactory(DoubleCollection.Empty), new PropertyChangedCallback(GuidelineSet.GuidelinesYPropertyChanged), null, false, null);
			GuidelineSet.IsDynamicProperty = Animatable.RegisterProperty("IsDynamic", typeof(bool), typeFromHandle, false, new PropertyChangedCallback(GuidelineSet.IsDynamicPropertyChanged), null, false, null);
		}

		// Token: 0x04002717 RID: 10007
		public static readonly DependencyProperty GuidelinesXProperty;

		// Token: 0x04002718 RID: 10008
		public static readonly DependencyProperty GuidelinesYProperty;

		// Token: 0x04002719 RID: 10009
		internal static readonly DependencyProperty IsDynamicProperty;

		// Token: 0x0400271A RID: 10010
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x0400271B RID: 10011
		internal static DoubleCollection s_GuidelinesX = DoubleCollection.Empty;

		// Token: 0x0400271C RID: 10012
		internal static DoubleCollection s_GuidelinesY = DoubleCollection.Empty;

		// Token: 0x0400271D RID: 10013
		internal const bool c_IsDynamic = false;
	}
}
