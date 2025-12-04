using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x020002D2 RID: 722
	internal sealed class ParticleContentValidator : ContentValidator
	{
		// Token: 0x06001E25 RID: 7717 RVA: 0x00109B36 File Offset: 0x00108736
		public ParticleContentValidator(XmlSchemaContentType contentType) : this(contentType, true)
		{
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x00109B40 File Offset: 0x00108740
		public ParticleContentValidator(XmlSchemaContentType contentType, bool enableUpaCheck) : base(contentType)
		{
			this._enableUpaCheck = enableUpaCheck;
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x00074700 File Offset: 0x00073300
		public override void InitValidation(ValidationState context)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001E28 RID: 7720 RVA: 0x00074700 File Offset: 0x00073300
		public override object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001E29 RID: 7721 RVA: 0x00074700 File Offset: 0x00073300
		public override bool CompleteValidation(ValidationState context)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x00109B50 File Offset: 0x00108750
		public void Start()
		{
			this._symbols = new SymbolsDictionary();
			this._positions = new Positions();
			this._stack = new Stack<SyntaxTreeNode>();
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x00109B73 File Offset: 0x00108773
		public void OpenGroup()
		{
			this._stack.Push(null);
		}

		// Token: 0x06001E2C RID: 7724 RVA: 0x00109B84 File Offset: 0x00108784
		public void CloseGroup()
		{
			SyntaxTreeNode syntaxTreeNode = this._stack.Pop();
			if (syntaxTreeNode == null)
			{
				return;
			}
			if (this._stack.Count == 0)
			{
				this._contentNode = syntaxTreeNode;
				this._isPartial = false;
				return;
			}
			InteriorNode interiorNode = (InteriorNode)this._stack.Pop();
			if (interiorNode != null)
			{
				interiorNode.RightChild = syntaxTreeNode;
				syntaxTreeNode = interiorNode;
				this._isPartial = true;
			}
			else
			{
				this._isPartial = false;
			}
			this._stack.Push(syntaxTreeNode);
		}

		// Token: 0x06001E2D RID: 7725 RVA: 0x00109BF6 File Offset: 0x001087F6
		public bool Exists(XmlQualifiedName name)
		{
			return this._symbols.Exists(name);
		}

		// Token: 0x06001E2E RID: 7726 RVA: 0x00109C09 File Offset: 0x00108809
		public void AddName(XmlQualifiedName name, object particle)
		{
			this.AddLeafNode(new LeafNode(this._positions.Add(this._symbols.AddName(name, particle), particle)));
		}

		// Token: 0x06001E2F RID: 7727 RVA: 0x00109C2F File Offset: 0x0010882F
		public void AddNamespaceList(NamespaceList namespaceList, object particle)
		{
			this._symbols.AddNamespaceList(namespaceList, particle, false);
			this.AddLeafNode(new NamespaceListNode(namespaceList, particle));
		}

		// Token: 0x06001E30 RID: 7728 RVA: 0x00109C4C File Offset: 0x0010884C
		private void AddLeafNode(SyntaxTreeNode node)
		{
			if (this._stack.Count > 0)
			{
				InteriorNode interiorNode = (InteriorNode)this._stack.Pop();
				if (interiorNode != null)
				{
					interiorNode.RightChild = node;
					node = interiorNode;
				}
			}
			this._stack.Push(node);
			this._isPartial = true;
		}

		// Token: 0x06001E31 RID: 7729 RVA: 0x00109C98 File Offset: 0x00108898
		public void AddChoice()
		{
			SyntaxTreeNode leftChild = this._stack.Pop();
			InteriorNode interiorNode = new ChoiceNode();
			interiorNode.LeftChild = leftChild;
			this._stack.Push(interiorNode);
		}

		// Token: 0x06001E32 RID: 7730 RVA: 0x00109CCC File Offset: 0x001088CC
		public void AddSequence()
		{
			SyntaxTreeNode leftChild = this._stack.Pop();
			InteriorNode interiorNode = new SequenceNode();
			interiorNode.LeftChild = leftChild;
			this._stack.Push(interiorNode);
		}

		// Token: 0x06001E33 RID: 7731 RVA: 0x00109CFE File Offset: 0x001088FE
		public void AddStar()
		{
			this.Closure(new StarNode());
		}

		// Token: 0x06001E34 RID: 7732 RVA: 0x00109D0B File Offset: 0x0010890B
		public void AddPlus()
		{
			this.Closure(new PlusNode());
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x00109D18 File Offset: 0x00108918
		public void AddQMark()
		{
			this.Closure(new QmarkNode());
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x00109D28 File Offset: 0x00108928
		public void AddLeafRange(decimal min, decimal max)
		{
			LeafRangeNode leafRangeNode = new LeafRangeNode(min, max);
			int pos = this._positions.Add(-2, leafRangeNode);
			leafRangeNode.Pos = pos;
			this.Closure(new SequenceNode
			{
				RightChild = leafRangeNode
			});
			this._minMaxNodesCount++;
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x00109D78 File Offset: 0x00108978
		private void Closure(InteriorNode node)
		{
			if (this._stack.Count > 0)
			{
				SyntaxTreeNode syntaxTreeNode = this._stack.Pop();
				InteriorNode interiorNode = syntaxTreeNode as InteriorNode;
				if (this._isPartial && interiorNode != null)
				{
					node.LeftChild = interiorNode.RightChild;
					interiorNode.RightChild = node;
				}
				else
				{
					node.LeftChild = syntaxTreeNode;
					syntaxTreeNode = node;
				}
				this._stack.Push(syntaxTreeNode);
				return;
			}
			if (this._contentNode != null)
			{
				node.LeftChild = this._contentNode;
				this._contentNode = node;
			}
		}

		// Token: 0x06001E38 RID: 7736 RVA: 0x00109DF8 File Offset: 0x001089F8
		public ContentValidator Finish(bool useDFA)
		{
			if (this._contentNode == null)
			{
				if (base.ContentType != XmlSchemaContentType.Mixed)
				{
					return ContentValidator.Empty;
				}
				string text = base.IsOpen ? "Any" : "TextOnly";
				if (!base.IsOpen)
				{
					return ContentValidator.TextOnly;
				}
				return ContentValidator.Any;
			}
			else
			{
				InteriorNode interiorNode = new SequenceNode();
				interiorNode.LeftChild = this._contentNode;
				LeafNode leafNode = new LeafNode(this._positions.Add(this._symbols.AddName(XmlQualifiedName.Empty, null), null));
				interiorNode.RightChild = leafNode;
				this._contentNode.ExpandTree(interiorNode, this._symbols, this._positions);
				int count = this._symbols.Count;
				int count2 = this._positions.Count;
				BitSet bitSet = new BitSet(count2);
				BitSet lastpos = new BitSet(count2);
				BitSet[] array = new BitSet[count2];
				for (int i = 0; i < count2; i++)
				{
					array[i] = new BitSet(count2);
				}
				interiorNode.ConstructPos(bitSet, lastpos, array);
				if (this._minMaxNodesCount > 0)
				{
					BitSet bitSet2;
					BitSet[] minmaxFollowPos = this.CalculateTotalFollowposForRangeNodes(bitSet, array, out bitSet2);
					if (this._enableUpaCheck)
					{
						this.CheckCMUPAWithLeafRangeNodes(this.GetApplicableMinMaxFollowPos(bitSet, bitSet2, minmaxFollowPos));
						for (int j = 0; j < count2; j++)
						{
							this.CheckCMUPAWithLeafRangeNodes(this.GetApplicableMinMaxFollowPos(array[j], bitSet2, minmaxFollowPos));
						}
					}
					return new RangeContentValidator(bitSet, array, this._symbols, this._positions, leafNode.Pos, base.ContentType, interiorNode.LeftChild.IsNullable, bitSet2, this._minMaxNodesCount);
				}
				int[][] array2 = null;
				if (!this._symbols.IsUpaEnforced)
				{
					if (this._enableUpaCheck)
					{
						this.CheckUniqueParticleAttribution(bitSet, array);
					}
				}
				else if (useDFA)
				{
					array2 = this.BuildTransitionTable(bitSet, array, leafNode.Pos);
				}
				if (array2 != null)
				{
					return new DfaContentValidator(array2, this._symbols, base.ContentType, base.IsOpen, interiorNode.LeftChild.IsNullable);
				}
				return new NfaContentValidator(bitSet, array, this._symbols, this._positions, leafNode.Pos, base.ContentType, base.IsOpen, interiorNode.LeftChild.IsNullable);
			}
		}

		// Token: 0x06001E39 RID: 7737 RVA: 0x0010A014 File Offset: 0x00108C14
		private BitSet[] CalculateTotalFollowposForRangeNodes(BitSet firstpos, BitSet[] followpos, out BitSet posWithRangeTerminals)
		{
			int count = this._positions.Count;
			posWithRangeTerminals = new BitSet(count);
			BitSet[] array = new BitSet[this._minMaxNodesCount];
			int num = 0;
			for (int i = count - 1; i >= 0; i--)
			{
				Position position = this._positions[i];
				if (position.symbol == -2)
				{
					LeafRangeNode leafRangeNode = position.particle as LeafRangeNode;
					BitSet bitSet = new BitSet(count);
					bitSet.Clear();
					bitSet.Or(followpos[i]);
					if (leafRangeNode.Min != leafRangeNode.Max)
					{
						bitSet.Or(leafRangeNode.NextIteration);
					}
					for (int num2 = bitSet.NextSet(-1); num2 != -1; num2 = bitSet.NextSet(num2))
					{
						if (num2 > i)
						{
							Position position2 = this._positions[num2];
							if (position2.symbol == -2)
							{
								LeafRangeNode leafRangeNode2 = position2.particle as LeafRangeNode;
								bitSet.Or(array[leafRangeNode2.Pos]);
							}
						}
					}
					array[num] = bitSet;
					leafRangeNode.Pos = num++;
					posWithRangeTerminals.Set(i);
				}
			}
			return array;
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x0010A130 File Offset: 0x00108D30
		private void CheckCMUPAWithLeafRangeNodes(BitSet curpos)
		{
			object[] array = new object[this._symbols.Count];
			for (int num = curpos.NextSet(-1); num != -1; num = curpos.NextSet(num))
			{
				Position position = this._positions[num];
				int symbol = position.symbol;
				if (symbol >= 0)
				{
					if (array[symbol] != null)
					{
						throw new UpaException(array[symbol], position.particle);
					}
					array[symbol] = position.particle;
				}
			}
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x0010A19C File Offset: 0x00108D9C
		private BitSet GetApplicableMinMaxFollowPos(BitSet curpos, BitSet posWithRangeTerminals, BitSet[] minmaxFollowPos)
		{
			if (curpos.Intersects(posWithRangeTerminals))
			{
				BitSet bitSet = new BitSet(this._positions.Count);
				bitSet.Or(curpos);
				bitSet.And(posWithRangeTerminals);
				curpos = curpos.Clone();
				for (int num = bitSet.NextSet(-1); num != -1; num = bitSet.NextSet(num))
				{
					LeafRangeNode leafRangeNode = this._positions[num].particle as LeafRangeNode;
					curpos.Or(minmaxFollowPos[leafRangeNode.Pos]);
				}
			}
			return curpos;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x0010A218 File Offset: 0x00108E18
		private void CheckUniqueParticleAttribution(BitSet firstpos, BitSet[] followpos)
		{
			this.CheckUniqueParticleAttribution(firstpos);
			for (int i = 0; i < this._positions.Count; i++)
			{
				this.CheckUniqueParticleAttribution(followpos[i]);
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x0010A24C File Offset: 0x00108E4C
		private void CheckUniqueParticleAttribution(BitSet curpos)
		{
			object[] array = new object[this._symbols.Count];
			for (int num = curpos.NextSet(-1); num != -1; num = curpos.NextSet(num))
			{
				int symbol = this._positions[num].symbol;
				if (array[symbol] == null)
				{
					array[symbol] = this._positions[num].particle;
				}
				else if (array[symbol] != this._positions[num].particle)
				{
					throw new UpaException(array[symbol], this._positions[num].particle);
				}
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x0010A2E0 File Offset: 0x00108EE0
		private int[][] BuildTransitionTable(BitSet firstpos, BitSet[] followpos, int endMarkerPos)
		{
			int count = this._positions.Count;
			int num = 8192 / count;
			int count2 = this._symbols.Count;
			ArrayList arrayList = new ArrayList();
			Hashtable hashtable = new Hashtable();
			hashtable.Add(new BitSet(count), -1);
			Queue<BitSet> queue = new Queue<BitSet>();
			int num2 = 0;
			queue.Enqueue(firstpos);
			hashtable.Add(firstpos, 0);
			arrayList.Add(new int[count2 + 1]);
			while (queue.Count > 0)
			{
				BitSet bitSet = queue.Dequeue();
				int[] array = (int[])arrayList[num2];
				if (bitSet[endMarkerPos])
				{
					array[count2] = 1;
				}
				for (int i = 0; i < count2; i++)
				{
					BitSet bitSet2 = new BitSet(count);
					for (int num3 = bitSet.NextSet(-1); num3 != -1; num3 = bitSet.NextSet(num3))
					{
						if (i == this._positions[num3].symbol)
						{
							bitSet2.Or(followpos[num3]);
						}
					}
					object obj = hashtable[bitSet2];
					if (obj != null)
					{
						array[i] = (int)obj;
					}
					else
					{
						int num4 = hashtable.Count - 1;
						if (num4 >= num)
						{
							return null;
						}
						queue.Enqueue(bitSet2);
						hashtable.Add(bitSet2, num4);
						arrayList.Add(new int[count2 + 1]);
						array[i] = num4;
					}
				}
				num2++;
			}
			return (int[][])arrayList.ToArray(typeof(int[]));
		}

		// Token: 0x0400100A RID: 4106
		private SymbolsDictionary _symbols;

		// Token: 0x0400100B RID: 4107
		private Positions _positions;

		// Token: 0x0400100C RID: 4108
		private Stack<SyntaxTreeNode> _stack;

		// Token: 0x0400100D RID: 4109
		private SyntaxTreeNode _contentNode;

		// Token: 0x0400100E RID: 4110
		private bool _isPartial;

		// Token: 0x0400100F RID: 4111
		private int _minMaxNodesCount;

		// Token: 0x04001010 RID: 4112
		private readonly bool _enableUpaCheck;
	}
}
