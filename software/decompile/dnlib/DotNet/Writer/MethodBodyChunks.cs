using System;
using System.Collections.Generic;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000190 RID: 400
	public sealed class MethodBodyChunks : IChunk
	{
		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x0003F313 File Offset: 0x0003D513
		public FileOffset FileOffset
		{
			get
			{
				return this.offset;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x0003F31B File Offset: 0x0003D51B
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x060015B9 RID: 5561 RVA: 0x0003F323 File Offset: 0x0003D523
		public uint SavedBytes
		{
			get
			{
				return this.savedBytes;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x0003F32B File Offset: 0x0003D52B
		// (set) Token: 0x060015BB RID: 5563 RVA: 0x0003F333 File Offset: 0x0003D533
		internal bool CanReuseOldBodyLocation { get; set; }

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x0003F33C File Offset: 0x0003D53C
		internal bool ReusedAllMethodBodyLocations
		{
			get
			{
				return this.tinyMethods.Count == 0 && this.fatMethods.Count == 0;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x0003F35B File Offset: 0x0003D55B
		internal bool HasReusedMethods
		{
			get
			{
				return this.reusedMethods.Count > 0;
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x0003F36C File Offset: 0x0003D56C
		public MethodBodyChunks(bool shareBodies)
		{
			this.shareBodies = shareBodies;
			this.alignFatBodies = true;
			if (shareBodies)
			{
				this.tinyMethodsDict = new Dictionary<MethodBody, MethodBody>();
				this.fatMethodsDict = new Dictionary<MethodBody, MethodBody>();
			}
			this.tinyMethods = new List<MethodBody>();
			this.fatMethods = new List<MethodBody>();
			this.reusedMethods = new List<MethodBodyChunks.ReusedMethodInfo>();
			this.rvaToReusedMethod = new Dictionary<uint, MethodBody>();
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x0003F3D2 File Offset: 0x0003D5D2
		public MethodBody Add(MethodBody methodBody)
		{
			return this.Add(methodBody, (RVA)0U, 0U);
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x0003F3E0 File Offset: 0x0003D5E0
		internal MethodBody Add(MethodBody methodBody, RVA origRva, uint origSize)
		{
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			if (this.CanReuseOldBodyLocation && origRva != (RVA)0U && origSize != 0U && methodBody.CanReuse(origRva, origSize))
			{
				MethodBody methodBody2;
				if (!this.rvaToReusedMethod.TryGetValue((uint)origRva, out methodBody2))
				{
					this.rvaToReusedMethod.Add((uint)origRva, methodBody);
					this.reusedMethods.Add(new MethodBodyChunks.ReusedMethodInfo(methodBody, origRva));
					return methodBody;
				}
				if (methodBody.Equals(methodBody2))
				{
					return methodBody2;
				}
			}
			if (this.shareBodies)
			{
				Dictionary<MethodBody, MethodBody> dictionary = methodBody.IsFat ? this.fatMethodsDict : this.tinyMethodsDict;
				MethodBody result;
				if (dictionary.TryGetValue(methodBody, out result))
				{
					this.savedBytes += (uint)methodBody.GetApproximateSizeOfMethodBody();
					return result;
				}
				dictionary[methodBody] = methodBody;
			}
			(methodBody.IsFat ? this.fatMethods : this.tinyMethods).Add(methodBody);
			return methodBody;
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x0003F4B8 File Offset: 0x0003D6B8
		public bool Remove(MethodBody methodBody)
		{
			if (methodBody == null)
			{
				throw new ArgumentNullException("methodBody");
			}
			if (this.setOffsetCalled)
			{
				throw new InvalidOperationException("SetOffset() has already been called");
			}
			if (this.CanReuseOldBodyLocation)
			{
				throw new InvalidOperationException("Reusing old body locations is enabled. Can't remove bodies.");
			}
			return (methodBody.IsFat ? this.fatMethods : this.tinyMethods).Remove(methodBody);
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x0003F518 File Offset: 0x0003D718
		internal void InitializeReusedMethodBodies(Func<RVA, FileOffset> getNewFileOffset)
		{
			foreach (MethodBodyChunks.ReusedMethodInfo reusedMethodInfo in this.reusedMethods)
			{
				FileOffset fileOffset = getNewFileOffset(reusedMethodInfo.RVA);
				reusedMethodInfo.MethodBody.SetOffset(fileOffset, reusedMethodInfo.RVA);
			}
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x0003F584 File Offset: 0x0003D784
		internal void WriteReusedMethodBodies(DataWriter writer, long destStreamBaseOffset)
		{
			foreach (MethodBodyChunks.ReusedMethodInfo reusedMethodInfo in this.reusedMethods)
			{
				if (reusedMethodInfo.MethodBody.RVA != reusedMethodInfo.RVA)
				{
					throw new InvalidOperationException();
				}
				writer.Position = destStreamBaseOffset + (long)((ulong)reusedMethodInfo.MethodBody.FileOffset);
				reusedMethodInfo.MethodBody.VerifyWriteTo(writer);
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x0003F60C File Offset: 0x0003D80C
		public void SetOffset(FileOffset offset, RVA rva)
		{
			this.setOffsetCalled = true;
			this.offset = offset;
			this.rva = rva;
			this.tinyMethodsDict = null;
			this.fatMethodsDict = null;
			RVA rva2 = rva;
			foreach (MethodBody methodBody in this.tinyMethods)
			{
				methodBody.SetOffset(offset, rva2);
				uint fileLength = methodBody.GetFileLength();
				rva2 += fileLength;
				offset += fileLength;
			}
			foreach (MethodBody methodBody2 in this.fatMethods)
			{
				if (this.alignFatBodies)
				{
					uint num = rva2.AlignUp(4U) - rva2;
					rva2 += num;
					offset += num;
				}
				methodBody2.SetOffset(offset, rva2);
				uint fileLength2 = methodBody2.GetFileLength();
				rva2 += fileLength2;
				offset += fileLength2;
			}
			this.length = rva2 - rva;
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x0003F70C File Offset: 0x0003D90C
		public uint GetFileLength()
		{
			return this.length;
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x0003F714 File Offset: 0x0003D914
		public uint GetVirtualSize()
		{
			return this.GetFileLength();
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x0003F71C File Offset: 0x0003D91C
		public void WriteTo(DataWriter writer)
		{
			RVA rva = this.rva;
			foreach (MethodBody methodBody in this.tinyMethods)
			{
				methodBody.VerifyWriteTo(writer);
				rva += methodBody.GetFileLength();
			}
			foreach (MethodBody methodBody2 in this.fatMethods)
			{
				if (this.alignFatBodies)
				{
					int num = (int)(rva.AlignUp(4U) - rva);
					writer.WriteZeroes(num);
					rva += (uint)num;
				}
				methodBody2.VerifyWriteTo(writer);
				rva += methodBody2.GetFileLength();
			}
		}

		// Token: 0x040006F4 RID: 1780
		private const uint FAT_BODY_ALIGNMENT = 4U;

		// Token: 0x040006F5 RID: 1781
		private Dictionary<MethodBody, MethodBody> tinyMethodsDict;

		// Token: 0x040006F6 RID: 1782
		private Dictionary<MethodBody, MethodBody> fatMethodsDict;

		// Token: 0x040006F7 RID: 1783
		private readonly List<MethodBody> tinyMethods;

		// Token: 0x040006F8 RID: 1784
		private readonly List<MethodBody> fatMethods;

		// Token: 0x040006F9 RID: 1785
		private readonly List<MethodBodyChunks.ReusedMethodInfo> reusedMethods;

		// Token: 0x040006FA RID: 1786
		private readonly Dictionary<uint, MethodBody> rvaToReusedMethod;

		// Token: 0x040006FB RID: 1787
		private readonly bool shareBodies;

		// Token: 0x040006FC RID: 1788
		private FileOffset offset;

		// Token: 0x040006FD RID: 1789
		private RVA rva;

		// Token: 0x040006FE RID: 1790
		private uint length;

		// Token: 0x040006FF RID: 1791
		private bool setOffsetCalled;

		// Token: 0x04000700 RID: 1792
		private readonly bool alignFatBodies;

		// Token: 0x04000701 RID: 1793
		private uint savedBytes;

		// Token: 0x0200032C RID: 812
		private readonly struct ReusedMethodInfo
		{
			// Token: 0x0600230E RID: 8974 RVA: 0x0006CF9B File Offset: 0x0006B19B
			public ReusedMethodInfo(MethodBody methodBody, RVA rva)
			{
				this.MethodBody = methodBody;
				this.RVA = rva;
			}

			// Token: 0x04001168 RID: 4456
			public readonly MethodBody MethodBody;

			// Token: 0x04001169 RID: 4457
			public readonly RVA RVA;
		}
	}
}
