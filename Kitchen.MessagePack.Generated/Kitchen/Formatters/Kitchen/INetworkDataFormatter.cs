using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006B RID: 107
	public sealed class INetworkDataFormatter : IMessagePackFormatter<INetworkData>, IMessagePackFormatter
	{
		// Token: 0x06000138 RID: 312 RVA: 0x00009AE0 File Offset: 0x00007CE0
		public INetworkDataFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(2, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(CommandUpdate).TypeHandle,
					new KeyValuePair<int, int>(-1938433307, 0)
				},
				{
					typeof(EntityUpdate).TypeHandle,
					new KeyValuePair<int, int>(653809342, 1)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(2)
			{
				{ -1938433307, 0 },
				{ 653809342, 1 }
			};
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00009B68 File Offset: 0x00007D68
		public void Serialize(ref MessagePackWriter writer, INetworkData value, MessagePackSerializerOptions options)
		{
			KeyValuePair<int, int> keyValuePair;
			if (value == null || !this.typeToKeyAndJumpMap.TryGetValue(value.GetType().TypeHandle, out keyValuePair))
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			writer.WriteInt32(keyValuePair.Key);
			int value2 = keyValuePair.Value;
			if (value2 == 0)
			{
				options.Resolver.GetFormatterWithVerify<CommandUpdate>().Serialize(ref writer, (CommandUpdate)value, options);
				return;
			}
			if (value2 != 1)
			{
				return;
			}
			options.Resolver.GetFormatterWithVerify<EntityUpdate>().Serialize(ref writer, (EntityUpdate)value, options);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00009BF0 File Offset: 0x00007DF0
		public INetworkData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.INetworkData");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			INetworkData networkData = null;
			if (num != 0)
			{
				if (num != 1)
				{
					reader.Skip();
				}
				else
				{
					networkData = options.Resolver.GetFormatterWithVerify<EntityUpdate>().Deserialize(ref reader, options);
				}
			}
			else
			{
				networkData = options.Resolver.GetFormatterWithVerify<CommandUpdate>().Deserialize(ref reader, options);
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return networkData;
		}

		// Token: 0x0400000C RID: 12
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x0400000D RID: 13
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
