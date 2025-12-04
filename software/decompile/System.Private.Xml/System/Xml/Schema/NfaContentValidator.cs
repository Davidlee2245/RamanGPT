using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002D4 RID: 724
	internal sealed class NfaContentValidator : ContentValidator
	{
		// Token: 0x06001E45 RID: 7749 RVA: 0x0010A645 File Offset: 0x00109245
		internal NfaContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isOpen, bool isEmptiable) : base(contentType, isOpen, isEmptiable)
		{
			this._firstpos = firstpos;
			this._followpos = followpos;
			this._symbols = symbols;
			this._positions = positions;
			this._endMarkerPos = endMarkerPos;
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x0010A678 File Offset: 0x00109278
		public override void InitValidation(ValidationState context)
		{
			context.CurPos[0] = this._firstpos.Clone();
			context.CurPos[1] = new BitSet(this._firstpos.Count);
			context.CurrentState.CurPosIndex = 0;
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x0010A6B4 File Offset: 0x001092B4
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			BitSet bitSet = context.CurPos[context.CurrentState.CurPosIndex];
			int num = (context.CurrentState.CurPosIndex + 1) % 2;
			BitSet bitSet2 = context.CurPos[num];
			bitSet2.Clear();
			int num2 = this._symbols[name];
			object result = null;
			errorCode = 0;
			for (int num3 = bitSet.NextSet(-1); num3 != -1; num3 = bitSet.NextSet(num3))
			{
				if (num2 == this._positions[num3].symbol)
				{
					bitSet2.Or(this._followpos[num3]);
					result = this._positions[num3].particle;
					break;
				}
			}
			if (!bitSet2.IsEmpty)
			{
				context.CurrentState.CurPosIndex = num;
				return result;
			}
			if (base.IsOpen && bitSet[this._endMarkerPos])
			{
				return null;
			}
			context.NeedValidateChildren = false;
			errorCode = -1;
			return null;
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x0010A794 File Offset: 0x00109394
		public override bool CompleteValidation(ValidationState context)
		{
			return context.CurPos[context.CurrentState.CurPosIndex][this._endMarkerPos];
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x0010A7B8 File Offset: 0x001093B8
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			ArrayList arrayList = null;
			BitSet bitSet = context.CurPos[context.CurrentState.CurPosIndex];
			for (int num = bitSet.NextSet(-1); num != -1; num = bitSet.NextSet(num))
			{
				if (arrayList == null)
				{
					arrayList = new ArrayList();
				}
				XmlSchemaParticle xmlSchemaParticle = (XmlSchemaParticle)this._positions[num].particle;
				if (xmlSchemaParticle == null)
				{
					string text = this._symbols.NameOf(this._positions[num].symbol);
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
			return arrayList;
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x0010A864 File Offset: 0x00109464
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			ArrayList arrayList = new ArrayList();
			BitSet bitSet = context.CurPos[context.CurrentState.CurPosIndex];
			for (int num = bitSet.NextSet(-1); num != -1; num = bitSet.NextSet(num))
			{
				XmlSchemaParticle xmlSchemaParticle = (XmlSchemaParticle)this._positions[num].particle;
				if (xmlSchemaParticle != null)
				{
					ContentValidator.AddParticleToExpected(xmlSchemaParticle, schemaSet, arrayList);
				}
			}
			return arrayList;
		}

		// Token: 0x04001013 RID: 4115
		private readonly BitSet _firstpos;

		// Token: 0x04001014 RID: 4116
		private readonly BitSet[] _followpos;

		// Token: 0x04001015 RID: 4117
		private readonly SymbolsDictionary _symbols;

		// Token: 0x04001016 RID: 4118
		private readonly Positions _positions;

		// Token: 0x04001017 RID: 4119
		private readonly int _endMarkerPos;
	}
}
