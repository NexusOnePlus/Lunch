using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using Lunch.Interop;

namespace Lunch.Services
{
    public class IconService
    {
        private static Dictionary<string, BitmapSource> _cache = new Dictionary<string, BitmapSource>();

        /// <summary>
        /// Obtiene el icono jumbo (256x256) para una ruta o AUMID. Usa caché y fallback.
        /// </summary>
        /// <param name="path">Ruta del ejecutable o AUMID</param>
        /// <returns>BitmapSource del icono o null</returns>
        public static BitmapSource? GetJumboIcon(string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (_cache.ContainsKey(path)) return _cache[path];

            Logger.Log($"Intentando cargar icono: {path}");
            
            // Si es AUMID (no tiene : y no empieza con \), agregar prefijo shell:AppsFolder\
            string shellPath = path;
            if (!path.Contains(":") && !path.StartsWith("\\"))
            {
                shellPath = $@"shell:AppsFolder\{path}";
                Logger.Log($"  Detectado AUMID, usando: {shellPath}");
            }
            
            BitmapSource? icon = GetIconFromShellItem(shellPath) ?? GetIconLegacy(path);

            if (icon != null)
            {
                Logger.Log($"✓ Icono cargado: {path}");
                _cache[path] = icon;
            }
            else
            {
                Logger.Log($"✗ Fallo cargando icono: {path}");
            }

            return icon;
        }

        private static BitmapSource? GetIconFromShellItem(string path)
        {
            try
            {
                Logger.Log($"  [ShellItem] Intentando: {path}");
                // 1. Crear IShellItem desde el path/AUMID
                ShellCom.SHCreateItemFromParsingName(path, IntPtr.Zero, ref ShellCom.IShellItem_GUID, out IShellItem shellItem);
                
                if (shellItem is IShellItemImageFactory imageFactory)
                {
                    // 2. Pedir la imagen (SIZE y SIIGBF estan en el namespace Lunch.Interop, no en ShellCom class)
                    var size = new SIZE { cx = 256, cy = 256 };
                    imageFactory.GetImage(size, SIIGBF.BIGGERSIZEOK | SIIGBF.ICONONLY, out IntPtr hBitmap);

                    if (hBitmap != IntPtr.Zero)
                    {
                        var bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(
                            hBitmap,
                            IntPtr.Zero,
                            Int32Rect.Empty,
                            BitmapSizeOptions.FromEmptyOptions());

                        Win32Helper.DeleteObject(hBitmap);
                        bitmapSource.Freeze();
                        Logger.Log($"  [ShellItem] ✓ Éxito");
                        return bitmapSource;
                    }
                }
                Logger.Log($"  [ShellItem] ✗ No se pudo obtener bitmap");
                return null;
            }
            catch (Exception ex)
            {
                Logger.Log($"  [ShellItem] ✗ Error: {ex.Message}");
                return null;
            }
        }

        private static BitmapSource? GetIconLegacy(string path)
        {
            try
            {
                var iidImageList = new Guid("46EB5926-582E-4017-9FDF-E8998DAA0950");
                Win32.IImageList iml;
                
                int hResult = Win32.SHGetImageList(Win32.SHIL_JUMBO, ref iidImageList, out iml);
                if (hResult != 0) return null;

                Win32.SHFILEINFO shinfo = new Win32.SHFILEINFO();
                Win32.SHGetFileInfo(path, 0, ref shinfo, (uint)Marshal.SizeOf(shinfo), Win32.SHGFI_SYSICONINDEX | Win32.SHGFI_LARGEICON);

                IntPtr hIcon = IntPtr.Zero;
                iml.GetIcon(shinfo.iIcon, 1, ref hIcon);

                if (hIcon == IntPtr.Zero) return null;

                var bitmapSource = Imaging.CreateBitmapSourceFromHIcon(
                    hIcon,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());

                Win32.DestroyIcon(hIcon);
                bitmapSource.Freeze(); 

                return bitmapSource;
            }
            catch
            {
                return null;
            }
        }
    }
    
    // Extender Win32 partialmente para DeleteObject si no esta en el otro archivo
    public static partial class Win32Helper {
        [DllImport("gdi32.dll")]
        public static extern bool DeleteObject(IntPtr hObject);
    }
}
