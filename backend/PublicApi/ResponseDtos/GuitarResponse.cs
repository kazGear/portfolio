using Repository.Guitar;

﻿namespace PublicApi.ResponseDtos
{
    public record GuitarResponse
    {
        public int Maker { get; init; }

        public string MakerName { get; init; } = string.Empty;

        public string Name { get; init; } = string.Empty;

        public string Color { get; init; } = string.Empty;

        public int ColorCd { get; init; }

        public string BodyFinish { get; init; } = string.Empty;

        public string BodyMaterial { get; init; } = string.Empty;

        public int BodyMaterialTop { get; init; }

        public int BodyMaterialBack { get; init; }

        public string Bridge { get; init; } = string.Empty;

        public string Controls { get; init; } = string.Empty;

        public string Comment { get; init; } = string.Empty;

        public int Fingerboard { get; init; }

        public string FingerboardName { get; init; } = string.Empty;

        public int FretCount { get; init; }

        public string Inlays { get; init; } = string.Empty;

        public string Joint { get; init; } = string.Empty;

        public int NeckMaterial { get; init; }

        public string NeckMaterialName { get; init; } = string.Empty;

        public string Pickups { get; init; } = string.Empty;

        public int Price { get; init; }

        public int ScaleLengthMm { get; init; }

        public string Series { get; init; } = string.Empty;

        public string Src { get; init; } = string.Empty;

        public double Weight { get; init; }

        public string Updated { get; init; } = string.Empty;

        internal static GuitarResponse FromRow(GuitarRow row) => new()
        {
            Maker = row.Maker,
            MakerName = row.MakerName,
            Name = row.Name,
            Color = row.Color,
            ColorCd = row.ColorCd,
            BodyFinish = row.BodyFinish,
            BodyMaterial = row.BodyMaterial,
            BodyMaterialTop = row.BodyMaterialTop,
            BodyMaterialBack = row.BodyMaterialBack,
            Bridge = row.Bridge,
            Controls = row.Controls,
            Comment = row.Comment,
            Fingerboard = row.Fingerboard,
            FingerboardName = row.FingerboardName,
            FretCount = row.FretCount,
            Inlays = row.Inlays,
            Joint = row.Joint,
            NeckMaterial = row.NeckMaterial,
            NeckMaterialName = row.NeckMaterialName,
            Pickups = row.Pickups,
            Price = row.Price,
            ScaleLengthMm = row.ScaleLengthMm,
            Series = row.Series,
            Src = row.Src,
            Weight = row.Weight,
            Updated = row.Updated
        };
    }
}
