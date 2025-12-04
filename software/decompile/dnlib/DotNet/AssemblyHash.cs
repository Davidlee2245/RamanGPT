using System;
using System.IO;
using System.Security.Cryptography;

namespace dnlib.DotNet
{
	// Token: 0x0200004E RID: 78
	internal readonly struct AssemblyHash : IDisposable
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x00007D34 File Offset: 0x00005F34
		public AssemblyHash(AssemblyHashAlgorithm hashAlgo)
		{
			HashAlgorithm hashAlgorithm;
			if (hashAlgo != AssemblyHashAlgorithm.MD5)
			{
				switch (hashAlgo)
				{
				case AssemblyHashAlgorithm.SHA_256:
					hashAlgorithm = SHA256.Create();
					break;
				case AssemblyHashAlgorithm.SHA_384:
					hashAlgorithm = SHA384.Create();
					break;
				case AssemblyHashAlgorithm.SHA_512:
					hashAlgorithm = SHA512.Create();
					break;
				default:
					hashAlgorithm = SHA1.Create();
					break;
				}
			}
			else
			{
				hashAlgorithm = MD5.Create();
			}
			this.hasher = hashAlgorithm;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00007D90 File Offset: 0x00005F90
		public void Dispose()
		{
			if (this.hasher != null)
			{
				((IDisposable)this.hasher).Dispose();
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00007DA8 File Offset: 0x00005FA8
		public static byte[] Hash(byte[] data, AssemblyHashAlgorithm hashAlgo)
		{
			if (data == null)
			{
				return null;
			}
			byte[] result;
			using (AssemblyHash assemblyHash = new AssemblyHash(hashAlgo))
			{
				assemblyHash.Hash(data);
				result = assemblyHash.ComputeHash();
			}
			return result;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00007DF4 File Offset: 0x00005FF4
		public void Hash(byte[] data)
		{
			this.Hash(data, 0, data.Length);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x00007E01 File Offset: 0x00006001
		public void Hash(byte[] data, int offset, int length)
		{
			if (this.hasher.TransformBlock(data, offset, length, data, offset) != length)
			{
				throw new IOException("Could not calculate hash");
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00007E24 File Offset: 0x00006024
		public void Hash(Stream stream, uint length, byte[] buffer)
		{
			while (length > 0U)
			{
				int num = (length > (uint)buffer.Length) ? buffer.Length : ((int)length);
				if (stream.Read(buffer, 0, num) != num)
				{
					throw new IOException("Could not read data");
				}
				this.Hash(buffer, 0, num);
				length -= (uint)num;
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00007E69 File Offset: 0x00006069
		public byte[] ComputeHash()
		{
			this.hasher.TransformFinalBlock(Array2.Empty<byte>(), 0, 0);
			return this.hasher.Hash;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00007E8C File Offset: 0x0000608C
		public static PublicKeyToken CreatePublicKeyToken(byte[] publicKeyData)
		{
			if (publicKeyData == null)
			{
				return new PublicKeyToken();
			}
			byte[] array = AssemblyHash.Hash(publicKeyData, AssemblyHashAlgorithm.SHA1);
			byte[] array2 = new byte[8];
			int num = 0;
			while (num < array2.Length && num < array.Length)
			{
				array2[num] = array[array.Length - num - 1];
				num++;
			}
			return new PublicKeyToken(array2);
		}

		// Token: 0x04000160 RID: 352
		private readonly HashAlgorithm hasher;
	}
}
