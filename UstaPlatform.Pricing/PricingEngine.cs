using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Loader;
using UstaPlatform.Abstractions;
using UstaPlatform.Domain.Entities;

namespace UstaPlatform.Pricing
{
    // Pricing engine: plugin klasörünü tarar, IPricingRule implementasyonlarını yükler ve sıralı uygular.
    public class PricingEngine
    {
        private readonly List<IPricingRule> _rules = new();

        // Dışarıdan okunabilir liste (readonly döndürülüyor)
        public IEnumerable<IPricingRule> Rules => _rules.AsReadOnly();

        // Test edilebilirlik için AddRule (unit testlerde kullan)
        public void AddRule(IPricingRule rule) => _rules.Add(rule);

        // Plugin klasöründen .dll'leri yükler. İzolasyon için custom AssemblyLoadContext kullanılır.
        public void LoadRulesFromFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath)) return;

            foreach (var dll in Directory.EnumerateFiles(folderPath, "*.dll"))
            {
                try
                {
                    var alc = new PluginLoadContext(dll);
                    var asm = alc.LoadFromAssemblyPath(dll);
                    var types = asm.GetTypes()
                        .Where(t => typeof(IPricingRule).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

                    foreach (var t in types)
                    {
                        if (Activator.CreateInstance(t) is IPricingRule rule)
                        {
                            _rules.Add(rule);
                            Console.WriteLine($"Loaded pricing rule: {rule.Name} from {Path.GetFileName(dll)}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to load plugin {dll}: {ex.Message}");
                }
            }
        }

        // Kompozisyon: kurallar sırayla uygulanır
        public decimal CalculatePrice(decimal basePrice, WorkOrder workOrder)
        {
            decimal price = basePrice;
            foreach (var rule in _rules)
            {
                price = rule.Apply(price, workOrder);
            }
            return price;
        }
    }

    // PluginLoadContext: plugin assembly bağımlılıklarını çözmek için kullanılır
    public class PluginLoadContext : AssemblyLoadContext
    {
        private readonly AssemblyDependencyResolver _resolver;
        public PluginLoadContext(string pluginPath) : base(true)
        {
            _resolver = new AssemblyDependencyResolver(pluginPath);
        }

        protected override Assembly? Load(AssemblyName assemblyName)
        {
            string? path = _resolver.ResolveAssemblyToPath(assemblyName);
            if (path != null)
            {
                return LoadFromAssemblyPath(path);
            }
            return null;
        }
    }
}
