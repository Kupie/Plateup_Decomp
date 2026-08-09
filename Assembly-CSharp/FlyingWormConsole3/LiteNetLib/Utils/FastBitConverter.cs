using System;
using System.Runtime.InteropServices;

namespace FlyingWormConsole3.LiteNetLib.Utils
{
	// Token: 0x0200004C RID: 76
	public static class FastBitConverter
	{
		// Token: 0x06000212 RID: 530 RVA: 0x0000BC98 File Offset: 0x00009E98
		private static void WriteLittleEndian(byte[] buffer, int offset, ulong data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
			buffer[offset + 2] = (byte)(data >> 16);
			buffer[offset + 3] = (byte)(data >> 24);
			buffer[offset + 4] = (byte)(data >> 32);
			buffer[offset + 5] = (byte)(data >> 40);
			buffer[offset + 6] = (byte)(data >> 48);
			buffer[offset + 7] = (byte)(data >> 56);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000BCEF File Offset: 0x00009EEF
		private static void WriteLittleEndian(byte[] buffer, int offset, int data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
			buffer[offset + 2] = (byte)(data >> 16);
			buffer[offset + 3] = (byte)(data >> 24);
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000BD13 File Offset: 0x00009F13
		public static void WriteLittleEndian(byte[] buffer, int offset, short data)
		{
			buffer[offset] = (byte)data;
			buffer[offset + 1] = (byte)(data >> 8);
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000BD24 File Offset: 0x00009F24
		public static void GetBytes(byte[] bytes, int startIndex, double value)
		{
			FastBitConverter.ConverterHelperDouble converterHelperDouble = new FastBitConverter.ConverterHelperDouble
			{
				Adouble = value
			};
			FastBitConverter.WriteLittleEndian(bytes, startIndex, converterHelperDouble.Along);
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000BD50 File Offset: 0x00009F50
		public static void GetBytes(byte[] bytes, int startIndex, float value)
		{
			FastBitConverter.ConverterHelperFloat converterHelperFloat = new FastBitConverter.ConverterHelperFloat
			{
				Afloat = value
			};
			FastBitConverter.WriteLittleEndian(bytes, startIndex, converterHelperFloat.Aint);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000BD7C File Offset: 0x00009F7C
		public static void GetBytes(byte[] bytes, int startIndex, short value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x0000BD86 File Offset: 0x00009F86
		public static void GetBytes(byte[] bytes, int startIndex, ushort value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (short)value);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000BD91 File Offset: 0x00009F91
		public static void GetBytes(byte[] bytes, int startIndex, int value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000BD9B File Offset: 0x00009F9B
		public static void GetBytes(byte[] bytes, int startIndex, uint value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (int)value);
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000BDA5 File Offset: 0x00009FA5
		public static void GetBytes(byte[] bytes, int startIndex, long value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, (ulong)value);
		}

		// Token: 0x0600021C RID: 540 RVA: 0x0000BDAF File Offset: 0x00009FAF
		public static void GetBytes(byte[] bytes, int startIndex, ulong value)
		{
			FastBitConverter.WriteLittleEndian(bytes, startIndex, value);
		}

		// Token: 0x0200007E RID: 126
		[StructLayout(LayoutKind.Explicit)]
		private struct ConverterHelperDouble
		{
			// Token: 0x040002CB RID: 715
			[FieldOffset(0)]
			public ulong Along;

			// Token: 0x040002CC RID: 716
			[FieldOffset(0)]
			public double Adouble;
		}

		// Token: 0x0200007F RID: 127
		[StructLayout(LayoutKind.Explicit)]
		private struct ConverterHelperFloat
		{
			// Token: 0x040002CD RID: 717
			[FieldOffset(0)]
			public int Aint;

			// Token: 0x040002CE RID: 718
			[FieldOffset(0)]
			public float Afloat;
		}
	}
}
