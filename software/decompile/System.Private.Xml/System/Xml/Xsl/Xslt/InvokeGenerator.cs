using System;
using System.Collections.Generic;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000415 RID: 1045
	internal class InvokeGenerator : QilCloneVisitor
	{
		// Token: 0x06002ACD RID: 10957 RVA: 0x00148A30 File Offset: 0x00147630
		public InvokeGenerator(XsltQilFactory f, bool debug) : base(f.BaseFactory)
		{
			this._debug = debug;
			this._fac = f;
			this._iterStack = new Stack<QilIterator>();
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x00148A58 File Offset: 0x00147658
		public QilNode GenerateInvoke(QilFunction func, IList<XslNode> actualArgs)
		{
			this._iterStack.Clear();
			this._formalArgs = func.Arguments;
			this._invokeArgs = this._fac.ActualParameterList();
			this._curArg = 0;
			while (this._curArg < this._formalArgs.Count)
			{
				QilParameter qilParameter = (QilParameter)this._formalArgs[this._curArg];
				QilNode qilNode = this.FindActualArg(qilParameter, actualArgs);
				if (qilNode == null)
				{
					if (this._debug)
					{
						if (qilParameter.Name.NamespaceUri == "urn:schemas-microsoft-com:xslt-debug")
						{
							qilNode = base.Clone(qilParameter.DefaultValue);
						}
						else
						{
							qilNode = this._fac.DefaultValueMarker();
						}
					}
					else
					{
						qilNode = base.Clone(qilParameter.DefaultValue);
					}
				}
				XmlQueryType xmlType = qilParameter.XmlType;
				XmlQueryType xmlType2 = qilNode.XmlType;
				if (!xmlType2.IsSubtypeOf(xmlType))
				{
					qilNode = this._fac.TypeAssert(qilNode, xmlType);
				}
				this._invokeArgs.Add(qilNode);
				this._curArg++;
			}
			QilNode qilNode2 = this._fac.Invoke(func, this._invokeArgs);
			while (this._iterStack.Count != 0)
			{
				qilNode2 = this._fac.Loop(this._iterStack.Pop(), qilNode2);
			}
			return qilNode2;
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x00148B98 File Offset: 0x00147798
		private QilNode FindActualArg(QilParameter formalArg, IList<XslNode> actualArgs)
		{
			QilName name = formalArg.Name;
			foreach (XslNode xslNode in actualArgs)
			{
				if (xslNode.Name.Equals(name))
				{
					return ((VarPar)xslNode).Value;
				}
			}
			return null;
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x00148C00 File Offset: 0x00147800
		protected override QilNode VisitReference(QilNode n)
		{
			QilNode qilNode = base.FindClonedReference(n);
			if (qilNode != null)
			{
				return qilNode;
			}
			int i = 0;
			while (i < this._curArg)
			{
				if (n == this._formalArgs[i])
				{
					if (this._invokeArgs[i] is QilLiteral)
					{
						return this._invokeArgs[i].ShallowClone(this._fac.BaseFactory);
					}
					if (!(this._invokeArgs[i] is QilIterator))
					{
						QilIterator qilIterator = this._fac.BaseFactory.Let(this._invokeArgs[i]);
						this._iterStack.Push(qilIterator);
						this._invokeArgs[i] = qilIterator;
					}
					return this._invokeArgs[i];
				}
				else
				{
					i++;
				}
			}
			return n;
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x00071083 File Offset: 0x0006FC83
		protected override QilNode VisitFunction(QilFunction n)
		{
			return n;
		}

		// Token: 0x040017A5 RID: 6053
		private readonly bool _debug;

		// Token: 0x040017A6 RID: 6054
		private readonly Stack<QilIterator> _iterStack;

		// Token: 0x040017A7 RID: 6055
		private QilList _formalArgs;

		// Token: 0x040017A8 RID: 6056
		private QilList _invokeArgs;

		// Token: 0x040017A9 RID: 6057
		private int _curArg;

		// Token: 0x040017AA RID: 6058
		private readonly XsltQilFactory _fac;
	}
}
