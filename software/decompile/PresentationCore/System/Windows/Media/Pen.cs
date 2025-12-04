using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200028D RID: 653
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class Pen : Animatable, DUCE.IResource
	{
		// Token: 0x06001C91 RID: 7313 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public Pen()
		{
		}

		// Token: 0x06001C92 RID: 7314 RVA: 0x000DD702 File Offset: 0x000DBD02
		public Pen(Brush brush, double thickness)
		{
			this.Brush = brush;
			this.Thickness = thickness;
		}

		// Token: 0x06001C93 RID: 7315 RVA: 0x000DD718 File Offset: 0x000DBD18
		internal Pen(Brush brush, double thickness, PenLineCap startLineCap, PenLineCap endLineCap, PenLineCap dashCap, PenLineJoin lineJoin, double miterLimit, DashStyle dashStyle)
		{
			this.Thickness = thickness;
			this.StartLineCap = startLineCap;
			this.EndLineCap = endLineCap;
			this.DashCap = dashCap;
			this.LineJoin = lineJoin;
			this.MiterLimit = miterLimit;
			this.Brush = brush;
			this.DashStyle = dashStyle;
		}

		// Token: 0x06001C94 RID: 7316 RVA: 0x000DD768 File Offset: 0x000DBD68
		private MIL_PEN_CAP GetInternalCapType(PenLineCap cap)
		{
			return (MIL_PEN_CAP)cap;
		}

		// Token: 0x06001C95 RID: 7317 RVA: 0x000DD768 File Offset: 0x000DBD68
		private MIL_PEN_JOIN GetInternalJoinType(PenLineJoin join)
		{
			return (MIL_PEN_JOIN)join;
		}

		// Token: 0x06001C96 RID: 7318 RVA: 0x000DD76C File Offset: 0x000DBD6C
		internal unsafe void GetBasicPenData(MIL_PEN_DATA* pData, out double[] dashArray)
		{
			dashArray = null;
			Invariant.Assert(pData != null);
			pData->Thickness = this.Thickness;
			pData->StartLineCap = this.GetInternalCapType(this.StartLineCap);
			pData->EndLineCap = this.GetInternalCapType(this.EndLineCap);
			pData->DashCap = this.GetInternalCapType(this.DashCap);
			pData->LineJoin = this.GetInternalJoinType(this.LineJoin);
			pData->MiterLimit = this.MiterLimit;
			if (this.DashStyle != null)
			{
				this.DashStyle.GetDashData(pData, out dashArray);
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001C97 RID: 7319 RVA: 0x000DD800 File Offset: 0x000DBE00
		internal bool DoesNotContainGaps
		{
			get
			{
				DashStyle dashStyle = this.DashStyle;
				if (dashStyle != null)
				{
					DoubleCollection dashes = dashStyle.Dashes;
					if (dashes != null && dashes.Count > 0)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06001C98 RID: 7320 RVA: 0x000DD82D File Offset: 0x000DBE2D
		internal static bool ContributesToBounds(Pen pen)
		{
			return pen != null && pen.Brush != null;
		}

		// Token: 0x06001C99 RID: 7321 RVA: 0x000DD83D File Offset: 0x000DBE3D
		public new Pen Clone()
		{
			return (Pen)base.Clone();
		}

		// Token: 0x06001C9A RID: 7322 RVA: 0x000DD84A File Offset: 0x000DBE4A
		public new Pen CloneCurrentValue()
		{
			return (Pen)base.CloneCurrentValue();
		}

		// Token: 0x06001C9B RID: 7323 RVA: 0x000DD858 File Offset: 0x000DBE58
		private static void BrushPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Pen pen = (Pen)d;
			Brush resource = (Brush)e.OldValue;
			Brush resource2 = (Brush)e.NewValue;
			if (pen.Dispatcher != null)
			{
				DUCE.IResource resource3 = pen;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						pen.ReleaseResource(resource, channel);
						pen.AddRefResource(resource2, channel);
					}
				}
			}
			pen.PropertyChanged(Pen.BrushProperty);
		}

		// Token: 0x06001C9C RID: 7324 RVA: 0x000DD914 File Offset: 0x000DBF14
		private static void ThicknessPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.ThicknessProperty);
		}

		// Token: 0x06001C9D RID: 7325 RVA: 0x000DD926 File Offset: 0x000DBF26
		private static void StartLineCapPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.StartLineCapProperty);
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x000DD938 File Offset: 0x000DBF38
		private static void EndLineCapPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.EndLineCapProperty);
		}

		// Token: 0x06001C9F RID: 7327 RVA: 0x000DD94A File Offset: 0x000DBF4A
		private static void DashCapPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.DashCapProperty);
		}

		// Token: 0x06001CA0 RID: 7328 RVA: 0x000DD95C File Offset: 0x000DBF5C
		private static void LineJoinPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.LineJoinProperty);
		}

		// Token: 0x06001CA1 RID: 7329 RVA: 0x000DD96E File Offset: 0x000DBF6E
		private static void MiterLimitPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Pen)d).PropertyChanged(Pen.MiterLimitProperty);
		}

		// Token: 0x06001CA2 RID: 7330 RVA: 0x000DD980 File Offset: 0x000DBF80
		private static void DashStylePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (e.IsASubPropertyChange && e.OldValueSource == e.NewValueSource)
			{
				return;
			}
			Pen pen = (Pen)d;
			DashStyle resource = (DashStyle)e.OldValue;
			DashStyle resource2 = (DashStyle)e.NewValue;
			if (pen.Dispatcher != null)
			{
				DUCE.IResource resource3 = pen;
				using (CompositionEngineLock.Acquire())
				{
					int channelCount = resource3.GetChannelCount();
					for (int i = 0; i < channelCount; i++)
					{
						DUCE.Channel channel = resource3.GetChannel(i);
						pen.ReleaseResource(resource, channel);
						pen.AddRefResource(resource2, channel);
					}
				}
			}
			pen.PropertyChanged(Pen.DashStyleProperty);
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001CA3 RID: 7331 RVA: 0x000DDA3C File Offset: 0x000DC03C
		// (set) Token: 0x06001CA4 RID: 7332 RVA: 0x000DDA4E File Offset: 0x000DC04E
		public Brush Brush
		{
			get
			{
				return (Brush)base.GetValue(Pen.BrushProperty);
			}
			set
			{
				base.SetValueInternal(Pen.BrushProperty, value);
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001CA5 RID: 7333 RVA: 0x000DDA5C File Offset: 0x000DC05C
		// (set) Token: 0x06001CA6 RID: 7334 RVA: 0x000DDA6E File Offset: 0x000DC06E
		public double Thickness
		{
			get
			{
				return (double)base.GetValue(Pen.ThicknessProperty);
			}
			set
			{
				base.SetValueInternal(Pen.ThicknessProperty, value);
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001CA7 RID: 7335 RVA: 0x000DDA81 File Offset: 0x000DC081
		// (set) Token: 0x06001CA8 RID: 7336 RVA: 0x000DDA93 File Offset: 0x000DC093
		public PenLineCap StartLineCap
		{
			get
			{
				return (PenLineCap)base.GetValue(Pen.StartLineCapProperty);
			}
			set
			{
				base.SetValueInternal(Pen.StartLineCapProperty, value);
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001CA9 RID: 7337 RVA: 0x000DDAA6 File Offset: 0x000DC0A6
		// (set) Token: 0x06001CAA RID: 7338 RVA: 0x000DDAB8 File Offset: 0x000DC0B8
		public PenLineCap EndLineCap
		{
			get
			{
				return (PenLineCap)base.GetValue(Pen.EndLineCapProperty);
			}
			set
			{
				base.SetValueInternal(Pen.EndLineCapProperty, value);
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001CAB RID: 7339 RVA: 0x000DDACB File Offset: 0x000DC0CB
		// (set) Token: 0x06001CAC RID: 7340 RVA: 0x000DDADD File Offset: 0x000DC0DD
		public PenLineCap DashCap
		{
			get
			{
				return (PenLineCap)base.GetValue(Pen.DashCapProperty);
			}
			set
			{
				base.SetValueInternal(Pen.DashCapProperty, value);
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001CAD RID: 7341 RVA: 0x000DDAF0 File Offset: 0x000DC0F0
		// (set) Token: 0x06001CAE RID: 7342 RVA: 0x000DDB02 File Offset: 0x000DC102
		public PenLineJoin LineJoin
		{
			get
			{
				return (PenLineJoin)base.GetValue(Pen.LineJoinProperty);
			}
			set
			{
				base.SetValueInternal(Pen.LineJoinProperty, value);
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001CAF RID: 7343 RVA: 0x000DDB15 File Offset: 0x000DC115
		// (set) Token: 0x06001CB0 RID: 7344 RVA: 0x000DDB27 File Offset: 0x000DC127
		public double MiterLimit
		{
			get
			{
				return (double)base.GetValue(Pen.MiterLimitProperty);
			}
			set
			{
				base.SetValueInternal(Pen.MiterLimitProperty, value);
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001CB1 RID: 7345 RVA: 0x000DDB3A File Offset: 0x000DC13A
		// (set) Token: 0x06001CB2 RID: 7346 RVA: 0x000DDB4C File Offset: 0x000DC14C
		public DashStyle DashStyle
		{
			get
			{
				return (DashStyle)base.GetValue(Pen.DashStyleProperty);
			}
			set
			{
				base.SetValueInternal(Pen.DashStyleProperty, value);
			}
		}

		// Token: 0x06001CB3 RID: 7347 RVA: 0x000DDB5A File Offset: 0x000DC15A
		protected override Freezable CreateInstanceCore()
		{
			return new Pen();
		}

		// Token: 0x06001CB4 RID: 7348 RVA: 0x000DDB64 File Offset: 0x000DC164
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				Brush brush = this.Brush;
				DashStyle dashStyle = this.DashStyle;
				DUCE.ResourceHandle hBrush = (brush != null) ? ((DUCE.IResource)brush).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle hDashStyle = (dashStyle != null) ? ((DUCE.IResource)dashStyle).GetHandle(channel) : DUCE.ResourceHandle.Null;
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Pen.ThicknessProperty, channel);
				DUCE.MILCMD_PEN milcmd_PEN;
				milcmd_PEN.Type = MILCMD.MilCmdPen;
				milcmd_PEN.Handle = this._duceResource.GetHandle(channel);
				milcmd_PEN.hBrush = hBrush;
				if (animationResourceHandle.IsNull)
				{
					milcmd_PEN.Thickness = this.Thickness;
				}
				milcmd_PEN.hThicknessAnimations = animationResourceHandle;
				milcmd_PEN.StartLineCap = this.StartLineCap;
				milcmd_PEN.EndLineCap = this.EndLineCap;
				milcmd_PEN.DashCap = this.DashCap;
				milcmd_PEN.LineJoin = this.LineJoin;
				milcmd_PEN.MiterLimit = this.MiterLimit;
				milcmd_PEN.hDashStyle = hDashStyle;
				channel.SendCommand((byte*)(&milcmd_PEN), sizeof(DUCE.MILCMD_PEN));
			}
		}

		// Token: 0x06001CB5 RID: 7349 RVA: 0x000DDC6C File Offset: 0x000DC26C
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_PEN))
				{
					Brush brush = this.Brush;
					if (brush != null)
					{
						((DUCE.IResource)brush).AddRefOnChannel(channel);
					}
					DashStyle dashStyle = this.DashStyle;
					if (dashStyle != null)
					{
						((DUCE.IResource)dashStyle).AddRefOnChannel(channel);
					}
					this.AddRefOnChannelAnimations(channel);
					this.UpdateResource(channel, true);
				}
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06001CB6 RID: 7350 RVA: 0x000DDCF4 File Offset: 0x000DC2F4
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				if (this._duceResource.ReleaseOnChannel(channel))
				{
					Brush brush = this.Brush;
					if (brush != null)
					{
						((DUCE.IResource)brush).ReleaseOnChannel(channel);
					}
					DashStyle dashStyle = this.DashStyle;
					if (dashStyle != null)
					{
						((DUCE.IResource)dashStyle).ReleaseOnChannel(channel);
					}
					this.ReleaseOnChannelAnimations(channel);
				}
			}
		}

		// Token: 0x06001CB7 RID: 7351 RVA: 0x000DDD60 File Offset: 0x000DC360
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handle;
			using (CompositionEngineLock.Acquire())
			{
				handle = this._duceResource.GetHandle(channel);
			}
			return handle;
		}

		// Token: 0x06001CB8 RID: 7352 RVA: 0x000DDDA4 File Offset: 0x000DC3A4
		int DUCE.IResource.GetChannelCount()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06001CB9 RID: 7353 RVA: 0x000DDDB1 File Offset: 0x000DC3B1
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06001CBA RID: 7354 RVA: 0x000DDDC0 File Offset: 0x000DC3C0
		static Pen()
		{
			Type typeFromHandle = typeof(Pen);
			Pen.BrushProperty = Animatable.RegisterProperty("Brush", typeof(Brush), typeFromHandle, null, new PropertyChangedCallback(Pen.BrushPropertyChanged), null, false, null);
			Pen.ThicknessProperty = Animatable.RegisterProperty("Thickness", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(Pen.ThicknessPropertyChanged), null, true, null);
			Pen.StartLineCapProperty = Animatable.RegisterProperty("StartLineCap", typeof(PenLineCap), typeFromHandle, PenLineCap.Flat, new PropertyChangedCallback(Pen.StartLineCapPropertyChanged), new ValidateValueCallback(ValidateEnums.IsPenLineCapValid), false, null);
			Pen.EndLineCapProperty = Animatable.RegisterProperty("EndLineCap", typeof(PenLineCap), typeFromHandle, PenLineCap.Flat, new PropertyChangedCallback(Pen.EndLineCapPropertyChanged), new ValidateValueCallback(ValidateEnums.IsPenLineCapValid), false, null);
			Pen.DashCapProperty = Animatable.RegisterProperty("DashCap", typeof(PenLineCap), typeFromHandle, PenLineCap.Square, new PropertyChangedCallback(Pen.DashCapPropertyChanged), new ValidateValueCallback(ValidateEnums.IsPenLineCapValid), false, null);
			Pen.LineJoinProperty = Animatable.RegisterProperty("LineJoin", typeof(PenLineJoin), typeFromHandle, PenLineJoin.Miter, new PropertyChangedCallback(Pen.LineJoinPropertyChanged), new ValidateValueCallback(ValidateEnums.IsPenLineJoinValid), false, null);
			Pen.MiterLimitProperty = Animatable.RegisterProperty("MiterLimit", typeof(double), typeFromHandle, 10.0, new PropertyChangedCallback(Pen.MiterLimitPropertyChanged), null, false, null);
			Pen.DashStyleProperty = Animatable.RegisterProperty("DashStyle", typeof(DashStyle), typeFromHandle, DashStyles.Solid, new PropertyChangedCallback(Pen.DashStylePropertyChanged), null, false, null);
		}

		// Token: 0x040012F5 RID: 4853
		public static readonly DependencyProperty BrushProperty;

		// Token: 0x040012F6 RID: 4854
		public static readonly DependencyProperty ThicknessProperty;

		// Token: 0x040012F7 RID: 4855
		public static readonly DependencyProperty StartLineCapProperty;

		// Token: 0x040012F8 RID: 4856
		public static readonly DependencyProperty EndLineCapProperty;

		// Token: 0x040012F9 RID: 4857
		public static readonly DependencyProperty DashCapProperty;

		// Token: 0x040012FA RID: 4858
		public static readonly DependencyProperty LineJoinProperty;

		// Token: 0x040012FB RID: 4859
		public static readonly DependencyProperty MiterLimitProperty;

		// Token: 0x040012FC RID: 4860
		public static readonly DependencyProperty DashStyleProperty;

		// Token: 0x040012FD RID: 4861
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040012FE RID: 4862
		internal const double c_Thickness = 1.0;

		// Token: 0x040012FF RID: 4863
		internal const PenLineCap c_StartLineCap = PenLineCap.Flat;

		// Token: 0x04001300 RID: 4864
		internal const PenLineCap c_EndLineCap = PenLineCap.Flat;

		// Token: 0x04001301 RID: 4865
		internal const PenLineCap c_DashCap = PenLineCap.Square;

		// Token: 0x04001302 RID: 4866
		internal const PenLineJoin c_LineJoin = PenLineJoin.Miter;

		// Token: 0x04001303 RID: 4867
		internal const double c_MiterLimit = 10.0;

		// Token: 0x04001304 RID: 4868
		internal static DashStyle s_DashStyle = DashStyles.Solid;
	}
}
