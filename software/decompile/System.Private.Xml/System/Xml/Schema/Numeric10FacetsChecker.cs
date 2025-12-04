using System;
using System.Collections;
using System.Globalization;

namespace System.Xml.Schema
{
	// Token: 0x02000322 RID: 802
	internal class Numeric10FacetsChecker : FacetsChecker
	{
		// Token: 0x06002035 RID: 8245 RVA: 0x00110C5C File Offset: 0x0010F85C
		internal Numeric10FacetsChecker(decimal minVal, decimal maxVal)
		{
			this._minValue = minVal;
			this._maxValue = maxVal;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x00110C74 File Offset: 0x0010F874
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			decimal value2 = datatype.ValueConverter.ToDecimal(value);
			return this.CheckValueFacets(value2, datatype);
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x00110C98 File Offset: 0x0010F898
		internal override Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype)
		{
			RestrictionFacets restriction = datatype.Restriction;
			RestrictionFlags restrictionFlags = (restriction != null) ? restriction.Flags : ((RestrictionFlags)0);
			XmlValueConverter valueConverter = datatype.ValueConverter;
			if (value > this._maxValue || value < this._minValue)
			{
				return new OverflowException(SR.Format(SR.XmlConvert_Overflow, value.ToString(CultureInfo.InvariantCulture), datatype.TypeCodeString));
			}
			if (restrictionFlags == (RestrictionFlags)0)
			{
				return null;
			}
			if ((restrictionFlags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && value > valueConverter.ToDecimal(restriction.MaxInclusive))
			{
				return new XmlSchemaException(SR.Sch_MaxInclusiveConstraintFailed, string.Empty);
			}
			if ((restrictionFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && value >= valueConverter.ToDecimal(restriction.MaxExclusive))
			{
				return new XmlSchemaException(SR.Sch_MaxExclusiveConstraintFailed, string.Empty);
			}
			if ((restrictionFlags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && value < valueConverter.ToDecimal(restriction.MinInclusive))
			{
				return new XmlSchemaException(SR.Sch_MinInclusiveConstraintFailed, string.Empty);
			}
			if ((restrictionFlags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && value <= valueConverter.ToDecimal(restriction.MinExclusive))
			{
				return new XmlSchemaException(SR.Sch_MinExclusiveConstraintFailed, string.Empty);
			}
			if ((restrictionFlags & RestrictionFlags.Enumeration) != (RestrictionFlags)0 && !this.MatchEnumeration(value, restriction.Enumeration, valueConverter))
			{
				return new XmlSchemaException(SR.Sch_EnumerationConstraintFailed, string.Empty);
			}
			return this.CheckTotalAndFractionDigits(value, restriction.TotalDigits, restriction.FractionDigits, (restrictionFlags & RestrictionFlags.TotalDigits) > (RestrictionFlags)0, (restrictionFlags & RestrictionFlags.FractionDigits) > (RestrictionFlags)0);
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x00110E04 File Offset: 0x0010FA04
		internal override Exception CheckValueFacets(long value, XmlSchemaDatatype datatype)
		{
			decimal value2 = value;
			return this.CheckValueFacets(value2, datatype);
		}

		// Token: 0x06002039 RID: 8249 RVA: 0x00110E20 File Offset: 0x0010FA20
		internal override Exception CheckValueFacets(int value, XmlSchemaDatatype datatype)
		{
			decimal value2 = value;
			return this.CheckValueFacets(value2, datatype);
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x00110E3C File Offset: 0x0010FA3C
		internal override Exception CheckValueFacets(short value, XmlSchemaDatatype datatype)
		{
			decimal value2 = value;
			return this.CheckValueFacets(value2, datatype);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x00110E58 File Offset: 0x0010FA58
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return this.MatchEnumeration(datatype.ValueConverter.ToDecimal(value), enumeration, datatype.ValueConverter);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x00110E74 File Offset: 0x0010FA74
		internal bool MatchEnumeration(decimal value, ArrayList enumeration, XmlValueConverter valueConverter)
		{
			for (int i = 0; i < enumeration.Count; i++)
			{
				if (value == valueConverter.ToDecimal(enumeration[i]))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600203D RID: 8253 RVA: 0x00110EAC File Offset: 0x0010FAAC
		internal Exception CheckTotalAndFractionDigits(decimal value, int totalDigits, int fractionDigits, bool checkTotal, bool checkFraction)
		{
			decimal d = FacetsChecker.Power(10, totalDigits) - 1m;
			int num = 0;
			if (value < 0m)
			{
				value = decimal.Negate(value);
			}
			while (decimal.Truncate(value) != value)
			{
				value *= 10m;
				num++;
			}
			if (checkTotal && (value > d || num > totalDigits))
			{
				return new XmlSchemaException(SR.Sch_TotalDigitsConstraintFailed, string.Empty);
			}
			if (checkFraction && num > fractionDigits)
			{
				return new XmlSchemaException(SR.Sch_FractionDigitsConstraintFailed, string.Empty);
			}
			return null;
		}

		// Token: 0x040010FE RID: 4350
		private readonly decimal _maxValue;

		// Token: 0x040010FF RID: 4351
		private readonly decimal _minValue;
	}
}
