using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200028B RID: 651
	public sealed class ScaleTransform : Transform
	{
		// Token: 0x06001C5E RID: 7262 RVA: 0x000A9F88 File Offset: 0x000A8588
		public ScaleTransform()
		{
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000DCEF2 File Offset: 0x000DB4F2
		public ScaleTransform(double scaleX, double scaleY)
		{
			this.ScaleX = scaleX;
			this.ScaleY = scaleY;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000DCF08 File Offset: 0x000DB508
		public ScaleTransform(double scaleX, double scaleY, double centerX, double centerY) : this(scaleX, scaleY)
		{
			this.CenterX = centerX;
			this.CenterY = centerY;
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001C61 RID: 7265 RVA: 0x000DCF24 File Offset: 0x000DB524
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				Matrix result = default(Matrix);
				result.ScaleAt(this.ScaleX, this.ScaleY, this.CenterX, this.CenterY);
				return result;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001C62 RID: 7266 RVA: 0x000DCF5F File Offset: 0x000DB55F
		internal override bool IsIdentity
		{
			get
			{
				return this.ScaleX == 1.0 && this.ScaleY == 1.0 && base.CanFreeze;
			}
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000DCF8C File Offset: 0x000DB58C
		internal override void TransformRect(ref Rect rect)
		{
			if (rect.IsEmpty)
			{
				return;
			}
			double scaleX = this.ScaleX;
			double scaleY = this.ScaleY;
			double centerX = this.CenterX;
			double centerY = this.CenterY;
			bool flag = centerX != 0.0 || centerY != 0.0;
			if (flag)
			{
				rect.X -= centerX;
				rect.Y -= centerY;
			}
			rect.Scale(scaleX, scaleY);
			if (flag)
			{
				rect.X += centerX;
				rect.Y += centerY;
			}
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000DD024 File Offset: 0x000DB624
		internal override void MultiplyValueByMatrix(ref Matrix result, ref Matrix matrixToMultiplyBy)
		{
			result = Matrix.Identity;
			result._m11 = this.ScaleX;
			result._m22 = this.ScaleY;
			double centerX = this.CenterX;
			double centerY = this.CenterY;
			result._type = MatrixTypes.TRANSFORM_IS_SCALING;
			if (centerX != 0.0 || centerY != 0.0)
			{
				result._offsetX = centerX - centerX * result._m11;
				result._offsetY = centerY - centerY * result._m22;
				result._type |= MatrixTypes.TRANSFORM_IS_TRANSLATION;
			}
			MatrixUtil.MultiplyMatrix(ref result, ref matrixToMultiplyBy);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000DD0B3 File Offset: 0x000DB6B3
		public new ScaleTransform Clone()
		{
			return (ScaleTransform)base.Clone();
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000DD0C0 File Offset: 0x000DB6C0
		public new ScaleTransform CloneCurrentValue()
		{
			return (ScaleTransform)base.CloneCurrentValue();
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x000DD0CD File Offset: 0x000DB6CD
		private static void ScaleXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ScaleTransform)d).PropertyChanged(ScaleTransform.ScaleXProperty);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000DD0DF File Offset: 0x000DB6DF
		private static void ScaleYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ScaleTransform)d).PropertyChanged(ScaleTransform.ScaleYProperty);
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000DD0F1 File Offset: 0x000DB6F1
		private static void CenterXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ScaleTransform)d).PropertyChanged(ScaleTransform.CenterXProperty);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000DD103 File Offset: 0x000DB703
		private static void CenterYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((ScaleTransform)d).PropertyChanged(ScaleTransform.CenterYProperty);
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001C6B RID: 7275 RVA: 0x000DD115 File Offset: 0x000DB715
		// (set) Token: 0x06001C6C RID: 7276 RVA: 0x000DD127 File Offset: 0x000DB727
		public double ScaleX
		{
			get
			{
				return (double)base.GetValue(ScaleTransform.ScaleXProperty);
			}
			set
			{
				base.SetValueInternal(ScaleTransform.ScaleXProperty, value);
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001C6D RID: 7277 RVA: 0x000DD13A File Offset: 0x000DB73A
		// (set) Token: 0x06001C6E RID: 7278 RVA: 0x000DD14C File Offset: 0x000DB74C
		public double ScaleY
		{
			get
			{
				return (double)base.GetValue(ScaleTransform.ScaleYProperty);
			}
			set
			{
				base.SetValueInternal(ScaleTransform.ScaleYProperty, value);
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000DD15F File Offset: 0x000DB75F
		// (set) Token: 0x06001C70 RID: 7280 RVA: 0x000DD171 File Offset: 0x000DB771
		public double CenterX
		{
			get
			{
				return (double)base.GetValue(ScaleTransform.CenterXProperty);
			}
			set
			{
				base.SetValueInternal(ScaleTransform.CenterXProperty, value);
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000DD184 File Offset: 0x000DB784
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x000DD196 File Offset: 0x000DB796
		public double CenterY
		{
			get
			{
				return (double)base.GetValue(ScaleTransform.CenterYProperty);
			}
			set
			{
				base.SetValueInternal(ScaleTransform.CenterYProperty, value);
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000DD1A9 File Offset: 0x000DB7A9
		protected override Freezable CreateInstanceCore()
		{
			return new ScaleTransform();
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000DD1B0 File Offset: 0x000DB7B0
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(ScaleTransform.ScaleXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(ScaleTransform.ScaleYProperty, channel);
				DUCE.ResourceHandle animationResourceHandle3 = base.GetAnimationResourceHandle(ScaleTransform.CenterXProperty, channel);
				DUCE.ResourceHandle animationResourceHandle4 = base.GetAnimationResourceHandle(ScaleTransform.CenterYProperty, channel);
				DUCE.MILCMD_SCALETRANSFORM milcmd_SCALETRANSFORM;
				milcmd_SCALETRANSFORM.Type = MILCMD.MilCmdScaleTransform;
				milcmd_SCALETRANSFORM.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_SCALETRANSFORM.ScaleX = this.ScaleX;
				}
				milcmd_SCALETRANSFORM.hScaleXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_SCALETRANSFORM.ScaleY = this.ScaleY;
				}
				milcmd_SCALETRANSFORM.hScaleYAnimations = animationResourceHandle2;
				if (animationResourceHandle3.IsNull)
				{
					milcmd_SCALETRANSFORM.CenterX = this.CenterX;
				}
				milcmd_SCALETRANSFORM.hCenterXAnimations = animationResourceHandle3;
				if (animationResourceHandle4.IsNull)
				{
					milcmd_SCALETRANSFORM.CenterY = this.CenterY;
				}
				milcmd_SCALETRANSFORM.hCenterYAnimations = animationResourceHandle4;
				channel.SendCommand((byte*)(&milcmd_SCALETRANSFORM), sizeof(DUCE.MILCMD_SCALETRANSFORM));
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000DD2B0 File Offset: 0x000DB8B0
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_SCALETRANSFORM))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000DD2DE File Offset: 0x000DB8DE
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000DD2F5 File Offset: 0x000DB8F5
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000DD303 File Offset: 0x000DB903
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000DD310 File Offset: 0x000DB910
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000DD320 File Offset: 0x000DB920
		static ScaleTransform()
		{
			Type typeFromHandle = typeof(ScaleTransform);
			ScaleTransform.ScaleXProperty = Animatable.RegisterProperty("ScaleX", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(ScaleTransform.ScaleXPropertyChanged), null, true, null);
			ScaleTransform.ScaleYProperty = Animatable.RegisterProperty("ScaleY", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(ScaleTransform.ScaleYPropertyChanged), null, true, null);
			ScaleTransform.CenterXProperty = Animatable.RegisterProperty("CenterX", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(ScaleTransform.CenterXPropertyChanged), null, true, null);
			ScaleTransform.CenterYProperty = Animatable.RegisterProperty("CenterY", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(ScaleTransform.CenterYPropertyChanged), null, true, null);
		}

		// Token: 0x040012E7 RID: 4839
		public static readonly DependencyProperty ScaleXProperty;

		// Token: 0x040012E8 RID: 4840
		public static readonly DependencyProperty ScaleYProperty;

		// Token: 0x040012E9 RID: 4841
		public static readonly DependencyProperty CenterXProperty;

		// Token: 0x040012EA RID: 4842
		public static readonly DependencyProperty CenterYProperty;

		// Token: 0x040012EB RID: 4843
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040012EC RID: 4844
		internal const double c_ScaleX = 1.0;

		// Token: 0x040012ED RID: 4845
		internal const double c_ScaleY = 1.0;

		// Token: 0x040012EE RID: 4846
		internal const double c_CenterX = 0.0;

		// Token: 0x040012EF RID: 4847
		internal const double c_CenterY = 0.0;
	}
}
