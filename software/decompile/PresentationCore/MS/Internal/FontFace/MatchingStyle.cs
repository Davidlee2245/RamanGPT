using System;
using System.Windows;

namespace MS.Internal.FontFace
{
	// Token: 0x02000149 RID: 329
	internal struct MatchingStyle
	{
		// Token: 0x0600114D RID: 4429 RVA: 0x000B26C4 File Offset: 0x000B0CC4
		internal MatchingStyle(FontStyle style, FontWeight weight, FontStretch stretch)
		{
			this._vector = new MatchingStyle.Vector((double)(stretch.ToOpenTypeStretch() - FontStretches.Normal.ToOpenTypeStretch()) * 11.0, (double)style.GetStyleForInternalConstruction() * 7.0, (double)(weight.ToOpenTypeWeight() - FontWeights.Normal.ToOpenTypeWeight()) / 100.0 * 5.0);
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x000B2738 File Offset: 0x000B0D38
		public static bool operator ==(MatchingStyle l, MatchingStyle r)
		{
			return l._vector == r._vector;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x000B274B File Offset: 0x000B0D4B
		public static bool operator !=(MatchingStyle l, MatchingStyle r)
		{
			return l._vector != r._vector;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000B275E File Offset: 0x000B0D5E
		public override bool Equals(object o)
		{
			return o != null && o is MatchingStyle && this == (MatchingStyle)o;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000B2780 File Offset: 0x000B0D80
		public override int GetHashCode()
		{
			return this._vector.GetHashCode();
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x000B2793 File Offset: 0x000B0D93
		internal static bool IsBetterMatch(MatchingStyle target, MatchingStyle best, ref MatchingStyle matching)
		{
			return matching.IsBetterMatch(target, best);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x000B27A0 File Offset: 0x000B0DA0
		internal bool IsBetterMatch(MatchingStyle target, MatchingStyle best)
		{
			double lengthSquared = (this._vector - target._vector).LengthSquared;
			double lengthSquared2 = (best._vector - target._vector).LengthSquared;
			if (lengthSquared < lengthSquared2)
			{
				return true;
			}
			if (lengthSquared == lengthSquared2)
			{
				double num = MatchingStyle.Vector.DotProduct(this._vector, target._vector);
				double num2 = MatchingStyle.Vector.DotProduct(best._vector, target._vector);
				if (num > num2)
				{
					return true;
				}
				if (num == num2 && (this._vector.X > best._vector.X || (this._vector.X == best._vector.X && (this._vector.Y > best._vector.Y || (this._vector.Y == best._vector.Y && this._vector.Z > best._vector.Z)))))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000BC2 RID: 3010
		private MatchingStyle.Vector _vector;

		// Token: 0x04000BC3 RID: 3011
		private const double FontWeightScale = 5.0;

		// Token: 0x04000BC4 RID: 3012
		private const double FontStyleScale = 7.0;

		// Token: 0x04000BC5 RID: 3013
		private const double FontStretchScale = 11.0;

		// Token: 0x020002C6 RID: 710
		private struct Vector
		{
			// Token: 0x06001E57 RID: 7767 RVA: 0x000E41C0 File Offset: 0x000E27C0
			internal Vector(double x, double y, double z)
			{
				this._x = x;
				this._y = y;
				this._z = z;
			}

			// Token: 0x170005FF RID: 1535
			// (get) Token: 0x06001E58 RID: 7768 RVA: 0x000E41D7 File Offset: 0x000E27D7
			internal double X
			{
				get
				{
					return this._x;
				}
			}

			// Token: 0x17000600 RID: 1536
			// (get) Token: 0x06001E59 RID: 7769 RVA: 0x000E41DF File Offset: 0x000E27DF
			internal double Y
			{
				get
				{
					return this._y;
				}
			}

			// Token: 0x17000601 RID: 1537
			// (get) Token: 0x06001E5A RID: 7770 RVA: 0x000E41E7 File Offset: 0x000E27E7
			internal double Z
			{
				get
				{
					return this._z;
				}
			}

			// Token: 0x17000602 RID: 1538
			// (get) Token: 0x06001E5B RID: 7771 RVA: 0x000E41EF File Offset: 0x000E27EF
			internal double LengthSquared
			{
				get
				{
					return this._x * this._x + this._y * this._y + this._z * this._z;
				}
			}

			// Token: 0x06001E5C RID: 7772 RVA: 0x000E421A File Offset: 0x000E281A
			internal static double DotProduct(MatchingStyle.Vector l, MatchingStyle.Vector r)
			{
				return l._x * r._x + l._y * r._y + l._z * r._z;
			}

			// Token: 0x06001E5D RID: 7773 RVA: 0x000E4245 File Offset: 0x000E2845
			public static MatchingStyle.Vector operator -(MatchingStyle.Vector l, MatchingStyle.Vector r)
			{
				return new MatchingStyle.Vector(l._x - r._x, l._y - r._y, l._z - r._z);
			}

			// Token: 0x06001E5E RID: 7774 RVA: 0x000E4273 File Offset: 0x000E2873
			public static bool operator ==(MatchingStyle.Vector l, MatchingStyle.Vector r)
			{
				return l._x == r._x && l._y == r._y && l._z == r._z;
			}

			// Token: 0x06001E5F RID: 7775 RVA: 0x000E42A1 File Offset: 0x000E28A1
			public static bool operator !=(MatchingStyle.Vector l, MatchingStyle.Vector r)
			{
				return !(l == r);
			}

			// Token: 0x06001E60 RID: 7776 RVA: 0x000E42B0 File Offset: 0x000E28B0
			public override bool Equals(object o)
			{
				if (o == null)
				{
					return false;
				}
				if (o is MatchingStyle.Vector)
				{
					MatchingStyle.Vector r = (MatchingStyle.Vector)o;
					return this == r;
				}
				return false;
			}

			// Token: 0x06001E61 RID: 7777 RVA: 0x000E42DF File Offset: 0x000E28DF
			public override int GetHashCode()
			{
				return this._x.GetHashCode() ^ this._y.GetHashCode() ^ this._z.GetHashCode();
			}

			// Token: 0x0400149D RID: 5277
			private double _x;

			// Token: 0x0400149E RID: 5278
			private double _y;

			// Token: 0x0400149F RID: 5279
			private double _z;
		}
	}
}
