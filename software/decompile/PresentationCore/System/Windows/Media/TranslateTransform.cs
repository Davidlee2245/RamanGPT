using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200028C RID: 652
	public sealed class TranslateTransform : Transform
	{
		// Token: 0x06001C7B RID: 7291 RVA: 0x000A9F88 File Offset: 0x000A8588
		public TranslateTransform()
		{
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000DD414 File Offset: 0x000DBA14
		public TranslateTransform(double offsetX, double offsetY)
		{
			this.X = offsetX;
			this.Y = offsetY;
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000DD42C File Offset: 0x000DBA2C
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				Matrix identity = Matrix.Identity;
				identity.Translate(this.X, this.Y);
				return identity;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x000DD459 File Offset: 0x000DBA59
		internal override bool IsIdentity
		{
			get
			{
				return this.X == 0.0 && this.Y == 0.0 && base.CanFreeze;
			}
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x000DD485 File Offset: 0x000DBA85
		internal override void TransformRect(ref Rect rect)
		{
			if (!rect.IsEmpty)
			{
				rect.Offset(this.X, this.Y);
			}
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x000DD4A1 File Offset: 0x000DBAA1
		internal override void MultiplyValueByMatrix(ref Matrix result, ref Matrix matrixToMultiplyBy)
		{
			result = Matrix.Identity;
			result._offsetX = this.X;
			result._offsetY = this.Y;
			result._type = MatrixTypes.TRANSFORM_IS_TRANSLATION;
			MatrixUtil.MultiplyMatrix(ref result, ref matrixToMultiplyBy);
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x000DD4D4 File Offset: 0x000DBAD4
		public new TranslateTransform Clone()
		{
			return (TranslateTransform)base.Clone();
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x000DD4E1 File Offset: 0x000DBAE1
		public new TranslateTransform CloneCurrentValue()
		{
			return (TranslateTransform)base.CloneCurrentValue();
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x000DD4EE File Offset: 0x000DBAEE
		private static void XPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TranslateTransform)d).PropertyChanged(TranslateTransform.XProperty);
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x000DD500 File Offset: 0x000DBB00
		private static void YPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TranslateTransform)d).PropertyChanged(TranslateTransform.YProperty);
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000DD512 File Offset: 0x000DBB12
		// (set) Token: 0x06001C86 RID: 7302 RVA: 0x000DD524 File Offset: 0x000DBB24
		public double X
		{
			get
			{
				return (double)base.GetValue(TranslateTransform.XProperty);
			}
			set
			{
				base.SetValueInternal(TranslateTransform.XProperty, value);
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x000DD537 File Offset: 0x000DBB37
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x000DD549 File Offset: 0x000DBB49
		public double Y
		{
			get
			{
				return (double)base.GetValue(TranslateTransform.YProperty);
			}
			set
			{
				base.SetValueInternal(TranslateTransform.YProperty, value);
			}
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x000DD55C File Offset: 0x000DBB5C
		protected override Freezable CreateInstanceCore()
		{
			return new TranslateTransform();
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000DD564 File Offset: 0x000DBB64
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(TranslateTransform.XProperty, channel);
				DUCE.ResourceHandle animationResourceHandle2 = base.GetAnimationResourceHandle(TranslateTransform.YProperty, channel);
				DUCE.MILCMD_TRANSLATETRANSFORM milcmd_TRANSLATETRANSFORM;
				milcmd_TRANSLATETRANSFORM.Type = MILCMD.MilCmdTranslateTransform;
				milcmd_TRANSLATETRANSFORM.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_TRANSLATETRANSFORM.X = this.X;
				}
				milcmd_TRANSLATETRANSFORM.hXAnimations = animationResourceHandle;
				if (animationResourceHandle2.IsNull)
				{
					milcmd_TRANSLATETRANSFORM.Y = this.Y;
				}
				milcmd_TRANSLATETRANSFORM.hYAnimations = animationResourceHandle2;
				channel.SendCommand((byte*)(&milcmd_TRANSLATETRANSFORM), sizeof(DUCE.MILCMD_TRANSLATETRANSFORM));
			}
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x000DD60E File Offset: 0x000DBC0E
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_TRANSLATETRANSFORM))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x000DD63C File Offset: 0x000DBC3C
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x000DD653 File Offset: 0x000DBC53
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x000DD661 File Offset: 0x000DBC61
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06001C8F RID: 7311 RVA: 0x000DD66E File Offset: 0x000DBC6E
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x06001C90 RID: 7312 RVA: 0x000DD67C File Offset: 0x000DBC7C
		static TranslateTransform()
		{
			Type typeFromHandle = typeof(TranslateTransform);
			TranslateTransform.XProperty = Animatable.RegisterProperty("X", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(TranslateTransform.XPropertyChanged), null, true, null);
			TranslateTransform.YProperty = Animatable.RegisterProperty("Y", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(TranslateTransform.YPropertyChanged), null, true, null);
		}

		// Token: 0x040012F0 RID: 4848
		public static readonly DependencyProperty XProperty;

		// Token: 0x040012F1 RID: 4849
		public static readonly DependencyProperty YProperty;

		// Token: 0x040012F2 RID: 4850
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x040012F3 RID: 4851
		internal const double c_X = 0.0;

		// Token: 0x040012F4 RID: 4852
		internal const double c_Y = 0.0;
	}
}
