using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003D9 RID: 985
	internal readonly struct MethodBodyInfo
	{
		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x00088734 File Offset: 0x00086934
		public IList<uint> Tokens { get; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x0008873C File Offset: 0x0008693C
		public HexSpan HeaderSpan { get; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x00088744 File Offset: 0x00086944
		public HexSpan InstructionsSpan { get; }

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x0008874C File Offset: 0x0008694C
		public HexSpan ExceptionsSpan { get; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x00088754 File Offset: 0x00086954
		public MethodBodyInfoFlags Flags { get; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x0008875C File Offset: 0x0008695C
		public bool IsSmallExceptionClauses
		{
			get
			{
				return (this.Flags & MethodBodyInfoFlags.SmallExceptionClauses) > MethodBodyInfoFlags.None;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x060021AD RID: 8621 RVA: 0x00088769 File Offset: 0x00086969
		public bool IsInvalid
		{
			get
			{
				return (this.Flags & MethodBodyInfoFlags.Invalid) > MethodBodyInfoFlags.None;
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x00088778 File Offset: 0x00086978
		public HexSpan Span
		{
			get
			{
				HexPosition end;
				if (this.ExceptionsSpan.Length != 0)
				{
					end = this.ExceptionsSpan.End;
				}
				else if (this.InstructionsSpan.Length != 0)
				{
					end = this.InstructionsSpan.End;
				}
				else
				{
					end = this.HeaderSpan.End;
				}
				return HexSpan.FromBounds(this.HeaderSpan.Start, end);
			}
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x00088800 File Offset: 0x00086A00
		public MethodBodyInfo(IList<uint> tokens, HexSpan headerSpan, HexSpan instructionsSpan, HexSpan exceptionsSpan, MethodBodyInfoFlags flags)
		{
			this.Tokens = tokens;
			this.HeaderSpan = headerSpan;
			this.InstructionsSpan = instructionsSpan;
			this.ExceptionsSpan = exceptionsSpan;
			this.Flags = flags;
		}
	}
}
