using BalotoAppOnline;
using Newtonsoft.Json;

Environment.SetEnvironmentVariable("BALOTO_TEST_DATA", Path.GetFullPath(args[0]));
Directory.CreateDirectory(args[0]);
int passed = 0;
void Check(bool ok, string name) { if (!ok) throw new Exception("FAIL: " + name); passed++; }
Sorteo Draw(int[] nums, int day = 1, int month = 1, int year = 2000) => new() { Fecha = new DateTime(year, month, day), Numeros = nums };
var first = Draw(new[] { 1, 2, 3, 4, 5, 6 });
Check(first.EsValido(), "valid draw");
Check(!Draw(new[] { 1, 1, 3, 4, 5, 6 }).EsValido(), "duplicate main ball");
Check(!Draw(new[] { 0, 2, 3, 4, 5, 6 }).EsValido(), "lower main bound");
Check(!Draw(new[] { 1, 2, 3, 4, 44, 6 }).EsValido(), "upper main bound");
Check(!Draw(new[] { 1, 2, 3, 4, 5, 17 }).EsValido(), "upper super bound");
Check(!Draw(new[] { 1, 2, 3, 4, 5, 0 }).EsValido(), "lower super bound");
Check(DatosBaloto.Sorteos.Count == 0, "isolated empty storage");
Check(DatosBaloto.AgregarSorteo(first, out _), "save");
Check(!DatosBaloto.AgregarSorteo(first, out var duplicate) && duplicate.Contains("ya se encuentra"), "duplicate rejected");
var more = new List<Sorteo> { Draw(new[] { 1, 2, 3, 4, 5, 6 }, 2), Draw(new[] { 6, 7, 8, 9, 10, 11 }, 3), Draw(new[] { 11, 12, 13, 14, 15, 16 }, 1, 2), Draw(new[] { 21, 22, 23, 24, 25, 1 }, 1, 1, 2001) };
Check(DatosBaloto.AgregarSorteosMultiples(more, out var errors) == 4 && errors.Count == 0, "batch save");
DatosBaloto.Cargar();
Check(DatosBaloto.Sorteos.Count == 5, "persistence reload");
Check(DatosBaloto.ObtenerFrecuenciasPorPosicion()[0][1] == 2, "global frequency");
Check(DatosBaloto.ObtenerFrecuenciasPorMes("012000")[0].Values.Sum() == 3, "month filter");
Check(DatosBaloto.ObtenerFrecuenciasPorAnio(2000)[0].Values.Sum() == 4, "year filter");
Check(DatosBaloto.ObtenerFrecuenciasPorAnio(1999)[0].Count == 0, "empty period");
Check(DatosBaloto.SugerenciaFrecuentista().SequenceEqual(new[] { 1, 2, 3, 4, 5, 6 }), "frequency expected result");
Check(DatosBaloto.CombinacionesMasFrecuentesGeneral()[0] == ("1,2,3,4,5", 2), "repeated combination");
Check(DatosBaloto.CombinacionesMasFrecuentesPorMes("012000")[0].frecuencia == 2, "monthly repeated combination");
for (int seed = 0; seed < 100; seed++)
{
    Check(Draw(DatosBaloto.SugerenciaGaussiana(new Random(seed))).EsValido(), "weighted valid " + seed);
    var automatic = DatosBaloto.SugerenciaAutomatica(new Random(seed));
    Check(Draw(automatic).EsValido() && automatic.Take(5).SequenceEqual(automatic.Take(5).OrderBy(n => n)), "automatic valid/sorted " + seed);
}
var export = Path.Combine(args[0], "roundtrip.txt");
DatosBaloto.ExportarTxt(export);
Check(File.ReadAllLines(export).Length == 5 && File.ReadAllLines(export)[0] == "01/01/2000 01 02 03 04 05 06", "Windows TXT format");
DatosBaloto.Sorteos.Clear();
DatosBaloto.Guardar();
DatosBaloto.ImportarTxt(export);
Check(DatosBaloto.Sorteos.Count == 5, "TXT roundtrip");
DatosBaloto.ImportarTxt(export);
Check(DatosBaloto.Sorteos.Count == 5, "existing import duplicates skipped");
var permuted = new[] { 5, 4, 3, 2, 1, 6 };
Check(DatosBaloto.Sorteos.Count(s => s.CompararTiquete(permuted).Categoria == 1) == 2, "permuted main balls match across dates");
Check(first.CompararTiquete(permuted) == (5, true, 1), "permuted jackpot");
var tickets = new[]
{
    permuted, new[] { 1, 2, 3, 4, 5, 7 }, new[] { 1, 2, 3, 4, 6, 6 },
    new[] { 1, 2, 3, 4, 6, 7 }, new[] { 1, 2, 3, 6, 7, 6 },
    new[] { 1, 2, 3, 6, 7, 7 }, new[] { 1, 2, 6, 7, 8, 6 },
    new[] { 6, 7, 8, 9, 10, 6 }
};
for (int i = 0; i < tickets.Length; i++)
    Check(first.CompararTiquete(tickets[i]).Categoria == i + 1, $"prize category {i + 1}");
