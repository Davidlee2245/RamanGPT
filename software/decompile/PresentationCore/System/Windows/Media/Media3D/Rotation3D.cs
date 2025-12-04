using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000392 RID: 914
	public abstract class Rotation3D : Animatable, IFormattable, DUCE.IResource
	{
		// Token: 0x060025D3 RID: 9683 RVA: 0x001093D5 File Offset: 0x001079D5
		static Rotation3D()
		{
			Rotation3D.s_identity.Freeze();
		}

		// Token: 0x060025D4 RID: 9684 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal Rotation3D()
		{
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x060025D5 RID: 9685 RVA: 0x001093EB File Offset: 0x001079EB
		public static Rotation3D Identity
		{
			get
			{
				return Rotation3D.s_identity;
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x060025D6 RID: 9686
		internal abstract Quaternion InternalQuaternion { get; }

		// Token: 0x060025D7 RID: 9687 RVA: 0x001093F2 File Offset: 0x001079F2
		public new Rotation3D Clone()
		{
			return (Rotation3D)base.Clone();
		}

		// Token: 0x060025D8 RID: 9688 RVA: 0x001093FF File Offset: 0x001079FF
		public new Rotation3D CloneCurrentValue()
		{
			return (Rotation3D)base.CloneCurrentValue();
		}

		// Token: 0x060025D9 RID: 9689
		internal abstract DUCE.ResourceHandle AddRefOnChannelCore(DUCE.Channel channel);

		// Token: 0x060025DA RID: 9690 RVA: 0x0010940C File Offset: 0x00107A0C
		DUCE.ResourceHandle DUCE.IResource.AddRefOnChannel(DUCE.Channel channel)
		{
			DUCE.ResourceHandle result;
			using (CompositionEngineLock.Acquire())
			{
				result = this.AddRefOnChannelCore(channel);
			}
			return result;
		}

		// Token: 0x060025DB RID: 9691
		internal abstract void ReleaseOnChannelCore(DUCE.Channel channel);

		// Token: 0x060025DC RID: 9692 RVA: 0x00109448 File Offset: 0x00107A48
		void DUCE.IResource.ReleaseOnChannel(DUCE.Channel channel)
		{
			using (CompositionEngineLock.Acquire())
			{
				this.ReleaseOnChannelCore(channel);
			}
		}

		// Token: 0x060025DD RID: 9693
		internal abstract DUCE.ResourceHandle GetHandleCore(DUCE.Channel channel);

		// Token: 0x060025DE RID: 9694 RVA: 0x00109484 File Offset: 0x00107A84
		DUCE.ResourceHandle DUCE.IResource.GetHandle(DUCE.Channel channel)
		{
			DUCE.ResourceHandle handleCore;
			using (CompositionEngineLock.Acquire())
			{
				handleCore = this.GetHandleCore(channel);
			}
			return handleCore;
		}

		// Token: 0x060025DF RID: 9695
		internal abstract int GetChannelCountCore();

		// Token: 0x060025E0 RID: 9696 RVA: 0x001094C0 File Offset: 0x00107AC0
		int DUCE.IResource.GetChannelCount()
		{
			return this.GetChannelCountCore();
		}

		// Token: 0x060025E1 RID: 9697
		internal abstract DUCE.Channel GetChannelCore(int index);

		// Token: 0x060025E2 RID: 9698 RVA: 0x001094C8 File Offset: 0x00107AC8
		DUCE.Channel DUCE.IResource.GetChannel(int index)
		{
			return this.GetChannelCore(index);
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x001094D1 File Offset: 0x00107AD1
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x001094E1 File Offset: 0x00107AE1
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x001094F1 File Offset: 0x00107AF1
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}

		// Token: 0x04001BCB RID: 7115
		private static readonly Rotation3D s_identity = new QuaternionRotation3D();
	}
}
