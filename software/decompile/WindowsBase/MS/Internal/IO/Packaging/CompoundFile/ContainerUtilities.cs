using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal.IO.Packaging.CompoundFile
{
	// Token: 0x020000DE RID: 222
	internal static class ContainerUtilities
	{
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0003E848 File Offset: 0x0003CE48
		internal static int Int16Size
		{
			get
			{
				return ContainerUtilities._int16Size;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0003E84F File Offset: 0x0003CE4F
		internal static int Int32Size
		{
			get
			{
				return ContainerUtilities._int32Size;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0003E856 File Offset: 0x0003CE56
		internal static int Int64Size
		{
			get
			{
				return ContainerUtilities._int64Size;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x0003E85D File Offset: 0x0003CE5D
		internal static CaseInsensitiveOrdinalStringComparer StringCaseInsensitiveComparer
		{
			get
			{
				return ContainerUtilities._stringCaseInsensitiveComparer;
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0003E864 File Offset: 0x0003CE64
		internal static int CalculateDWordPadBytesLength(int length)
		{
			int num = length & 3;
			if (num > 0)
			{
				num = 4 - num;
			}
			return num;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0003E880 File Offset: 0x0003CE80
		internal static int WriteByteLengthPrefixedDWordPaddedUnicodeString(BinaryWriter writer, string outputString)
		{
			int num = 0;
			checked
			{
				if (outputString != null)
				{
					num = outputString.Length * 2;
				}
				if (writer != null)
				{
					writer.Write(num);
					if (num != 0)
					{
						writer.Write(outputString.ToCharArray());
					}
				}
				if (num != 0)
				{
					int num2 = ContainerUtilities.CalculateDWordPadBytesLength(num);
					if (num2 != 0)
					{
						num += num2;
						if (writer != null)
						{
							writer.Write(ContainerUtilities._paddingBuf, 0, num2);
						}
					}
				}
				return num + ContainerUtilities._int32Size;
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0003E8E0 File Offset: 0x0003CEE0
		internal static string ReadByteLengthPrefixedDWordPaddedUnicodeString(BinaryReader reader)
		{
			int num;
			return ContainerUtilities.ReadByteLengthPrefixedDWordPaddedUnicodeString(reader, out num);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0003E8F8 File Offset: 0x0003CEF8
		internal static string ReadByteLengthPrefixedDWordPaddedUnicodeString(BinaryReader reader, out int bytesRead)
		{
			bytesRead = 0;
			ContainerUtilities.CheckAgainstNull(reader, "reader");
			bytesRead = reader.ReadInt32();
			string text;
			if (bytesRead > 0)
			{
				try
				{
					if (reader.BaseStream.Length < (long)(bytesRead / 2))
					{
						throw new FileFormatException(SR.Get("InvalidStringFormat"));
					}
				}
				catch (NotSupportedException)
				{
				}
				text = new string(reader.ReadChars(bytesRead / 2));
				if (text.Length != bytesRead / 2)
				{
					throw new FileFormatException(SR.Get("InvalidStringFormat"));
				}
			}
			else
			{
				if (bytesRead != 0)
				{
					throw new FileFormatException(SR.Get("InvalidStringFormat"));
				}
				text = string.Empty;
			}
			int num = ContainerUtilities.CalculateDWordPadBytesLength(bytesRead);
			checked
			{
				if (num > 0)
				{
					if (reader.ReadBytes(num).Length != num)
					{
						throw new FileFormatException(SR.Get("InvalidStringFormat"));
					}
					bytesRead += num;
				}
				bytesRead += ContainerUtilities._int32Size;
				return text;
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0003E9DC File Offset: 0x0003CFDC
		internal static void CheckAgainstNull(object paramRef, string testStringIdentifier)
		{
			if (paramRef == null)
			{
				throw new ArgumentNullException(testStringIdentifier);
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0003E9E8 File Offset: 0x0003CFE8
		private static int SizeOfInt16()
		{
			return Marshal.SizeOf(typeof(short));
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0003E9F9 File Offset: 0x0003CFF9
		private static int SizeOfInt32()
		{
			return Marshal.SizeOf(typeof(int));
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0003EA0A File Offset: 0x0003D00A
		private static int SizeOfInt64()
		{
			return Marshal.SizeOf(typeof(long));
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0003EA1C File Offset: 0x0003D01C
		internal static string[] ConvertBackSlashPathToStringArrayPath(string backSlashPath)
		{
			if (backSlashPath == null || backSlashPath.Length == 0)
			{
				return Array.Empty<string>();
			}
			if (char.IsWhiteSpace(backSlashPath[0]) || char.IsWhiteSpace(backSlashPath[backSlashPath.Length - 1]))
			{
				throw new ArgumentException(SR.Get("MalformedCompoundFilePath"));
			}
			string[] array = backSlashPath.Split(ContainerUtilities._PathSeparatorArray);
			foreach (string text in array)
			{
				if (text.Length == 0)
				{
					throw new ArgumentException(SR.Get("PathHasEmptyElement"), "backSlashPath");
				}
			}
			return array;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0003EAAC File Offset: 0x0003D0AC
		internal static string ConvertStringArrayPathToBackSlashPath(IList arrayPath)
		{
			if (arrayPath == null || 1 > arrayPath.Count)
			{
				return string.Empty;
			}
			if (1 == arrayPath.Count)
			{
				return (string)arrayPath[0];
			}
			ContainerUtilities.CheckStringForEmbeddedPathSeparator((string)arrayPath[0], "Path array element");
			StringBuilder stringBuilder = new StringBuilder((string)arrayPath[0]);
			for (int i = 1; i < arrayPath.Count; i++)
			{
				ContainerUtilities.CheckStringForEmbeddedPathSeparator((string)arrayPath[i], "Path array element");
				stringBuilder.Append(ContainerUtilities.PathSeparator);
				stringBuilder.Append((string)arrayPath[i]);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0003EB58 File Offset: 0x0003D158
		internal static string ConvertStringArrayPathToBackSlashPath(IList storages, string streamName)
		{
			string text = ContainerUtilities.ConvertStringArrayPathToBackSlashPath(storages);
			if (text.Length > 0)
			{
				return text + ContainerUtilities.PathSeparator.ToString() + streamName;
			}
			return streamName;
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0003EB88 File Offset: 0x0003D188
		internal static void CheckStringAgainstNullAndEmpty(string testString, string testStringIdentifier)
		{
			if (testString == null)
			{
				throw new ArgumentNullException(testStringIdentifier);
			}
			if (testString.Length == 0)
			{
				throw new ArgumentException(SR.Get("StringEmpty"), testStringIdentifier);
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0003EBAD File Offset: 0x0003D1AD
		internal static void CheckStringAgainstReservedName(string nameString, string nameStringIdentifier)
		{
			if (ContainerUtilities.IsReservedName(nameString))
			{
				throw new ArgumentException(SR.Get("StringCanNotBeReservedName", new object[]
				{
					nameStringIdentifier
				}));
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0003EBD1 File Offset: 0x0003D1D1
		internal static bool IsReservedName(string nameString)
		{
			ContainerUtilities.CheckStringAgainstNullAndEmpty(nameString, "nameString");
			return nameString[0] >= '\u0001' && nameString[0] <= '\u001f';
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0003EBF8 File Offset: 0x0003D1F8
		internal static void CheckStringForEmbeddedPathSeparator(string testString, string testStringIdentifier)
		{
			ContainerUtilities.CheckStringAgainstNullAndEmpty(testString, testStringIdentifier);
			if (testString.IndexOf(ContainerUtilities.PathSeparator) != -1)
			{
				throw new ArgumentException(SR.Get("NameCanNotHaveDelimiter", new object[]
				{
					testStringIdentifier,
					ContainerUtilities.PathSeparator
				}), "testString");
			}
		}

		// Token: 0x04000D0D RID: 3341
		private static readonly int _int16Size = ContainerUtilities.SizeOfInt16();

		// Token: 0x04000D0E RID: 3342
		private static readonly int _int32Size = ContainerUtilities.SizeOfInt32();

		// Token: 0x04000D0F RID: 3343
		private static readonly byte[] _paddingBuf = new byte[4];

		// Token: 0x04000D10 RID: 3344
		private static readonly int _int64Size = ContainerUtilities.SizeOfInt64();

		// Token: 0x04000D11 RID: 3345
		internal static readonly char PathSeparator = Path.DirectorySeparatorChar;

		// Token: 0x04000D12 RID: 3346
		private static readonly char[] _PathSeparatorArray = new char[]
		{
			ContainerUtilities.PathSeparator
		};

		// Token: 0x04000D13 RID: 3347
		internal static readonly string PathSeparatorAsString = new string(ContainerUtilities.PathSeparator, 1);

		// Token: 0x04000D14 RID: 3348
		private static readonly CaseInsensitiveOrdinalStringComparer _stringCaseInsensitiveComparer = new CaseInsensitiveOrdinalStringComparer();
	}
}
