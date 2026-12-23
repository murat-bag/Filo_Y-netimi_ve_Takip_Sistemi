using System.Data;
using System.Globalization;
using System.Text.Json;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

var connStr = builder.Configuration.GetConnectionString("FiloDb")
    ?? throw new InvalidOperationException("ConnectionStrings:FiloDb tanımlı değil.");

var tableOrder = new[]
{
    "Depo", "Arac", "Surucu", "AracSurucuAtama", "AracServis",
    "Musteri", "GunlukPlan", "AracaOzelRota", "Siparis"
};

var tables = new Dictionary<string, TableMeta>(StringComparer.OrdinalIgnoreCase)
{
    ["Depo"] = new("Depolar", "Depo", "depo_id", new[]
    {
        new ColMeta("depo_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("depo_adi", "Depo Adı", "nvarchar", Required: true, MaxLen: 100),
        new ColMeta("depo_iletisim_numarasi", "İletişim Tel", "nvarchar", Nullable: true, MaxLen: 20),
        new ColMeta("depo_acilis_saati", "Açılış Saati", "time", Nullable: true),
        new ColMeta("depo_kapanis_saati", "Kapanış Saati", "time", Nullable: true),
        new ColMeta("depo_aktiflik_durumu", "Aktif", "bit", Required: true, Default: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["Arac"] = new("Araçlar", "Araç", "arac_id", new[]
    {
        new ColMeta("arac_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("depo_id", "Depo", "int", Required: true, FkTable: "Depo"),
        new ColMeta("arac_plaka", "Plaka", "nvarchar", Required: true, MaxLen: 15),
        new ColMeta("arac_turu", "Araç Türü", "nvarchar", Required: true, MaxLen: 40),
        new ColMeta("arac_marka_model", "Marka / Model", "nvarchar", Required: true, MaxLen: 100),
        new ColMeta("arac_model_yili", "Model Yılı", "smallint", Nullable: true),
        new ColMeta("yakit_turu", "Yakıt Türü", "nvarchar", Required: true, MaxLen: 20),
        new ColMeta("toplam_km", "Toplam KM", "decimal", Required: true, Default: 0),
        new ColMeta("anlik_hiz", "Anlık Hız", "decimal", Nullable: true),
        new ColMeta("anlik_yakit_miktari", "Anlık Yakıt", "decimal", Nullable: true),
        new ColMeta("anlik_konum", "Anlık Konum", "nvarchar", Nullable: true, MaxLen: 100),
        new ColMeta("max_kg", "Max KG", "decimal", Required: true),
        new ColMeta("max_hacim", "Max Hacim (m³)", "decimal", Required: true),
        new ColMeta("sigorta_bitis_tarihi", "Sigorta Bitiş", "date", Nullable: true),
        new ColMeta("muayene_bitis_tarihi", "Muayene Bitiş", "date", Nullable: true),
        new ColMeta("arac_aktiflik_durumu", "Aktif", "bit", Required: true, Default: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["Surucu"] = new("Sürücüler", "Sürücü", "surucu_id", new[]
    {
        new ColMeta("surucu_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("sicil_no", "Sicil No", "nvarchar", Required: true, MaxLen: 30),
        new ColMeta("ehliyet_turu", "Ehliyet Türü", "nvarchar", Required: true, MaxLen: 20),
        new ColMeta("ehliyet_bitis_tarihi", "Ehliyet Bitiş", "date", Required: true),
        new ColMeta("dogum_tarihi", "Doğum Tarihi", "date", Required: true),
        new ColMeta("ise_baslangic_tarihi", "İşe Başlangıç", "date", Required: true),
        new ColMeta("gunluk_max_surus_saati", "Günlük Max Sürüş", "decimal", Required: true, Default: 8),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["AracSurucuAtama"] = new("Araç-Sürücü Atama", "Atama", "atama_id", new[]
    {
        new ColMeta("atama_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("arac_id", "Araç", "int", Required: true, FkTable: "Arac"),
        new ColMeta("surucu_id", "Sürücü", "int", Required: true, FkTable: "Surucu"),
        new ColMeta("atama_baslangic_tarihi", "Başlangıç Zamanı", "datetime", Required: true),
        new ColMeta("atama_bitis_tarihi", "Bitiş Zamanı", "datetime", Nullable: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["AracServis"] = new("Araç Servis", "Servis Kaydı", "servis_id", new[]
    {
        new ColMeta("servis_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("arac_id", "Araç", "int", Required: true, FkTable: "Arac"),
        new ColMeta("servis_nedeni", "Servis Nedeni", "nvarchar", Required: true, MaxLen: 200),
        new ColMeta("yapilan_islem", "Yapılan İşlem", "nvarchar", Nullable: true, MaxLen: 500),
        new ColMeta("yapan_firma", "Yapan Firma", "nvarchar", Nullable: true, MaxLen: 150),
        new ColMeta("servis_baslangic_km", "Başlangıç KM", "decimal", Nullable: true),
        new ColMeta("servis_baslangic_tarihi", "Başlangıç Tarihi", "datetime", Required: true),
        new ColMeta("servis_bitis_tarihi", "Bitiş Tarihi", "datetime", Nullable: true),
        new ColMeta("sonraki_servis_km", "Sonraki Servis KM", "decimal", Nullable: true),
        new ColMeta("sonraki_servis_tarihi", "Sonraki Servis Tarihi", "date", Nullable: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["Musteri"] = new("Müşteriler", "Müşteri", "musteri_id", new[]
    {
        new ColMeta("musteri_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("musteri_adi", "Ad", "nvarchar", Required: true, MaxLen: 50),
        new ColMeta("musteri_soyadi", "Soyad", "nvarchar", Required: true, MaxLen: 50),
        new ColMeta("telefon_numarasi", "Telefon", "nvarchar", Nullable: true, MaxLen: 20),
        new ColMeta("mail_adresi", "E-posta", "nvarchar", Nullable: true, MaxLen: 254),
        new ColMeta("adres", "Adres", "nvarchar", Required: true, MaxLen: 300),
        new ColMeta("aktiflik_durumu", "Aktif", "bit", Required: true, Default: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["GunlukPlan"] = new("Günlük Planlar", "Günlük Plan", "plan_id", new[]
    {
        new ColMeta("plan_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("plan_tarihi", "Plan Tarihi", "date", Required: true),
        new ColMeta("plan_durumu", "Durum", "nvarchar", Required: true, MaxLen: 20, Options: new[] { "Taslak", "Onaylandı", "Tamamlandı", "İptal" }),
        new ColMeta("plani_onaylayan", "Onaylayan", "nvarchar", Nullable: true, MaxLen: 100),
        new ColMeta("onay_zamani", "Onay Zamanı", "datetime", Nullable: true),
        new ColMeta("toplam_km", "Toplam KM", "decimal", Nullable: true),
        new ColMeta("toplam_siparis", "Toplam Sipariş", "int", Required: true, Default: 0),
        new ColMeta("toplam_sure", "Toplam Süre (dk)", "int", Nullable: true),
        new ColMeta("plan_notu", "Not", "nvarchar", Nullable: true, MaxLen: 500),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["AracaOzelRota"] = new("Araç Rotaları", "Rota", "rota_id", new[]
    {
        new ColMeta("rota_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("plan_id", "Plan", "int", Required: true, FkTable: "GunlukPlan"),
        new ColMeta("arac_id", "Araç", "int", Required: true, FkTable: "Arac"),
        new ColMeta("surucu_id", "Sürücü", "int", Required: true, FkTable: "Surucu"),
        new ColMeta("depo_id", "Depo", "int", Required: true, FkTable: "Depo"),
        new ColMeta("rota_durumu", "Durum", "nvarchar", Required: true, MaxLen: 20, Options: new[] { "Planlandı", "Devam Ediyor", "Tamamlandı", "İptal" }),
        new ColMeta("toplam_yuk", "Toplam Yük (kg)", "decimal", Required: true, Default: 0),
        new ColMeta("baslangic_zamani", "Plan Başlangıç", "datetime", Nullable: true),
        new ColMeta("bitis_zamani", "Plan Bitiş", "datetime", Nullable: true),
        new ColMeta("toplam_mesafe", "Plan Mesafe (km)", "decimal", Nullable: true),
        new ColMeta("gercek_baslangic_zamani", "Gerçek Başlangıç", "datetime", Nullable: true),
        new ColMeta("gercek_bitis_zamani", "Gerçek Bitiş", "datetime", Nullable: true),
        new ColMeta("gercek_toplam_mesafe", "Gerçek Mesafe (km)", "decimal", Nullable: true),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
    ["Siparis"] = new("Siparişler", "Sipariş", "siparis_id", new[]
    {
        new ColMeta("siparis_id", "ID", "int", Pk: true, Readonly: true),
        new ColMeta("siparis_no", "Sipariş No", "nvarchar", Required: true, MaxLen: 30),
        new ColMeta("agirlik", "Ağırlık (kg)", "decimal", Required: true),
        new ColMeta("hacim", "Hacim (m³)", "decimal", Required: true),
        new ColMeta("oncelik_durumu", "Öncelik", "nvarchar", Required: true, MaxLen: 20, Options: new[] { "Düşük", "Normal", "Yüksek", "Acil" }),
        new ColMeta("musteri_id", "Müşteri", "int", Required: true, FkTable: "Musteri"),
        new ColMeta("rota_id", "Rota", "int", Nullable: true, FkTable: "AracaOzelRota"),
        new ColMeta("teslimat_baslangic_tarihi", "Teslimat Başlangıç", "datetime", Required: true),
        new ColMeta("teslimat_bitis_tarihi", "Teslimat Bitiş", "datetime", Required: true),
        new ColMeta("teslimat_suresi", "Teslimat Süresi (dk)", "int", Required: true),
        new ColMeta("teslimat_notu", "Teslimat Notu", "nvarchar", Nullable: true, MaxLen: 500),
        new ColMeta("teslimat_durumu", "Durum", "nvarchar", Required: true, MaxLen: 20, Options: new[] { "Bekliyor", "Yolda", "Teslim Edildi", "İptal" }),
        new ColMeta("kayit_tarihi", "Kayıt Tarihi", "datetime", Readonly: true),
    }),
};

var reports = new Dictionary<string, (string Title, string Sql)>
{
    ["arac-depo"] = ("Araçlar ve Depolar",
        @"SELECT a.arac_id, a.arac_plaka, a.arac_turu, a.arac_marka_model, a.toplam_km, d.depo_adi
          FROM Arac a JOIN Depo d ON a.depo_id = d.depo_id ORDER BY a.arac_id;"),
    ["rota-siparis"] = ("Rota ve Siparişler",
        @"SELECT r.rota_id, a.arac_plaka, s.siparis_no, s.agirlik, s.hacim, m.musteri_adi, m.musteri_soyadi
          FROM AracaOzelRota r
          JOIN Arac a ON r.arac_id = a.arac_id
          JOIN Siparis s ON r.rota_id = s.rota_id
          JOIN Musteri m ON s.musteri_id = m.musteri_id ORDER BY r.rota_id;"),
    ["servis-gecmisi"] = ("Araç Servis Geçmişi",
        @"SELECT a.arac_plaka, s.servis_nedeni, s.yapilan_islem, s.yapan_firma, s.servis_baslangic_tarihi, s.servis_bitis_tarihi
          FROM AracServis s JOIN Arac a ON s.arac_id = a.arac_id ORDER BY s.servis_baslangic_tarihi DESC;"),
    ["aktif-atamalar"] = ("Aktif Atamalar",
        @"SELECT a.arac_plaka, s.sicil_no, s.ehliyet_turu, atama.atama_baslangic_tarihi, atama.atama_bitis_tarihi
          FROM AracSurucuAtama atama
          JOIN Arac a ON atama.arac_id = a.arac_id
          JOIN Surucu s ON atama.surucu_id = s.surucu_id
          WHERE atama.atama_baslangic_tarihi <= SYSDATETIME()
            AND (atama.atama_bitis_tarihi IS NULL OR atama.atama_bitis_tarihi > SYSDATETIME());"),
};

async Task<List<Dictionary<string, object?>>> ReadRowsAsync(string sql, Action<SqlCommand>? bind = null)
{
    await using var conn = new SqlConnection(connStr);
    await conn.OpenAsync();
    await using var cmd = new SqlCommand(sql, conn);
    bind?.Invoke(cmd);
    await using var rdr = await cmd.ExecuteReaderAsync();
    var list = new List<Dictionary<string, object?>>();
    while (await rdr.ReadAsync())
    {
        var row = new Dictionary<string, object?>();
        for (int i = 0; i < rdr.FieldCount; i++)
            row[rdr.GetName(i)] = rdr.IsDBNull(i) ? null : rdr.GetValue(i);
        list.Add(row);
    }
    return list;
}

IResult HandleSqlError(SqlException ex)
{
    if (ex.Number >= 50001 && ex.Number <= 50004)
        return Results.Conflict(new { error = $"Trigger Uyarısı ({ex.Number}): {ex.Message}" });
    if (ex.Number is 2627 or 2601)
        return Results.Conflict(new { error = "Bu benzersiz değer zaten kayıtlı (plaka, sicil no veya sipariş no)." });
    if (ex.Number == 547)
        return ex.Message.Contains("DELETE", StringComparison.OrdinalIgnoreCase)
            ? Results.Conflict(new { error = "Kayıt başka tabloda kullanıldığı için silinemiyor." })
            : Results.BadRequest(new { error = "CHECK veya FOREIGN KEY kısıtı ihlal edildi." });
    if (ex.Number == 515)
        return Results.BadRequest(new { error = "Zorunlu bir alan boş bırakıldı." });
    return Results.Problem(ex.Message, statusCode: 500);
}

object? ParseValue(ColMeta col, JsonElement el)
{
    if (el.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined) return DBNull.Value;
    var s = el.ValueKind == JsonValueKind.String ? el.GetString()?.Trim() : el.GetRawText().Trim();
    if (string.IsNullOrEmpty(s)) return col.Type == "bit" ? false : DBNull.Value;

    return col.Type switch
    {
        "int" => int.Parse(s, CultureInfo.InvariantCulture),
        "smallint" => short.Parse(s, CultureInfo.InvariantCulture),
        "decimal" => decimal.Parse(s.Replace(',', '.'), CultureInfo.InvariantCulture),
        "bit" => el.ValueKind == JsonValueKind.True || s is "1" or "true" or "True",
        "date" => DateTime.Parse(s, CultureInfo.InvariantCulture).Date,
        "datetime" => DateTime.Parse(s, CultureInfo.InvariantCulture),
        "time" => TimeSpan.Parse(s.Length == 5 ? s + ":00" : s, CultureInfo.InvariantCulture),
        _ => s
    };
}

// Kök dizindeki admin.html'i doğrudan aç
var adminPath = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "admin.html"));
app.MapGet("/", () => Results.File(adminPath, "text/html; charset=utf-8"));
app.MapGet("/admin.html", () => Results.File(adminPath, "text/html; charset=utf-8"));

app.MapGet("/api/health", async () =>
{
    try
    {
        await using var conn = new SqlConnection(connStr);
        await conn.OpenAsync();
        return Results.Ok(new { ok = true, database = conn.Database });
    }
    catch (Exception ex) { return Results.Json(new { ok = false, error = ex.Message }, statusCode: 500); }
});

app.MapGet("/api/tables/schema", () => Results.Ok(new { order = tableOrder, tables }));

app.MapGet("/api/tables/lookups", async () =>
{
    try
    {
        return Results.Ok(new
        {
            Depo = await ReadRowsAsync("SELECT depo_id AS value, depo_adi AS label FROM Depo ORDER BY depo_id"),
            Arac = await ReadRowsAsync("SELECT arac_id AS value, CONCAT(arac_plaka, ' (', arac_marka_model, ')') AS label FROM Arac ORDER BY arac_id"),
            Surucu = await ReadRowsAsync("SELECT surucu_id AS value, CONCAT(sicil_no, ' - ', ehliyet_turu) AS label FROM Surucu ORDER BY surucu_id"),
            Musteri = await ReadRowsAsync("SELECT musteri_id AS value, CONCAT(musteri_adi, ' ', musteri_soyadi) AS label FROM Musteri ORDER BY musteri_id"),
            GunlukPlan = await ReadRowsAsync("SELECT plan_id AS value, CONCAT('#', plan_id, ' - ', CONVERT(VARCHAR(10), plan_tarihi, 23)) AS label FROM GunlukPlan ORDER BY plan_id DESC"),
            AracaOzelRota = await ReadRowsAsync("SELECT r.rota_id AS value, CONCAT('Rota #', r.rota_id, ' - ', a.arac_plaka) AS label FROM AracaOzelRota r JOIN Arac a ON r.arac_id = a.arac_id ORDER BY r.rota_id DESC"),
        });
    }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapGet("/api/tables/{table}", async (string table) =>
{
    if (!tables.TryGetValue(table, out var meta)) return Results.NotFound(new { error = "Geçersiz tablo." });
    try { return Results.Ok(new { rows = await ReadRowsAsync($"SELECT * FROM [{table}] ORDER BY [{meta.Pk}] DESC") }); }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapPost("/api/tables/{table}", async (string table, JsonElement body) =>
{
    if (!tables.TryGetValue(table, out var meta)) return Results.NotFound(new { error = "Geçersiz tablo." });
    try
    {
        var cols = new List<string>();
        var prms = new List<string>();
        var vals = new List<(string Name, object Val)>();

        foreach (var col in meta.Columns.Where(c => !c.Pk && !c.Readonly))
        {
            if (!body.TryGetProperty(col.Name, out var el)) continue;
            var val = ParseValue(col, el);
            if (col.Required && val is DBNull)
                return Results.BadRequest(new { error = $"{col.Label} alanı zorunludur." });
            cols.Add($"[{col.Name}]");
            prms.Add($"@{col.Name}");
            vals.Add(($"@{col.Name}", val ?? DBNull.Value));
        }

        var rows = await ReadRowsAsync(
            $"INSERT INTO [{table}] ({string.Join(",", cols)}) OUTPUT INSERTED.* VALUES ({string.Join(",", prms)});",
            cmd => { foreach (var (n, v) in vals) cmd.Parameters.AddWithValue(n, v); });
        return Results.Json(new { message = $"{meta.Singular} eklendi.", row = rows.FirstOrDefault() }, statusCode: 201);
    }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapPut("/api/tables/{table}/{id:int}", async (string table, int id, JsonElement body) =>
{
    if (!tables.TryGetValue(table, out var meta)) return Results.NotFound(new { error = "Geçersiz tablo." });
    try
    {
        var sets = new List<string>();
        var vals = new List<(string Name, object Val)>();

        foreach (var col in meta.Columns.Where(c => !c.Pk && !c.Readonly))
        {
            if (!body.TryGetProperty(col.Name, out var el)) continue;
            var val = ParseValue(col, el);
            if (col.Required && val is DBNull)
                return Results.BadRequest(new { error = $"{col.Label} alanı zorunludur." });
            sets.Add($"[{col.Name}] = @{col.Name}");
            vals.Add(($"@{col.Name}", val ?? DBNull.Value));
        }

        var rows = await ReadRowsAsync(
            $"UPDATE [{table}] SET {string.Join(",", sets)} OUTPUT INSERTED.* WHERE [{meta.Pk}] = @__pk;",
            cmd =>
            {
                cmd.Parameters.AddWithValue("@__pk", id);
                foreach (var (n, v) in vals) cmd.Parameters.AddWithValue(n, v);
            });
        if (rows.Count == 0) return Results.NotFound(new { error = "Kayıt bulunamadı." });
        return Results.Ok(new { message = $"{meta.Singular} güncellendi.", row = rows[0] });
    }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapDelete("/api/tables/{table}/{id:int}", async (string table, int id) =>
{
    if (!tables.TryGetValue(table, out var meta)) return Results.NotFound(new { error = "Geçersiz tablo." });
    try
    {
        await using var conn = new SqlConnection(connStr);
        await conn.OpenAsync();
        await using var cmd = new SqlCommand($"DELETE FROM [{table}] WHERE [{meta.Pk}] = @__pk;", conn);
        cmd.Parameters.AddWithValue("@__pk", id);
        var affected = await cmd.ExecuteNonQueryAsync();
        return affected == 0
            ? Results.NotFound(new { error = "Kayıt bulunamadı." })
            : Results.Ok(new { message = $"{meta.Singular} silindi." });
    }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapGet("/api/reports/summary", async () =>
{
    try
    {
        var rows = await ReadRowsAsync(@"
            SELECT
              (SELECT COUNT(*) FROM Depo) AS Depo,
              (SELECT COUNT(*) FROM Arac) AS Arac,
              (SELECT COUNT(*) FROM Surucu) AS Surucu,
              (SELECT COUNT(*) FROM AracSurucuAtama) AS AracSurucuAtama,
              (SELECT COUNT(*) FROM AracServis) AS AracServis,
              (SELECT COUNT(*) FROM Musteri) AS Musteri,
              (SELECT COUNT(*) FROM GunlukPlan) AS GunlukPlan,
              (SELECT COUNT(*) FROM AracaOzelRota) AS AracaOzelRota,
              (SELECT COUNT(*) FROM Siparis) AS Siparis");
        return Results.Ok(rows[0]);
    }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.MapGet("/api/reports/list", () => Results.Ok(reports.Select(r => new { key = r.Key, title = r.Value.Title })));

app.MapGet("/api/reports/{key}", async (string key) =>
{
    if (!reports.TryGetValue(key, out var r)) return Results.NotFound(new { error = "Rapor bulunamadı." });
    try { return Results.Ok(new { title = r.Title, rows = await ReadRowsAsync(r.Sql) }); }
    catch (SqlException ex) { return HandleSqlError(ex); }
});

app.Run();

record ColMeta(string Name, string Label, string Type, bool Pk = false, bool Readonly = false,
    bool Required = false, bool Nullable = false, int? MaxLen = null, object? Default = null,
    string? FkTable = null, string[]? Options = null);
record TableMeta(string Label, string Singular, string Pk, ColMeta[] Columns);
