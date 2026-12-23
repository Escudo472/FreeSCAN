using System.Runtime.InteropServices;

namespace FreeSCAN
{
	static class ScreenSize
	{

		private struct RECT
		{
			// UPGRADE_NOTE: left was upgraded to left_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
			public int left_Renamed;
			public int tOp;
			// UPGRADE_NOTE: Right was upgraded to Right_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
			public int Right_Renamed;
			public int Bottom;
		}

		[DllImport("user32")]
		private static extern int MoveWindow(int hwnd, int x, int y, int nWidth, int nHeight, short bRepaint);

		private const short SPI_GETWORKAREA = 48;

		// UPGRADE_ISSUE: Declaring a parameter 'As Any' is not supported. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="FAE78A8D-8978-4FD4-8208-5B7324A8F795"'
		[DllImport("user32", EntryPoint = "SystemParametersInfoA")]
		private static extern int SystemParametersInfo(int uAction, int uParam, ref int lpvParam, short fuWinIni);

		// Sub GetWorkArea(ByRef waLeft As Integer, ByRef waTop As Integer, ByRef waWidth As Integer, ByRef waHeight As Short)
		// Dim rcWork As RECT'''''

		// SystemParametersInfo(SPI_GETWORKAREA, 0, rcWork, 0)
		// With rcWork
		// waLeft = .left_Renamed
		// waTop = .tOp
		// waWidth = (.Right_Renamed - .left_Renamed)
		// waHeight = (.Bottom - .tOp)
		// End With
		// End Sub
	}
}