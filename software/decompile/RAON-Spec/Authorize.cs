using System;
using System.IO;
using System.Management;

namespace RAON_Spec
{
	// Token: 0x02000007 RID: 7
	internal class Authorize
	{
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0001379C File Offset: 0x0001199C
		public static string SerialNumber
		{
			get
			{
				string result;
				try
				{
					using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = Authorize.baseboardSearcher.Get().GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							return ((ManagementObject)enumerator.Current)["SerialNumber"].ToString();
						}
					}
					result = "";
				}
				catch (Exception)
				{
					result = "";
				}
				return result;
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0001381C File Offset: 0x00011A1C
		public bool Identify()
		{
			bool bIsValid = false;
			if (!new FileInfo(Environment.CurrentDirectory + "\\product.dat").Exists)
			{
				return false;
			}
			FileStream fs = new FileStream(Environment.CurrentDirectory + "\\product.dat", FileMode.Open, FileAccess.Read);
			BinaryReader br = new BinaryReader(fs);
			IniFile ini = new IniFile();
			bool bIsEmpty;
			if (fs.Length == 0L)
			{
				bIsEmpty = true;
				bIsValid = true;
			}
			else
			{
				bIsEmpty = false;
			}
			string strSerialNumber = Authorize.SerialNumber;
			if (bIsEmpty)
			{
				br.Close();
				fs.Close();
				fs = new FileStream(Environment.CurrentDirectory + "\\product.dat", FileMode.Create, FileAccess.Write);
				BinaryWriter binaryWriter = new BinaryWriter(fs);
				strSerialNumber = ini.Encrypt(strSerialNumber);
				binaryWriter.Write(strSerialNumber);
			}
			else
			{
				try
				{
					string strExistNumber = br.ReadString();
					strExistNumber = ini.Decrypt(strExistNumber);
					bIsValid = strExistNumber.Contains(strSerialNumber);
				}
				catch (Exception)
				{
					return false;
				}
				br.Close();
			}
			fs.Close();
			return bIsValid;
		}

		// Token: 0x0400021C RID: 540
		private static ManagementObjectSearcher baseboardSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_BaseBoard");
	}
}
