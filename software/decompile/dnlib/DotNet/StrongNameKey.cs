using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace dnlib.DotNet
{
	// Token: 0x0200012C RID: 300
	public sealed class StrongNameKey
	{
		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0002B3B7 File Offset: 0x000295B7
		public byte[] PublicKey
		{
			get
			{
				if (this.publicKey == null)
				{
					Interlocked.CompareExchange<byte[]>(ref this.publicKey, this.CreatePublicKey(), null);
				}
				return this.publicKey;
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x0002B3DA File Offset: 0x000295DA
		public int SignatureSize
		{
			get
			{
				return this.modulus.Length;
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x0002B3E4 File Offset: 0x000295E4
		public AssemblyHashAlgorithm HashAlgorithm
		{
			get
			{
				return this.hashAlg;
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x0002B3EC File Offset: 0x000295EC
		public byte[] PublicExponent
		{
			get
			{
				return this.publicExponent;
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x0002B3F4 File Offset: 0x000295F4
		public byte[] Modulus
		{
			get
			{
				return this.modulus;
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0002B3FC File Offset: 0x000295FC
		public byte[] Prime1
		{
			get
			{
				return this.prime1;
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x0002B404 File Offset: 0x00029604
		public byte[] Prime2
		{
			get
			{
				return this.prime2;
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x0002B40C File Offset: 0x0002960C
		public byte[] Exponent1
		{
			get
			{
				return this.exponent1;
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0002B414 File Offset: 0x00029614
		public byte[] Exponent2
		{
			get
			{
				return this.exponent2;
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0002B41C File Offset: 0x0002961C
		public byte[] Coefficient
		{
			get
			{
				return this.coefficient;
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0002B424 File Offset: 0x00029624
		public byte[] PrivateExponent
		{
			get
			{
				return this.privateExponent;
			}
		}

		// Token: 0x06000FFC RID: 4092 RVA: 0x0002B42C File Offset: 0x0002962C
		public StrongNameKey(byte[] keyData) : this(new BinaryReader(new MemoryStream(keyData)))
		{
		}

		// Token: 0x06000FFD RID: 4093 RVA: 0x0002B43F File Offset: 0x0002963F
		public StrongNameKey(string filename) : this(File.ReadAllBytes(filename))
		{
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x0002B44D File Offset: 0x0002964D
		public StrongNameKey(Stream stream) : this(new BinaryReader(stream))
		{
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x0002B45C File Offset: 0x0002965C
		public StrongNameKey(BinaryReader reader)
		{
			try
			{
				this.publicKey = null;
				if (reader.ReadByte() != 7)
				{
					throw new InvalidKeyException("Not a public/private key pair");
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
				if (reader.ReadUInt32() != 843141970U)
				{
					throw new InvalidKeyException("Invalid RSA2 magic");
				}
				uint num = reader.ReadUInt32();
				this.publicExponent = reader.ReadBytesReverse(4);
				int len = (int)(num / 8U);
				int len2 = (int)(num / 16U);
				this.modulus = reader.ReadBytesReverse(len);
				this.prime1 = reader.ReadBytesReverse(len2);
				this.prime2 = reader.ReadBytesReverse(len2);
				this.exponent1 = reader.ReadBytesReverse(len2);
				this.exponent2 = reader.ReadBytesReverse(len2);
				this.coefficient = reader.ReadBytesReverse(len2);
				this.privateExponent = reader.ReadBytesReverse(len);
			}
			catch (IOException innerException)
			{
				throw new InvalidKeyException("Couldn't read strong name key", innerException);
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x0002B56C File Offset: 0x0002976C
		private StrongNameKey(AssemblyHashAlgorithm hashAlg, byte[] publicExponent, byte[] modulus, byte[] prime1, byte[] prime2, byte[] exponent1, byte[] exponent2, byte[] coefficient, byte[] privateExponent)
		{
			this.hashAlg = hashAlg;
			this.publicExponent = publicExponent;
			this.modulus = modulus;
			this.prime1 = prime1;
			this.prime2 = prime2;
			this.exponent1 = exponent1;
			this.exponent2 = exponent2;
			this.coefficient = coefficient;
			this.privateExponent = privateExponent;
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x0002B5C4 File Offset: 0x000297C4
		public StrongNameKey WithHashAlgorithm(AssemblyHashAlgorithm hashAlgorithm)
		{
			if (this.hashAlg == hashAlgorithm)
			{
				return this;
			}
			return new StrongNameKey(hashAlgorithm, this.publicExponent, this.modulus, this.prime1, this.prime2, this.exponent1, this.exponent2, this.coefficient, this.privateExponent);
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x0002B614 File Offset: 0x00029814
		private byte[] CreatePublicKey()
		{
			AssemblyHashAlgorithm assemblyHashAlgorithm = (this.hashAlg == AssemblyHashAlgorithm.None) ? AssemblyHashAlgorithm.SHA1 : this.hashAlg;
			return StrongNamePublicKey.CreatePublicKey(SignatureAlgorithm.CALG_RSA_SIGN, assemblyHashAlgorithm, this.modulus, this.publicExponent);
		}

		// Token: 0x06001003 RID: 4099 RVA: 0x0002B650 File Offset: 0x00029850
		public RSA CreateRSA()
		{
			RSAParameters parameters = new RSAParameters
			{
				Exponent = this.publicExponent,
				Modulus = this.modulus,
				P = this.prime1,
				Q = this.prime2,
				DP = this.exponent1,
				DQ = this.exponent2,
				InverseQ = this.coefficient,
				D = this.privateExponent
			};
			RSA rsa = RSA.Create();
			RSA result;
			try
			{
				rsa.ImportParameters(parameters);
				result = rsa;
			}
			catch
			{
				((IDisposable)rsa).Dispose();
				throw;
			}
			return result;
		}

		// Token: 0x06001004 RID: 4100 RVA: 0x0002B6FC File Offset: 0x000298FC
		public byte[] CreateStrongName()
		{
			MemoryStream memoryStream = new MemoryStream();
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(7);
			binaryWriter.Write(2);
			binaryWriter.Write(0);
			binaryWriter.Write(9216U);
			binaryWriter.Write(843141970U);
			binaryWriter.Write(this.modulus.Length * 8);
			binaryWriter.WriteReverse(this.publicExponent);
			binaryWriter.WriteReverse(this.modulus);
			binaryWriter.WriteReverse(this.prime1);
			binaryWriter.WriteReverse(this.prime2);
			binaryWriter.WriteReverse(this.exponent1);
			binaryWriter.WriteReverse(this.exponent2);
			binaryWriter.WriteReverse(this.coefficient);
			binaryWriter.WriteReverse(this.privateExponent);
			return memoryStream.ToArray();
		}

		// Token: 0x06001005 RID: 4101 RVA: 0x0002B7B3 File Offset: 0x000299B3
		public static string CreateCounterSignatureAsString(StrongNamePublicKey identityPubKey, StrongNameKey identityKey, StrongNamePublicKey signaturePubKey)
		{
			return Utils.ToHex(StrongNameKey.CreateCounterSignature(identityPubKey, identityKey, signaturePubKey), false);
		}

		// Token: 0x06001006 RID: 4102 RVA: 0x0002B7C4 File Offset: 0x000299C4
		public static byte[] CreateCounterSignature(StrongNamePublicKey identityPubKey, StrongNameKey identityKey, StrongNamePublicKey signaturePubKey)
		{
			byte[] rgbHash = AssemblyHash.Hash(signaturePubKey.CreatePublicKey(), identityPubKey.HashAlgorithm);
			byte[] result;
			using (RSA rsa = identityKey.CreateRSA())
			{
				RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsa);
				string name = identityPubKey.HashAlgorithm.GetName();
				rsapkcs1SignatureFormatter.SetHashAlgorithm(name);
				byte[] array = rsapkcs1SignatureFormatter.CreateSignature(rgbHash);
				Array.Reverse(array);
				result = array;
			}
			return result;
		}

		// Token: 0x040004F6 RID: 1270
		private const uint RSA2_SIG = 843141970U;

		// Token: 0x040004F7 RID: 1271
		private byte[] publicKey;

		// Token: 0x040004F8 RID: 1272
		private readonly AssemblyHashAlgorithm hashAlg;

		// Token: 0x040004F9 RID: 1273
		private readonly byte[] publicExponent;

		// Token: 0x040004FA RID: 1274
		private readonly byte[] modulus;

		// Token: 0x040004FB RID: 1275
		private readonly byte[] prime1;

		// Token: 0x040004FC RID: 1276
		private readonly byte[] prime2;

		// Token: 0x040004FD RID: 1277
		private readonly byte[] exponent1;

		// Token: 0x040004FE RID: 1278
		private readonly byte[] exponent2;

		// Token: 0x040004FF RID: 1279
		private readonly byte[] coefficient;

		// Token: 0x04000500 RID: 1280
		private readonly byte[] privateExponent;
	}
}
