using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using Lunch.Interop;
using Lunch.Models;

namespace Lunch.Services
{
    public class DataService
    {
        private readonly string _dataFile = "layout.json";

        /// <summary>
        /// Carga el layout desde el archivo JSON. Si no existe o hay error, crea uno por defecto.
        /// </summary>
        /// <returns>Layout cargado o generado</returns>
        public Layout LoadLayout()
        {
            Logger.Log("Cargando Layout...");
            if (!File.Exists(_dataFile))
            {
                Logger.Log("No existe layout.json, creando por defecto.");
                return CreateDefaultLayout();
            }

            try
            {
                string json = File.ReadAllText(_dataFile);
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    PropertyNameCaseInsensitive = true
                };
                var layout = JsonSerializer.Deserialize<Layout>(json, options);
                Logger.Log("Layout cargado correctamente.");
                return layout ?? CreateDefaultLayout();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error cargando layout.json");
                return CreateDefaultLayout();
            }
        }

        public void SaveLayout(Layout layout)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                string json = JsonSerializer.Serialize(layout, options);
                File.WriteAllText(_dataFile, json);
                Logger.Log("Layout guardado.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error guardando layout");
            }
        }

        private Layout CreateDefaultLayout()
        {
            Logger.Log("Generando layout por defecto desde shell:appsfolder...");
            var layout = new Layout();
            var page = new Page { Id = 1 };
            
            var apps = ScanAppsFolder();
            page.Items.AddRange(apps);

            layout.Pages.Add(page);
            return layout;
        }

        private List<Item> ScanAppsFolder()
        {
            var items = new List<Item>();
            Logger.Log("Iniciando escaneo tipo Shell.Application...");
            
            try
            {
                Type? shellType = Type.GetTypeFromProgID("Shell.Application");
                if (shellType == null) throw new InvalidOperationException("No se pudo obtener Shell.Application");
                dynamic shell = Activator.CreateInstance(shellType)!;
                dynamic appsFolder = shell.NameSpace("shell:AppsFolder");
                if (appsFolder == null) throw new InvalidOperationException("No se pudo acceder a shell:AppsFolder");

                int x = 0;
                int y = 0;
                int maxCols = 8;
                int count = 0;

                foreach (var item in appsFolder.Items())
                {
                    string? name = item?.Name;
                    string? path = item?.Path;

                    if (!string.IsNullOrEmpty(name))
                    {
                        // Filtros
                        if (name.Contains("Uninstall", StringComparison.OrdinalIgnoreCase)) continue;

                        items.Add(new AppItem
                        {
                            Name = name,
                            Path = path,
                            X = x,
                            Y = y
                        });

                        x++;
                        if (x >= maxCols)
                        {
                            x = 0;
                            y++;
                        }
                        count++;
                        if (count >= 100) break;
                    }
                }
                Logger.Log($"Escaneo Shell completado. Total: {items.Count} items.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error fatal en escaneo dinámico");
                
                // Ultimo recurso: añadir un item dummy para ver si la UI funciona
                items.Add(new AppItem { Name = "Error en Escaneo", Path = "null", X = 0, Y = 0 });
            }

            return items;
        }

        /// <summary>
        /// Obtiene el nombre de display de un IShellItem usando SIGDN.
        /// </summary>
        /// <param name="item">IShellItem</param>
        /// <param name="sigdn">Tipo de display name</param>
        /// <returns>Nombre o null</returns>
        private string? GetDisplayName(IShellItem item, SIGDN sigdn)
        {
            try
            {
                IntPtr pszName = IntPtr.Zero;
                item.GetDisplayName(sigdn, out pszName);
                if (pszName != IntPtr.Zero)
                {
                    string? name = Marshal.PtrToStringUni(pszName);
                    Marshal.FreeCoTaskMem(pszName);
                    return name;
                }
            }
            catch
            {
                // Algunos items fallan al obtener ciertas propiedades, es normal
            }
            return null;
        }
    }
}
