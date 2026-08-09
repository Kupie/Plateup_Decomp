using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006E RID: 110
	public sealed class ISaveObjectFormatter : IMessagePackFormatter<ISaveObject>, IMessagePackFormatter
	{
		// Token: 0x06000141 RID: 321 RVA: 0x0000A550 File Offset: 0x00008750
		public ISaveObjectFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(16, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(PackSaveUpgrades.V1).TypeHandle,
					new KeyValuePair<int, int>(-1784243180, 0)
				},
				{
					typeof(IPackSaveObject).TypeHandle,
					new KeyValuePair<int, int>(-1716215254, 1)
				},
				{
					typeof(PackSaveExpGrants.V1).TypeHandle,
					new KeyValuePair<int, int>(0, 2)
				},
				{
					typeof(PackSaveCardSets.V1).TypeHandle,
					new KeyValuePair<int, int>(1, 3)
				},
				{
					typeof(PackSaveLevel.V1).TypeHandle,
					new KeyValuePair<int, int>(2, 4)
				},
				{
					typeof(PackSaveUpgrades.V2).TypeHandle,
					new KeyValuePair<int, int>(3, 5)
				},
				{
					typeof(PackSaveCardSets.V2).TypeHandle,
					new KeyValuePair<int, int>(4, 6)
				},
				{
					typeof(PackSaveCardSets.V3).TypeHandle,
					new KeyValuePair<int, int>(5, 7)
				},
				{
					typeof(PackSaveCardSets.V4).TypeHandle,
					new KeyValuePair<int, int>(6, 8)
				},
				{
					typeof(PackSaveSpeedrun.V1).TypeHandle,
					new KeyValuePair<int, int>(7, 9)
				},
				{
					typeof(PackSaveAchievements.V1).TypeHandle,
					new KeyValuePair<int, int>(8, 10)
				},
				{
					typeof(PackSaveUpgrades.V3).TypeHandle,
					new KeyValuePair<int, int>(9, 11)
				},
				{
					typeof(PackSavePlants.V1).TypeHandle,
					new KeyValuePair<int, int>(10, 12)
				},
				{
					typeof(PackSaveWater.V1).TypeHandle,
					new KeyValuePair<int, int>(11, 13)
				},
				{
					typeof(PackSaveCompost.V1).TypeHandle,
					new KeyValuePair<int, int>(12, 14)
				},
				{
					typeof(PackSaveHeatGrants.V1).TypeHandle,
					new KeyValuePair<int, int>(13, 15)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(16)
			{
				{ -1784243180, 0 },
				{ -1716215254, 1 },
				{ 0, 2 },
				{ 1, 3 },
				{ 2, 4 },
				{ 3, 5 },
				{ 4, 6 },
				{ 5, 7 },
				{ 6, 8 },
				{ 7, 9 },
				{ 8, 10 },
				{ 9, 11 },
				{ 10, 12 },
				{ 11, 13 },
				{ 12, 14 },
				{ 13, 15 }
			};
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000A7EC File Offset: 0x000089EC
		public void Serialize(ref MessagePackWriter writer, ISaveObject value, MessagePackSerializerOptions options)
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
				options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V1>().Serialize(ref writer, (PackSaveUpgrades.V1)value, options);
				return;
			case 1:
				options.Resolver.GetFormatterWithVerify<IPackSaveObject>().Serialize(ref writer, (IPackSaveObject)value, options);
				return;
			case 2:
				options.Resolver.GetFormatterWithVerify<PackSaveExpGrants.V1>().Serialize(ref writer, (PackSaveExpGrants.V1)value, options);
				return;
			case 3:
				options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V1>().Serialize(ref writer, (PackSaveCardSets.V1)value, options);
				return;
			case 4:
				options.Resolver.GetFormatterWithVerify<PackSaveLevel.V1>().Serialize(ref writer, (PackSaveLevel.V1)value, options);
				return;
			case 5:
				options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V2>().Serialize(ref writer, (PackSaveUpgrades.V2)value, options);
				return;
			case 6:
				options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V2>().Serialize(ref writer, (PackSaveCardSets.V2)value, options);
				return;
			case 7:
				options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V3>().Serialize(ref writer, (PackSaveCardSets.V3)value, options);
				return;
			case 8:
				options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V4>().Serialize(ref writer, (PackSaveCardSets.V4)value, options);
				return;
			case 9:
				options.Resolver.GetFormatterWithVerify<PackSaveSpeedrun.V1>().Serialize(ref writer, (PackSaveSpeedrun.V1)value, options);
				return;
			case 10:
				options.Resolver.GetFormatterWithVerify<PackSaveAchievements.V1>().Serialize(ref writer, (PackSaveAchievements.V1)value, options);
				return;
			case 11:
				options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V3>().Serialize(ref writer, (PackSaveUpgrades.V3)value, options);
				return;
			case 12:
				options.Resolver.GetFormatterWithVerify<PackSavePlants.V1>().Serialize(ref writer, (PackSavePlants.V1)value, options);
				return;
			case 13:
				options.Resolver.GetFormatterWithVerify<PackSaveWater.V1>().Serialize(ref writer, (PackSaveWater.V1)value, options);
				return;
			case 14:
				options.Resolver.GetFormatterWithVerify<PackSaveCompost.V1>().Serialize(ref writer, (PackSaveCompost.V1)value, options);
				return;
			case 15:
				options.Resolver.GetFormatterWithVerify<PackSaveHeatGrants.V1>().Serialize(ref writer, (PackSaveHeatGrants.V1)value, options);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000AA18 File Offset: 0x00008C18
		public ISaveObject Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.ISaveObject");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			ISaveObject saveObject = null;
			switch (num)
			{
			case 0:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V1>().Deserialize(ref reader, options);
				break;
			case 1:
				saveObject = options.Resolver.GetFormatterWithVerify<IPackSaveObject>().Deserialize(ref reader, options);
				break;
			case 2:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveExpGrants.V1>().Deserialize(ref reader, options);
				break;
			case 3:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V1>().Deserialize(ref reader, options);
				break;
			case 4:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveLevel.V1>().Deserialize(ref reader, options);
				break;
			case 5:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V2>().Deserialize(ref reader, options);
				break;
			case 6:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V2>().Deserialize(ref reader, options);
				break;
			case 7:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V3>().Deserialize(ref reader, options);
				break;
			case 8:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveCardSets.V4>().Deserialize(ref reader, options);
				break;
			case 9:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveSpeedrun.V1>().Deserialize(ref reader, options);
				break;
			case 10:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveAchievements.V1>().Deserialize(ref reader, options);
				break;
			case 11:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveUpgrades.V3>().Deserialize(ref reader, options);
				break;
			case 12:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSavePlants.V1>().Deserialize(ref reader, options);
				break;
			case 13:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveWater.V1>().Deserialize(ref reader, options);
				break;
			case 14:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveCompost.V1>().Deserialize(ref reader, options);
				break;
			case 15:
				saveObject = options.Resolver.GetFormatterWithVerify<PackSaveHeatGrants.V1>().Deserialize(ref reader, options);
				break;
			default:
				reader.Skip();
				break;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return saveObject;
		}

		// Token: 0x04000010 RID: 16
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x04000011 RID: 17
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
