using System;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020006F9 RID: 1785
	public abstract class AffineTransform3D : Transform3D
	{
		// Token: 0x060044EB RID: 17643 RVA: 0x000C7F75 File Offset: 0x000C6575
		internal AffineTransform3D()
		{
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x060044EC RID: 17644 RVA: 0x0016ED61 File Offset: 0x0016D361
		public override bool IsAffine
		{
			get
			{
				base.ReadPreamble();
				return true;
			}
		}

		// Token: 0x060044ED RID: 17645 RVA: 0x0016ED6A File Offset: 0x0016D36A
		public new AffineTransform3D Clone()
		{
			return (AffineTransform3D)base.Clone();
		}

		// Token: 0x060044EE RID: 17646 RVA: 0x0016ED77 File Offset: 0x0016D377
		public new AffineTransform3D CloneCurrentValue()
		{
			return (AffineTransform3D)base.CloneCurrentValue();
		}
	}
}
