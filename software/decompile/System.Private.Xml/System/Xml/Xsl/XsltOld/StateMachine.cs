using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000491 RID: 1169
	internal class StateMachine
	{
		// Token: 0x06002FEA RID: 12266 RVA: 0x001662F6 File Offset: 0x00164EF6
		internal StateMachine()
		{
			this._State = 0;
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x00166305 File Offset: 0x00164F05
		// (set) Token: 0x06002FEC RID: 12268 RVA: 0x0016630D File Offset: 0x00164F0D
		internal int State
		{
			get
			{
				return this._State;
			}
			set
			{
				this._State = value;
			}
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x00166316 File Offset: 0x00164F16
		internal void Reset()
		{
			this._State = 0;
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x00166320 File Offset: 0x00164F20
		internal int BeginOutlook(XPathNodeType nodeType)
		{
			return StateMachine.s_BeginTransitions[(int)nodeType][this._State];
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x00166340 File Offset: 0x00164F40
		internal int Begin(XPathNodeType nodeType)
		{
			int num = StateMachine.s_BeginTransitions[(int)nodeType][this._State];
			if (num != 16 && num != 32)
			{
				this._State = (num & 15);
			}
			return num;
		}

		// Token: 0x06002FF0 RID: 12272 RVA: 0x00166374 File Offset: 0x00164F74
		internal int EndOutlook(XPathNodeType nodeType)
		{
			return StateMachine.s_EndTransitions[(int)nodeType][this._State];
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x00166394 File Offset: 0x00164F94
		internal int End(XPathNodeType nodeType)
		{
			int num = StateMachine.s_EndTransitions[(int)nodeType][this._State];
			if (num != 16 && num != 32)
			{
				this._State = (num & 15);
			}
			return num;
		}

		// Token: 0x04001AA0 RID: 6816
		private int _State;

		// Token: 0x04001AA1 RID: 6817
		private static readonly int[][] s_BeginTransitions = new int[][]
		{
			new int[]
			{
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16
			},
			new int[]
			{
				40961,
				42241,
				16,
				16,
				41985,
				16,
				16,
				41985,
				40961,
				106497,
				16,
				16
			},
			new int[]
			{
				16,
				261,
				16,
				16,
				5,
				16,
				16,
				5,
				16,
				16,
				16,
				16
			},
			new int[]
			{
				16,
				258,
				16,
				16,
				2,
				16,
				16,
				16,
				16,
				16,
				16,
				16
			},
			new int[]
			{
				8200,
				9480,
				259,
				3,
				9224,
				262,
				6,
				9224,
				8,
				73736,
				10,
				11
			},
			new int[]
			{
				8200,
				9480,
				259,
				3,
				9224,
				262,
				6,
				9224,
				8,
				73736,
				10,
				11
			},
			new int[]
			{
				8200,
				9480,
				259,
				3,
				9224,
				262,
				6,
				9224,
				8,
				73736,
				10,
				11
			},
			new int[]
			{
				8203,
				9483,
				16,
				16,
				9227,
				16,
				16,
				9227,
				8203,
				73739,
				16,
				16
			},
			new int[]
			{
				8202,
				9482,
				16,
				16,
				9226,
				16,
				16,
				9226,
				8202,
				73738,
				16,
				16
			},
			new int[]
			{
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16,
				16
			}
		};

		// Token: 0x04001AA2 RID: 6818
		private static readonly int[][] s_EndTransitions = new int[][]
		{
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				94217,
				48,
				48,
				94729,
				48,
				48,
				94729,
				92681,
				92681,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				7,
				519,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				4,
				516,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				16393
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				16393,
				48
			},
			new int[]
			{
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48,
				48
			}
		};
	}
}
