using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D3 RID: 1235
	[EditorBrowsable(EditorBrowsableState.Never)]
	public struct DodSequenceMerge
	{
		// Token: 0x06003174 RID: 12660 RVA: 0x0016DC3A File Offset: 0x0016C83A
		public void Create(XmlQueryRuntime runtime)
		{
			this._firstSequence = null;
			this._sequencesToMerge = null;
			this._nodeCount = 0;
			this._runtime = runtime;
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x0016DC58 File Offset: 0x0016C858
		public void AddSequence(IList<XPathNavigator> sequence)
		{
			if (sequence.Count == 0)
			{
				return;
			}
			if (this._firstSequence == null)
			{
				this._firstSequence = sequence;
				return;
			}
			if (this._sequencesToMerge == null)
			{
				this._sequencesToMerge = new List<IEnumerator<XPathNavigator>>();
				this.MoveAndInsertSequence(this._firstSequence.GetEnumerator());
				this._nodeCount = this._firstSequence.Count;
			}
			this.MoveAndInsertSequence(sequence.GetEnumerator());
			this._nodeCount += sequence.Count;
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x0016DCD4 File Offset: 0x0016C8D4
		public IList<XPathNavigator> MergeSequences()
		{
			if (this._firstSequence == null)
			{
				return XmlQueryNodeSequence.Empty;
			}
			if (this._sequencesToMerge == null || this._sequencesToMerge.Count <= 1)
			{
				return this._firstSequence;
			}
			XmlQueryNodeSequence xmlQueryNodeSequence = new XmlQueryNodeSequence(this._nodeCount);
			while (this._sequencesToMerge.Count != 1)
			{
				IEnumerator<XPathNavigator> enumerator = this._sequencesToMerge[this._sequencesToMerge.Count - 1];
				this._sequencesToMerge.RemoveAt(this._sequencesToMerge.Count - 1);
				xmlQueryNodeSequence.Add(enumerator.Current);
				this.MoveAndInsertSequence(enumerator);
			}
			do
			{
				xmlQueryNodeSequence.Add(this._sequencesToMerge[0].Current);
			}
			while (this._sequencesToMerge[0].MoveNext());
			return xmlQueryNodeSequence;
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x0016DD97 File Offset: 0x0016C997
		private void MoveAndInsertSequence(IEnumerator<XPathNavigator> sequence)
		{
			if (sequence.MoveNext())
			{
				this.InsertSequence(sequence);
			}
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x0016DDA8 File Offset: 0x0016C9A8
		private void InsertSequence(IEnumerator<XPathNavigator> sequence)
		{
			for (int i = this._sequencesToMerge.Count - 1; i >= 0; i--)
			{
				int num = this._runtime.ComparePosition(sequence.Current, this._sequencesToMerge[i].Current);
				if (num == -1)
				{
					this._sequencesToMerge.Insert(i + 1, sequence);
					return;
				}
				if (num == 0 && !sequence.MoveNext())
				{
					return;
				}
			}
			this._sequencesToMerge.Insert(0, sequence);
		}

		// Token: 0x04001BDF RID: 7135
		private IList<XPathNavigator> _firstSequence;

		// Token: 0x04001BE0 RID: 7136
		private List<IEnumerator<XPathNavigator>> _sequencesToMerge;

		// Token: 0x04001BE1 RID: 7137
		private int _nodeCount;

		// Token: 0x04001BE2 RID: 7138
		private XmlQueryRuntime _runtime;
	}
}
