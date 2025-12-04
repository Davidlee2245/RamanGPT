using System;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x0200018F RID: 399
	public sealed class MethodBody : IChunk
	{
		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x060015A4 RID: 5540 RVA: 0x0003F0ED File Offset: 0x0003D2ED
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x0003F0F5 File Offset: 0x0003D2F5
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x060015A6 RID: 5542 RVA: 0x0003F0FD File Offset: 0x0003D2FD
		public byte[] Code
		{
			get
			{
				return this.code;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x0003F105 File Offset: 0x0003D305
		public byte[] ExtraSections
		{
			get
			{
				return this.extraSections;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x060015A8 RID: 5544 RVA: 0x0003F10D File Offset: 0x0003D30D
		public uint LocalVarSigTok
		{
			get
			{
				return this.localVarSigTok;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x0003F115 File Offset: 0x0003D315
		public bool IsFat
		{
			get
			{
				return !this.isTiny;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x060015AA RID: 5546 RVA: 0x0003F120 File Offset: 0x0003D320
		public bool IsTiny
		{
			get
			{
				return this.isTiny;
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x0003F128 File Offset: 0x0003D328
		public bool HasExtraSections
		{
			get
			{
				return this.extraSections != null && this.extraSections.Length != 0;
			}
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0003F13E File Offset: 0x0003D33E
		public MethodBody(byte[] code) : this(code, null, 0U)
		{
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0003F149 File Offset: 0x0003D349
		public MethodBody(byte[] code, byte[] extraSections) : this(code, extraSections, 0U)
		{
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0003F154 File Offset: 0x0003D354
		public MethodBody(byte[] code, byte[] extraSections, uint localVarSigTok)
		{
			this.isTiny = ((code[0] & 3) == 2);
			this.code = code;
			this.extraSections = extraSections;
			this.localVarSigTok = localVarSigTok;
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0003F180 File Offset: 0x0003D380
		public int GetApproximateSizeOfMethodBody()
		{
			int num = this.code.Length;
			if (this.extraSections != null)
			{
				num = Utils.AlignUp(num, 4U);
				num += this.extraSections.Length;
				num = Utils.AlignUp(num, 4U);
			}
			return num;
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x0003F1BC File Offset: 0x0003D3BC
		internal bool CanReuse(RVA origRva, uint origSize)
		{
			uint num;
			if (this.HasExtraSections)
			{
				num = (origRva + (uint)this.code.Length).AlignUp(4U) + (uint)this.extraSections.Length - origRva;
			}
			else
			{
				num = (uint)this.code.Length;
			}
			return num <= origSize;
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x0003F200 File Offset: 0x0003D400
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.offset = offset;
			this.rva = rva;
			if (this.HasExtraSections)
			{
				RVA rva2 = rva + (uint)this.code.Length;
				rva2 = rva2.AlignUp(4U);
				rva2 += (uint)this.extraSections.Length;
				this.length = rva2 - rva;
				return;
			}
			this.length = (uint)this.code.Length;
		}

		// Token: 0x060015B2 RID: 5554 RVA: 0x0003F259 File Offset: 0x0003D459
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x0003F261 File Offset: 0x0003D461
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x0003F26C File Offset: 0x0003D46C
		public void WriteTo(DataWriter writer)
		{
			writer.WriteBytes(this.code);
			if (this.HasExtraSections)
			{
				RVA rva = this.rva + (uint)this.code.Length;
				writer.WriteZeroes((int)(rva.AlignUp(4U) - rva));
				writer.WriteBytes(this.extraSections);
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x0003F2B8 File Offset: 0x0003D4B8
		public override int GetHashCode()
		{
			return Utils.GetHashCode(this.code) + Utils.GetHashCode(this.extraSections);
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x0003F2D4 File Offset: 0x0003D4D4
		public override bool Equals(object obj)
		{
			MethodBody methodBody = obj as MethodBody;
			return methodBody != null && Utils.Equals(this.code, methodBody.code) && Utils.Equals(this.extraSections, methodBody.extraSections);
		}

		// Token: 0x040006EC RID: 1772
		private const uint EXTRA_SECTIONS_ALIGNMENT = 4U;

		// Token: 0x040006ED RID: 1773
		private readonly bool isTiny;

		// Token: 0x040006EE RID: 1774
		private readonly byte[] code;

		// Token: 0x040006EF RID: 1775
		private readonly byte[] extraSections;

		// Token: 0x040006F0 RID: 1776
		private uint length;

		// Token: 0x040006F1 RID: 1777
		private FileOffset offset;

		// Token: 0x040006F2 RID: 1778
		private RVA rva;

		// Token: 0x040006F3 RID: 1779
		private readonly uint localVarSigTok;
	}
}
