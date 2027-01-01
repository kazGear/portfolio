using CSLib.Database;
using Repository.Guitar.Sql;

namespace Repository.Guitar;

public sealed class GuitarCatalogRepository(IDatabase database)
{
    public Task<IEnumerable<GuitarCodeRow>> SelectBodyMaterials()
        => database.Select<GuitarCodeRow>(BodyMaterialsSQL.GetBodyMaterials());

    public Task<IEnumerable<GuitarCodeRow>> SelectColors()
        => database.Select<GuitarCodeRow>(ColorsSQL.GetColors());

    public Task<IEnumerable<GuitarCodeRow>> SelectMakers()
        => database.Select<GuitarCodeRow>(MakersSQL.GetMakers());

    public Task<IEnumerable<GuitarCodeRow>> SelectSeries(int makerCode)
        => database.Select<GuitarCodeRow>(SeriesSQL.GetSeries(), new { maker = makerCode });
}
