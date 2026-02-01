using System;
using System.Runtime.InteropServices;

namespace Lunch.Interop
{
    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe")]
    public interface IShellItem
    {
        void BindToHandler(IntPtr pbc, ref Guid bhid, ref Guid riid, out IntPtr ppv);
        void GetParent(out IShellItem ppsi);
        void GetDisplayName(SIGDN sigdnName, out IntPtr ppszName);
        void GetAttributes(uint sfgaoMask, out uint psfgaoAttribs);
        void Compare(IShellItem psi, uint hint, out int piOrder);
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("70629033-e363-4a28-a567-0db7800694d7")]
    public interface IEnumShellItems
    {
        void Next(uint celt, out IShellItem rgelt, out uint pceltFetched);
        void Skip(uint celt);
        void Reset();
        void Clone(out IEnumShellItems ppenum);
    }

    public enum SIGDN : uint
    {
        NORMALDISPLAY = 0,
        PARENTRELATIVEPARSING = 0x80018001,
        DESKTOPABSOLUTEPARSING = 0x80028000,
        PARENTRELATIVEEDITING = 0x80031001,
        DESKTOPABSOLUTEEDITING = 0x8004c000,
        FILESYSPATH = 0x80058000,
        URL = 0x80068000,
        PARENTRELATIVEFORADDRESSBAR = 0x8007c001,
        PARENTRELATIVE = 0x80080001
    }

    [ComImport]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    [Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b")]
    public interface IShellItemImageFactory
    {
        void GetImage(
            [In] SIZE size,
            [In] SIIGBF flags,
            [Out] out IntPtr phbm);
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct SIZE
    {
        public int cx;
        public int cy;
    }

    [Flags]
    public enum SIIGBF
    {
        RESIZETOFIT = 0x00000000,
        BIGGERSIZEOK = 0x00000001,
        MEMORYONLY = 0x00000002,
        ICONONLY = 0x00000004,
        THUMBNAILONLY = 0x00000008,
        INCACHEONLY = 0x00000010,
    }

    public static class ShellCom
    {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        public static extern void SHCreateItemFromParsingName(
            [MarshalAs(UnmanagedType.LPWStr)] string pszPath,
            IntPtr pbc,
            ref Guid riid,
            [MarshalAs(UnmanagedType.Interface)] out IShellItem ppv);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)]
        public static extern void SHGetKnownFolderItem(
            [In] ref Guid rfid,
            uint dwFlags,
            IntPtr hToken,
            ref Guid riid,
            out IShellItem ppv);

        public static Guid IShellItem_GUID = new Guid("43826d1e-e718-42ee-bc55-a1e261c37bfe");
        public static Guid IEnumShellItems_GUID = new Guid("70629033-e363-4a28-a567-0db7800694d7");
        public static Guid IShellItemImageFactory_GUID = new Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b");
        public static Guid BHID_EnumItems = new Guid("94f60519-2850-4924-aa52-008d166fbbc0");
        
        // GUID for AppsFolder
        public static Guid FOLDERID_AppsFolder = new Guid("1e87508d-89c2-42f0-8a7e-645a0f50ca58");
    }
}
