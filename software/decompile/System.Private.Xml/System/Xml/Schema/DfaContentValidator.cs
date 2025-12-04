using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002D3 RID: 723
	internal sealed class DfaContentValidator : ContentValidator
	{
		// Token: 0x06001E3F RID: 7743 RVA: 0x0010A469 File Offset: 0x00109069
		internal DfaContentValidator(int[][] transitionTable, SymbolsDictionary symbols, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) : base(contentType, isOpen, isEmptiable)
		{
			this._transitionTable = transitionTable;
			this._symbols = symbols;
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x0010A484 File Offset: 0x00109084
		public override void InitValidation(ValidationState context)
		{
			context.CurrentState.State = 0;
			context.HasMatched = (this._transitionTable[0][this._symbols.Count] > 0);
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x0010A4B0 File Offset: 0x001090B0
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			int num = this._symbols[name];
			int num2 = this._transitionTable[context.CurrentState.State][num];
			errorCode = 0;
			if (num2 != -1)
			{
				context.CurrentState.State = num2;
				context.HasMatched = (this._transitionTable[context.CurrentState.State][this._symbols.Count] > 0);
				return this._symbols.GetParticle(num);
			}
			if (base.IsOpen && context.HasMatched)
			{
				return null;
			}
			context.NeedValidateChildren = false;
			errorCode = -1;
			return null;
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x0010A543 File Offset: 0x00109143
		public override bool CompleteValidation(ValidationState context)
		{
			return context.HasMatched;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x0010A550 File Offset: 0x00109150
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			ArrayList arrayList = null;
			int[] array = this._transitionTable[context.CurrentState.State];
			if (array != null)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (array[i] != -1)
					{
						if (arrayList == null)
						{
							arrayList = new ArrayList();
						}
						XmlSchemaParticle xmlSchemaParticle = (XmlSchemaParticle)this._symbols.GetParticle(i);
						if (xmlSchemaParticle == null)
						{
							string text = this._symbols.NameOf(i);
							if (text.Length != 0)
							{
								arrayList.Add(text);
							}
						}
						else
						{
							string nameString = xmlSchemaParticle.NameString;
							if (!arrayList.Contains(nameString))
							{
								arrayList.Add(nameString);
							}
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x0010A5E8 File Offset: 0x001091E8
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			ArrayList arrayList = new ArrayList();
			int[] array = this._transitionTable[context.CurrentState.State];
			if (array != null)
			{
				for (int i = 0; i < array.Length - 1; i++)
				{
					if (array[i] != -1)
					{
						XmlSchemaParticle xmlSchemaParticle = (XmlSchemaParticle)this._symbols.GetParticle(i);
						if (xmlSchemaParticle != null)
						{
							ContentValidator.AddParticleToExpected(xmlSchemaParticle, schemaSet, arrayList);
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x04001011 RID: 4113
		private readonly int[][] _transitionTable;

		// Token: 0x04001012 RID: 4114
		private readonly SymbolsDictionary _symbols;
	}
}
