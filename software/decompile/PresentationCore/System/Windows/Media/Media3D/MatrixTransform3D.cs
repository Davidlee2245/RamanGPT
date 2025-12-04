using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001CE RID: 462
	public sealed class MatrixTransform3D : Transform3D
	{
		// Token: 0x060016CC RID: 5836 RVA: 0x000C7F75 File Offset: 0x000C6575
		public MatrixTransform3D()
		{
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000C7F7D File Offset: 0x000C657D
		public MatrixTransform3D(Matrix3D matrix)
		{
			this.Matrix = matrix;
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x000C7F8C File Offset: 0x000C658C
		public override Matrix3D Value
		{
			get
			{
				return this.Matrix;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x000C7F94 File Offset: 0x000C6594
		public override bool IsAffine
		{
			get
			{
				return this.Matrix.IsAffine;
			}
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x000C7FAF File Offset: 0x000C65AF
		internal override void Append(ref Matrix3D matrix)
		{
			matrix *= this.Matrix;
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000C7FC8 File Offset: 0x000C65C8
		public new MatrixTransform3D Clone()
		{
			return (MatrixTransform3D)base.Clone();
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x000C7FD5 File Offset: 0x000C65D5
		public new MatrixTransform3D CloneCurrentValue()
		{
			return (MatrixTransform3D)base.CloneCurrentValue();
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x000C7FE2 File Offset: 0x000C65E2
		private static void MatrixPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((MatrixTransform3D)d).PropertyChanged(MatrixTransform3D.MatrixProperty);
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060016D4 RID: 5844 RVA: 0x000C7FF4 File Offset: 0x000C65F4
		// (set) Token: 0x060016D5 RID: 5845 RVA: 0x000C8006 File Offset: 0x000C6606
		public Matrix3D Matrix
		{
			get
			{
				return (Matrix3D)base.GetValue(MatrixTransform3D.MatrixProperty);
			}
			set
			{
				base.SetValueInternal(MatrixTransform3D.MatrixProperty, value);
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x000C8019 File Offset: 0x000C6619
		protected override Freezable CreateInstanceCore()
		{
			return new MatrixTransform3D();
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000C8020 File Offset: 0x000C6620
		internal unsafe override void UpdateResource(DUCE.Channel channel, bool skipOnChannelCheck)
		{
			if (skipOnChannelCheck || this._duceResource.IsOnChannel(channel))
			{
				base.UpdateResource(channel, skipOnChannelCheck);
				DUCE.MILCMD_MATRIXTRANSFORM3D milcmd_MATRIXTRANSFORM3D;
				milcmd_MATRIXTRANSFORM3D.Type = MILCMD.MilCmdMatrixTransform3D;
				milcmd_MATRIXTRANSFORM3D.Handle = this._duceResource.GetHandle(channel);
				milcmd_MATRIXTRANSFORM3D.matrix = CompositionResourceManager.Matrix3DToD3DMATRIX(this.Matrix);
				channel.SendCommand((byte*)(&milcmd_MATRIXTRANSFORM3D), sizeof(DUCE.MILCMD_MATRIXTRANSFORM3D));
			}
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x000C8083 File Offset: 0x000C6683
		internal override DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.CreateOrAddRefOnChannel(this, channel, DUCE.ResourceType.TYPE_MATRIXTRANSFORM3D))
			{
				this.AddRefOnChannelAnimations(channel);
				this.UpdateResource(channel, true);
			}
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000C80B1 File Offset: 0x000C66B1
		internal override void ReleaseOnChannelCore(DUCE.Channel channel)
		{
			if (this._duceResource.ReleaseOnChannel(channel))
			{
				this.ReleaseOnChannelAnimations(channel);
			}
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x000C80C8 File Offset: 0x000C66C8
		internal override DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel)
		{
			return this._duceResource.GetHandle(channel);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x000C80D6 File Offset: 0x000C66D6
		internal override int GetChannelCountCore()
		{
			return this._duceResource.GetChannelCount();
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000C80E3 File Offset: 0x000C66E3
		internal override DUCE.Channel GetChannelCore(int index)
		{
			return this._duceResource.GetChannel(index);
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060016DD RID: 5853 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000C80F4 File Offset: 0x000C66F4
		static MatrixTransform3D()
		{
			Type typeFromHandle = typeof(MatrixTransform3D);
			MatrixTransform3D.MatrixProperty = Animatable.RegisterProperty("Matrix", typeof(Matrix3D), typeFromHandle, Matrix3D.Identity, new PropertyChangedCallback(MatrixTransform3D.MatrixPropertyChanged), null, false, null);
		}

		// Token: 0x04000E45 RID: 3653
		public static readonly DependencyProperty MatrixProperty;

		// Token: 0x04000E46 RID: 3654
		internal DUCE.MultiChannelResource _duceResource;

		// Token: 0x04000E47 RID: 3655
		internal static Matrix3D s_Matrix = Matrix3D.Identity;
	}
}
