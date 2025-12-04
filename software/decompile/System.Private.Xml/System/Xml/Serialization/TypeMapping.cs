using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Serialization
{
	// Token: 0x020005AF RID: 1455
	internal abstract class TypeMapping : Mapping
	{
		// Token: 0x17000EDA RID: 3802
		// (set) Token: 0x06003C05 RID: 15365 RVA: 0x0019757D File Offset: 0x0019617D
		internal bool ReferencedByTopLevelElement
		{
			set
			{
				this._referencedByTopLevelElement = value;
			}
		}

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06003C06 RID: 15366 RVA: 0x00197586 File Offset: 0x00196186
		// (set) Token: 0x06003C07 RID: 15367 RVA: 0x00197598 File Offset: 0x00196198
		internal bool ReferencedByElement
		{
			get
			{
				return this._referencedByElement || this._referencedByTopLevelElement;
			}
			set
			{
				this._referencedByElement = value;
			}
		}

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06003C08 RID: 15368 RVA: 0x001975A1 File Offset: 0x001961A1
		// (set) Token: 0x06003C09 RID: 15369 RVA: 0x001975A9 File Offset: 0x001961A9
		internal string Namespace
		{
			get
			{
				return this._typeNs;
			}
			set
			{
				this._typeNs = value;
			}
		}

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06003C0A RID: 15370 RVA: 0x001975B2 File Offset: 0x001961B2
		// (set) Token: 0x06003C0B RID: 15371 RVA: 0x001975BA File Offset: 0x001961BA
		internal string TypeName
		{
			get
			{
				return this._typeName;
			}
			set
			{
				this._typeName = value;
			}
		}

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06003C0C RID: 15372 RVA: 0x001975C3 File Offset: 0x001961C3
		// (set) Token: 0x06003C0D RID: 15373 RVA: 0x001975CB File Offset: 0x001961CB
		internal TypeDesc TypeDesc
		{
			get
			{
				return this._typeDesc;
			}
			set
			{
				this._typeDesc = value;
			}
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06003C0E RID: 15374 RVA: 0x001975D4 File Offset: 0x001961D4
		// (set) Token: 0x06003C0F RID: 15375 RVA: 0x001975DC File Offset: 0x001961DC
		internal bool IncludeInSchema
		{
			get
			{
				return this._includeInSchema;
			}
			set
			{
				this._includeInSchema = value;
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06003C10 RID: 15376 RVA: 0x00070238 File Offset: 0x0006EE38
		// (set) Token: 0x06003C11 RID: 15377 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual bool IsList
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000EE1 RID: 3809
		// (set) Token: 0x06003C12 RID: 15378 RVA: 0x001975E5 File Offset: 0x001961E5
		internal bool IsReference
		{
			set
			{
				this._reference = value;
			}
		}

		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06003C13 RID: 15379 RVA: 0x001975EE File Offset: 0x001961EE
		[MemberNotNullWhen(false, "_typeName")]
		internal bool IsAnonymousType
		{
			[MemberNotNullWhen(false, "_typeName")]
			get
			{
				return this._typeName == null || this._typeName.Length == 0;
			}
		}

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06003C14 RID: 15380 RVA: 0x00197608 File Offset: 0x00196208
		internal virtual string DefaultElementName
		{
			get
			{
				if (!this.IsAnonymousType)
				{
					return this._typeName;
				}
				return XmlConvert.EncodeLocalName(this._typeDesc.Name);
			}
		}

		// Token: 0x04002110 RID: 8464
		private TypeDesc _typeDesc;

		// Token: 0x04002111 RID: 8465
		private string _typeNs;

		// Token: 0x04002112 RID: 8466
		private string _typeName;

		// Token: 0x04002113 RID: 8467
		private bool _referencedByElement;

		// Token: 0x04002114 RID: 8468
		private bool _referencedByTopLevelElement;

		// Token: 0x04002115 RID: 8469
		private bool _includeInSchema = true;

		// Token: 0x04002116 RID: 8470
		private bool _reference;
	}
}
