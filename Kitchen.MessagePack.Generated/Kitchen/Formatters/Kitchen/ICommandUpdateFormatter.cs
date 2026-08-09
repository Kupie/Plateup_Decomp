using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x02000069 RID: 105
	public sealed class ICommandUpdateFormatter : IMessagePackFormatter<ICommandUpdate>, IMessagePackFormatter
	{
		// Token: 0x06000132 RID: 306 RVA: 0x000094DC File Offset: 0x000076DC
		public ICommandUpdateFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(3, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(UserInputUpdate).TypeHandle,
					new KeyValuePair<int, int>(-945005371, 0)
				},
				{
					typeof(ControlCommand).TypeHandle,
					new KeyValuePair<int, int>(-246690337, 1)
				},
				{
					typeof(ResponseUpdateCommand).TypeHandle,
					new KeyValuePair<int, int>(1630395257, 2)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(3)
			{
				{ -945005371, 0 },
				{ -246690337, 1 },
				{ 1630395257, 2 }
			};
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009590 File Offset: 0x00007790
		public void Serialize(ref MessagePackWriter writer, ICommandUpdate value, MessagePackSerializerOptions options)
		{
			KeyValuePair<int, int> keyValuePair;
			if (value == null || !this.typeToKeyAndJumpMap.TryGetValue(value.GetType().TypeHandle, out keyValuePair))
			{
				writer.WriteNil();
				return;
			}
			writer.WriteArrayHeader(2);
			writer.WriteInt32(keyValuePair.Key);
			switch (keyValuePair.Value)
			{
			case 0:
				options.Resolver.GetFormatterWithVerify<UserInputUpdate>().Serialize(ref writer, (UserInputUpdate)value, options);
				return;
			case 1:
				options.Resolver.GetFormatterWithVerify<ControlCommand>().Serialize(ref writer, (ControlCommand)value, options);
				return;
			case 2:
				options.Resolver.GetFormatterWithVerify<ResponseUpdateCommand>().Serialize(ref writer, (ResponseUpdateCommand)value, options);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009640 File Offset: 0x00007840
		public ICommandUpdate Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.ICommandUpdate");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			ICommandUpdate commandUpdate = null;
			switch (num)
			{
			case 0:
				commandUpdate = options.Resolver.GetFormatterWithVerify<UserInputUpdate>().Deserialize(ref reader, options);
				break;
			case 1:
				commandUpdate = options.Resolver.GetFormatterWithVerify<ControlCommand>().Deserialize(ref reader, options);
				break;
			case 2:
				commandUpdate = options.Resolver.GetFormatterWithVerify<ResponseUpdateCommand>().Deserialize(ref reader, options);
				break;
			default:
				reader.Skip();
				break;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return commandUpdate;
		}

		// Token: 0x04000008 RID: 8
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x04000009 RID: 9
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
