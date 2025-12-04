using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020002D6 RID: 726
	internal sealed class RangeContentValidator : ContentValidator
	{
		// Token: 0x06001E4B RID: 7755 RVA: 0x0010A8C4 File Offset: 0x001094C4
		internal RangeContentValidator(BitSet firstpos, BitSet[] followpos, SymbolsDictionary symbols, Positions positions, int endMarkerPos, XmlSchemaContentType contentType, bool isEmptiable, BitSet positionsWithRangeTerminals, int minmaxNodesCount) : base(contentType, false, isEmptiable)
		{
			this._firstpos = firstpos;
			this._followpos = followpos;
			this._symbols = symbols;
			this._positions = positions;
			this._positionsWithRangeTerminals = positionsWithRangeTerminals;
			this._minMaxNodesCount = minmaxNodesCount;
			this._endMarkerPos = endMarkerPos;
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x0010A914 File Offset: 0x00109514
		public override void InitValidation(ValidationState context)
		{
			int count = this._positions.Count;
			List<RangePositionInfo> list = context.RunningPositions;
			if (list != null)
			{
				list.Clear();
			}
			else
			{
				list = new List<RangePositionInfo>();
				context.RunningPositions = list;
			}
			RangePositionInfo rangePositionInfo = new RangePositionInfo
			{
				curpos = this._firstpos.Clone(),
				rangeCounters = new decimal[this._minMaxNodesCount]
			};
			list.Add(rangePositionInfo);
			context.CurrentState.NumberOfRunningPos = 1;
			context.HasMatched = rangePositionInfo.curpos.Get(this._endMarkerPos);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x0010A9A4 File Offset: 0x001095A4
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			errorCode = 0;
			int num = this._symbols[name];
			bool flag = false;
			List<RangePositionInfo> runningPositions = context.RunningPositions;
			int num2 = context.CurrentState.NumberOfRunningPos;
			int i = 0;
			int num3 = -1;
			int num4 = -1;
			bool flag2 = false;
			while (i < num2)
			{
				RangePositionInfo rangePositionInfo = runningPositions[i];
				BitSet curpos = rangePositionInfo.curpos;
				for (int num5 = curpos.NextSet(-1); num5 != -1; num5 = curpos.NextSet(num5))
				{
					if (num == this._positions[num5].symbol)
					{
						num3 = num5;
						if (num4 == -1)
						{
							num4 = i;
						}
						flag2 = true;
						break;
					}
				}
				if (flag2 && this._positions[num3].particle is XmlSchemaElement)
				{
					break;
				}
				i++;
			}
			if (i == num2 && num3 != -1)
			{
				i = num4;
			}
			if (i < num2)
			{
				if (i != 0)
				{
					runningPositions.RemoveRange(0, i);
				}
				num2 -= i;
				i = 0;
				while (i < num2)
				{
					RangePositionInfo rangePositionInfo = runningPositions[i];
					flag2 = rangePositionInfo.curpos.Get(num3);
					if (flag2)
					{
						rangePositionInfo.curpos = this._followpos[num3];
						runningPositions[i] = rangePositionInfo;
						i++;
					}
					else
					{
						num2--;
						if (num2 > 0)
						{
							RangePositionInfo value = runningPositions[num2];
							runningPositions[num2] = runningPositions[i];
							runningPositions[i] = value;
						}
					}
				}
			}
			else
			{
				num2 = 0;
			}
			if (num2 > 0)
			{
				if (num2 >= 10000)
				{
					context.TooComplex = true;
					num2 /= 2;
				}
				for (i = num2 - 1; i >= 0; i--)
				{
					int index = i;
					BitSet curpos2 = runningPositions[i].curpos;
					flag = (flag || curpos2.Get(this._endMarkerPos));
					while (num2 < 10000 && curpos2.Intersects(this._positionsWithRangeTerminals))
					{
						BitSet bitSet = curpos2.Clone();
						bitSet.And(this._positionsWithRangeTerminals);
						int num6 = bitSet.NextSet(-1);
						LeafRangeNode leafRangeNode = this._positions[num6].particle as LeafRangeNode;
						RangePositionInfo rangePositionInfo = runningPositions[index];
						if (num2 + 2 >= runningPositions.Count)
						{
							runningPositions.Add(default(RangePositionInfo));
							runningPositions.Add(default(RangePositionInfo));
						}
						RangePositionInfo rangePositionInfo2 = runningPositions[num2];
						if (rangePositionInfo2.rangeCounters == null)
						{
							rangePositionInfo2.rangeCounters = new decimal[this._minMaxNodesCount];
						}
						Array.Copy(rangePositionInfo.rangeCounters, rangePositionInfo2.rangeCounters, rangePositionInfo.rangeCounters.Length);
						decimal[] rangeCounters = rangePositionInfo2.rangeCounters;
						int pos = leafRangeNode.Pos;
						decimal num7 = ++rangeCounters[pos];
						rangeCounters[pos] = num7;
						decimal d = num7;
						if (d == leafRangeNode.Max)
						{
							rangePositionInfo2.curpos = this._followpos[num6];
							rangePositionInfo2.rangeCounters[leafRangeNode.Pos] = 0m;
							runningPositions[num2] = rangePositionInfo2;
							index = num2++;
						}
						else
						{
							if (d < leafRangeNode.Min)
							{
								rangePositionInfo2.curpos = leafRangeNode.NextIteration;
								runningPositions[num2] = rangePositionInfo2;
								num2++;
								break;
							}
							rangePositionInfo2.curpos = leafRangeNode.NextIteration;
							runningPositions[num2] = rangePositionInfo2;
							index = num2 + 1;
							rangePositionInfo2 = runningPositions[index];
							if (rangePositionInfo2.rangeCounters == null)
							{
								rangePositionInfo2.rangeCounters = new decimal[this._minMaxNodesCount];
							}
							Array.Copy(rangePositionInfo.rangeCounters, rangePositionInfo2.rangeCounters, rangePositionInfo.rangeCounters.Length);
							rangePositionInfo2.curpos = this._followpos[num6];
							rangePositionInfo2.rangeCounters[leafRangeNode.Pos] = 0m;
							runningPositions[index] = rangePositionInfo2;
							num2 += 2;
						}
						curpos2 = runningPositions[index].curpos;
						flag = (flag || curpos2.Get(this._endMarkerPos));
					}
				}
				context.HasMatched = flag;
				context.CurrentState.NumberOfRunningPos = num2;
				return this._positions[num3].particle;
			}
			errorCode = -1;
			context.NeedValidateChildren = false;
			return null;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x0010ADB9 File Offset: 0x001099B9
		public override bool CompleteValidation(ValidationState context)
		{
			return context.HasMatched;
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x0010ADC4 File Offset: 0x001099C4
		public override ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			ArrayList arrayList = null;
			if (context.RunningPositions != null)
			{
				List<RangePositionInfo> runningPositions = context.RunningPositions;
				BitSet bitSet = new BitSet(this._positions.Count);
				for (int i = context.CurrentState.NumberOfRunningPos - 1; i >= 0; i--)
				{
					bitSet.Or(runningPositions[i].curpos);
				}
				for (int num = bitSet.NextSet(-1); num != -1; num = bitSet.NextSet(num))
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					int symbol = this._positions[num].symbol;
					if (symbol >= 0)
					{
						XmlSchemaParticle xmlSchemaParticle = this._positions[num].particle as XmlSchemaParticle;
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
				}
			}
			return arrayList;
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0010AED0 File Offset: 0x00109AD0
		public override ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			ArrayList arrayList = new ArrayList();
			if (context.RunningPositions != null)
			{
				List<RangePositionInfo> runningPositions = context.RunningPositions;
				BitSet bitSet = new BitSet(this._positions.Count);
				for (int i = context.CurrentState.NumberOfRunningPos - 1; i >= 0; i--)
				{
					bitSet.Or(runningPositions[i].curpos);
				}
				for (int num = bitSet.NextSet(-1); num != -1; num = bitSet.NextSet(num))
				{
					int symbol = this._positions[num].symbol;
					if (symbol >= 0)
					{
						XmlSchemaParticle xmlSchemaParticle = this._positions[num].particle as XmlSchemaParticle;
						if (xmlSchemaParticle != null)
						{
							ContentValidator.AddParticleToExpected(xmlSchemaParticle, schemaSet, arrayList);
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0400101A RID: 4122
		private readonly BitSet _firstpos;

		// Token: 0x0400101B RID: 4123
		private readonly BitSet[] _followpos;

		// Token: 0x0400101C RID: 4124
		private readonly BitSet _positionsWithRangeTerminals;

		// Token: 0x0400101D RID: 4125
		private readonly SymbolsDictionary _symbols;

		// Token: 0x0400101E RID: 4126
		private readonly Positions _positions;

		// Token: 0x0400101F RID: 4127
		private readonly int _minMaxNodesCount;

		// Token: 0x04001020 RID: 4128
		private readonly int _endMarkerPos;
	}
}
