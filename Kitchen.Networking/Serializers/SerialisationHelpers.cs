using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Kitchen.Serializers
{
	// Token: 0x0200000A RID: 10
	public static class SerialisationHelpers
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00002174 File Offset: 0x00000374
		public static byte[] SerializeBinary(object objectToSerialize)
		{
			MemoryStream memoryStream = SerialisationHelpers.SerializeToStream<object>(objectToSerialize);
			try
			{
				byte[] array = new byte[16384];
				using (MemoryStream memoryStream2 = new MemoryStream())
				{
					memoryStream.Position = 0L;
					int num;
					while ((num = memoryStream.Read(array, 0, array.Length)) > 0)
					{
						memoryStream2.Write(array, 0, num);
					}
					return memoryStream2.ToArray();
				}
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return new byte[0];
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000021FC File Offset: 0x000003FC
		public static MemoryStream SerializeToStream<T>(T objectToSerialize)
		{
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				new BinaryFormatter().Serialize(memoryStream, objectToSerialize);
				return memoryStream;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return null;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002240 File Offset: 0x00000440
		public static bool DeserializeFromStream<T>(MemoryStream stream, out T deserializedObject)
		{
			deserializedObject = default(T);
			if (stream.Length > 0L)
			{
				try
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					stream.Seek(0L, SeekOrigin.Begin);
					deserializedObject = (T)((object)binaryFormatter.Deserialize(stream));
					return true;
				}
				catch (Exception ex)
				{
					Debug.LogException(ex);
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000022A0 File Offset: 0x000004A0
		public static bool DeserializeBinary<T>(byte[] data, out T deserialzedObject)
		{
			deserialzedObject = default(T);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.Write(data, 0, data.Length);
				SerialisationHelpers.DeserializeFromStream<T>(memoryStream, out deserialzedObject);
				return true;
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
			}
			return false;
		}
	}
}
