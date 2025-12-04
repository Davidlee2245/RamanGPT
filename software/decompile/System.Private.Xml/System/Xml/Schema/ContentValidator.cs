using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002D1 RID: 721
	internal class ContentValidator
	{
		// Token: 0x06001E16 RID: 7702 RVA: 0x001099B9 File Offset: 0x001085B9
		public ContentValidator(XmlSchemaContentType contentType)
		{
			this._contentType = contentType;
			this._isEmptiable = true;
		}

		// Token: 0x06001E17 RID: 7703 RVA: 0x001099CF File Offset: 0x001085CF
		protected ContentValidator(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
		{
			this._contentType = contentType;
			this._isOpen = isOpen;
			this._isEmptiable = isEmptiable;
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x001099EC File Offset: 0x001085EC
		public XmlSchemaContentType ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06001E19 RID: 7705 RVA: 0x001099F4 File Offset: 0x001085F4
		public bool PreserveWhitespace
		{
			get
			{
				return this._contentType == XmlSchemaContentType.TextOnly || this._contentType == XmlSchemaContentType.Mixed;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x00109A09 File Offset: 0x00108609
		public virtual bool IsEmptiable
		{
			get
			{
				return this._isEmptiable;
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x00109A11 File Offset: 0x00108611
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x00109A2C File Offset: 0x0010862C
		public bool IsOpen
		{
			get
			{
				return this._contentType != XmlSchemaContentType.TextOnly && this._contentType != XmlSchemaContentType.Empty && this._isOpen;
			}
			set
			{
				this._isOpen = value;
			}
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x00070D8A File Offset: 0x0006F98A
		public virtual void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00109A35 File Offset: 0x00108635
		public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			if (this._contentType == XmlSchemaContentType.TextOnly || this._contentType == XmlSchemaContentType.Empty)
			{
				context.NeedValidateChildren = false;
			}
			errorCode = -1;
			return null;
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x0007108E File Offset: 0x0006FC8E
		public virtual bool CompleteValidation(ValidationState context)
		{
			return true;
		}

		// Token: 0x06001E20 RID: 7712 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06001E21 RID: 7713 RVA: 0x0007140A File Offset: 0x0007000A
		public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06001E22 RID: 7714 RVA: 0x00109A53 File Offset: 0x00108653
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles)
		{
			ContentValidator.AddParticleToExpected(p, schemaSet, particles, false);
		}

		// Token: 0x06001E23 RID: 7715 RVA: 0x00109A60 File Offset: 0x00108660
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global)
		{
			if (!particles.Contains(p))
			{
				particles.Add(p);
			}
			XmlSchemaElement xmlSchemaElement = p as XmlSchemaElement;
			if (xmlSchemaElement != null && (global || !xmlSchemaElement.RefName.IsEmpty))
			{
				XmlSchemaObjectTable substitutionGroups = schemaSet.SubstitutionGroups;
				XmlSchemaSubstitutionGroup xmlSchemaSubstitutionGroup = (XmlSchemaSubstitutionGroup)substitutionGroups[xmlSchemaElement.QualifiedName];
				if (xmlSchemaSubstitutionGroup != null)
				{
					for (int i = 0; i < xmlSchemaSubstitutionGroup.Members.Count; i++)
					{
						XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)xmlSchemaSubstitutionGroup.Members[i];
						if (!xmlSchemaElement.QualifiedName.Equals(xmlSchemaElement2.QualifiedName) && !particles.Contains(xmlSchemaElement2))
						{
							particles.Add(xmlSchemaElement2);
						}
					}
				}
			}
		}

		// Token: 0x04001003 RID: 4099
		private readonly XmlSchemaContentType _contentType;

		// Token: 0x04001004 RID: 4100
		private bool _isOpen;

		// Token: 0x04001005 RID: 4101
		private readonly bool _isEmptiable;

		// Token: 0x04001006 RID: 4102
		public static readonly ContentValidator Empty = new ContentValidator(XmlSchemaContentType.Empty);

		// Token: 0x04001007 RID: 4103
		public static readonly ContentValidator TextOnly = new ContentValidator(XmlSchemaContentType.TextOnly, false, false);

		// Token: 0x04001008 RID: 4104
		public static readonly ContentValidator Mixed = new ContentValidator(XmlSchemaContentType.Mixed);

		// Token: 0x04001009 RID: 4105
		public static readonly ContentValidator Any = new ContentValidator(XmlSchemaContentType.Mixed, true, true);
	}
}
