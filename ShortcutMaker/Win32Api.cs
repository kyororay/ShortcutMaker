using System;
using System.Runtime.InteropServices;
using System.Text;

namespace FolderCustomizer
{
    public class Win32Api
    {

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        public static extern UInt32 SHGetSetFolderCustomSettings(
            ref LPSHFOLDERCUSTOMSETTINGS folder_settings, 
            string folder_path, 
            UInt32 dwReadWrite);

        public static void SetFolderCustomSettings(string folder_path)
        {
            var folder_settings = new LPSHFOLDERCUSTOMSETTINGS() { dwMask = 0x10 };
            UInt32 FCS_READ = 0x00000001;
            UInt32 FCS_FORCEWRITE = 0x00000002;
            UInt32 FCS_WRITE = FCS_READ | FCS_FORCEWRITE;
            SHGetSetFolderCustomSettings(ref folder_settings, folder_path, FCS_WRITE);
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct LPSHFOLDERCUSTOMSETTINGS
        {
            public UInt32 dwSize;
            public UInt32 dwMask;
            public IntPtr pvid;
            public string pszWebViewTemplate;
            public UInt32 cchWebViewTemplate;
            public string pszWebViewTemplateVersion;
            public string pszInfoTip;
            public UInt32 cchInfoTip;
            public IntPtr pclsid;
            public UInt32 dwFlags;
            public string pszIconFile;
            public UInt32 cchIconFile;
            public int iIconIndex;
            public string pszLogo;
            public UInt32 cchLogo;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        public static extern bool PickIconDlg(IntPtr hwndOwner, StringBuilder lpstrFile, int nMaxFile, ref int lpdwIconIndex);



    }
}
