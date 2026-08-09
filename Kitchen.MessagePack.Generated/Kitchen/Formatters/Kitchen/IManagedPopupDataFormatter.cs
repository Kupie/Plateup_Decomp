using System;
using System.Collections.Generic;
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Internal;

namespace Kitchen.Formatters.Kitchen
{
	// Token: 0x0200006A RID: 106
	public sealed class IManagedPopupDataFormatter : IMessagePackFormatter<IManagedPopupData>, IMessagePackFormatter
	{
		// Token: 0x06000135 RID: 309 RVA: 0x0000970C File Offset: 0x0000790C
		public IManagedPopupDataFormatter()
		{
			this.typeToKeyAndJumpMap = new Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>>(7, RuntimeTypeHandleEqualityComparer.Default)
			{
				{
					typeof(CPopupEndDayData).TypeHandle,
					new KeyValuePair<int, int>(-1750067856, 0)
				},
				{
					typeof(CPopupFloat).TypeHandle,
					new KeyValuePair<int, int>(-1193961480, 1)
				},
				{
					typeof(CLocationPopupRequest).TypeHandle,
					new KeyValuePair<int, int>(-799573293, 2)
				},
				{
					typeof(CPopupSpeedrunCompleted).TypeHandle,
					new KeyValuePair<int, int>(-713795405, 3)
				},
				{
					typeof(StartPracticePopup.CRequest).TypeHandle,
					new KeyValuePair<int, int>(1277820882, 4)
				},
				{
					typeof(CPopupRecipe).TypeHandle,
					new KeyValuePair<int, int>(1874842382, 5)
				},
				{
					typeof(RestartDayPopup.SPopup).TypeHandle,
					new KeyValuePair<int, int>(1954237876, 6)
				}
			};
			this.keyToJumpMap = new Dictionary<int, int>(7)
			{
				{ -1750067856, 0 },
				{ -1193961480, 1 },
				{ -799573293, 2 },
				{ -713795405, 3 },
				{ 1277820882, 4 },
				{ 1874842382, 5 },
				{ 1954237876, 6 }
			};
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00009870 File Offset: 0x00007A70
		public void Serialize(ref MessagePackWriter writer, IManagedPopupData value, MessagePackSerializerOptions options)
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
				options.Resolver.GetFormatterWithVerify<CPopupEndDayData>().Serialize(ref writer, (CPopupEndDayData)value, options);
				return;
			case 1:
				options.Resolver.GetFormatterWithVerify<CPopupFloat>().Serialize(ref writer, (CPopupFloat)value, options);
				return;
			case 2:
				options.Resolver.GetFormatterWithVerify<CLocationPopupRequest>().Serialize(ref writer, (CLocationPopupRequest)value, options);
				return;
			case 3:
				options.Resolver.GetFormatterWithVerify<CPopupSpeedrunCompleted>().Serialize(ref writer, (CPopupSpeedrunCompleted)value, options);
				return;
			case 4:
				options.Resolver.GetFormatterWithVerify<StartPracticePopup.CRequest>().Serialize(ref writer, (StartPracticePopup.CRequest)value, options);
				return;
			case 5:
				options.Resolver.GetFormatterWithVerify<CPopupRecipe>().Serialize(ref writer, (CPopupRecipe)value, options);
				return;
			case 6:
				options.Resolver.GetFormatterWithVerify<RestartDayPopup.SPopup>().Serialize(ref writer, (RestartDayPopup.SPopup)value, options);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00009994 File Offset: 0x00007B94
		public IManagedPopupData Deserialize(ref MessagePackReader reader, MessagePackSerializerOptions options)
		{
			if (reader.TryReadNil())
			{
				return null;
			}
			if (reader.ReadArrayHeader() != 2)
			{
				throw new InvalidOperationException("Invalid Union data was detected. Type:global::Kitchen.IManagedPopupData");
			}
			options.Security.DepthStep(ref reader);
			int num = reader.ReadInt32();
			if (!this.keyToJumpMap.TryGetValue(num, out num))
			{
				num = -1;
			}
			IManagedPopupData managedPopupData = null;
			switch (num)
			{
			case 0:
				managedPopupData = options.Resolver.GetFormatterWithVerify<CPopupEndDayData>().Deserialize(ref reader, options);
				break;
			case 1:
				managedPopupData = options.Resolver.GetFormatterWithVerify<CPopupFloat>().Deserialize(ref reader, options);
				break;
			case 2:
				managedPopupData = options.Resolver.GetFormatterWithVerify<CLocationPopupRequest>().Deserialize(ref reader, options);
				break;
			case 3:
				managedPopupData = options.Resolver.GetFormatterWithVerify<CPopupSpeedrunCompleted>().Deserialize(ref reader, options);
				break;
			case 4:
				managedPopupData = options.Resolver.GetFormatterWithVerify<StartPracticePopup.CRequest>().Deserialize(ref reader, options);
				break;
			case 5:
				managedPopupData = options.Resolver.GetFormatterWithVerify<CPopupRecipe>().Deserialize(ref reader, options);
				break;
			case 6:
				managedPopupData = options.Resolver.GetFormatterWithVerify<RestartDayPopup.SPopup>().Deserialize(ref reader, options);
				break;
			default:
				reader.Skip();
				break;
			}
			int depth = reader.Depth;
			reader.Depth = depth - 1;
			return managedPopupData;
		}

		// Token: 0x0400000A RID: 10
		private readonly Dictionary<RuntimeTypeHandle, KeyValuePair<int, int>> typeToKeyAndJumpMap;

		// Token: 0x0400000B RID: 11
		private readonly Dictionary<int, int> keyToJumpMap;
	}
}
