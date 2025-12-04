using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x0200032B RID: 811
	internal class UnionFacetsChecker : FacetsChecker
	{
		// Token: 0x06002064 RID: 8292 RVA: 0x00111984 File Offset: 0x00110584
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			RestrictionFacets restriction = datatype.Restriction;
			RestrictionFlags restrictionFlags = (restriction != null) ? restriction.Flags : ((RestrictionFlags)0);
			if ((restrictionFlags & RestrictionFlags.Enumeration) != (RestrictionFlags)0 && !this.MatchEnumeration(value, restriction.Enumeration, datatype))
			{
				return new XmlSchemaException(SR.Sch_EnumerationConstraintFailed, string.Empty);
			}
			return null;
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x00111950 File Offset: 0x00110550
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			for (int i = 0; i < enumeration.Count; i++)
			{
				if (datatype.Compare(value, enumeration[i]) == 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
