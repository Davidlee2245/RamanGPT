using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.XPath;
using MS.Internal.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000451 RID: 1105
	internal class ActionFrame
	{
		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06002D30 RID: 11568 RVA: 0x0015AC9C File Offset: 0x0015989C
		// (set) Token: 0x06002D31 RID: 11569 RVA: 0x0015ACA4 File Offset: 0x001598A4
		internal PrefixQName CalulatedName
		{
			get
			{
				return this._calulatedName;
			}
			set
			{
				this._calulatedName = value;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x0015ACAD File Offset: 0x001598AD
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x0015ACB5 File Offset: 0x001598B5
		internal string StoredOutput
		{
			get
			{
				return this._storedOutput;
			}
			set
			{
				this._storedOutput = value;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x0015ACBE File Offset: 0x001598BE
		// (set) Token: 0x06002D35 RID: 11573 RVA: 0x0015ACC6 File Offset: 0x001598C6
		internal int State
		{
			get
			{
				return this._state;
			}
			set
			{
				this._state = value;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06002D36 RID: 11574 RVA: 0x0015ACCF File Offset: 0x001598CF
		// (set) Token: 0x06002D37 RID: 11575 RVA: 0x0015ACD7 File Offset: 0x001598D7
		internal int Counter
		{
			get
			{
				return this._counter;
			}
			set
			{
				this._counter = value;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x0015ACE0 File Offset: 0x001598E0
		internal XPathNavigator Node
		{
			get
			{
				if (this._nodeSet != null)
				{
					return this._nodeSet.Current;
				}
				return null;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06002D39 RID: 11577 RVA: 0x0015ACF7 File Offset: 0x001598F7
		internal XPathNodeIterator NodeSet
		{
			get
			{
				return this._nodeSet;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002D3A RID: 11578 RVA: 0x0015ACFF File Offset: 0x001598FF
		internal XPathNodeIterator NewNodeSet
		{
			get
			{
				return this._newNodeSet;
			}
		}

		// Token: 0x06002D3B RID: 11579 RVA: 0x0015AD08 File Offset: 0x00159908
		internal int IncrementCounter()
		{
			int num = this._counter + 1;
			this._counter = num;
			return num;
		}

		// Token: 0x06002D3C RID: 11580 RVA: 0x0015AD26 File Offset: 0x00159926
		internal void AllocateVariables(int count)
		{
			if (0 < count)
			{
				this._variables = new object[count];
				return;
			}
			this._variables = null;
		}

		// Token: 0x06002D3D RID: 11581 RVA: 0x0015AD40 File Offset: 0x00159940
		internal object GetVariable(int index)
		{
			return this._variables[index];
		}

		// Token: 0x06002D3E RID: 11582 RVA: 0x0015AD4A File Offset: 0x0015994A
		internal void SetVariable(int index, object value)
		{
			this._variables[index] = value;
		}

		// Token: 0x06002D3F RID: 11583 RVA: 0x0015AD55 File Offset: 0x00159955
		internal void SetParameter(XmlQualifiedName name, object value)
		{
			if (this._withParams == null)
			{
				this._withParams = new Hashtable();
			}
			this._withParams[name] = value;
		}

		// Token: 0x06002D40 RID: 11584 RVA: 0x0015AD77 File Offset: 0x00159977
		internal void ResetParams()
		{
			if (this._withParams != null)
			{
				this._withParams.Clear();
			}
		}

		// Token: 0x06002D41 RID: 11585 RVA: 0x0015AD8C File Offset: 0x0015998C
		internal object GetParameter(XmlQualifiedName name)
		{
			if (this._withParams != null)
			{
				return this._withParams[name];
			}
			return null;
		}

		// Token: 0x06002D42 RID: 11586 RVA: 0x0015ADA4 File Offset: 0x001599A4
		internal void InitNodeSet(XPathNodeIterator nodeSet)
		{
			this._nodeSet = nodeSet;
		}

		// Token: 0x06002D43 RID: 11587 RVA: 0x0015ADAD File Offset: 0x001599AD
		[MemberNotNull("_newNodeSet")]
		internal void InitNewNodeSet(XPathNodeIterator nodeSet)
		{
			this._newNodeSet = nodeSet;
		}

		// Token: 0x06002D44 RID: 11588 RVA: 0x0015ADB8 File Offset: 0x001599B8
		[MemberNotNull("_newNodeSet")]
		internal void SortNewNodeSet(Processor proc, ArrayList sortarray)
		{
			int count = sortarray.Count;
			XPathSortComparer xpathSortComparer = new XPathSortComparer(count);
			for (int i = 0; i < count; i++)
			{
				Sort sort = (Sort)sortarray[i];
				Query compiledQuery = proc.GetCompiledQuery(sort.select);
				xpathSortComparer.AddSort(compiledQuery, new XPathComparerHelper(sort.order, sort.caseOrder, sort.lang, sort.dataType));
			}
			List<SortKey> list = new List<SortKey>();
			while (this.NewNextNode(proc))
			{
				XPathNodeIterator nodeSet = this._nodeSet;
				this._nodeSet = this._newNodeSet;
				SortKey sortKey = new SortKey(count, list.Count, this._newNodeSet.Current.Clone());
				for (int j = 0; j < count; j++)
				{
					sortKey[j] = xpathSortComparer.Expression(j).Evaluate(this._newNodeSet);
				}
				list.Add(sortKey);
				this._nodeSet = nodeSet;
			}
			list.Sort(xpathSortComparer);
			this._newNodeSet = new ActionFrame.XPathSortArrayIterator(list);
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x0015AEB7 File Offset: 0x00159AB7
		internal void Finished()
		{
			this.State = -1;
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x0015AEC0 File Offset: 0x00159AC0
		internal void Inherit(ActionFrame parent)
		{
			this._variables = parent._variables;
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x0015AECE File Offset: 0x00159ACE
		private void Init(Action action, ActionFrame container, XPathNodeIterator nodeSet)
		{
			this._state = 0;
			this._action = action;
			this._container = container;
			this._currentAction = 0;
			this._nodeSet = nodeSet;
			this._newNodeSet = null;
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x0015AEFA File Offset: 0x00159AFA
		internal void Init(Action action, XPathNodeIterator nodeSet)
		{
			this.Init(action, null, nodeSet);
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x0015AF05 File Offset: 0x00159B05
		internal void Init(ActionFrame containerFrame, XPathNodeIterator nodeSet)
		{
			this.Init(containerFrame.GetAction(0), containerFrame, nodeSet);
		}

		// Token: 0x06002D4A RID: 11594 RVA: 0x0015AF16 File Offset: 0x00159B16
		internal void SetAction(Action action)
		{
			this.SetAction(action, 0);
		}

		// Token: 0x06002D4B RID: 11595 RVA: 0x0015AF20 File Offset: 0x00159B20
		internal void SetAction(Action action, int state)
		{
			this._action = action;
			this._state = state;
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x0015AF30 File Offset: 0x00159B30
		private Action GetAction(int actionIndex)
		{
			return ((ContainerAction)this._action).GetAction(actionIndex);
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x0015AF43 File Offset: 0x00159B43
		internal void Exit()
		{
			this.Finished();
			this._container = null;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x0015AF54 File Offset: 0x00159B54
		[MemberNotNullWhen(false, "_action")]
		internal bool Execute(Processor processor)
		{
			if (this._action == null)
			{
				return true;
			}
			this._action.Execute(processor, this);
			if (this.State == -1)
			{
				if (this._container != null)
				{
					this._currentAction++;
					this._action = this._container.GetAction(this._currentAction);
					this.State = 0;
				}
				else
				{
					this._action = null;
				}
				return this._action == null;
			}
			return false;
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x0015AFCC File Offset: 0x00159BCC
		internal bool NextNode(Processor proc)
		{
			bool flag = this._nodeSet.MoveNext();
			if (flag && proc.Stylesheet.Whitespace)
			{
				XPathNodeType nodeType = this._nodeSet.Current.NodeType;
				if (nodeType == XPathNodeType.Whitespace)
				{
					XPathNavigator xpathNavigator = this._nodeSet.Current.Clone();
					bool flag2;
					do
					{
						xpathNavigator.MoveTo(this._nodeSet.Current);
						xpathNavigator.MoveToParent();
						flag2 = (!proc.Stylesheet.PreserveWhiteSpace(proc, xpathNavigator) && (flag = this._nodeSet.MoveNext()));
						nodeType = this._nodeSet.Current.NodeType;
					}
					while (flag2 && nodeType == XPathNodeType.Whitespace);
				}
			}
			return flag;
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x0015B070 File Offset: 0x00159C70
		internal bool NewNextNode(Processor proc)
		{
			bool flag = this._newNodeSet.MoveNext();
			if (flag && proc.Stylesheet.Whitespace)
			{
				XPathNodeType nodeType = this._newNodeSet.Current.NodeType;
				if (nodeType == XPathNodeType.Whitespace)
				{
					XPathNavigator xpathNavigator = this._newNodeSet.Current.Clone();
					bool flag2;
					do
					{
						xpathNavigator.MoveTo(this._newNodeSet.Current);
						xpathNavigator.MoveToParent();
						flag2 = (!proc.Stylesheet.PreserveWhiteSpace(proc, xpathNavigator) && (flag = this._newNodeSet.MoveNext()));
						nodeType = this._newNodeSet.Current.NodeType;
					}
					while (flag2 && nodeType == XPathNodeType.Whitespace);
				}
			}
			return flag;
		}

		// Token: 0x04001968 RID: 6504
		private int _state;

		// Token: 0x04001969 RID: 6505
		private int _counter;

		// Token: 0x0400196A RID: 6506
		private object[] _variables;

		// Token: 0x0400196B RID: 6507
		private Hashtable _withParams;

		// Token: 0x0400196C RID: 6508
		private Action _action;

		// Token: 0x0400196D RID: 6509
		private ActionFrame _container;

		// Token: 0x0400196E RID: 6510
		private int _currentAction;

		// Token: 0x0400196F RID: 6511
		private XPathNodeIterator _nodeSet;

		// Token: 0x04001970 RID: 6512
		private XPathNodeIterator _newNodeSet;

		// Token: 0x04001971 RID: 6513
		private PrefixQName _calulatedName;

		// Token: 0x04001972 RID: 6514
		private string _storedOutput;

		// Token: 0x02000452 RID: 1106
		private class XPathSortArrayIterator : XPathArrayIterator
		{
			// Token: 0x06002D52 RID: 11602 RVA: 0x0015B114 File Offset: 0x00159D14
			public XPathSortArrayIterator(List<SortKey> list) : base(list)
			{
			}

			// Token: 0x06002D53 RID: 11603 RVA: 0x0015B11D File Offset: 0x00159D1D
			public XPathSortArrayIterator(ActionFrame.XPathSortArrayIterator it) : base(it)
			{
			}

			// Token: 0x06002D54 RID: 11604 RVA: 0x0015B126 File Offset: 0x00159D26
			public override XPathNodeIterator Clone()
			{
				return new ActionFrame.XPathSortArrayIterator(this);
			}

			// Token: 0x17000C9A RID: 3226
			// (get) Token: 0x06002D55 RID: 11605 RVA: 0x0015B12E File Offset: 0x00159D2E
			public override XPathNavigator Current
			{
				get
				{
					return ((SortKey)this.list[this.index - 1]).Node;
				}
			}
		}
	}
}
