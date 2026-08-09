using System;
using System.Collections.Generic;
using Networking.Formatters;
using Platforms;
using Unity.Collections;

namespace Networking.Resolver
{
	// Token: 0x02000117 RID: 279
	internal static class SampleCustomResolverGetFormatterHelper
	{
		// Token: 0x0600033C RID: 828 RVA: 0x00015E8C File Offset: 0x0001408C
		internal static object GetFormatter(Type t)
		{
			object obj;
			if (SampleCustomResolverGetFormatterHelper.formatterMap.TryGetValue(t, out obj))
			{
				return obj;
			}
			return null;
		}

		// Token: 0x04000015 RID: 21
		private static readonly Dictionary<Type, object> formatterMap = new Dictionary<Type, object>
		{
			{
				typeof(FixedListInt64),
				new FixedListInt64Formatter()
			},
			{
				typeof(FixedString64),
				new FixedString64Formatter()
			},
			{
				typeof(PlatformUser),
				new PlatformUserFormatter()
			}
		};
	}
}
