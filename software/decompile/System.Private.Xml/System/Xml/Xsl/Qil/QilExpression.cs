using System;
using System.Collections.Generic;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000532 RID: 1330
	internal class QilExpression : QilNode
	{
		// Token: 0x06003475 RID: 13429 RVA: 0x00177290 File Offset: 0x00175E90
		public QilExpression(QilNodeType nodeType, QilNode root, QilFactory factory) : base(nodeType)
		{
			this._factory = factory;
			this._isDebug = factory.False();
			this._defWSet = factory.LiteralObject(new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Auto
			});
			this._wsRules = factory.LiteralObject(new List<WhitespaceRule>());
			this._gloVars = factory.GlobalVariableList();
			this._gloParams = factory.GlobalParameterList();
			this._earlBnd = factory.LiteralObject(new List<EarlyBoundInfo>());
			this._funList = factory.FunctionList();
			this._rootNod = root;
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003476 RID: 13430 RVA: 0x000E899D File Offset: 0x000E759D
		public override int Count
		{
			get
			{
				return 8;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		public override QilNode this[int index]
		{
			get
			{
				QilNode result;
				switch (index)
				{
				case 0:
					result = this._isDebug;
					break;
				case 1:
					result = this._defWSet;
					break;
				case 2:
					result = this._wsRules;
					break;
				case 3:
					result = this._gloParams;
					break;
				case 4:
					result = this._gloVars;
					break;
				case 5:
					result = this._earlBnd;
					break;
				case 6:
					result = this._funList;
					break;
				case 7:
					result = this._rootNod;
					break;
				default:
					throw new IndexOutOfRangeException();
				}
				return result;
			}
			set
			{
				switch (index)
				{
				case 0:
					this._isDebug = value;
					return;
				case 1:
					this._defWSet = value;
					return;
				case 2:
					this._wsRules = value;
					return;
				case 3:
					this._gloParams = value;
					return;
				case 4:
					this._gloVars = value;
					return;
				case 5:
					this._earlBnd = value;
					return;
				case 6:
					this._funList = value;
					return;
				case 7:
					this._rootNod = value;
					return;
				default:
					throw new IndexOutOfRangeException();
				}
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06003479 RID: 13433 RVA: 0x0017741E File Offset: 0x0017601E
		public QilFactory Factory
		{
			get
			{
				return this._factory;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x0600347A RID: 13434 RVA: 0x00177426 File Offset: 0x00176026
		// (set) Token: 0x0600347B RID: 13435 RVA: 0x00177437 File Offset: 0x00176037
		public bool IsDebug
		{
			get
			{
				return this._isDebug.NodeType == QilNodeType.True;
			}
			set
			{
				this._isDebug = (value ? this._factory.True() : this._factory.False());
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600347C RID: 13436 RVA: 0x0017745A File Offset: 0x0017605A
		// (set) Token: 0x0600347D RID: 13437 RVA: 0x00177471 File Offset: 0x00176071
		public XmlWriterSettings DefaultWriterSettings
		{
			get
			{
				return (XmlWriterSettings)((QilLiteral)this._defWSet).Value;
			}
			set
			{
				value.ReadOnly = true;
				((QilLiteral)this._defWSet).Value = value;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600347E RID: 13438 RVA: 0x0017748B File Offset: 0x0017608B
		// (set) Token: 0x0600347F RID: 13439 RVA: 0x001774A2 File Offset: 0x001760A2
		public IList<WhitespaceRule> WhitespaceRules
		{
			get
			{
				return (IList<WhitespaceRule>)((QilLiteral)this._wsRules).Value;
			}
			set
			{
				((QilLiteral)this._wsRules).Value = value;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06003480 RID: 13440 RVA: 0x001774B5 File Offset: 0x001760B5
		// (set) Token: 0x06003481 RID: 13441 RVA: 0x001774C2 File Offset: 0x001760C2
		public QilList GlobalParameterList
		{
			get
			{
				return (QilList)this._gloParams;
			}
			set
			{
				this._gloParams = value;
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06003482 RID: 13442 RVA: 0x001774CB File Offset: 0x001760CB
		// (set) Token: 0x06003483 RID: 13443 RVA: 0x001774D8 File Offset: 0x001760D8
		public QilList GlobalVariableList
		{
			get
			{
				return (QilList)this._gloVars;
			}
			set
			{
				this._gloVars = value;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06003484 RID: 13444 RVA: 0x001774E1 File Offset: 0x001760E1
		// (set) Token: 0x06003485 RID: 13445 RVA: 0x001774F8 File Offset: 0x001760F8
		public IList<EarlyBoundInfo> EarlyBoundTypes
		{
			get
			{
				return (IList<EarlyBoundInfo>)((QilLiteral)this._earlBnd).Value;
			}
			set
			{
				((QilLiteral)this._earlBnd).Value = value;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06003486 RID: 13446 RVA: 0x0017750B File Offset: 0x0017610B
		// (set) Token: 0x06003487 RID: 13447 RVA: 0x00177518 File Offset: 0x00176118
		public QilList FunctionList
		{
			get
			{
				return (QilList)this._funList;
			}
			set
			{
				this._funList = value;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06003488 RID: 13448 RVA: 0x00177521 File Offset: 0x00176121
		// (set) Token: 0x06003489 RID: 13449 RVA: 0x00177529 File Offset: 0x00176129
		public QilNode Root
		{
			get
			{
				return this._rootNod;
			}
			set
			{
				this._rootNod = value;
			}
		}

		// Token: 0x04001D76 RID: 7542
		private QilFactory _factory;

		// Token: 0x04001D77 RID: 7543
		private QilNode _isDebug;

		// Token: 0x04001D78 RID: 7544
		private QilNode _defWSet;

		// Token: 0x04001D79 RID: 7545
		private QilNode _wsRules;

		// Token: 0x04001D7A RID: 7546
		private QilNode _gloVars;

		// Token: 0x04001D7B RID: 7547
		private QilNode _gloParams;

		// Token: 0x04001D7C RID: 7548
		private QilNode _earlBnd;

		// Token: 0x04001D7D RID: 7549
		private QilNode _funList;

		// Token: 0x04001D7E RID: 7550
		private QilNode _rootNod;
	}
}
