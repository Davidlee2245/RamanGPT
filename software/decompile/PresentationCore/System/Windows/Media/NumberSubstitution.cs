using System;
using System.ComponentModel;
using System.Globalization;
using MS.Internal.FontCache;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000245 RID: 581
	public class NumberSubstitution
	{
		// Token: 0x06001B36 RID: 6966 RVA: 0x000D89B7 File Offset: 0x000D6FB7
		public NumberSubstitution()
		{
			this._source = NumberCultureSource.Text;
			this._cultureOverride = null;
			this._substitution = NumberSubstitutionMethod.AsCulture;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000D89D4 File Offset: 0x000D6FD4
		public NumberSubstitution(NumberCultureSource source, CultureInfo cultureOverride, NumberSubstitutionMethod substitution)
		{
			this._source = source;
			this._cultureOverride = NumberSubstitution.ThrowIfInvalidCultureOverride(cultureOverride);
			this._substitution = substitution;
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001B38 RID: 6968 RVA: 0x000D89F6 File Offset: 0x000D6FF6
		// (set) Token: 0x06001B39 RID: 6969 RVA: 0x000D89FE File Offset: 0x000D6FFE
		public NumberCultureSource CultureSource
		{
			get
			{
				return this._source;
			}
			set
			{
				if (value > NumberCultureSource.Override)
				{
					throw new InvalidEnumArgumentException("CultureSource", (int)value, typeof(NumberCultureSource));
				}
				this._source = value;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001B3A RID: 6970 RVA: 0x000D8A21 File Offset: 0x000D7021
		// (set) Token: 0x06001B3B RID: 6971 RVA: 0x000D8A29 File Offset: 0x000D7029
		[TypeConverter(typeof(CultureInfoIetfLanguageTagConverter))]
		public CultureInfo CultureOverride
		{
			get
			{
				return this._cultureOverride;
			}
			set
			{
				this._cultureOverride = NumberSubstitution.ThrowIfInvalidCultureOverride(value);
			}
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x000D8A37 File Offset: 0x000D7037
		private static CultureInfo ThrowIfInvalidCultureOverride(CultureInfo culture)
		{
			if (!NumberSubstitution.IsValidCultureOverride(culture))
			{
				throw new ArgumentException(SR.Get("SpecificNumberCultureRequired"));
			}
			return culture;
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x000D8A52 File Offset: 0x000D7052
		private static bool IsValidCultureOverride(CultureInfo culture)
		{
			return culture == null || (!culture.IsNeutralCulture && !culture.Equals(CultureInfo.InvariantCulture));
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x000D8A71 File Offset: 0x000D7071
		private static bool IsValidCultureOverrideValue(object value)
		{
			return NumberSubstitution.IsValidCultureOverride((CultureInfo)value);
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001B3F RID: 6975 RVA: 0x000D8A7E File Offset: 0x000D707E
		// (set) Token: 0x06001B40 RID: 6976 RVA: 0x000D8A86 File Offset: 0x000D7086
		public NumberSubstitutionMethod Substitution
		{
			get
			{
				return this._substitution;
			}
			set
			{
				if (value > NumberSubstitutionMethod.Traditional)
				{
					throw new InvalidEnumArgumentException("Substitution", (int)value, typeof(NumberSubstitutionMethod));
				}
				this._substitution = value;
			}
		}

		// Token: 0x06001B41 RID: 6977 RVA: 0x000D8AA9 File Offset: 0x000D70A9
		public static void SetCultureSource(DependencyObject target, NumberCultureSource value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(NumberSubstitution.CultureSourceProperty, value);
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x000D8ACA File Offset: 0x000D70CA
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static NumberCultureSource GetCultureSource(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (NumberCultureSource)target.GetValue(NumberSubstitution.CultureSourceProperty);
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x000D8AEA File Offset: 0x000D70EA
		public static void SetCultureOverride(DependencyObject target, CultureInfo value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(NumberSubstitution.CultureOverrideProperty, value);
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x000D8B06 File Offset: 0x000D7106
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		[TypeConverter(typeof(CultureInfoIetfLanguageTagConverter))]
		public static CultureInfo GetCultureOverride(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (CultureInfo)target.GetValue(NumberSubstitution.CultureOverrideProperty);
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000D8B26 File Offset: 0x000D7126
		public static void SetSubstitution(DependencyObject target, NumberSubstitutionMethod value)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(NumberSubstitution.SubstitutionProperty, value);
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000D8B47 File Offset: 0x000D7147
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static NumberSubstitutionMethod GetSubstitution(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (NumberSubstitutionMethod)target.GetValue(NumberSubstitution.SubstitutionProperty);
		}

		// Token: 0x06001B47 RID: 6983 RVA: 0x000D8B68 File Offset: 0x000D7168
		public override int GetHashCode()
		{
			int hash = (int)(HashFn.HashMultiply((int)this._source) + this._substitution);
			if (this._cultureOverride != null)
			{
				hash = HashFn.HashMultiply(hash) + this._cultureOverride.GetHashCode();
			}
			return HashFn.HashScramble(hash);
		}

		// Token: 0x06001B48 RID: 6984 RVA: 0x000D8BAC File Offset: 0x000D71AC
		public override bool Equals(object obj)
		{
			NumberSubstitution numberSubstitution = obj as NumberSubstitution;
			if (numberSubstitution == null || this._source != numberSubstitution._source || this._substitution != numberSubstitution._substitution)
			{
				return false;
			}
			if (this._cultureOverride != null)
			{
				return this._cultureOverride.Equals(numberSubstitution._cultureOverride);
			}
			return numberSubstitution._cultureOverride == null;
		}

		// Token: 0x04001127 RID: 4391
		public static readonly DependencyProperty CultureSourceProperty = DependencyProperty.RegisterAttached("CultureSource", typeof(NumberCultureSource), typeof(NumberSubstitution));

		// Token: 0x04001128 RID: 4392
		public static readonly DependencyProperty CultureOverrideProperty = DependencyProperty.RegisterAttached("CultureOverride", typeof(CultureInfo), typeof(NumberSubstitution), null, new ValidateValueCallback(NumberSubstitution.IsValidCultureOverrideValue));

		// Token: 0x04001129 RID: 4393
		public static readonly DependencyProperty SubstitutionProperty = DependencyProperty.RegisterAttached("Substitution", typeof(NumberSubstitutionMethod), typeof(NumberSubstitution));

		// Token: 0x0400112A RID: 4394
		private NumberCultureSource _source;

		// Token: 0x0400112B RID: 4395
		private CultureInfo _cultureOverride;

		// Token: 0x0400112C RID: 4396
		private NumberSubstitutionMethod _substitution;
	}
}
