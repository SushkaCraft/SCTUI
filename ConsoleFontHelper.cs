using System;
using System.Runtime.InteropServices;
using System.ComponentModel;

namespace SCTUI
{
	/// <summary>
	/// Вспомогательный класс для управления шрифтом консоли.
	/// </summary>
	internal static class ConsoleFontHelper
	{
		private const int FixedWidthTrueType = 54;
		private const int StandardOutputHandle = -11;

		[DllImport("kernel32.dll", SetLastError = true)]
		private static extern IntPtr GetStdHandle(int nStdHandle);

		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool SetCurrentConsoleFontEx(
			IntPtr hConsoleOutput,
			bool MaximumWindow,
			ref FontInfo ConsoleCurrentFontEx);

		[DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetCurrentConsoleFontEx(
			IntPtr hConsoleOutput,
			bool MaximumWindow,
			ref FontInfo ConsoleCurrentFontEx);

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct FontInfo
		{
			internal int cbSize;
			internal int FontIndex;
			internal short FontWidth;
			public short FontSize;
			public int FontFamily;
			public int FontWeight;
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string FontName;
		}

		private static readonly IntPtr ConsoleOutputHandle = GetStdHandle(StandardOutputHandle);

		/// <summary>
		/// Получить информацию о текущем шрифте консоли.
		/// </summary>
		public static (string FontName, short FontSize) GetCurrentFontInfo()
		{
			FontInfo info = new FontInfo
			{
				cbSize = Marshal.SizeOf<FontInfo>()
			};

			if (!GetCurrentConsoleFontEx(ConsoleOutputHandle, false, ref info))
			{
				int error = Marshal.GetLastWin32Error();
				throw new Win32Exception(error, $"Не удалось получить информацию о шрифте (ошибка {error}).");
			}

			return (info.FontName, info.FontSize);
		}

		/// <summary>
		/// Установить размер шрифта консоли, сохраняя текущее имя шрифта.
		/// </summary>
		/// <param name="fontSize">Новый размер шрифта (высота в пикселях).</param>
		public static void SetFontSize(short fontSize)
		{
			if (fontSize <= 0)
				throw new ArgumentOutOfRangeException(nameof(fontSize), "Размер шрифта должен быть положительным.");

			var (currentFontName, _) = GetCurrentFontInfo();

			FontInfo newInfo = new FontInfo
			{
				cbSize = Marshal.SizeOf<FontInfo>(),
				FontIndex = 0,
				FontFamily = FixedWidthTrueType,
				FontName = currentFontName,
				FontWeight = 400,
				FontSize = fontSize
			};

			if (!SetCurrentConsoleFontEx(ConsoleOutputHandle, false, ref newInfo))
			{
				int error = Marshal.GetLastWin32Error();
				throw new Win32Exception(error, $"Не удалось установить размер шрифта (ошибка {error}).");
			}
		}
	}
}