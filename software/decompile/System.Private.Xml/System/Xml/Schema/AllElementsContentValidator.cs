using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002D7 RID: 727
	internal sealed class AllElementsContentValidator : ContentValidator
	{
		// Token: 0x06001E51 RID: 7761 RVA: 0x0010AF8A File Offset: 0x00109B8A
		public AllElementsContentValidator(XmlSchemaContentType contentType, int size, bool isEmptiable) : base(contentType, false, isEmptiable)
		{
			this._elements = new Hashtable(size);
			this._particles = new object[size];
			this._isRequired = new BitSet(size);
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0010AFBC File Offset: 0x00109BBC
		public bool AddElement(XmlQualifiedName name, object particle, bool isEmptiable)
		{
			if (this._elements[name] != null)
			{
				return false;
			}
			int count = this._elements.Count;
			this._elements.Add(name, count);
			this._particles[count] = particle;
			if (!isEmptiable)
			{
				this._isRequired.Set(count);
				this._countRequired++;
			}
			return true;
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06001E53 RID: 7763 RVA: 0x0010B01E File Offset: 0x00109C1E
		public override bool IsEmptiable
		{
			get
			{
				return base.IsEmptiable || this._countRequired == 0;
			}
		}

		// Token: 0x06001E54 RID: 7764 RVA: 0x0010B033 File Offset: 0x00109C33
		public override void InitValidation(ValidationState context)
		{
			context.AllElementsSet = new BitSet(this._elements.Count);
			context.CurrentState.AllElementsRequired = -1;
		}

		// Token: 0x06001E55 RID: 7765 RVA: 0x0010B058 File Offset: 0x00109C58
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			object obj = this._elements[name];
			errorCode = 0;
			if (obj == null)
			{
				context.NeedValidateChildren = false;
				return null;
			}
			int num = (int)obj;
			if (context.AllElementsSet[num])
			{
				errorCode = -2;
				return null;
			}
			if (context.CurrentState.AllElementsRequired == -1)
			{
				context.CurrentState.AllElementsRequired = 0;
			}
			context.AllElementsSet.Set(num);
			if (this._isRequired[num])
			{
				context.CurrentState.AllElementsRequired = context.CurrentState.AllElementsRequired + 1;
			}
			return this._particles[num];
		}

		// Token: 0x06001E56 RID: 7766 RVA: 0x0010B0E8 File Offset: 0x00109CE8
		public override bool CompleteValidation(ValidationState context)
		{
			return context.CurrentState.AllElementsRequired == this._countRequired || (this.IsEmptiable && context.CurrentState.AllElementsRequired == -1);
		}

		// Token: 0x06001E57 RID: 7767 RVA: 0x0010B118 File Offset: 0x00109D18
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			ArrayList arrayList = null;
			foreach (object obj in this._elements)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!context.AllElementsSet[(int)dictionaryEntry.Value] && (!isRequiredOnly || this._isRequired[(int)dictionaryEntry.Value]))
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			return arrayList;
		}

		// Token: 0x06001E58 RID: 7768 RVA: 0x0010B1BC File Offset: 0x00109DBC
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this._elements)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (!context.AllElementsSet[(int)dictionaryEntry.Value] && (!isRequiredOnly || this._isRequired[(int)dictionaryEntry.Value]))
				{
					ContentValidator.AddParticleToExpected(this._particles[(int)dictionaryEntry.Value] as XmlSchemaParticle, schemaSet, arrayList);
				}
			}
			return arrayList;
		}

		// Token: 0x04001021 RID: 4129
		private readonly Hashtable _elements;

		// Token: 0x04001022 RID: 4130
		private readonly object[] _particles;

		// Token: 0x04001023 RID: 4131
		private readonly BitSet _isRequired;

		// Token: 0x04001024 RID: 4132
		private int _countRequired;
	}
}
