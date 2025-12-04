using System;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000117 RID: 279
	public class ResourceCollection : LazyList<Resource, object>
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x00023E25 File Offset: 0x00022025
		public ResourceCollection()
		{
		}

		// Token: 0x06000E60 RID: 3680 RVA: 0x00023E2D File Offset: 0x0002202D
		public ResourceCollection(IListListener<Resource> listener) : base(listener)
		{
		}

		// Token: 0x06000E61 RID: 3681 RVA: 0x00023E36 File Offset: 0x00022036
		public ResourceCollection(int length, object context, Func<object, int, Resource> readOriginalValue) : base(length, context, readOriginalValue)
		{
		}

		// Token: 0x06000E62 RID: 3682 RVA: 0x00023E44 File Offset: 0x00022044
		public int IndexOf(UTF8String name)
		{
			int num = -1;
			foreach (Resource resource in this)
			{
				num++;
				if (resource != null && resource.Name == name)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000E63 RID: 3683 RVA: 0x00023EAC File Offset: 0x000220AC
		public int IndexOfEmbeddedResource(UTF8String name)
		{
			int num = -1;
			foreach (Resource resource in this)
			{
				num++;
				if (resource != null && resource.ResourceType == ResourceType.Embedded && resource.Name == name)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000E64 RID: 3684 RVA: 0x00023F1C File Offset: 0x0002211C
		public int IndexOfAssemblyLinkedResource(UTF8String name)
		{
			int num = -1;
			foreach (Resource resource in this)
			{
				num++;
				if (resource != null && resource.ResourceType == ResourceType.AssemblyLinked && resource.Name == name)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00023F8C File Offset: 0x0002218C
		public int IndexOfLinkedResource(UTF8String name)
		{
			int num = -1;
			foreach (Resource resource in this)
			{
				num++;
				if (resource != null && resource.ResourceType == ResourceType.Linked && resource.Name == name)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000E66 RID: 3686 RVA: 0x00023FFC File Offset: 0x000221FC
		public Resource Find(UTF8String name)
		{
			foreach (Resource resource in this)
			{
				if (resource != null && resource.Name == name)
				{
					return resource;
				}
			}
			return null;
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0002405C File Offset: 0x0002225C
		public EmbeddedResource FindEmbeddedResource(UTF8String name)
		{
			foreach (Resource resource in this)
			{
				if (resource != null && resource.ResourceType == ResourceType.Embedded && resource.Name == name)
				{
					return (EmbeddedResource)resource;
				}
			}
			return null;
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x000240C8 File Offset: 0x000222C8
		public AssemblyLinkedResource FindAssemblyLinkedResource(UTF8String name)
		{
			foreach (Resource resource in this)
			{
				if (resource != null && resource.ResourceType == ResourceType.AssemblyLinked && resource.Name == name)
				{
					return (AssemblyLinkedResource)resource;
				}
			}
			return null;
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x00024138 File Offset: 0x00022338
		public LinkedResource FindLinkedResource(UTF8String name)
		{
			foreach (Resource resource in this)
			{
				if (resource != null && resource.ResourceType == ResourceType.Linked && resource.Name == name)
				{
					return (LinkedResource)resource;
				}
			}
			return null;
		}
	}
}
