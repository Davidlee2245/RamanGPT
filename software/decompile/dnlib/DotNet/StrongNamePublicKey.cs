using System;
using System.IO;

namespace dnlib.DotNet
{
	// Token: 0x0200012B RID: 299
	public sealed class StrongNamePublicKey
	{
		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0002B17E File Offset: 0x0002937E
		public SignatureAlgorithm SignatureAlgorithm
		{
			get
			{
				return this.signatureAlgorithm;
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0002B186 File Offset: 0x00029386
		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0002B18E File Offset: 0x0002938E
		public byte[] Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0002B196 File Offset: 0x00029396
		public byte[] PublicExponent
		{
			get
			{
				return this.publicExponent;
			}
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0002B19E File Offset: 0x0002939E
		public StrongNamePublicKey()
		{
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0002B1A6 File Offset: 0x000293A6
		public StrongNamePublicKey(byte[] modulus, byte[] publicExponent) : this(modulus, publicExponent, AssemblyHashAlgorithm.SHA1, SignatureAlgorithm.CALG_RSA_SIGN)
		{
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0002B1BA File Offset: 0x000293BA
		public StrongNamePublicKey(byte[] modulus, byte[] publicExponent, AssemblyHashAlgorithm hashAlgorithm) : this(modulus, publicExponent, hashAlgorithm, SignatureAlgorithm.CALG_RSA_SIGN)
		{
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x0002B1CA File Offset: 0x000293CA
		public StrongNamePublicKey(byte[] modulus, byte[] publicExponent, AssemblyHashAlgorithm hashAlgorithm, SignatureAlgorithm signatureAlgorithm)
		{
			this.signatureAlgorithm = signatureAlgorithm;
			this.hashAlgorithm = hashAlgorithm;
			this.modulus = modulus;
			this.publicExponent = publicExponent;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0002B1EF File Offset: 0x000293EF
		public StrongNamePublicKey(PublicKey pk) : this(pk.Data)
		{
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x0002B1FD File Offset: 0x000293FD
		public StrongNamePublicKey(byte[] pk) : this(new BinaryReader(new MemoryStream(pk)))
		{
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x0002B210 File Offset: 0x00029410
		public StrongNamePublicKey(string filename) : this(File.ReadAllBytes(filename))
		{
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x0002B21E File Offset: 0x0002941E
		public StrongNamePublicKey(Stream stream) : this(new BinaryReader(stream))
		{
		}

		// Token: 0x06000FED RID: 4077 RVA: 0x0002B22C File Offset: 0x0002942C
		public StrongNamePublicKey(BinaryReader reader)
		{
			try
			{
				this.signatureAlgorithm = (SignatureAlgorithm)reader.ReadUInt32();
				this.hashAlgorithm = (AssemblyHashAlgorithm)reader.ReadUInt32();
				reader.ReadInt32();
				if (reader.ReadByte() != 6)
				{
					throw new InvalidKeyException("Not a public key");
				}
				if (reader.ReadByte() != 2)
				{
					throw new InvalidKeyException("Invalid version");
				}
				reader.ReadUInt16();
				if (reader.ReadUInt32() != 9216U)
				{
					throw new InvalidKeyException("Not RSA sign");
				}
				if (reader.ReadUInt32() != 826364754U)
				{
					throw new InvalidKeyException("Invalid RSA1 magic");
				}
				uint num = reader.ReadUInt32();
				this.publicExponent = reader.ReadBytesReverse(4);
				this.modulus = reader.ReadBytesReverse((int)(num / 8U));
			}
			catch (IOException innerException)
			{
				throw new InvalidKeyException("Invalid public key", innerException);
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x0002B300 File Offset: 0x00029500
		public byte[] CreatePublicKey()
		{
			return StrongNamePublicKey.CreatePublicKey(this.signatureAlgorithm, this.hashAlgorithm, this.modulus, this.publicExponent);
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x0002B320 File Offset: 0x00029520
		internal static byte[] CreatePublicKey(SignatureAlgorithm sigAlg, AssemblyHashAlgorithm hashAlg, byte[] modulus, byte[] publicExponent)
		{
			if (sigAlg != SignatureAlgorithm.CALG_RSA_SIGN)
			{
				throw new ArgumentException("Signature algorithm must be RSA");
			}
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write((uint)sigAlg);
			binaryWriter.Write((uint)hashAlg);
			binaryWriter.Write(20 + modulus.Length);
			binaryWriter.Write(6);
			binaryWriter.Write(2);
			binaryWriter.Write(0);
			binaryWriter.Write((uint)sigAlg);
			binaryWriter.Write(826364754U);
			binaryWriter.Write(modulus.Length * 8);
			binaryWriter.WriteReverse(publicExponent);
			binaryWriter.WriteReverse(modulus);
			return memoryStream.ToArray();
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x0002B3A9 File Offset: 0x000295A9
		public override string ToString()
		{
			return Utils.ToHex(this.CreatePublicKey(), false);
		}

		// Token: 0x040004F1 RID: 1265
		private const uint RSA1_SIG = 826364754U;

		// Token: 0x040004F2 RID: 1266
		private readonly SignatureAlgorithm signatureAlgorithm;

		// Token: 0x040004F3 RID: 1267
		private readonly AssemblyHashAlgorithm hashAlgorithm;

		// Token: 0x040004F4 RID: 1268
		private readonly byte[] modulus;

		// Token: 0x040004F5 RID: 1269
		private readonly byte[] publicExponent;
	}
}
