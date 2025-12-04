using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media
{
	// Token: 0x02000670 RID: 1648
	public sealed class LinearGradientBrush : GradientBrush
	{
		// Token: 0x06004111 RID: 16657 RVA: 0x00163C74 File Offset: 0x00162274
		public LinearGradientBrush()
		{
		}

		// Token: 0x06004112 RID: 16658 RVA: 0x00163C7C File Offset: 0x0016227C
		public LinearGradientBrush(Color startColor, Color endColor, double angle)
		{
			this.EndPoint = this.EndPointFromAngle(angle);
			base.GradientStops.Add(new GradientStop(startColor, 0.0));
			base.GradientStops.Add(new GradientStop(endColor, 1.0));
		}

		// Token: 0x06004113 RID: 16659 RVA: 0x00163CD0 File Offset: 0x001622D0
		public LinearGradientBrush(Color startColor, Color endColor, Point startPoint, Point endPoint)
		{
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
			base.GradientStops.Add(new GradientStop(startColor, 0.0));
			base.GradientStops.Add(new GradientStop(endColor, 1.0));
		}

		// Token: 0x06004114 RID: 16660 RVA: 0x00163D26 File Offset: 0x00162326
		public LinearGradientBrush(GradientStopCollection gradientStopCollection) : base(gradientStopCollection)
		{
		}

		// Token: 0x06004115 RID: 16661 RVA: 0x00163D2F File Offset: 0x0016232F
		public LinearGradientBrush(GradientStopCollection gradientStopCollection, double angle) : base(gradientStopCollection)
		{
			this.EndPoint = this.EndPointFromAngle(angle);
		}

		// Token: 0x06004116 RID: 16662 RVA: 0x00163D45 File Offset: 0x00162345
		public LinearGradientBrush(GradientStopCollection gradientStopCollection, Point startPoint, Point endPoint) : base(gradientStopCollection)
		{
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
		}

		// Token: 0x06004117 RID: 16663 RVA: 0x00163D5C File Offset: 0x0016235C
		private unsafe void ManualUpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				Transform transform = base.Transform;
				Transform relativeTransform = base.RelativeTransform;
				GradientStopCollection gradientStops = base.GradientStops;
				DUCE.ResourceHandle hTransform;
				if (transform == null || transform == Transform.Identity)
				{
					hTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hTransform = ((DUCE.IResource)transform).GetHandle(channel);
				}
				DUCE.ResourceHandle hRelativeTransform;
				if (relativeTransform == null || relativeTransform == Transform.Identity)
				{
					hRelativeTransform = DUCE.ResourceHandle.Null;
				}
				else
				{
					hRelativeTransform = ((DUCE.IResource)relativeTransform).GetHandle(channel);
				}
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(Brush.OpacityProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(LinearGradientBrush.StartPointProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(LinearGradientBrush.EndPointProperty, channel);
				DUCE.MILCMD_LINEARGRADIENTBRUSH milcmd_LINEARGRADIENTBRUSH;
				milcmd_LINEARGRADIENTBRUSH.Type = MILCMD.MilCmdLinearGradientBrush;
				milcmd_LINEARGRADIENTBRUSH.Handle = this._duceResource.GetHandle(channel);
				double opacity = base.Opacity;
				DUCE.CopyBytes((byte*)(&milcmd_LINEARGRADIENTBRUSH.Opacity), (byte*)(&opacity), 8);
				milcmd_LINEARGRADIENTBRUSH.hOpacityAnimations = animationResourceHandle;
				milcmd_LINEARGRADIENTBRUSH.hTransform = hTransform;
				milcmd_LINEARGRADIENTBRUSH.hRelativeTransform = hRelativeTransform;
				milcmd_LINEARGRADIENTBRUSH.ColorInterpolationMode = base.ColorInterpolationMode;
				milcmd_LINEARGRADIENTBRUSH.MappingMode = base.MappingMode;
				milcmd_LINEARGRADIENTBRUSH.SpreadMethod = base.SpreadMethod;
				Point startPoint = this.StartPoint;
				DUCE.CopyBytes((byte*)(&milcmd_LINEARGRADIENTBRUSH.StartPoint), (byte*)(&startPoint), 16);
				milcmd_LINEARGRADIENTBRUSH.hStartPointAnimations = animationResourceHandle2;
				Point endPoint = this.EndPoint;
				DUCE.CopyBytes((byte*)(&milcmd_LINEARGRADIENTBRUSH.EndPoint), (byte*)(&endPoint), 16);
				milcmd_LINEARGRADIENTBRUSH.hEndPointAnimations = animationResourceHandle3;
				int num = (gradientStops == null) ? 0 : gradientStops.Count;
				milcmd_LINEARGRADIENTBRUSH.GradientStopsSize = (uint)(sizeof(DUCE.MIL_GRADIENTSTOP) * num);
				channel.BeginCommand((byte*)(&milcmd_LINEARGRADIENTBRUSH), sizeof(DUCE.MILCMD_LINEARGRADIENTBRUSH), sizeof(DUCE.MIL_GRADIENTSTOP) * num);
				for (int i = 0; i < num; i++)
				{
					GradientStop gradientStop = gradientStops.Internal_GetItem(i);
					double offset = gradientStop.Offset;
					DUCE.MIL_GRADIENTSTOP mil_GRADIENTSTOP;
					DUCE.CopyBytes((byte*)(&mil_GRADIENTSTOP.Position), (byte*)(&offset), 8);
					mil_GRADIENTSTOP.Color = CompositionResourceManager.ColorToMilColorF(gradientStop.Color);
					channel.AppendCommandData((byte*)(&mil_GRADIENTSTOP), sizeof(DUCE.MIL_GRADIENTSTOP));
				}
				channel.EndCommand();
			}
		}

		// Token: 0x06004118 RID: 16664 RVA: 0x00163F43 File Offset: 0x00162543
		private Point EndPointFromAngle(double angle)
		{
			angle = angle * 0.005555555555555556 * 3.141592653589793;
			return new Point(Math.Cos(angle), Math.Sin(angle));
		}

		// Token: 0x06004119 RID: 16665 RVA: 0x00163F6D File Offset: 0x0016256D
		public new LinearGradientBrush Clone()
		{
			return (LinearGradientBrush)base.Clone();
		}

		// Token: 0x0600411A RID: 16666 RVA: 0x00163F7A File Offset: 0x0016257A
		public new LinearGradientBrush CloneCurrentValue()
		{
			return (LinearGradientBrush)base.CloneCurrentValue();
		}

		// Token: 0x0600411B RID: 16667 RVA: 0x00163F87 File Offset: 0x00162587
		private static void StartPointPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((LinearGradientBrush)d).PropertyChanged(LinearGradientBrush.StartPointProperty);
		}

		// Token: 0x0600411C RID: 16668 RVA: 0x00163F99 File Offset: 0x00162599
		private static void EndPointPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((LinearGradientBrush)d).PropertyChanged(LinearGradientBrush.EndPointProperty);
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x0600411D RID: 16669 RVA: 0x00163FAB File Offset: 0x001625AB
		// (set) Token: 0x0600411E RID: 16670 RVA: 0x00163FBD File Offset: 0x001625BD
		public Point StartPoint
		{
			get
			{
				return (Point)base.GetValue(LinearGradientBrush.StartPointProperty);
			}
			set
			{
				base.SetValueInternal(LinearGradientBrush.StartPointProperty, value);
			}
		}

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x00163FD0 File Offset: 0x001625D0
		// (set) Token: 0x06004120 RID: 16672 RVA: 0x00163FE2 File Offset: 0x001625E2
		public Point EndPoint
		{
			get
			{
				return (Point)base.GetValue(LinearGradientBrush.EndPointProperty);
			}
			set
			{
				base.SetValueInternal(LinearGradientBrush.EndPointProperty, value);
			}
		}

		// Token: 0x06004121 RID: 16673 RVA: 0x00163FF5 File Offset: 0x001625F5
		protected override Freezable CreateInstanceCore()
		{
			return new LinearGradientBrush();
		}

		// Token: 0x06004122 RID: 16674 RVA: 0x00163FFC File Offset: 0x001625FC
		internal override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			this.ManualUpdateResource(channel, skipOnChannelCheck);
			base.UpdateResource(channel, skipOnChannelCheck);
		}

		// Token: 0x06004123 RID: 16675 RVA: 0x00164010 File Offset: 0x00162610
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_LINEARGRADIENTBRUSH))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).AddRefOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).AddRefOnChannel(channel);
				}
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004124 RID: 16676 RVA: 0x00164070 File Offset: 0x00162670
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				Transform transform = base.Transform;
				if (transform != null)
				{
					((DUCE.IResource)transform).ReleaseOnChannel(channel);
				}
				Transform relativeTransform = base.RelativeTransform;
				if (relativeTransform != null)
				{
					((DUCE.IResource)relativeTransform).ReleaseOnChannel(channel);
				}
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06004125 RID: 16677 RVA: 0x001640B4 File Offset: 0x001626B4
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06004126 RID: 16678 RVA: 0x001640C2 File Offset: 0x001626C2
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06004127 RID: 16679 RVA: 0x001640CF File Offset: 0x001626CF
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06004128 RID: 16680 RVA: 0x000B6CA1 File Offset: 0x000B52A1
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x06004129 RID: 16681 RVA: 0x001640E0 File Offset: 0x001626E0
		static LinearGradientBrush()
		{
			Type typeFromHandle = typeof(LinearGradientBrush);
			LinearGradientBrush.StartPointProperty = Animatable.RegisterProperty("StartPoint", typeof(Point), typeFromHandle, new Point(0.0, 0.0), new PropertyChangedCallback(LinearGradientBrush.StartPointPropertyChanged), null, true, null);
			LinearGradientBrush.EndPointProperty = Animatable.RegisterProperty("EndPoint", typeof(Point), typeFromHandle, new Point(1.0, 1.0), new PropertyChangedCallback(LinearGradientBrush.EndPointPropertyChanged), null, true, null);
		}

		// Token: 0x04002980 RID: 10624
		public static readonly DependencyProperty StartPointProperty;

		// Token: 0x04002981 RID: 10625
		public static readonly DependencyProperty EndPointProperty;

		// Token: 0x04002982 RID: 10626
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04002983 RID: 10627
		internal static Point s_StartPoint = new Point(0.0, 0.0);

		// Token: 0x04002984 RID: 10628
		internal static Point s_EndPoint = new Point(1.0, 1.0);
	}
}
