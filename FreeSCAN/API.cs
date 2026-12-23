using System.Runtime.InteropServices;

namespace FreeSCAN
{
	static class API
	{

		// For Comm Port Auto Detection
		// // API Declarations
		// UPGRADE_WARNING: Structure SECURITY_ATTRIBUTES may require marshalling attributes to be passed as an argument in this Declare statement. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="C429C3A5-5D47-4CD9-8F51-74A1616405DC"'
		[DllImport("kernel32", EntryPoint = "CreateFileA")]
		public static extern int CreateFile(string lpFileName, int dwDesiredAccess, int dwShareMode, ref SECURITY_ATTRIBUTES lpSecurityAttributes, int dwCreationDisposition, int dwFlagsAndAttributes, short hTemplateFile);
		[DllImport("kernel32")]
		public static extern int CloseHandle(short hObject);

		// // API Structures
		public struct SECURITY_ATTRIBUTES
		{
			public int nLength;
			public int lpSecurityDescriptor;
			public int bInheritHandle;
		}

		// // API constants
		public const short FILE_SHARE_READ = 0x1;
		public const short FILE_SHARE_WRITE = 0x2;
		public const short OPEN_EXISTING = 3;
		public const short FILE_ATTRIBUTE_NORMAL = 0x80;

		// // Return TRUE if the COM exists, FALSE if the COM does not exist
		public static bool COMAvailable(ref short COMNum)
		{
			bool COMAvailableRet = default;
			int hCOM;
			int ret;
			var sec = default(SECURITY_ATTRIBUTES);

			// // try to open the COM port
			string arglpFileName = @"\.\COM" + COMNum + "";
			hCOM = API.CreateFile(ref arglpFileName, 0, FILE_SHARE_READ + FILE_SHARE_WRITE, ref sec, (int)OPEN_EXISTING, (int)FILE_ATTRIBUTE_NORMAL, (short)0);
			if (hCOM == -1)
			{
				COMAvailableRet = false;
			}
			else
			{
				COMAvailableRet = true;
				// // close the COM port
				ret = CloseHandle((short)hCOM);
			}

			return COMAvailableRet;
		}
	}
}