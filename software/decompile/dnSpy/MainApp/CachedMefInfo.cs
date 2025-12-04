using System;
using System.IO;
using System.Reflection;

namespace dnSpy.MainApp
{
	// Token: 0x02000284 RID: 644
	internal sealed class CachedMefInfo
	{
		// Token: 0x06001726 RID: 5926 RVA: 0x0005CFD0 File Offset: 0x0005B1D0
		public CachedMefInfo(Assembly[] assemblies, Stream stream)
		{
			this.assemblies = assemblies;
			this.stream = stream;
		}

		// Token: 0x06001727 RID: 5927 RVA: 0x0005CFE8 File Offset: 0x0005B1E8
		private static string GetPathToClrDll()
		{
			string filename = Path.Combine(Path.GetDirectoryName(typeof(void).Assembly.Location), "coreclr.dll");
			if (File.Exists(filename))
			{
				return filename;
			}
			throw new InvalidProgramException("Couldn't find coreclr.dll");
		}

		// Token: 0x06001728 RID: 5928 RVA: 0x0005D030 File Offset: 0x0005B230
		public void WriteFile(int[] tokens, out long resourceManagerTokensOffset)
		{
			this.stream.Position = 0L;
			BinaryWriter writer = new BinaryWriter(this.stream);
			writer.Write(1467730175U);
			this.WriteFile(writer, CachedMefInfo.GetPathToClrDll());
			this.WriteAssembly(writer, typeof(void).Assembly);
			writer.Write(this.assemblies.Length);
			foreach (Assembly assembly in this.assemblies)
			{
				this.WriteAssembly(writer, assembly);
			}
			resourceManagerTokensOffset = writer.BaseStream.Position;
			foreach (int token in tokens)
			{
				writer.Write(token);
			}
			writer.Flush();
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0005D0E8 File Offset: 0x0005B2E8
		public void UpdateResourceManagerTokens(long resourceManagerTokensOffset, ResourceManagerTokenCacheImpl resourceManagerTokenCacheImpl)
		{
			if (resourceManagerTokensOffset < 0L)
			{
				return;
			}
			this.stream.Position = resourceManagerTokensOffset;
			BinaryWriter writer = new BinaryWriter(this.stream);
			int[] tokens = resourceManagerTokenCacheImpl.GetTokens(this.assemblies);
			if (tokens.Length != this.assemblies.Length)
			{
				throw new InvalidOperationException();
			}
			foreach (int token in tokens)
			{
				writer.Write(token);
			}
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0005D14C File Offset: 0x0005B34C
		private void WriteFile(BinaryWriter writer, string filename)
		{
			writer.Write(filename);
			if (File.Exists(filename))
			{
				FileInfo fileInfo = new FileInfo(filename);
				writer.Write(fileInfo.LastWriteTimeUtc.ToFileTimeUtc());
				writer.Write(fileInfo.CreationTimeUtc.ToFileTimeUtc());
				writer.Write(fileInfo.Length);
			}
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x0005D1A4 File Offset: 0x0005B3A4
		private void WriteAssembly(BinaryWriter writer, Assembly assembly)
		{
			string filename = assembly.Location;
			writer.Write(filename);
			FileInfo fileInfo = new FileInfo(filename);
			writer.Write(fileInfo.LastWriteTimeUtc.ToFileTimeUtc());
			writer.Write(fileInfo.CreationTimeUtc.ToFileTimeUtc());
			writer.Write(fileInfo.Length);
			writer.Write(assembly.ManifestModule.ModuleVersionId.ToByteArray());
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0005D214 File Offset: 0x0005B414
		public bool CheckFile(ResourceManagerTokenCacheImpl resourceManagerTokenCacheImpl, out long resourceManagerTokensOffset)
		{
			resourceManagerTokensOffset = -1L;
			this.stream.Position = 0L;
			BinaryReader reader = new BinaryReader(this.stream);
			if (reader.ReadUInt32() != 1467730175U)
			{
				return false;
			}
			if (!this.CheckFile(reader, CachedMefInfo.GetPathToClrDll()))
			{
				return false;
			}
			if (!this.CheckAssembly(reader, typeof(void).Assembly))
			{
				return false;
			}
			if (reader.ReadInt32() != this.assemblies.Length)
			{
				return false;
			}
			foreach (Assembly assembly in this.assemblies)
			{
				if (!this.CheckAssembly(reader, assembly))
				{
					return false;
				}
			}
			int[] tokens = new int[this.assemblies.Length];
			resourceManagerTokensOffset = reader.BaseStream.Position;
			for (int i = 0; i < tokens.Length; i++)
			{
				int token = reader.ReadInt32();
				if (token != 0 && (token >> 24 != 6 || (token & 16777215) == 0))
				{
					return false;
				}
				tokens[i] = token;
			}
			resourceManagerTokenCacheImpl.SetTokens(this.assemblies, tokens);
			return true;
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x0005D314 File Offset: 0x0005B514
		private bool CheckFile(BinaryReader reader, string filename)
		{
			if (reader.ReadString() != filename)
			{
				return false;
			}
			if (File.Exists(filename))
			{
				FileInfo fileInfo = new FileInfo(filename);
				if (reader.ReadInt64() != fileInfo.LastWriteTimeUtc.ToFileTimeUtc())
				{
					return false;
				}
				if (reader.ReadInt64() != fileInfo.CreationTimeUtc.ToFileTimeUtc())
				{
					return false;
				}
				if (reader.ReadInt64() != fileInfo.Length)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x0005D384 File Offset: 0x0005B584
		private bool CheckAssembly(BinaryReader reader, Assembly assembly)
		{
			string filename = assembly.Location;
			if (reader.ReadString() != filename)
			{
				return false;
			}
			FileInfo fileInfo = new FileInfo(filename);
			return reader.ReadInt64() == fileInfo.LastWriteTimeUtc.ToFileTimeUtc() && reader.ReadInt64() == fileInfo.CreationTimeUtc.ToFileTimeUtc() && reader.ReadInt64() == fileInfo.Length && !(new Guid(reader.ReadBytes(16)) != assembly.ManifestModule.ModuleVersionId);
		}

		// Token: 0x040008B5 RID: 2229
		private readonly Assembly[] assemblies;

		// Token: 0x040008B6 RID: 2230
		private readonly Stream stream;

		// Token: 0x040008B7 RID: 2231
		private const uint SIG = 1467730175U;
	}
}
