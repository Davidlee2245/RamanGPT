using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;

namespace System.Xml.Schema
{
	// Token: 0x0200031F RID: 799
	internal abstract class FacetsChecker
	{
		// Token: 0x06002009 RID: 8201 RVA: 0x0010F38C File Offset: 0x0010DF8C
		internal virtual Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype)
		{
			this.CheckWhitespaceFacets(ref parseString, datatype);
			return this.CheckPatternFacets(datatype.Restriction, parseString);
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600200C RID: 8204 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(byte[] value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x0007140A File Offset: 0x0007000A
		internal virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype)
		{
			return null;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x0010F3A4 File Offset: 0x0010DFA4
		internal void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype)
		{
			RestrictionFacets restriction = datatype.Restriction;
			XmlSchemaDatatypeVariety variety = datatype.Variety;
			if (variety != XmlSchemaDatatypeVariety.Atomic)
			{
				if (variety == XmlSchemaDatatypeVariety.List)
				{
					s = s.Trim();
					return;
				}
			}
			else
			{
				if (datatype.BuiltInWhitespaceFacet == XmlSchemaWhiteSpace.Collapse)
				{
					s = XmlComplianceUtil.NonCDataNormalize(s);
					return;
				}
				if (datatype.BuiltInWhitespaceFacet == XmlSchemaWhiteSpace.Replace)
				{
					s = XmlComplianceUtil.CDataNormalize(s);
					return;
				}
				if (restriction != null && (restriction.Flags & RestrictionFlags.WhiteSpace) != (RestrictionFlags)0)
				{
					if (restriction.WhiteSpace == XmlSchemaWhiteSpace.Replace)
					{
						s = XmlComplianceUtil.CDataNormalize(s);
						return;
					}
					if (restriction.WhiteSpace == XmlSchemaWhiteSpace.Collapse)
					{
						s = XmlComplianceUtil.NonCDataNormalize(s);
					}
				}
			}
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x0010F42C File Offset: 0x0010E02C
		internal Exception CheckPatternFacets(RestrictionFacets restriction, string value)
		{
			if (restriction != null && (restriction.Flags & RestrictionFlags.Pattern) != (RestrictionFlags)0)
			{
				for (int i = 0; i < restriction.Patterns.Count; i++)
				{
					Regex regex = (Regex)restriction.Patterns[i];
					if (!regex.IsMatch(value))
					{
						return new XmlSchemaException(SR.Sch_PatternConstraintFailed, string.Empty);
					}
				}
			}
			return null;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00070238 File Offset: 0x0006EE38
		internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			return false;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x0010F488 File Offset: 0x0010E088
		internal virtual RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable)
		{
			RestrictionFacets restrictionFacets = new RestrictionFacets();
			FacetsChecker.FacetsCompiler facetsCompiler = new FacetsChecker.FacetsCompiler(datatype, restrictionFacets);
			for (int i = 0; i < facets.Count; i++)
			{
				XmlSchemaFacet xmlSchemaFacet = (XmlSchemaFacet)facets[i];
				if (xmlSchemaFacet.Value == null)
				{
					throw new XmlSchemaException(SR.Sch_InvalidFacet, xmlSchemaFacet);
				}
				IXmlNamespaceResolver nsmgr = new SchemaNamespaceManager(xmlSchemaFacet);
				switch (xmlSchemaFacet.FacetType)
				{
				case FacetType.Length:
					facetsCompiler.CompileLengthFacet(xmlSchemaFacet);
					break;
				case FacetType.MinLength:
					facetsCompiler.CompileMinLengthFacet(xmlSchemaFacet);
					break;
				case FacetType.MaxLength:
					facetsCompiler.CompileMaxLengthFacet(xmlSchemaFacet);
					break;
				case FacetType.Pattern:
					facetsCompiler.CompilePatternFacet(xmlSchemaFacet as XmlSchemaPatternFacet);
					break;
				case FacetType.Whitespace:
					facetsCompiler.CompileWhitespaceFacet(xmlSchemaFacet);
					break;
				case FacetType.Enumeration:
					facetsCompiler.CompileEnumerationFacet(xmlSchemaFacet, nsmgr, nameTable);
					break;
				case FacetType.MinExclusive:
					facetsCompiler.CompileMinExclusiveFacet(xmlSchemaFacet);
					break;
				case FacetType.MinInclusive:
					facetsCompiler.CompileMinInclusiveFacet(xmlSchemaFacet);
					break;
				case FacetType.MaxExclusive:
					facetsCompiler.CompileMaxExclusiveFacet(xmlSchemaFacet);
					break;
				case FacetType.MaxInclusive:
					facetsCompiler.CompileMaxInclusiveFacet(xmlSchemaFacet);
					break;
				case FacetType.TotalDigits:
					facetsCompiler.CompileTotalDigitsFacet(xmlSchemaFacet);
					break;
				case FacetType.FractionDigits:
					facetsCompiler.CompileFractionDigitsFacet(xmlSchemaFacet);
					break;
				default:
					throw new XmlSchemaException(SR.Sch_UnknownFacet, xmlSchemaFacet);
				}
			}
			facetsCompiler.FinishFacetCompile();
			facetsCompiler.CompileFacetCombinations();
			return restrictionFacets;
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x0010F5C8 File Offset: 0x0010E1C8
		internal static decimal Power(int x, int y)
		{
			decimal num = 1m;
			decimal d = x;
			if (y > 28)
			{
				return decimal.MaxValue;
			}
			for (int i = 0; i < y; i++)
			{
				num *= d;
			}
			return num;
		}

		// Token: 0x02000320 RID: 800
		private struct FacetsCompiler
		{
			// Token: 0x0600201C RID: 8220 RVA: 0x0010F608 File Offset: 0x0010E208
			public FacetsCompiler(DatatypeImplementation baseDatatype, RestrictionFacets restriction)
			{
				this._firstPattern = true;
				this._regStr = null;
				this._pattern_facet = null;
				this._datatype = baseDatatype;
				this._derivedRestriction = restriction;
				this._baseFlags = ((this._datatype.Restriction != null) ? this._datatype.Restriction.Flags : ((RestrictionFlags)0));
				this._baseFixedFlags = ((this._datatype.Restriction != null) ? this._datatype.Restriction.FixedFlags : ((RestrictionFlags)0));
				this._validRestrictionFlags = this._datatype.ValidRestrictionFlags;
				this._nonNegativeInt = DatatypeImplementation.GetSimpleTypeFromTypeCode(XmlTypeCode.NonNegativeInteger).Datatype;
				this._builtInEnum = ((!(this._datatype is Datatype_union) && !(this._datatype is Datatype_List)) ? this._datatype.TypeCode : XmlTypeCode.None);
				this._builtInType = ((this._builtInEnum > XmlTypeCode.None) ? DatatypeImplementation.GetSimpleTypeFromTypeCode(this._builtInEnum).Datatype : this._datatype);
			}

			// Token: 0x0600201D RID: 8221 RVA: 0x0010F6FC File Offset: 0x0010E2FC
			internal void CompileLengthFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.Length, SR.Sch_LengthFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.Length, SR.Sch_DupLengthFacet);
				this._derivedRestriction.Length = XmlBaseConverter.DecimalToInt32((decimal)this.ParseFacetValue(this._nonNegativeInt, facet, SR.Sch_LengthFacetInvalid, null, null));
				if ((this._baseFixedFlags & RestrictionFlags.Length) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.Length, this._derivedRestriction.Length))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				if ((this._baseFlags & RestrictionFlags.Length) != (RestrictionFlags)0 && this._datatype.Restriction.Length < this._derivedRestriction.Length)
				{
					throw new XmlSchemaException(SR.Sch_LengthGtBaseLength, facet);
				}
				if ((this._baseFlags & RestrictionFlags.MinLength) != (RestrictionFlags)0 && this._datatype.Restriction.MinLength > this._derivedRestriction.Length)
				{
					throw new XmlSchemaException(SR.Sch_MaxMinLengthBaseLength, facet);
				}
				if ((this._baseFlags & RestrictionFlags.MaxLength) != (RestrictionFlags)0 && this._datatype.Restriction.MaxLength < this._derivedRestriction.Length)
				{
					throw new XmlSchemaException(SR.Sch_MaxMinLengthBaseLength, facet);
				}
				this.SetFlag(facet, RestrictionFlags.Length);
			}

			// Token: 0x0600201E RID: 8222 RVA: 0x0010F838 File Offset: 0x0010E438
			internal void CompileMinLengthFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MinLength, SR.Sch_MinLengthFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MinLength, SR.Sch_DupMinLengthFacet);
				this._derivedRestriction.MinLength = XmlBaseConverter.DecimalToInt32((decimal)this.ParseFacetValue(this._nonNegativeInt, facet, SR.Sch_MinLengthFacetInvalid, null, null));
				if ((this._baseFixedFlags & RestrictionFlags.MinLength) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MinLength, this._derivedRestriction.MinLength))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				if ((this._baseFlags & RestrictionFlags.MinLength) != (RestrictionFlags)0 && this._datatype.Restriction.MinLength > this._derivedRestriction.MinLength)
				{
					throw new XmlSchemaException(SR.Sch_MinLengthGtBaseMinLength, facet);
				}
				if ((this._baseFlags & RestrictionFlags.Length) != (RestrictionFlags)0 && this._datatype.Restriction.Length < this._derivedRestriction.MinLength)
				{
					throw new XmlSchemaException(SR.Sch_MaxMinLengthBaseLength, facet);
				}
				this.SetFlag(facet, RestrictionFlags.MinLength);
			}

			// Token: 0x0600201F RID: 8223 RVA: 0x0010F940 File Offset: 0x0010E540
			internal void CompileMaxLengthFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MaxLength, SR.Sch_MaxLengthFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MaxLength, SR.Sch_DupMaxLengthFacet);
				this._derivedRestriction.MaxLength = XmlBaseConverter.DecimalToInt32((decimal)this.ParseFacetValue(this._nonNegativeInt, facet, SR.Sch_MaxLengthFacetInvalid, null, null));
				if ((this._baseFixedFlags & RestrictionFlags.MaxLength) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MaxLength, this._derivedRestriction.MaxLength))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				if ((this._baseFlags & RestrictionFlags.MaxLength) != (RestrictionFlags)0 && this._datatype.Restriction.MaxLength < this._derivedRestriction.MaxLength)
				{
					throw new XmlSchemaException(SR.Sch_MaxLengthGtBaseMaxLength, facet);
				}
				if ((this._baseFlags & RestrictionFlags.Length) != (RestrictionFlags)0 && this._datatype.Restriction.Length > this._derivedRestriction.MaxLength)
				{
					throw new XmlSchemaException(SR.Sch_MaxMinLengthBaseLength, facet);
				}
				this.SetFlag(facet, RestrictionFlags.MaxLength);
			}

			// Token: 0x06002020 RID: 8224 RVA: 0x0010FA48 File Offset: 0x0010E648
			internal void CompilePatternFacet(XmlSchemaPatternFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.Pattern, SR.Sch_PatternFacetProhibited);
				if (this._firstPattern)
				{
					this._regStr = new StringBuilder();
					this._regStr.Append('(');
					this._regStr.Append(facet.Value);
					this._pattern_facet = facet;
					this._firstPattern = false;
				}
				else
				{
					this._regStr.Append(")|(");
					this._regStr.Append(facet.Value);
				}
				this.SetFlag(facet, RestrictionFlags.Pattern);
			}

			// Token: 0x06002021 RID: 8225 RVA: 0x0010FAD0 File Offset: 0x0010E6D0
			internal void CompileEnumerationFacet(XmlSchemaFacet facet, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.Enumeration, SR.Sch_EnumerationFacetProhibited);
				if (this._derivedRestriction.Enumeration == null)
				{
					this._derivedRestriction.Enumeration = new ArrayList();
				}
				this._derivedRestriction.Enumeration.Add(this.ParseFacetValue(this._datatype, facet, SR.Sch_EnumerationFacetInvalid, nsmgr, nameTable));
				this.SetFlag(facet, RestrictionFlags.Enumeration);
			}

			// Token: 0x06002022 RID: 8226 RVA: 0x0010FB38 File Offset: 0x0010E738
			internal void CompileWhitespaceFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.WhiteSpace, SR.Sch_WhiteSpaceFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.WhiteSpace, SR.Sch_DupWhiteSpaceFacet);
				if (facet.Value == "preserve")
				{
					this._derivedRestriction.WhiteSpace = XmlSchemaWhiteSpace.Preserve;
				}
				else if (facet.Value == "replace")
				{
					this._derivedRestriction.WhiteSpace = XmlSchemaWhiteSpace.Replace;
				}
				else
				{
					if (!(facet.Value == "collapse"))
					{
						throw new XmlSchemaException(SR.Sch_InvalidWhiteSpace, facet.Value, facet);
					}
					this._derivedRestriction.WhiteSpace = XmlSchemaWhiteSpace.Collapse;
				}
				if ((this._baseFixedFlags & RestrictionFlags.WhiteSpace) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.WhiteSpace, this._derivedRestriction.WhiteSpace))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				XmlSchemaWhiteSpace xmlSchemaWhiteSpace;
				if ((this._baseFlags & RestrictionFlags.WhiteSpace) != (RestrictionFlags)0)
				{
					xmlSchemaWhiteSpace = this._datatype.Restriction.WhiteSpace;
				}
				else
				{
					xmlSchemaWhiteSpace = this._datatype.BuiltInWhitespaceFacet;
				}
				if (xmlSchemaWhiteSpace == XmlSchemaWhiteSpace.Collapse && (this._derivedRestriction.WhiteSpace == XmlSchemaWhiteSpace.Replace || this._derivedRestriction.WhiteSpace == XmlSchemaWhiteSpace.Preserve))
				{
					throw new XmlSchemaException(SR.Sch_WhiteSpaceRestriction1, facet);
				}
				if (xmlSchemaWhiteSpace == XmlSchemaWhiteSpace.Replace && this._derivedRestriction.WhiteSpace == XmlSchemaWhiteSpace.Preserve)
				{
					throw new XmlSchemaException(SR.Sch_WhiteSpaceRestriction2, facet);
				}
				this.SetFlag(facet, RestrictionFlags.WhiteSpace);
			}

			// Token: 0x06002023 RID: 8227 RVA: 0x0010FC98 File Offset: 0x0010E898
			internal void CompileMaxInclusiveFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MaxInclusive, SR.Sch_MaxInclusiveFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MaxInclusive, SR.Sch_DupMaxInclusiveFacet);
				this._derivedRestriction.MaxInclusive = this.ParseFacetValue(this._builtInType, facet, SR.Sch_MaxInclusiveFacetInvalid, null, null);
				if ((this._baseFixedFlags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MaxInclusive, this._derivedRestriction.MaxInclusive))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				this.CheckValue(this._derivedRestriction.MaxInclusive, facet);
				this.SetFlag(facet, RestrictionFlags.MaxInclusive);
			}

			// Token: 0x06002024 RID: 8228 RVA: 0x0010FD3C File Offset: 0x0010E93C
			internal void CompileMaxExclusiveFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MaxExclusive, SR.Sch_MaxExclusiveFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MaxExclusive, SR.Sch_DupMaxExclusiveFacet);
				this._derivedRestriction.MaxExclusive = this.ParseFacetValue(this._builtInType, facet, SR.Sch_MaxExclusiveFacetInvalid, null, null);
				if ((this._baseFixedFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MaxExclusive, this._derivedRestriction.MaxExclusive))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				this.CheckValue(this._derivedRestriction.MaxExclusive, facet);
				this.SetFlag(facet, RestrictionFlags.MaxExclusive);
			}

			// Token: 0x06002025 RID: 8229 RVA: 0x0010FDEC File Offset: 0x0010E9EC
			internal void CompileMinInclusiveFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MinInclusive, SR.Sch_MinInclusiveFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MinInclusive, SR.Sch_DupMinInclusiveFacet);
				this._derivedRestriction.MinInclusive = this.ParseFacetValue(this._builtInType, facet, SR.Sch_MinInclusiveFacetInvalid, null, null);
				if ((this._baseFixedFlags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MinInclusive, this._derivedRestriction.MinInclusive))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				this.CheckValue(this._derivedRestriction.MinInclusive, facet);
				this.SetFlag(facet, RestrictionFlags.MinInclusive);
			}

			// Token: 0x06002026 RID: 8230 RVA: 0x0010FE9C File Offset: 0x0010EA9C
			internal void CompileMinExclusiveFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.MinExclusive, SR.Sch_MinExclusiveFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.MinExclusive, SR.Sch_DupMinExclusiveFacet);
				this._derivedRestriction.MinExclusive = this.ParseFacetValue(this._builtInType, facet, SR.Sch_MinExclusiveFacetInvalid, null, null);
				if ((this._baseFixedFlags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && !this._datatype.IsEqual(this._datatype.Restriction.MinExclusive, this._derivedRestriction.MinExclusive))
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				this.CheckValue(this._derivedRestriction.MinExclusive, facet);
				this.SetFlag(facet, RestrictionFlags.MinExclusive);
			}

			// Token: 0x06002027 RID: 8231 RVA: 0x0010FF4C File Offset: 0x0010EB4C
			internal void CompileTotalDigitsFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.TotalDigits, SR.Sch_TotalDigitsFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.TotalDigits, SR.Sch_DupTotalDigitsFacet);
				XmlSchemaDatatype datatype = DatatypeImplementation.GetSimpleTypeFromTypeCode(XmlTypeCode.PositiveInteger).Datatype;
				this._derivedRestriction.TotalDigits = XmlBaseConverter.DecimalToInt32((decimal)this.ParseFacetValue(datatype, facet, SR.Sch_TotalDigitsFacetInvalid, null, null));
				if ((this._baseFixedFlags & RestrictionFlags.TotalDigits) != (RestrictionFlags)0 && this._datatype.Restriction.TotalDigits != this._derivedRestriction.TotalDigits)
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				if ((this._baseFlags & RestrictionFlags.TotalDigits) != (RestrictionFlags)0 && this._derivedRestriction.TotalDigits > this._datatype.Restriction.TotalDigits)
				{
					throw new XmlSchemaException(SR.Sch_TotalDigitsMismatch, string.Empty);
				}
				this.SetFlag(facet, RestrictionFlags.TotalDigits);
			}

			// Token: 0x06002028 RID: 8232 RVA: 0x0011002C File Offset: 0x0010EC2C
			internal void CompileFractionDigitsFacet(XmlSchemaFacet facet)
			{
				this.CheckProhibitedFlag(facet, RestrictionFlags.FractionDigits, SR.Sch_FractionDigitsFacetProhibited);
				this.CheckDupFlag(facet, RestrictionFlags.FractionDigits, SR.Sch_DupFractionDigitsFacet);
				this._derivedRestriction.FractionDigits = XmlBaseConverter.DecimalToInt32((decimal)this.ParseFacetValue(this._nonNegativeInt, facet, SR.Sch_FractionDigitsFacetInvalid, null, null));
				if (this._derivedRestriction.FractionDigits != 0 && this._datatype.TypeCode != XmlTypeCode.Decimal)
				{
					throw new XmlSchemaException(SR.Sch_FractionDigitsFacetInvalid, SR.Sch_FractionDigitsNotOnDecimal, facet);
				}
				if ((this._baseFixedFlags & RestrictionFlags.FractionDigits) != (RestrictionFlags)0 && this._datatype.Restriction.FractionDigits != this._derivedRestriction.FractionDigits)
				{
					throw new XmlSchemaException(SR.Sch_FacetBaseFixed, facet);
				}
				if ((this._baseFlags & RestrictionFlags.FractionDigits) != (RestrictionFlags)0 && this._derivedRestriction.FractionDigits > this._datatype.Restriction.FractionDigits)
				{
					throw new XmlSchemaException(SR.Sch_FractionDigitsMismatch, string.Empty);
				}
				this.SetFlag(facet, RestrictionFlags.FractionDigits);
			}

			// Token: 0x06002029 RID: 8233 RVA: 0x00110130 File Offset: 0x0010ED30
			internal void FinishFacetCompile()
			{
				if (!this._firstPattern)
				{
					if (this._derivedRestriction.Patterns == null)
					{
						this._derivedRestriction.Patterns = new ArrayList();
					}
					try
					{
						this._regStr.Append(')');
						string text = this._regStr.ToString();
						if (text.Contains('|'))
						{
							this._regStr.Insert(0, '(');
							this._regStr.Append(')');
						}
						this._derivedRestriction.Patterns.Add(new Regex(FacetsChecker.FacetsCompiler.Preprocess(this._regStr.ToString())));
					}
					catch (Exception ex)
					{
						throw new XmlSchemaException(SR.Sch_PatternFacetInvalid, new string[]
						{
							ex.Message
						}, ex, this._pattern_facet.SourceUri, this._pattern_facet.LineNumber, this._pattern_facet.LinePosition, this._pattern_facet);
					}
				}
			}

			// Token: 0x0600202A RID: 8234 RVA: 0x00110224 File Offset: 0x0010EE24
			private void CheckValue(object value, XmlSchemaFacet facet)
			{
				RestrictionFacets restriction = this._datatype.Restriction;
				switch (facet.FacetType)
				{
				case FacetType.MinExclusive:
					if ((this._baseFlags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MinExclusive) < 0)
					{
						throw new XmlSchemaException(SR.Sch_MinExclusiveMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MinInclusive) < 0)
					{
						throw new XmlSchemaException(SR.Sch_MinExlIncMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxExclusive) >= 0)
					{
						throw new XmlSchemaException(SR.Sch_MinExlMaxExlMismatch, string.Empty);
					}
					break;
				case FacetType.MinInclusive:
					if ((this._baseFlags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MinInclusive) < 0)
					{
						throw new XmlSchemaException(SR.Sch_MinInclusiveMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MinExclusive) < 0)
					{
						throw new XmlSchemaException(SR.Sch_MinIncExlMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxExclusive) >= 0)
					{
						throw new XmlSchemaException(SR.Sch_MinIncMaxExlMismatch, string.Empty);
					}
					break;
				case FacetType.MaxExclusive:
					if ((this._baseFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxExclusive) > 0)
					{
						throw new XmlSchemaException(SR.Sch_MaxExclusiveMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxInclusive) > 0)
					{
						throw new XmlSchemaException(SR.Sch_MaxExlIncMismatch, string.Empty);
					}
					break;
				case FacetType.MaxInclusive:
					if ((this._baseFlags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxInclusive) > 0)
					{
						throw new XmlSchemaException(SR.Sch_MaxInclusiveMismatch, string.Empty);
					}
					if ((this._baseFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(value, restriction.MaxExclusive) >= 0)
					{
						throw new XmlSchemaException(SR.Sch_MaxIncExlMismatch, string.Empty);
					}
					break;
				default:
					return;
				}
			}

			// Token: 0x0600202B RID: 8235 RVA: 0x00110468 File Offset: 0x0010F068
			internal void CompileFacetCombinations()
			{
				RestrictionFacets restriction = this._datatype.Restriction;
				if ((this._derivedRestriction.Flags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0)
				{
					throw new XmlSchemaException(SR.Sch_MaxInclusiveExclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0)
				{
					throw new XmlSchemaException(SR.Sch_MinInclusiveExclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.Length) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & (RestrictionFlags.MinLength | RestrictionFlags.MaxLength)) != (RestrictionFlags)0)
				{
					throw new XmlSchemaException(SR.Sch_LengthAndMinMax, string.Empty);
				}
				this.CopyFacetsFromBaseType();
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinLength) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxLength) != (RestrictionFlags)0 && this._derivedRestriction.MinLength > this._derivedRestriction.MaxLength)
				{
					throw new XmlSchemaException(SR.Sch_MinLengthGtMaxLength, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && this._datatype.Compare(this._derivedRestriction.MinInclusive, this._derivedRestriction.MaxInclusive) > 0)
				{
					throw new XmlSchemaException(SR.Sch_MinInclusiveGtMaxInclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(this._derivedRestriction.MinInclusive, this._derivedRestriction.MaxExclusive) > 0)
				{
					throw new XmlSchemaException(SR.Sch_MinInclusiveGtMaxExclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0 && this._datatype.Compare(this._derivedRestriction.MinExclusive, this._derivedRestriction.MaxExclusive) > 0)
				{
					throw new XmlSchemaException(SR.Sch_MinExclusiveGtMaxExclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0 && (this._derivedRestriction.Flags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0 && this._datatype.Compare(this._derivedRestriction.MinExclusive, this._derivedRestriction.MaxInclusive) > 0)
				{
					throw new XmlSchemaException(SR.Sch_MinExclusiveGtMaxInclusive, string.Empty);
				}
				if ((this._derivedRestriction.Flags & (RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits)) == (RestrictionFlags.TotalDigits | RestrictionFlags.FractionDigits) && this._derivedRestriction.FractionDigits > this._derivedRestriction.TotalDigits)
				{
					throw new XmlSchemaException(SR.Sch_FractionDigitsGtTotalDigits, string.Empty);
				}
			}

			// Token: 0x0600202C RID: 8236 RVA: 0x00110708 File Offset: 0x0010F308
			private void CopyFacetsFromBaseType()
			{
				RestrictionFacets restriction = this._datatype.Restriction;
				if ((this._derivedRestriction.Flags & RestrictionFlags.Length) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.Length) != (RestrictionFlags)0)
				{
					this._derivedRestriction.Length = restriction.Length;
					this.SetFlag(RestrictionFlags.Length);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinLength) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MinLength) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MinLength = restriction.MinLength;
					this.SetFlag(RestrictionFlags.MinLength);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MaxLength) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MaxLength) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MaxLength = restriction.MaxLength;
					this.SetFlag(RestrictionFlags.MaxLength);
				}
				if ((this._baseFlags & RestrictionFlags.Pattern) != (RestrictionFlags)0)
				{
					if (this._derivedRestriction.Patterns == null)
					{
						this._derivedRestriction.Patterns = restriction.Patterns;
					}
					else
					{
						this._derivedRestriction.Patterns.AddRange(restriction.Patterns);
					}
					this.SetFlag(RestrictionFlags.Pattern);
				}
				if ((this._baseFlags & RestrictionFlags.Enumeration) != (RestrictionFlags)0)
				{
					if (this._derivedRestriction.Enumeration == null)
					{
						this._derivedRestriction.Enumeration = restriction.Enumeration;
					}
					this.SetFlag(RestrictionFlags.Enumeration);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.WhiteSpace) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.WhiteSpace) != (RestrictionFlags)0)
				{
					this._derivedRestriction.WhiteSpace = restriction.WhiteSpace;
					this.SetFlag(RestrictionFlags.WhiteSpace);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MaxInclusive) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MaxInclusive) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MaxInclusive = restriction.MaxInclusive;
					this.SetFlag(RestrictionFlags.MaxInclusive);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MaxExclusive) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MaxExclusive) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MaxExclusive = restriction.MaxExclusive;
					this.SetFlag(RestrictionFlags.MaxExclusive);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinInclusive) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MinInclusive) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MinInclusive = restriction.MinInclusive;
					this.SetFlag(RestrictionFlags.MinInclusive);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.MinExclusive) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.MinExclusive) != (RestrictionFlags)0)
				{
					this._derivedRestriction.MinExclusive = restriction.MinExclusive;
					this.SetFlag(RestrictionFlags.MinExclusive);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.TotalDigits) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.TotalDigits) != (RestrictionFlags)0)
				{
					this._derivedRestriction.TotalDigits = restriction.TotalDigits;
					this.SetFlag(RestrictionFlags.TotalDigits);
				}
				if ((this._derivedRestriction.Flags & RestrictionFlags.FractionDigits) == (RestrictionFlags)0 && (this._baseFlags & RestrictionFlags.FractionDigits) != (RestrictionFlags)0)
				{
					this._derivedRestriction.FractionDigits = restriction.FractionDigits;
					this.SetFlag(RestrictionFlags.FractionDigits);
				}
			}

			// Token: 0x0600202D RID: 8237 RVA: 0x001109C8 File Offset: 0x0010F5C8
			private object ParseFacetValue(XmlSchemaDatatype datatype, XmlSchemaFacet facet, string code, IXmlNamespaceResolver nsmgr, XmlNameTable nameTable)
			{
				object result;
				Exception ex = datatype.TryParseValue(facet.Value, nameTable, nsmgr, out result);
				if (ex == null)
				{
					return result;
				}
				throw new XmlSchemaException(code, new string[]
				{
					ex.Message
				}, ex, facet.SourceUri, facet.LineNumber, facet.LinePosition, facet);
			}

			// Token: 0x0600202E RID: 8238 RVA: 0x00110A18 File Offset: 0x0010F618
			private static string Preprocess(string pattern)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append('^');
				char[] array = pattern.ToCharArray();
				int length = pattern.Length;
				int num = 0;
				for (int i = 0; i < length - 2; i++)
				{
					if (array[i] == '\\')
					{
						if (array[i + 1] == '\\')
						{
							i++;
						}
						else
						{
							char c = array[i + 1];
							for (int j = 0; j < FacetsChecker.FacetsCompiler.s_map.Length; j++)
							{
								if (FacetsChecker.FacetsCompiler.s_map[j].match == c)
								{
									if (num < i)
									{
										stringBuilder.Append(array, num, i - num);
									}
									stringBuilder.Append(FacetsChecker.FacetsCompiler.s_map[j].replacement);
									i++;
									num = i + 1;
									break;
								}
							}
						}
					}
				}
				if (num < length)
				{
					stringBuilder.Append(array, num, length - num);
				}
				stringBuilder.Append('$');
				return stringBuilder.ToString();
			}

			// Token: 0x0600202F RID: 8239 RVA: 0x00110AFF File Offset: 0x0010F6FF
			private void CheckProhibitedFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
				if ((this._validRestrictionFlags & flag) == (RestrictionFlags)0)
				{
					throw new XmlSchemaException(errorCode, this._datatype.TypeCodeString, facet);
				}
			}

			// Token: 0x06002030 RID: 8240 RVA: 0x00110B1E File Offset: 0x0010F71E
			private void CheckDupFlag(XmlSchemaFacet facet, RestrictionFlags flag, string errorCode)
			{
				if ((this._derivedRestriction.Flags & flag) != (RestrictionFlags)0)
				{
					throw new XmlSchemaException(errorCode, facet);
				}
			}

			// Token: 0x06002031 RID: 8241 RVA: 0x00110B37 File Offset: 0x0010F737
			private void SetFlag(XmlSchemaFacet facet, RestrictionFlags flag)
			{
				this._derivedRestriction.Flags |= flag;
				if (facet.IsFixed)
				{
					this._derivedRestriction.FixedFlags |= flag;
				}
			}

			// Token: 0x06002032 RID: 8242 RVA: 0x00110B67 File Offset: 0x0010F767
			private void SetFlag(RestrictionFlags flag)
			{
				this._derivedRestriction.Flags |= flag;
				if ((this._baseFixedFlags & flag) != (RestrictionFlags)0)
				{
					this._derivedRestriction.FixedFlags |= flag;
				}
			}

			// Token: 0x040010F0 RID: 4336
			private readonly DatatypeImplementation _datatype;

			// Token: 0x040010F1 RID: 4337
			private readonly RestrictionFacets _derivedRestriction;

			// Token: 0x040010F2 RID: 4338
			private readonly RestrictionFlags _baseFlags;

			// Token: 0x040010F3 RID: 4339
			private readonly RestrictionFlags _baseFixedFlags;

			// Token: 0x040010F4 RID: 4340
			private readonly RestrictionFlags _validRestrictionFlags;

			// Token: 0x040010F5 RID: 4341
			private readonly XmlSchemaDatatype _nonNegativeInt;

			// Token: 0x040010F6 RID: 4342
			private readonly XmlSchemaDatatype _builtInType;

			// Token: 0x040010F7 RID: 4343
			private readonly XmlTypeCode _builtInEnum;

			// Token: 0x040010F8 RID: 4344
			private bool _firstPattern;

			// Token: 0x040010F9 RID: 4345
			private StringBuilder _regStr;

			// Token: 0x040010FA RID: 4346
			private XmlSchemaPatternFacet _pattern_facet;

			// Token: 0x040010FB RID: 4347
			private static readonly FacetsChecker.FacetsCompiler.Map[] s_map = new FacetsChecker.FacetsCompiler.Map[]
			{
				new FacetsChecker.FacetsCompiler.Map('c', "\\p{_xmlC}"),
				new FacetsChecker.FacetsCompiler.Map('C', "\\P{_xmlC}"),
				new FacetsChecker.FacetsCompiler.Map('d', "\\p{_xmlD}"),
				new FacetsChecker.FacetsCompiler.Map('D', "\\P{_xmlD}"),
				new FacetsChecker.FacetsCompiler.Map('i', "\\p{_xmlI}"),
				new FacetsChecker.FacetsCompiler.Map('I', "\\P{_xmlI}"),
				new FacetsChecker.FacetsCompiler.Map('w', "\\p{_xmlW}"),
				new FacetsChecker.FacetsCompiler.Map('W', "\\P{_xmlW}")
			};

			// Token: 0x02000321 RID: 801
			private struct Map
			{
				// Token: 0x06002034 RID: 8244 RVA: 0x00110C4C File Offset: 0x0010F84C
				internal Map(char m, string r)
				{
					this.match = m;
					this.replacement = r;
				}

				// Token: 0x040010FC RID: 4348
				internal char match;

				// Token: 0x040010FD RID: 4349
				internal string replacement;
			}
		}
	}
}
