using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000068 RID: 104
	public sealed class ICommandDataFormatter : IMessagePackFormatter<ICommandData>, IMessagePackFormatter
	{
		// Token: 0x0600012F RID: 303 RVA: 0x00009324 File Offset: 0x00007524
		public ICommandDataFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(2, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(KickUserData).TypeHandle,
					new KeyValuePair<int, int>(-592772741, 0)
				},
				{
					typeof(UserJoinData).TypeHandle,
					new KeyValuePair<int, int>(2146445293, 1)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(2)
			{
				{ -592772741, 0 },
				{ 2146445293, 1 }
			};
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000093AC File Offset: 0x000075AC
		public void Serialize(ref MessagePackWriter writer, ICommandData value, MessagePackSerializerOptions options)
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
				options.Resolver.GetFormatterWithVerify<KickUserData>().Serialize(ref writer, (KickUserData)value, options);
				return;
			}
			if (value2 != 1)
			{
				return;
			}
			options.Resolver.GetFormatterWithVerify<UserJoinData>().Serialize(ref writer, (UserJoinData)value, options);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00009434 File Offset: 0x00007634
		public ICommandData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.ICommandData");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			ICommandData commandData = null;
			if (num != 0)
			{
				if (num != 1)
				{
					reader.Skip();
				}
				else
				{
					commandData = options.Resolver.GetFormatterWithVerify<UserJoinData>().Deserialize(ref reader, options);
				}
			}
			else
			{
				commandData = options.Resolver.GetFormatterWithVerify<KickUserData>().Deserialize(ref reader, options);
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return commandData;
		}

		// Token: 0x04000006 RID: 6
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x04000007 RID: 7
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
