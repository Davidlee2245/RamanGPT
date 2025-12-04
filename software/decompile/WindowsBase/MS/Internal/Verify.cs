using System;
using System.IO;
using System.Threading;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000059 RID: 89
	internal static class Verify
	{
		// Token: 0x0600040E RID: 1038 RVA: 0x00031870 File Offset: 0x0002FE70
		public static void IsApartmentState(ApartmentState requiredState)
		{
			if (Thread.CurrentThread.GetApartmentState() != requiredState)
			{
				throw new InvalidOperationException(SR.Get("Verify_ApartmentState", new object[]
				{
					requiredState
				}));
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0003189E File Offset: 0x0002FE9E
		public static void IsNeitherNullNorEmpty(string value, string name)
		{
			if (value == null)
			{
				throw new ArgumentNullException(name, SR.Get("Verify_NeitherNullNorEmpty"));
			}
			if (value == "")
			{
				throw new ArgumentException(SR.Get("Verify_NeitherNullNorEmpty"), name);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000318D2 File Offset: 0x0002FED2
		public static void IsNotNull<T>(T obj, string name) where T : class
		{
			if (obj == null)
			{
				throw new ArgumentNullException(name);
			}
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x000318E3 File Offset: 0x0002FEE3
		public static void IsTrue(bool expression, string name, string message)
		{
			if (!expression)
			{
				throw new ArgumentException(message, name);
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x000318F0 File Offset: 0x0002FEF0
		public static void AreNotEqual<T>(T actual, T notExpected, string parameterName, string message)
		{
			if (notExpected == null)
			{
				if (actual == null || actual.Equals(notExpected))
				{
					throw new ArgumentException(SR.Get("Verify_AreNotEqual", new object[]
					{
						notExpected
					}), parameterName);
				}
			}
			else if (notExpected.Equals(actual))
			{
				throw new ArgumentException(SR.Get("Verify_AreNotEqual", new object[]
				{
					notExpected
				}), parameterName);
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00031977 File Offset: 0x0002FF77
		public static void FileExists(string filePath, string parameterName)
		{
			Verify.IsNeitherNullNorEmpty(filePath, parameterName);
			if (!File.Exists(filePath))
			{
				throw new ArgumentException(SR.Get("Verify_FileExists", new object[]
				{
					filePath
				}), parameterName);
			}
		}
	}
}
