using System.Security.Cryptography;

namespace DGVeRe.Services;

public static class MaHoaMatKhau
{
    // PBKDF2-SHA256: moi tai khoan co salt rieng, khong luu plain-text.
    public static string TaoMa(string matKhau)
    {
        var muoi = RandomNumberGenerator.GetBytes(16);
        var maHoa = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi, 150_000,
            HashAlgorithmName.SHA256, 32);
        return $"pbkdf2$150000${Convert.ToBase64String(muoi)}${Convert.ToBase64String(maHoa)}";
    }

    public static bool KiemTra(string matKhau, string maLuu)
    {
        try
        {
            var cacPhan = maLuu.Split('$');
            if (cacPhan.Length != 4 || cacPhan[0] != "pbkdf2") return false;
            var muoi = Convert.FromBase64String(cacPhan[2]);
            var maCu = Convert.FromBase64String(cacPhan[3]);
            var maMoi = Rfc2898DeriveBytes.Pbkdf2(matKhau, muoi,
                int.Parse(cacPhan[1]), HashAlgorithmName.SHA256, maCu.Length);
            return CryptographicOperations.FixedTimeEquals(maCu, maMoi);
        }
        catch (FormatException) { return false; }
        catch (OverflowException) { return false; }
    }
}
