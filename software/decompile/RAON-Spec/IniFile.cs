using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace RAON_Spec
{
	// Token: 0x0200000A RID: 10
	internal class IniFile
	{
		// Token: 0x06000263 RID: 611
		[DllImport("kernel32.dll")]
		private static extern int GetPrivateProfileSection(string section, byte[] buffer, int size, string filePath);

		// Token: 0x06000264 RID: 612
		[DllImport("kernel32.dll")]
		private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

		// Token: 0x06000265 RID: 613
		[DllImport("kernel32.dll")]
		private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);

		// Token: 0x06000266 RID: 614 RVA: 0x00005339 File Offset: 0x00003539
		public IniFile()
		{
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0001543D File Offset: 0x0001363D
		public IniFile(string path)
		{
			this.path = path;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0001544C File Offset: 0x0001364C
		public string[] GetKeys(string section)
		{
			byte[] byBuff = new byte[8192];
			IniFile.GetPrivateProfileSection(section, byBuff, 8192, this.path);
			string[] array = Encoding.ASCII.GetString(byBuff).Trim(new char[1]).Split(new char[1]);
			List<string> listKeys = new List<string>();
			foreach (string str in array)
			{
				if (str.IndexOf("=") != -1)
				{
					listKeys.Add(str.Substring(0, str.IndexOf("=")));
				}
			}
			return listKeys.ToArray();
		}

		// Token: 0x06000269 RID: 617 RVA: 0x000154E1 File Offset: 0x000136E1
		public void WriteValue(string section, string key, string value)
		{
			IniFile.WritePrivateProfileString(section, key, value, this.path);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000154F4 File Offset: 0x000136F4
		public string ReadValue(string section, string key)
		{
			StringBuilder str = new StringBuilder(1024);
			IniFile.GetPrivateProfileString(section, key, "", str, 1024, this.path);
			return str.ToString();
		}

		// Token: 0x0600026B RID: 619 RVA: 0x0001552C File Offset: 0x0001372C
		public string Encrypt(string data)
		{
			DESCryptoServiceProvider desServiceProvider = new DESCryptoServiceProvider();
			desServiceProvider.Key = IniFile.SKey;
			desServiceProvider.IV = IniFile.SKey;
			MemoryStream memoryStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memoryStream, desServiceProvider.CreateEncryptor(), CryptoStreamMode.Write);
			byte[] buffer = Encoding.UTF8.GetBytes(data.ToCharArray());
			cryptoStream.Write(buffer, 0, buffer.Length);
			cryptoStream.FlushFinalBlock();
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00015594 File Offset: 0x00013794
		public string Decrypt(string data)
		{
			DESCryptoServiceProvider desServiceProvider = new DESCryptoServiceProvider();
			desServiceProvider.Key = IniFile.SKey;
			desServiceProvider.IV = IniFile.SKey;
			MemoryStream memStream = new MemoryStream();
			CryptoStream cryptoStream = new CryptoStream(memStream, desServiceProvider.CreateDecryptor(), CryptoStreamMode.Write);
			byte[] buffer = Convert.FromBase64String(data);
			cryptoStream.Write(buffer, 0, buffer.Length);
			cryptoStream.FlushFinalBlock();
			return Encoding.UTF8.GetString(memStream.GetBuffer());
		}

		// Token: 0x0400023C RID: 572
		private string path;

		// Token: 0x0400023D RID: 573
		private static byte[] SKey = Encoding.ASCII.GetBytes("HEDA_Cfg");
	}
}