Check(first.CompararTiquete(new[] { 1, 2, 6, 7, 8, 7 }).Categoria == 0, "no prize with two mains alone");
Check(!DatosBaloto.AgregarSorteo(Draw(permuted), out _), "reordered manual duplicate rejected");

File.WriteAllLines(export, new[]
{
    "01/03/2000 01 02 03 04 05 06",
    "01/03/2000 01 02 03 04 05 06",
    "01/03/2000 05 04 03 02 01 06",
    "01/03/2000 05 04 03 02 01 07",
    "invalid line"
});
Check(DatosBaloto.ImportarTxt(export) == 2 && DatosBaloto.Sorteos.Count == 7, "same-file duplicates rejected, distinct Super preserved");
Check(DatosBaloto.ImportarTxt(export) == 0, "repeat import is idempotent");

DatosBaloto.EliminarSorteo(first);
DatosBaloto.Cargar();
Check(DatosBaloto.Sorteos.Count == 6, "delete persisted");
var fresh = Draw(new[] { 2, 3, 4, 5, 6, 7 }, 4);
var webCandidates = DatosBaloto.FiltrarSorteosWeb(new[] { Draw(permuted), more[0], fresh, fresh });
Check(webCandidates.Count == 1 && webCandidates[0] == fresh, "sync respects deleted draws, excludes duplicates and keeps new draws");
Check(DatosBaloto.AgregarSorteo(Draw(permuted), out _), "manual restoration allowed");

var historyPath = Path.Combine(args[0], "BalotoAppOnline", "historial.json");
var oldRows = DatosBaloto.Sorteos.Append(first).ToList();
File.WriteAllText(historyPath, JsonConvert.SerializeObject(oldRows));
DatosBaloto.Cargar();
Check(oldRows.Count == 8 && DatosBaloto.Sorteos.Count == 7, "legacy history remains readable and excludes reordered duplicates");
Check(JsonConvert.DeserializeObject<List<Sorteo>>(File.ReadAllText(historyPath)).Count == 8, "loading preserves legacy disk data");
DatosBaloto.Guardar();
const string damaged = "[{";
File.WriteAllText(historyPath, damaged);
DatosBaloto.Cargar();
Check(DatosBaloto.Sorteos.Count == 7 && DatosBaloto.AvisoRecuperacion != null, "truncated primary recovers backup");
Check(File.ReadAllText(historyPath) == damaged, "recovery leaves damaged original untouched");
Check(DatosBaloto.AgregarSorteo(fresh, out _), "can save after recovery");
DatosBaloto.Cargar();
Check(DatosBaloto.Sorteos.Count == 8 && DatosBaloto.AvisoRecuperacion == null, "repaired history persists");
Check(Directory.EnumerateFiles(Path.GetDirectoryName(historyPath), "historial.json.dañado-*").Any(p => File.ReadAllText(p) == damaged), "damaged original preserved when saving");
File.Delete(historyPath + ".bak");
File.WriteAllText(historyPath, damaged);
DatosBaloto.Cargar();
Check(DatosBaloto.Sorteos.Count == 0 && DatosBaloto.AvisoRecuperacion != null && File.ReadAllText(historyPath) == damaged, "corrupt primary without backup remains available");
Console.WriteLine($"PASS: {passed} checks; calculations, filters, prize categories, TXT imports, recovery and sync exclusions.");
await WebSyncChecks.Run(args[0]);
