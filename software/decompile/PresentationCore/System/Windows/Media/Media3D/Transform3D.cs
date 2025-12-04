using System;
using System.Windows.Media.Composition;
using MS.Internal.Media3D;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001D0 RID: 464
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class Transform3D : GeneralTransform3D, DUCE.IResource
	{
		// Token: 0x060016EA RID: 5866 RVA: 0x000C8297 File Offset: 0x000C6897
		internal Transform3D()
		{
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000C829F File Offset: 0x000C689F
		public new Point3D Transform(Point3D point)
		{
			return base.Transform(point);
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x000C82A8 File Offset: 0x000C68A8
		public Vector3D Transform(Vector3D vector)
		{
			return this.Value.Transform(vector);
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x000C82C4 File Offset: 0x000C68C4
		public Point4D Transform(Point4D point)
		{
			return this.Value.Transform(point);
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x000C82E0 File Offset: 0x000C68E0
		public void Transform(Point3D[] points)
		{
			this.Value.Transform(points);
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x000C82FC File Offset: 0x000C68FC
		public void Transform(Vector3D[] vectors)
		{
			this.Value.Transform(vectors);
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000C8318 File Offset: 0x000C6918
		public void Transform(Point4D[] points)
		{
			this.Value.Transform(points);
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000C8334 File Offset: 0x000C6934
		public override bool TryTransform(Point3D inPoint, out Point3D result)
		{
			result = this.Value.Transform(inPoint);
			return true;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000C8357 File Offset: 0x000C6957
		public override Rect3D TransformBounds(Rect3D rect)
		{
			return M3DUtil.ComputeTransformedAxisAlignedBoundingBox(ref rect, this);
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x000C8364 File Offset: 0x000C6964
		public override GeneralTransform3D Inverse
		{
			get
			{
				base.ReadPreamble();
				Matrix3D value = this.Value;
				if (!value.HasInverse)
				{
					return null;
				}
				value.Invert();
				return new MatrixTransform3D(value);
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		internal override Transform3D AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				return this;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x000C8396 File Offset: 0x000C6996
		public static Transform3D Identity
		{
			get
			{
				if (Transform3D.s_identity == null)
				{
					MatrixTransform3D matrixTransform3D = new MatrixTransform3D();
					matrixTransform3D.Freeze();
					Transform3D.s_identity = matrixTransform3D;
				}
				return Transform3D.s_identity;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060016F6 RID: 5878
		public abstract bool IsAffine { get; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060016F7 RID: 5879
		public abstract Matrix3D Value { get; }

		// Token: 0x060016F8 RID: 5880
		internal abstract void Append(ref Matrix3D matrix);

		// Token: 0x060016F9 RID: 5881 RVA: 0x000C83B4 File Offset: 0x000C69B4
		public new Transform3D Clone()
		{
			return (Transform3D)base.Clone();
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000C83C1 File Offset: 0x000C69C1
		public new Transform3D CloneCurrentValue()
		{
			return (Transform3D)base.CloneCurrentValue();
		}

		// Token: 0x060016FB RID: 5883
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x060016FC RID: 5884 RVA: 0x000C83D0 File Offset: 0x000C69D0
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x060016FD RID: 5885
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x060016FE RID: 5886 RVA: 0x000C840C File Offset: 0x000C6A0C
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x060016FF RID: 5887
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06001700 RID: 5888 RVA: 0x000C8448 File Offset: 0x000C6A48
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06001701 RID: 5889
		internal abstract int GetChannelCountCore();

		// Token: 0x06001702 RID: 5890 RVA: 0x000C8484 File Offset: 0x000C6A84
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06001703 RID: 5891
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06001704 RID: 5892 RVA: 0x000C848C File Offset: 0x000C6A8C
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x04000E4E RID: 3662
		private static Transform3D s_identity;
	}
}
