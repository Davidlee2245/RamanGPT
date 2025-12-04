using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Composition;
using System.Windows.Media.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020000B7 RID: 183
	[TypeConverter(typeof(TransformConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	[ValueSerializer(typeof(TransformValueSerializer))]
	public abstract class Transform : GeneralTransform, DUCE.IResource
	{
		// Token: 0x0600031E RID: 798 RVA: 0x0008C0BB File Offset: 0x0008A6BB
		internal Transform()
		{
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0008C0C3 File Offset: 0x0008A6C3
		public static Transform Identity
		{
			get
			{
				return System.Windows.Media.Transform.s_identity;
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0008C0CA File Offset: 0x0008A6CA
		private static Transform MakeIdentityTransform()
		{
			MatrixTransform matrixTransform = new MatrixTransform(Matrix.Identity);
			matrixTransform.Freeze();
			return matrixTransform;
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000321 RID: 801
		public abstract Matrix Value { get; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000322 RID: 802
		internal abstract bool IsIdentity { get; }

		// Token: 0x06000323 RID: 803 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool CanSerializeToString()
		{
			return false;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0008C0DC File Offset: 0x0008A6DC
		internal virtual void TransformRect(ref Rect rect)
		{
			Matrix value = this.Value;
			MatrixUtil.TransformRect(ref rect, ref value);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0008C0F8 File Offset: 0x0008A6F8
		internal virtual void MultiplyValueByMatrix(ref Matrix result, ref Matrix matrixToMultiplyBy)
		{
			result = this.Value;
			MatrixUtil.MultiplyMatrix(ref result, ref matrixToMultiplyBy);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0008C110 File Offset: 0x0008A710
		internal unsafe virtual void ConvertToD3DMATRIX(D3DMATRIX* milMatrix)
		{
			Matrix value = this.Value;
			MILUtilities.ConvertToD3DMATRIX(&value, milMatrix);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0008C12D File Offset: 0x0008A72D
		internal static void GetTransformValue(Transform transform, out Matrix currentTransformValue)
		{
			if (transform != null)
			{
				currentTransformValue = transform.Value;
				return;
			}
			currentTransformValue = Matrix.Identity;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0008C14C File Offset: 0x0008A74C
		public override bool TryTransform(Point inPoint, out Point result)
		{
			result = this.Value.Transform(inPoint);
			return true;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0008C16F File Offset: 0x0008A76F
		public override Rect TransformBounds(Rect rect)
		{
			this.TransformRect(ref rect);
			return rect;
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0008C17C File Offset: 0x0008A77C
		public override GeneralTransform Inverse
		{
			get
			{
				base.ReadPreamble();
				Matrix value = this.Value;
				if (!value.HasInverse)
				{
					return null;
				}
				value.Invert();
				return new MatrixTransform(value);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0008C1AE File Offset: 0x0008A7AE
		internal override Transform AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				return this;
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0008C1B1 File Offset: 0x0008A7B1
		public new Transform Clone()
		{
			return (Transform)base.Clone();
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0008C1BE File Offset: 0x0008A7BE
		public new Transform CloneCurrentValue()
		{
			return (Transform)base.CloneCurrentValue();
		}

		// Token: 0x0600032E RID: 814
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x0600032F RID: 815 RVA: 0x0008C1CC File Offset: 0x0008A7CC
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x06000330 RID: 816
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x06000331 RID: 817 RVA: 0x0008C208 File Offset: 0x0008A808
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x06000332 RID: 818
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x06000333 RID: 819 RVA: 0x0008C244 File Offset: 0x0008A844
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x06000334 RID: 820
		internal abstract int GetChannelCountCore();

		// Token: 0x06000335 RID: 821 RVA: 0x0008C280 File Offset: 0x0008A880
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x06000336 RID: 822
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x06000337 RID: 823 RVA: 0x0008C288 File Offset: 0x0008A888
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0008C294 File Offset: 0x0008A894
		public static Transform Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			return Parsers.ParseTransform(source, invariantEnglishUS);
		}

		// Token: 0x04000467 RID: 1127
		private static Transform s_identity = System.Windows.Media.Transform.MakeIdentityTransform();
	}
}
