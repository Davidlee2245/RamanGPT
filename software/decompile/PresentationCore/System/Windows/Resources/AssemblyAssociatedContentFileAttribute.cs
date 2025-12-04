using System;

namespace System.Windows.Resources
{
	// Token: 0x020001B3 RID: 435
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class AssemblyAssociatedContentFileAttribute : Attribute
	{
		// Token: 0x06001457 RID: 5207 RVA: 0x000BD4A5 File Offset: 0x000BBAA5
		public AssemblyAssociatedContentFileAttribute(string relativeContentFilePath)
		{
			this._path = relativeContentFilePath;
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x000BD4B4 File Offset: 0x000BBAB4
		public string RelativeContentFilePath
		{
			get
			{
				return this._path;
			}
		}

		// Token: 0x04000DC4 RID: 3524
		private string _path;
	}
}
