using System;
using System.Windows.Media.Animation;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020000BA RID: 186
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public abstract class GeneralTransform : Animatable, IFormattable
	{
		// Token: 0x060003C1 RID: 961
		public abstract bool TryTransform(Point inPoint, out Point result);

		// Token: 0x060003C2 RID: 962 RVA: 0x0008EB58 File Offset: 0x0008D158
		public Point Transform(Point point)
		{
			Point result;
			if (!this.TryTransform(point, out result))
			{
				throw new InvalidOperationException(SR.Get("GeneralTransform_TransformFailed", null));
			}
			return result;
		}

		// Token: 0x060003C3 RID: 963
		public abstract Rect TransformBounds(Rect rect);

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003C4 RID: 964
		public abstract GeneralTransform Inverse { get; }

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x000884F9 File Offset: 0x00086AF9
		internal virtual Transform AffineTransform
		{
			[FriendAccessAllowed]
			get
			{
				return null;
			}
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0008EB82 File Offset: 0x0008D182
		public new GeneralTransform Clone()
		{
			return (GeneralTransform)base.Clone();
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0008EB8F File Offset: 0x0008D18F
		public new GeneralTransform CloneCurrentValue()
		{
			return (GeneralTransform)base.CloneCurrentValue();
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0008EB9C File Offset: 0x0008D19C
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0008EBAC File Offset: 0x0008D1AC
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0008EBBC File Offset: 0x0008D1BC
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0008EBCC File Offset: 0x0008D1CC
		internal virtual string ConvertToString(string format, IFormatProvider provider)
		{
			return base.ToString();
		}
	}
}
