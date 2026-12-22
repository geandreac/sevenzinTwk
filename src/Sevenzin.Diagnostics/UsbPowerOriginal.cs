using System.Globalization;
using System.Text.Json;
using Microsoft.Win32;

namespace Sevenzin.Diagnostics;

/// <summary>Valor de registro salvo antes do "USB Power" para restauração exata.</summary>
public sealed record ValorUsbBackup(string CaminhoRelativo, string Nome, string Tipo, string Dado);

/// <summary>
/// "Dispositivos USB" ("USB Power Management") do modo original (02/12/2026): zera (DWORD 0) os valores
/// <c>EnhancedPowerManagementEnabled</c> (chave do dispositivo) e <c>AllowIdleIrpInD3</c>,
/// <c>EnableSelectiveSuspend</c>, <c>SelectiveSuspendEnabled</c>, <c>SelectiveSuspendOn</c>
/// (chave Device Parameters) em cada dispositivo em <c>HKLM\SYSTEM\CurrentControlSet\Enum\USB</c>,
/// guardando o valor original em JSON local para restaurar. Listas literais do original.</summary>
public static class UsbPowerOriginal
{
    public const string ChaveUsb = @"SYSTEM\CurrentControlSet\Enum\USB";
    public const string ChaveMarcador = @"SOFTWARE\USBPowerTweak";

    public static readonly IReadOnlyList<string> ValoresDispositivo = new[] { "EnhancedPowerManagementEnabled" };
    public static readonly IReadOnlyList<string> ValoresDeviceParameters = new[]
    {
        "AllowIdleIrpInD3", "EnableSelectiveSuspend", "SelectiveSuspendEnabled", "SelectiveSuspendOn",
    };

    internal static string ArquivoBackupPadrao => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Sevenzin", "usb-power-backup.json");

    public static bool Aplicado()
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(ChaveMarcador);
            return k?.GetValue("Applied") is not null;
        }
        catch { return false; }
    }

    /// <summary>Lista os caminhos relativos dispositivo\instância sob Enum\USB (ex.: VID_046D&PID_C52B\5&amp;...).</summary>
    static List<string> Dispositivos()
    {
        var lista = new List<string>();
        try
        {
            using var raiz = Registry.LocalMachine.OpenSubKey(ChaveUsb);
            if (raiz is null) return lista;
            foreach (var dev in raiz.GetSubKeyNames())
            {
                try
                {
                    using var dk = raiz.OpenSubKey(dev);
                    if (dk is null) continue;
                    foreach (var inst in dk.GetSubKeyNames()) lista.Add(dev + "\\" + inst);
                }
                catch { }
            }
        }
        catch { }
        return lista;
    }

    static ValorUsbBackup? Capturar(string caminhoRelativo, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(caminhoRelativo);
            if (k is null) return null;
            object? v;
            try { v = k.GetValue(nome, null, RegistryValueOptions.DoNotExpandEnvironmentNames); }
            catch { return null; }
            if (v is null) return null;
            var tipo = k.GetValueKind(nome);
            var dado = tipo switch
            {
                RegistryValueKind.DWord => Convert.ToInt32(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
                RegistryValueKind.QWord => Convert.ToInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture),
                RegistryValueKind.Binary => Convert.ToBase64String((byte[])v),
                RegistryValueKind.MultiString => string.Join("\u001f", (string[])v),
                _ => v as string ?? Convert.ToString(v, CultureInfo.InvariantCulture) ?? "",
            };
            return new ValorUsbBackup(caminhoRelativo, nome, tipo.ToString(), dado);
        }
        catch { return null; }
    }

    static bool EscreverZero(string caminhoRelativo, string nome)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(caminhoRelativo, writable: true);
            if (k is null || k.GetValue(nome) is null) return false;
            k.SetValue(nome, 0, RegistryValueKind.DWord);
            return true;
        }
        catch { return false; }
    }

    static bool RestaurarValor(ValorUsbBackup item)
    {
        try
        {
            using var k = Registry.LocalMachine.OpenSubKey(item.CaminhoRelativo, writable: true);
            if (k is null) return false;
            if (!Enum.TryParse<RegistryValueKind>(item.Tipo, out var tipo)) tipo = RegistryValueKind.String;
            object valor = tipo switch
            {
                RegistryValueKind.DWord => int.Parse(item.Dado, CultureInfo.InvariantCulture),
                RegistryValueKind.QWord => long.Parse(item.Dado, CultureInfo.InvariantCulture),
                RegistryValueKind.Binary => Convert.FromBase64String(item.Dado),
                RegistryValueKind.MultiString => item.Dado.Split('\u001f'),
                _ => item.Dado,
            };
            k.SetValue(item.Nome, valor, tipo);
            return true;
        }
        catch { return false; }
    }

    public static ResultadoOtimizacaoSistema Aplicar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? ArquivoBackupPadrao;
            Directory.CreateDirectory(Path.GetDirectoryName(arq)!);
            var backup = new List<ValorUsbBackup>();
            int alterados = 0;
            foreach (var disp in Dispositivos())
            {
                var relDev = $@"{ChaveUsb}\{disp}";
                foreach (var nome in ValoresDispositivo)
                {
                    var cap = Capturar(relDev, nome);
                    if (cap is null) continue;
                    backup.Add(cap);
                    if (EscreverZero(relDev, nome)) alterados++;
                }
                var relParams = $@"{ChaveUsb}\{disp}\Device Parameters";
                foreach (var nome in ValoresDeviceParameters)
                {
                    var cap = Capturar(relParams, nome);
                    if (cap is null) continue;
                    backup.Add(cap);
                    if (EscreverZero(relParams, nome)) alterados++;
                }
            }
            File.WriteAllText(arq, JsonSerializer.Serialize(backup));
            using (var k = Registry.LocalMachine.CreateSubKey(ChaveMarcador, writable: true))
                k?.SetValue("Applied", 1, RegistryValueKind.DWord);
            return new(true, $"USB Power do original: {alterados} de {backup.Count} valores existentes zerados.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }

    public static ResultadoOtimizacaoSistema Restaurar(string? arquivoBackup = null)
    {
        try
        {
            var arq = arquivoBackup ?? ArquivoBackupPadrao;
            int restaurados = 0, total = 0;
            if (File.Exists(arq))
            {
                var backup = JsonSerializer.Deserialize<List<ValorUsbBackup>>(File.ReadAllText(arq)) ?? new();
                total = backup.Count;
                foreach (var item in backup)
                    if (RestaurarValor(item)) restaurados++;
                try { File.Delete(arq); } catch { }
            }
            try { Registry.LocalMachine.DeleteSubKeyTree(ChaveMarcador, false); } catch { }
            return new(true, total == 0
                ? "USB Power: nenhum backup para restaurar."
                : $"USB Power restaurado: {restaurados} de {total} valores originais.");
        }
        catch (Exception ex) { return new(false, ex.Message); }
    }
}
