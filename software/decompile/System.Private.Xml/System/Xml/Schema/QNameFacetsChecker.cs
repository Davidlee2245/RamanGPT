using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x02000327 RID: 807
	internal class QNameFacetsChecker : FacetsChecker
	{
		// Token: 0x06002056 RID: 8278 RVA: 0x00111640 File Offset: 0x00110240
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			XmlQualifiedName value2 = (XmlQualifiedName)datatype.ValueConverter.ChangeType(value, typeof(XmlQualifiedName));
			return this.CheckValueFacets(value2, datatype);
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x00111674 File Offset: 0x00110274
		internal override Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype)
		{
			RestrictionFacets restriction = datatype.Restriction;
			RestrictionFlags restrictionFlags = (restriction != null) ? restriction.Flags : ((RestrictionFlags)0);
			if (restrictionFlags != (RestrictionFlags)0)
			{
				string text = value.ToString();
				int length = text.Length;
				if ((restrictionFlags & RestrictionFlags.Length) != (RestrictionFlags)0 && restriction.Length != length)
				{
					return new XmlSchemaException(SR.Sch_LengthConstraintFailed, string.Empty);
				}
				if ((restrictionFlags & RestrictionFlags.MinLength) != (RestrictionFlags)0 && length < restriction.MinLength)
				{
					return new XmlSchemaException(SR.Sch_MinLengthConstraintFailed, string.Empty);
				}
				if ((restrictionFlags & RestrictionFlags.MaxLength) != (RestrictionFlags)0 && restriction.MaxLength < length)
				{
					return new XmlSchemaException(SR.Sch_MaxLengthConstraintFailed, string.Empty);
				}
				if ((restrictionFlags & RestrictionFlags.Enumeration) != (RestrictionFlags)0 && !this.MatchEnumeration(value, restriction.Enumeration))
				{
					return new XmlSchemaException(SR.Sch_EnumerationConstraintFailed, string.Empty);
				}
			}
			return null;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x00111729 File Offset: 0x00110329
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return this.MatchEnumeration((XmlQualifiedName)datatype.ValueConverter.ChangeType(value, typeof(XmlQualifiedName)), enumeration);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x00111750 File Offset: 0x00110350
		private bool MatchEnumeration(XmlQualifiedName value, ArrayList enumeration)
		{
			for (int i = 0; i < enumeration.Count; i++)
			{
				if (value.Equals((XmlQualifiedName)enumeration[i]))
				{
					return true;
				}
			}
			return false;
		}
	}
}
