using System;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001D7 RID: 471
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class GeneralTransform3D : Animatable, IFormattable
	{
		// Token: 0x06001757 RID: 5975 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		internal GeneralTransform3D()
		{
		}

		// Token: 0x06001758 RID: 5976
		public abstract bool TryTransform(Point3D inPoint, out Point3D result);

		// Token: 0x06001759 RID: 5977 RVA: 0x000C8D30 File Offset: 0x000C7330
		public Point3D Transform(Point3D point)
		{
			Point3D result;
			if (!this.TryTransform(point, out result))
			{
				throw new InvalidOperationException(SR.Get("GeneralTransform_TransformFailed", null));
			}
			return result;
		}

		// Token: 0x0600175A RID: 5978
		public abstract Rect3D TransformBounds(Rect3D rect);

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x0600175B RID: 5979
		public abstract GeneralTransform3D Inverse { get; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x0600175C RID: 5980
		internal abstract Transform3D AffineTransform { [FriendAccessAllowed] get; }

		// Token: 0x0600175D RID: 5981 RVA: 0x000C8D5A File Offset: 0x000C735A
		public new GeneralTransform3D Clone()
		{
			return (GeneralTransform3D)base.Clone();
		}

		// Token: 0x0600175E RID: 5982 RVA: 0x000C8D67 File Offset: 0x000C7367
		public new GeneralTransform3D CloneCurrentValue()
		{
			return (GeneralTransform3D)base.CloneCurrentValue();
		}

		// Token: 0x0600175F RID: 5983 RVA: 0x000C8D74 File Offset: 0x000C7374
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000C8D84 File Offset: 0x000C7384
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x000C8D94 File Offset: 0x000C7394
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}
	}
}
