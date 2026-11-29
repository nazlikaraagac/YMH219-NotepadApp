using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp.Services;

/// <summary>
/// Gizli notların ana parola ile şifrelenmesini sağlar.
/// Parolanın kendisi saklanmaz: PBKDF2 ile anahtar türetilir, AES-GCM ile veri şifrelenir.
/// Dosyada yalnızca rastgele tuz ve parolayı doğrulamaya yarayan şifreli bir sabit metin tutulur.
/// </summary>
public class GizliKasa
{
    private const int Yineleme = 200_000;
    private const int AnahtarBayt = 32;
    private const int TuzBayt = 16;
    private const int NonceBayt = 12;
    private const int EtiketBayt = 16;
    private const string DogrulamaMetni = "YMH219-KASA-OK";

    private sealed class KasaDosyasi
    {
        public string Tuz { get; set; } = string.Empty;
        public string Dogrulayici { get; set; } = string.Empty;
    }

    private readonly string _dosyaYolu;
    private byte[]? _anahtar;
    private byte[]? _tuz;

    public GizliKasa(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
    }

    public bool Acik => _anahtar is not null;

    public bool KasaVarMi => File.Exists(_dosyaYolu);

    /// <summary>İlk kez ana parola belirler ve kasayı açık duruma getirir.</summary>
    public void Olustur(string parola)
    {
        YeniAnahtarAyarla(parola);
    }

    /// <summary>Parolayı doğrular; doğruysa kasayı açar.</summary>
    public bool Ac(string parola)
    {
        try
        {
            var dosya = JsonSerializer.Deserialize<KasaDosyasi>(File.ReadAllText(_dosyaYolu, Encoding.UTF8));
            if (dosya is null || string.IsNullOrEmpty(dosya.Tuz))
            {
                return false;
            }

            var tuz = Convert.FromBase64String(dosya.Tuz);
            var anahtar = AnahtarTuret(parola, tuz);
            var cozulen = CozInternal(anahtar, dosya.Dogrulayici);
            if (cozulen != DogrulamaMetni)
            {
                return false;
            }

            _tuz = tuz;
            _anahtar = anahtar;
            return true;
        }
        catch (Exception ex) when (ex is IOException or JsonException or FormatException
                                       or CryptographicException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>Açık kasa için yeni parola belirler (notlar bir sonraki kayıtta yeni anahtarla şifrelenir).</summary>
    public void ParolaDegistir(string yeniParola)
    {
        if (!Acik)
        {
            throw new InvalidOperationException("Parolayı değiştirmek için kasa açık olmalıdır.");
        }

        YeniAnahtarAyarla(yeniParola);
    }

    public void Kilitle()
    {
        if (_anahtar is not null)
        {
            CryptographicOperations.ZeroMemory(_anahtar);
        }

        _anahtar = null;
        _tuz = null;
    }

    /// <summary>Kasa dosyasını siler (parola unutulduğunda sıfırlama için).</summary>
    public void Sifirla()
    {
        Kilitle();
        if (File.Exists(_dosyaYolu))
        {
            File.Delete(_dosyaYolu);
        }
    }

    public string Sifrele(string duzMetin)
    {
        if (_anahtar is null)
        {
            throw new InvalidOperationException("Kasa kilitli.");
        }

        return SifreleInternal(_anahtar, duzMetin);
    }

    public string Coz(string sifreliMetin)
    {
        if (_anahtar is null)
        {
            throw new InvalidOperationException("Kasa kilitli.");
        }

        return CozInternal(_anahtar, sifreliMetin);
    }

    private void YeniAnahtarAyarla(string parola)
    {
        var tuz = RandomNumberGenerator.GetBytes(TuzBayt);
        var anahtar = AnahtarTuret(parola, tuz);

        var dosya = new KasaDosyasi
        {
            Tuz = Convert.ToBase64String(tuz),
            Dogrulayici = SifreleInternal(anahtar, DogrulamaMetni)
        };

        var klasor = Path.GetDirectoryName(_dosyaYolu);
        if (!string.IsNullOrWhiteSpace(klasor))
        {
            Directory.CreateDirectory(klasor);
        }

        File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(dosya), Encoding.UTF8);

        if (_anahtar is not null)
        {
            CryptographicOperations.ZeroMemory(_anahtar);
        }

        _tuz = tuz;
        _anahtar = anahtar;
    }

    private static byte[] AnahtarTuret(string parola, byte[] tuz)
    {
        return Rfc2898DeriveBytes.Pbkdf2(parola, tuz, Yineleme, HashAlgorithmName.SHA256, AnahtarBayt);
    }

    private static string SifreleInternal(byte[] anahtar, string duzMetin)
    {
        var veri = Encoding.UTF8.GetBytes(duzMetin);
        var nonce = RandomNumberGenerator.GetBytes(NonceBayt);
        var sifreli = new byte[veri.Length];
        var etiket = new byte[EtiketBayt];

        using var aes = new AesGcm(anahtar, EtiketBayt);
        aes.Encrypt(nonce, veri, sifreli, etiket);

        var sonuc = new byte[NonceBayt + EtiketBayt + sifreli.Length];
        Buffer.BlockCopy(nonce, 0, sonuc, 0, NonceBayt);
        Buffer.BlockCopy(etiket, 0, sonuc, NonceBayt, EtiketBayt);
        Buffer.BlockCopy(sifreli, 0, sonuc, NonceBayt + EtiketBayt, sifreli.Length);
        return Convert.ToBase64String(sonuc);
    }

    private static string CozInternal(byte[] anahtar, string sifreliMetin)
    {
        var tum = Convert.FromBase64String(sifreliMetin);
        if (tum.Length < NonceBayt + EtiketBayt)
        {
            throw new CryptographicException("Şifreli veri geçersiz.");
        }

        var nonce = tum.AsSpan(0, NonceBayt);
        var etiket = tum.AsSpan(NonceBayt, EtiketBayt);
        var sifreli = tum.AsSpan(NonceBayt + EtiketBayt);
        var duz = new byte[sifreli.Length];

        using var aes = new AesGcm(anahtar, EtiketBayt);
        aes.Decrypt(nonce, sifreli, etiket, duz);
        return Encoding.UTF8.GetString(duz);
    }
}
