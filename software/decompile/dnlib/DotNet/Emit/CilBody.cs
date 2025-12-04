using System;
using System.Collections.Generic;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet.Emit
{
	// Token: 0x020002BC RID: 700
	public sealed class CilBody : MethodBody
	{
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002091 RID: 8337 RVA: 0x00064393 File Offset: 0x00062593
		// (set) Token: 0x06002092 RID: 8338 RVA: 0x0006439B File Offset: 0x0006259B
		public bool KeepOldMaxStack
		{
			get
			{
				return this.keepOldMaxStack;
			}
			set
			{
				this.keepOldMaxStack = value;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002093 RID: 8339 RVA: 0x000643A4 File Offset: 0x000625A4
		// (set) Token: 0x06002094 RID: 8340 RVA: 0x000643AC File Offset: 0x000625AC
		public bool InitLocals
		{
			get
			{
				return this.initLocals;
			}
			set
			{
				this.initLocals = value;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002095 RID: 8341 RVA: 0x000643B5 File Offset: 0x000625B5
		// (set) Token: 0x06002096 RID: 8342 RVA: 0x000643BD File Offset: 0x000625BD
		public byte HeaderSize
		{
			get
			{
				return this.headerSize;
			}
			set
			{
				this.headerSize = value;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002097 RID: 8343 RVA: 0x000643C6 File Offset: 0x000625C6
		public bool IsSmallHeader
		{
			get
			{
				return this.headerSize == 1;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x000643D1 File Offset: 0x000625D1
		public bool IsBigHeader
		{
			get
			{
				return this.headerSize != 1;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002099 RID: 8345 RVA: 0x000643DF File Offset: 0x000625DF
		// (set) Token: 0x0600209A RID: 8346 RVA: 0x000643E7 File Offset: 0x000625E7
		public ushort MaxStack
		{
			get
			{
				return this.maxStack;
			}
			set
			{
				this.maxStack = value;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x0600209B RID: 8347 RVA: 0x000643F0 File Offset: 0x000625F0
		// (set) Token: 0x0600209C RID: 8348 RVA: 0x000643F8 File Offset: 0x000625F8
		public uint LocalVarSigTok
		{
			get
			{
				return this.localVarSigTok;
			}
			set
			{
				this.localVarSigTok = value;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x0600209D RID: 8349 RVA: 0x00064401 File Offset: 0x00062601
		public bool HasInstructions
		{
			get
			{
				return this.instructions.Count > 0;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x00064411 File Offset: 0x00062611
		public IList<Instruction> Instructions
		{
			get
			{
				return this.instructions;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x0600209F RID: 8351 RVA: 0x00064419 File Offset: 0x00062619
		public bool HasExceptionHandlers
		{
			get
			{
				return this.exceptionHandlers.Count > 0;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x00064429 File Offset: 0x00062629
		public IList<ExceptionHandler> ExceptionHandlers
		{
			get
			{
				return this.exceptionHandlers;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060020A1 RID: 8353 RVA: 0x00064431 File Offset: 0x00062631
		public bool HasVariables
		{
			get
			{
				return this.localList.Count > 0;
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x00064441 File Offset: 0x00062641
		public LocalList Variables
		{
			get
			{
				return this.localList;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060020A3 RID: 8355 RVA: 0x00064449 File Offset: 0x00062649
		// (set) Token: 0x060020A4 RID: 8356 RVA: 0x00064451 File Offset: 0x00062651
		public PdbMethod PdbMethod
		{
			get
			{
				return this.pdbMethod;
			}
			set
			{
				this.pdbMethod = value;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060020A5 RID: 8357 RVA: 0x0006445A File Offset: 0x0006265A
		public bool HasPdbMethod
		{
			get
			{
				return this.PdbMethod != null;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x00064468 File Offset: 0x00062668
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x00064470 File Offset: 0x00062670
		internal uint MetadataBodySize { get; set; }

		// Token: 0x060020A8 RID: 8360 RVA: 0x00064479 File Offset: 0x00062679
		public CilBody()
		{
			this.initLocals = true;
			this.instructions = new List<Instruction>();
			this.exceptionHandlers = new List<ExceptionHandler>();
			this.localList = new LocalList();
		}

		// Token: 0x060020A9 RID: 8361 RVA: 0x000644A9 File Offset: 0x000626A9
		public CilBody(bool initLocals, IList<Instruction> instructions, IList<ExceptionHandler> exceptionHandlers, IList<Local> locals)
		{
			this.initLocals = initLocals;
			this.instructions = instructions;
			this.exceptionHandlers = exceptionHandlers;
			this.localList = new LocalList(locals);
		}

		// Token: 0x060020AA RID: 8362 RVA: 0x000644D3 File Offset: 0x000626D3
		public void SimplifyMacros(IList<Parameter> parameters)
		{
			this.instructions.SimplifyMacros(this.localList, parameters);
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000644E7 File Offset: 0x000626E7
		public void OptimizeMacros()
		{
			this.instructions.OptimizeMacros();
		}

		// Token: 0x060020AC RID: 8364 RVA: 0x000644F4 File Offset: 0x000626F4
		public void SimplifyBranches()
		{
			this.instructions.SimplifyBranches();
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x00064501 File Offset: 0x00062701
		public void OptimizeBranches()
		{
			this.instructions.OptimizeBranches();
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x0006450E File Offset: 0x0006270E
		public uint UpdateInstructionOffsets()
		{
			return this.instructions.UpdateInstructionOffsets();
		}

		// Token: 0x04000E3E RID: 3646
		private bool keepOldMaxStack;

		// Token: 0x04000E3F RID: 3647
		private bool initLocals;

		// Token: 0x04000E40 RID: 3648
		private byte headerSize;

		// Token: 0x04000E41 RID: 3649
		private ushort maxStack;

		// Token: 0x04000E42 RID: 3650
		private uint localVarSigTok;

		// Token: 0x04000E43 RID: 3651
		private readonly IList<Instruction> instructions;

		// Token: 0x04000E44 RID: 3652
		private readonly IList<ExceptionHandler> exceptionHandlers;

		// Token: 0x04000E45 RID: 3653
		private readonly LocalList localList;

		// Token: 0x04000E46 RID: 3654
		public const byte SMALL_HEADER_SIZE = 1;

		// Token: 0x04000E47 RID: 3655
		private PdbMethod pdbMethod;
	}
}
