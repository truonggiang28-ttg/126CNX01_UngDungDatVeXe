using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using DGVeRe.Models;

namespace DGVeRe.Services;

public static class KiemTraXml
{
    public static XDocument DocVaKiemTra(string duongDanXml, string duongDanXsd)
    {
        var taiLieu = XDocument.Load(duongDanXml, LoadOptions.SetLineInfo);
        var boSchema = new XmlSchemaSet();
        boSchema.Add(null, duongDanXsd);
        // Fail-fast: quy tac / so do sai cau truc se khong duoc dung am tham.
        taiLieu.Validate(boSchema, (_, thongBao) =>
            throw new InvalidDataException($"XML không hợp lệ ({duongDanXml}): {thongBao.Message}"));
        return taiLieu;
    }

    public static KetQuaKiemTraXml KiemTraTepChiTiet(
        string duongDanXml,
        string duongDanXsd,
        string? tenTaiLieu = null,
        string? tenSchema = null)
    {
        var tenTep = tenTaiLieu ?? Path.GetFileName(duongDanXml);
        var tenXsd = tenSchema ?? Path.GetFileName(duongDanXsd);
        if (!File.Exists(duongDanXml))
        {
            return new KetQuaKiemTraXml
            {
                HopLe = false,
                TenTaiLieu = tenTep,
                TenSchema = tenXsd,
                DanhSachLoi = new List<LoiKiemTraXml>
                {
                    new() { Dong = 0, Cot = 0, MucDo = "Error", NoiDung = $"Không tìm thấy tệp XML: {tenTep}." }
                }
            };
        }
        var noiDung = File.ReadAllText(duongDanXml);
        return KiemTraChiTiet(noiDung, duongDanXsd, tenTep, tenXsd);
    }

    public static KetQuaKiemTraXml KiemTraChiTiet(
        string noiDungXml,
        string duongDanXsd,
        string tenTaiLieu = "XML",
        string tenSchema = "XSD")
    {
        var danhSachLoi = new List<LoiKiemTraXml>();
        if (string.IsNullOrWhiteSpace(noiDungXml))
        {
            danhSachLoi.Add(new LoiKiemTraXml
            {
                Dong = 1,
                Cot = 1,
                MucDo = "Error",
                NoiDung = "Nội dung XML đang trống."
            });
            return new KetQuaKiemTraXml
            {
                HopLe = false,
                TenTaiLieu = tenTaiLieu,
                TenSchema = tenSchema,
                DanhSachLoi = danhSachLoi
            };
        }

        if (!File.Exists(duongDanXsd))
        {
            danhSachLoi.Add(new LoiKiemTraXml
            {
                Dong = 0,
                Cot = 0,
                MucDo = "Error",
                NoiDung = $"Không tìm thấy lược đồ XSD: {tenSchema}."
            });
            return new KetQuaKiemTraXml
            {
                HopLe = false,
                TenTaiLieu = tenTaiLieu,
                TenSchema = tenSchema,
                DanhSachLoi = danhSachLoi
            };
        }

        var caiDat = new XmlReaderSettings
        {
            ValidationType = ValidationType.Schema,
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null
        };
        caiDat.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
        caiDat.Schemas.Add(null, duongDanXsd);
        caiDat.ValidationEventHandler += (_, suKien) =>
        {
            danhSachLoi.Add(new LoiKiemTraXml
            {
                Dong = suKien.Exception?.LineNumber ?? 0,
                Cot = suKien.Exception?.LinePosition ?? 0,
                MucDo = suKien.Severity.ToString(),
                NoiDung = suKien.Message
            });
        };

        try
        {
            using var boDocChuoi = new StringReader(noiDungXml);
            using var boDocXml = XmlReader.Create(boDocChuoi, caiDat);
            while (boDocXml.Read()) { }
        }
        catch (XmlException loiCuPhap)
        {
            danhSachLoi.Add(new LoiKiemTraXml
            {
                Dong = loiCuPhap.LineNumber,
                Cot = loiCuPhap.LinePosition,
                MucDo = "SyntaxError",
                NoiDung = $"Lỗi cú pháp XML: {loiCuPhap.Message}"
            });
        }
        catch (XmlSchemaException loiSchema)
        {
            danhSachLoi.Add(new LoiKiemTraXml
            {
                Dong = loiSchema.LineNumber,
                Cot = loiSchema.LinePosition,
                MucDo = "SchemaError",
                NoiDung = $"Lỗi lược đồ XSD: {loiSchema.Message}"
            });
        }

        return new KetQuaKiemTraXml
        {
            HopLe = danhSachLoi.Count == 0,
            TenTaiLieu = tenTaiLieu,
            TenSchema = tenSchema,
            DanhSachLoi = danhSachLoi
        };
    }
}
