using System;
using System.Collections;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000564 RID: 1380
	internal class XmlILConstructInfo : IQilAnnotation
	{
		// Token: 0x06003815 RID: 14357 RVA: 0x0017FA88 File Offset: 0x0017E688
		public static XmlILConstructInfo Read(QilNode nd)
		{
			XmlILAnnotation xmlILAnnotation = nd.Annotation as XmlILAnnotation;
			XmlILConstructInfo xmlILConstructInfo = (xmlILAnnotation != null) ? xmlILAnnotation.ConstructInfo : null;
			if (xmlILConstructInfo == null)
			{
				if (XmlILConstructInfo.s_default == null)
				{
					xmlILConstructInfo = new XmlILConstructInfo(QilNodeType.Unknown);
					xmlILConstructInfo._isReadOnly = true;
					XmlILConstructInfo.s_default = xmlILConstructInfo;
				}
				else
				{
					xmlILConstructInfo = XmlILConstructInfo.s_default;
				}
			}
			return xmlILConstructInfo;
		}

		// Token: 0x06003816 RID: 14358 RVA: 0x0017FADC File Offset: 0x0017E6DC
		public static XmlILConstructInfo Write(QilNode nd)
		{
			XmlILAnnotation xmlILAnnotation = XmlILAnnotation.Write(nd);
			XmlILConstructInfo xmlILConstructInfo = xmlILAnnotation.ConstructInfo;
			if (xmlILConstructInfo == null || xmlILConstructInfo._isReadOnly)
			{
				xmlILConstructInfo = new XmlILConstructInfo(nd.NodeType);
				xmlILAnnotation.ConstructInfo = xmlILConstructInfo;
			}
			return xmlILConstructInfo;
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x0017FB18 File Offset: 0x0017E718
		private XmlILConstructInfo(QilNodeType nodeType)
		{
			this._nodeType = nodeType;
			this._xstatesInitial = (this._xstatesFinal = PossibleXmlStates.Any);
			this._xstatesBeginLoop = (this._xstatesEndLoop = PossibleXmlStates.None);
			this._isNmspInScope = false;
			this._mightHaveNmsp = true;
			this._mightHaveAttrs = true;
			this._mightHaveDupAttrs = true;
			this._mightHaveNmspAfterAttrs = true;
			this._constrMeth = XmlILConstructMethod.Iterator;
			this._parentInfo = null;
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003818 RID: 14360 RVA: 0x0017FB83 File Offset: 0x0017E783
		// (set) Token: 0x06003819 RID: 14361 RVA: 0x0017FB8B File Offset: 0x0017E78B
		public PossibleXmlStates InitialStates
		{
			get
			{
				return this._xstatesInitial;
			}
			set
			{
				this._xstatesInitial = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x0600381A RID: 14362 RVA: 0x0017FB94 File Offset: 0x0017E794
		// (set) Token: 0x0600381B RID: 14363 RVA: 0x0017FB9C File Offset: 0x0017E79C
		public PossibleXmlStates FinalStates
		{
			get
			{
				return this._xstatesFinal;
			}
			set
			{
				this._xstatesFinal = value;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (set) Token: 0x0600381C RID: 14364 RVA: 0x0017FBA5 File Offset: 0x0017E7A5
		public PossibleXmlStates BeginLoopStates
		{
			set
			{
				this._xstatesBeginLoop = value;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (set) Token: 0x0600381D RID: 14365 RVA: 0x0017FBAE File Offset: 0x0017E7AE
		public PossibleXmlStates EndLoopStates
		{
			set
			{
				this._xstatesEndLoop = value;
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x0600381E RID: 14366 RVA: 0x0017FBB7 File Offset: 0x0017E7B7
		// (set) Token: 0x0600381F RID: 14367 RVA: 0x0017FBBF File Offset: 0x0017E7BF
		public XmlILConstructMethod ConstructMethod
		{
			get
			{
				return this._constrMeth;
			}
			set
			{
				this._constrMeth = value;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (set) Token: 0x06003820 RID: 14368 RVA: 0x0017FBC8 File Offset: 0x0017E7C8
		public bool PushToWriterFirst
		{
			set
			{
				XmlILConstructMethod constrMeth = this._constrMeth;
				if (constrMeth == XmlILConstructMethod.Iterator)
				{
					this._constrMeth = XmlILConstructMethod.WriterThenIterator;
					return;
				}
				if (constrMeth != XmlILConstructMethod.IteratorThenWriter)
				{
					return;
				}
				this._constrMeth = XmlILConstructMethod.Writer;
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06003821 RID: 14369 RVA: 0x0017FBF3 File Offset: 0x0017E7F3
		// (set) Token: 0x06003822 RID: 14370 RVA: 0x0017FC0C File Offset: 0x0017E80C
		public bool PushToWriterLast
		{
			get
			{
				return this._constrMeth == XmlILConstructMethod.Writer || this._constrMeth == XmlILConstructMethod.IteratorThenWriter;
			}
			set
			{
				XmlILConstructMethod constrMeth = this._constrMeth;
				if (constrMeth == XmlILConstructMethod.Iterator)
				{
					this._constrMeth = XmlILConstructMethod.IteratorThenWriter;
					return;
				}
				if (constrMeth != XmlILConstructMethod.WriterThenIterator)
				{
					return;
				}
				this._constrMeth = XmlILConstructMethod.Writer;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (set) Token: 0x06003823 RID: 14371 RVA: 0x0017FC38 File Offset: 0x0017E838
		public bool PullFromIteratorFirst
		{
			set
			{
				XmlILConstructMethod constrMeth = this._constrMeth;
				if (constrMeth == XmlILConstructMethod.Writer)
				{
					this._constrMeth = XmlILConstructMethod.IteratorThenWriter;
					return;
				}
				if (constrMeth != XmlILConstructMethod.WriterThenIterator)
				{
					return;
				}
				this._constrMeth = XmlILConstructMethod.Iterator;
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (set) Token: 0x06003824 RID: 14372 RVA: 0x0017FC64 File Offset: 0x0017E864
		public XmlILConstructInfo ParentInfo
		{
			set
			{
				this._parentInfo = value;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06003825 RID: 14373 RVA: 0x0017FC6D File Offset: 0x0017E86D
		public XmlILConstructInfo ParentElementInfo
		{
			get
			{
				if (this._parentInfo != null && this._parentInfo._nodeType == QilNodeType.ElementCtor)
				{
					return this._parentInfo;
				}
				return null;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06003826 RID: 14374 RVA: 0x0017FC8E File Offset: 0x0017E88E
		// (set) Token: 0x06003827 RID: 14375 RVA: 0x0017FC96 File Offset: 0x0017E896
		public bool IsNamespaceInScope
		{
			get
			{
				return this._isNmspInScope;
			}
			set
			{
				this._isNmspInScope = value;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06003828 RID: 14376 RVA: 0x0017FC9F File Offset: 0x0017E89F
		// (set) Token: 0x06003829 RID: 14377 RVA: 0x0017FCA7 File Offset: 0x0017E8A7
		public bool MightHaveNamespaces
		{
			get
			{
				return this._mightHaveNmsp;
			}
			set
			{
				this._mightHaveNmsp = value;
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600382A RID: 14378 RVA: 0x0017FCB0 File Offset: 0x0017E8B0
		// (set) Token: 0x0600382B RID: 14379 RVA: 0x0017FCB8 File Offset: 0x0017E8B8
		public bool MightHaveNamespacesAfterAttributes
		{
			get
			{
				return this._mightHaveNmspAfterAttrs;
			}
			set
			{
				this._mightHaveNmspAfterAttrs = value;
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600382C RID: 14380 RVA: 0x0017FCC1 File Offset: 0x0017E8C1
		// (set) Token: 0x0600382D RID: 14381 RVA: 0x0017FCC9 File Offset: 0x0017E8C9
		public bool MightHaveAttributes
		{
			get
			{
				return this._mightHaveAttrs;
			}
			set
			{
				this._mightHaveAttrs = value;
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x0600382E RID: 14382 RVA: 0x0017FCD2 File Offset: 0x0017E8D2
		// (set) Token: 0x0600382F RID: 14383 RVA: 0x0017FCDA File Offset: 0x0017E8DA
		public bool MightHaveDuplicateAttributes
		{
			get
			{
				return this._mightHaveDupAttrs;
			}
			set
			{
				this._mightHaveDupAttrs = value;
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003830 RID: 14384 RVA: 0x0017FCE3 File Offset: 0x0017E8E3
		public ArrayList CallersInfo
		{
			get
			{
				if (this._callersInfo == null)
				{
					this._callersInfo = new ArrayList();
				}
				return this._callersInfo;
			}
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x0017FD00 File Offset: 0x0017E900
		public override string ToString()
		{
			string text = "";
			if (this._constrMeth != XmlILConstructMethod.Iterator)
			{
				text += this._constrMeth.ToString();
				text = text + ", " + this._xstatesInitial.ToString();
				if (this._xstatesBeginLoop != PossibleXmlStates.None)
				{
					text = string.Concat(new string[]
					{
						text,
						" => ",
						this._xstatesBeginLoop.ToString(),
						" => ",
						this._xstatesEndLoop.ToString()
					});
				}
				text = text + " => " + this._xstatesFinal.ToString();
				if (!this.MightHaveAttributes)
				{
					text += ", NoAttrs";
				}
				if (!this.MightHaveDuplicateAttributes)
				{
					text += ", NoDupAttrs";
				}
				if (!this.MightHaveNamespaces)
				{
					text += ", NoNmsp";
				}
				if (!this.MightHaveNamespacesAfterAttributes)
				{
					text += ", NoNmspAfterAttrs";
				}
			}
			return text;
		}

		// Token: 0x04001F6B RID: 8043
		private readonly QilNodeType _nodeType;

		// Token: 0x04001F6C RID: 8044
		private PossibleXmlStates _xstatesInitial;

		// Token: 0x04001F6D RID: 8045
		private PossibleXmlStates _xstatesFinal;

		// Token: 0x04001F6E RID: 8046
		private PossibleXmlStates _xstatesBeginLoop;

		// Token: 0x04001F6F RID: 8047
		private PossibleXmlStates _xstatesEndLoop;

		// Token: 0x04001F70 RID: 8048
		private bool _isNmspInScope;

		// Token: 0x04001F71 RID: 8049
		private bool _mightHaveNmsp;

		// Token: 0x04001F72 RID: 8050
		private bool _mightHaveAttrs;

		// Token: 0x04001F73 RID: 8051
		private bool _mightHaveDupAttrs;

		// Token: 0x04001F74 RID: 8052
		private bool _mightHaveNmspAfterAttrs;

		// Token: 0x04001F75 RID: 8053
		private XmlILConstructMethod _constrMeth;

		// Token: 0x04001F76 RID: 8054
		private XmlILConstructInfo _parentInfo;

		// Token: 0x04001F77 RID: 8055
		private ArrayList _callersInfo;

		// Token: 0x04001F78 RID: 8056
		private bool _isReadOnly;

		// Token: 0x04001F79 RID: 8057
		private static volatile XmlILConstructInfo s_default;
	}
}
