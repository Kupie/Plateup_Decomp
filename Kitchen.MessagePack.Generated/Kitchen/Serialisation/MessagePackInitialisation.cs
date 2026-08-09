using System;
using Kitchen.Resolvers;
using MessagePack;
using MessagePack.Resolvers;
using MessagePack.Unity;
using MessagePack.Unity.Extension;
using Networking.Resolver;
using UnityEngine;

namespace Kitchen.Serialisation
{
	// Token: 0x02000004 RID: 4
	public static class MessagePackInitialisation
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002124 File Offset: 0x00000324
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		public static void Initialise()
		{
			if (MessagePackUtility.DefaultOptions == null)
			{
				StaticCompositeResolver.Instance.Register(new IFormatterResolver[]
				{
					CustomResolver.Instance,
					UnityResolver.Instance,
					UnityBlitWithPrimitiveArrayResolver.Instance,
					GeneratedResolver.Instance,
					StandardResolver.Instance
				});
				MessagePackUtility.DefaultOptions = MessagePackSerializerOptions.Standard.WithResolver(StaticCompositeResolver.Instance);
				MessagePackSerializer.DefaultOptions = MessagePackUtility.DefaultOptions;
			}
			if (MessagePackUtility.ObsoleteOptionsWithoutAOT == null)
			{
				MessagePackUtility.ObsoleteOptionsWithoutAOT = MessagePackSerializerOptions.Standard;
			}
		}
	}
}
