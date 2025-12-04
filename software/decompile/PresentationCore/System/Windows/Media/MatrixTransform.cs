using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200011F RID: 287
	public sealed class MatrixTransform : Transform
	{
		// Token: 0x06000E68 RID: 3688 RVA: 0x000A9F88 File Offset: 0x000A8588
		public MatrixTransform()
		{
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x000A9F90 File Offset: 0x000A8590
		public MatrixTransform(double m11, double m12, double m21, double m22, double offsetX, double offsetY)
		{
			this.Matrix = new Matrix(m11, m12, m21, m22, offsetX, offsetY);
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x000A9FAC File Offset: 0x000A85AC
		public MatrixTransform(Matrix matrix)
		{
			this.Matrix = matrix;
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000A9FBB File Offset: 0x000A85BB
		public override Matrix Value
		{
			get
			{
				base.ReadPreamble();
				return this.Matrix;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x000A9FCC File Offset: 0x000A85CC
		internal override bool IsIdentity
		{
			get
			{
				return this.Matrix.IsIdentity && base.CanFreeze;
			}
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x000A9FF1 File Offset: 0x000A85F1
		internal override bool CanSerializeToString()
		{
			return base.CanFreeze;
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x000A9FF9 File Offset: 0x000A85F9
		internal override string ConvertToString(string format, IFormatProvider provider)
		{
			if (!this.CanSerializeToString())
			{
				return base.ConvertToString(format, provider);
			}
			return ((IFormattable)this.Matrix).ToString(format, provider);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x000AA020 File Offset: 0x000A8620
		internal override void TransformRect(ref Rect rect)
		{
			Matrix matrix = this.Matrix;
			MatrixUtil.TransformRect(ref rect, ref matrix);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000AA03C File Offset: 0x000A863C
		internal override void MultiplyValueByMatrix(ref Matrix result, ref Matrix matrixToMultiplyBy)
		{
			result = this.Matrix;
			MatrixUtil.MultiplyMatrix(ref result, ref matrixToMultiplyBy);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x000AA051 File Offset: 0x000A8651
		public new MatrixTransform Clone()
		{
			return (MatrixTransform)base.Clone();
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x000AA05E File Offset: 0x000A865E
		public new MatrixTransform CloneCurrentValue()
		{
			return (MatrixTransform)base.CloneCurrentValue();
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x000AA06B File Offset: 0x000A866B
		private static void MatrixPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MatrixTransform)d).PropertyChanged(MatrixTransform.MatrixProperty);
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x000AA07D File Offset: 0x000A867D
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x000AA08F File Offset: 0x000A868F
		public Matrix Matrix
		{
			get
			{
				return (Matrix)base.GetValue(MatrixTransform.MatrixProperty);
			}
			set
			{
				base.SetValueInternal(MatrixTransform.MatrixProperty, value);
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x000AA0A2 File Offset: 0x000A86A2
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixTransform();
		}

		// Token: 0x06000E77 RID: 3703 RVA: 0x000AA0AC File Offset: 0x000A86AC
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.ResourceHandle animationResourceHandle = base.GetAnimationResourceHandle(MatrixTransform.MatrixProperty, channel);
				DUCE.MILCMD_MATRIXTRANSFORM milcmd_MATRIXTRANSFORM;
				milcmd_MATRIXTRANSFORM.Type = MILCMD.MilCmdMatrixTransform;
				milcmd_MATRIXTRANSFORM.Handle = this._duceResource.GetHandle(channel);
				if (animationResourceHandle.IsNull)
				{
					milcmd_MATRIXTRANSFORM.Matrix = CompositionResourceManager.MatrixToMilMatrix3x2D(this.Matrix);
				}
				milcmd_MATRIXTRANSFORM.hMatrixAnimations = animationResourceHandle;
				channel.SendCommand((byte*)(&milcmd_MATRIXTRANSFORM), sizeof(DUCE.MILCMD_MATRIXTRANSFORM));
			}
		}

		// Token: 0x06000E78 RID: 3704 RVA: 0x000AA12D File Offset: 0x000A872D
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MATRIXTRANSFORM))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000E79 RID: 3705 RVA: 0x000AA15B File Offset: 0x000A875B
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x000AA172 File Offset: 0x000A8772
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x000AA180 File Offset: 0x000A8780
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x000AA18D File Offset: 0x000A878D
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x000AA19C File Offset: 0x000A879C
		static MatrixTransform()
		{
			Type typeFromHandle = typeof(MatrixTransform);
			MatrixTransform.MatrixProperty = Animatable.RegisterProperty("Matrix", typeof(Matrix), typeFromHandle, default(Matrix), new PropertyChangedCallback(MatrixTransform.MatrixPropertyChanged), null, true, null);
		}

		// Token: 0x04000AFE RID: 2814
		public static readonly DependencyProperty MatrixProperty;

		// Token: 0x04000AFF RID: 2815
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000B00 RID: 2816
		internal static Matrix s_Matrix;
	}
}
