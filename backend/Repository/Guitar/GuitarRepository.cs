using CSLib.Database;
using Dapper;
using Repository.Guitar.Sql;
using System.Text;

namespace Repository.Guitar;

public sealed class GuitarRepository(IDatabase database)
{
    public async Task<(IEnumerable<GuitarRow> Guitars, int TotalCount)> SelectGuitars(GuitarSearch req)
    {
        // SQL パーツ構築
        string conditions = CreateConditions(req);
        string order      = CreateOrder(req);
        string sort       = CreateSortTarget(req, order);

        DynamicParameters param = CreateParams(req);

        // ギター情報取得
        IEnumerable<GuitarRow> guitars =
            await database.Select<GuitarRow>(GuitarsSQL.GetGuitars(conditions, sort), param);
        
        // 検索総件数
        int totalCount =
            (await database.Select<int>(GuitarsSQL.GetTotalCount(conditions), param)).First();

        return (guitars, totalCount);
    }

    private DynamicParameters CreateParams(GuitarSearch req)
    {
        var param = new DynamicParameters();

        param.Add("maker", req.MakerCd);
        param.Add("name", string.IsNullOrWhiteSpace(req.Name) ? null : $"%{req.Name}%");
        param.Add("series", string.IsNullOrWhiteSpace(req.Series) ? null : $"%{req.Series}%");
        param.Add("color_cd", req.ColorCd);
        param.Add("color", req.Color);
        param.Add("body_material_top_cd", req.BodyMaterialTopCd);
        param.Add("body_material_back_cd", req.BodyMaterialBackCd);
        param.Add("min_price", req.MinPrice);
        param.Add("max_price", req.MaxPrice);
        param.Add("page", req.Page);
        param.Add("page_size", req.PageSize);

        return param;
    }

    private string CreateConditions(GuitarSearch req)
    {
        StringBuilder conditions = new StringBuilder();

        if (req.MakerCd != null && req.MakerCd != 0) 
        {
            conditions.AppendLine("AND maker = @maker");
        }
        if (!string.IsNullOrWhiteSpace(req.Name))
        {
            conditions.AppendLine($"AND guitars.name ilike @name");
        }
        if (!string.IsNullOrWhiteSpace(req.Series))
        {
            conditions.AppendLine("AND series ilike @series");
        }
        if (req.ColorCd != null && req.ColorCd != 0)
        {
            conditions.AppendLine("AND color_cd = @color_cd");
        }
        if (!string.IsNullOrWhiteSpace(req.Color))
        {
            conditions.AppendLine("AND color = @color");
        }
        if (req.BodyMaterialTopCd != null && req.BodyMaterialTopCd != 0)
        {
            conditions.AppendLine("AND body_material_top = @body_material_top_cd");
        }
        if (req.BodyMaterialBackCd != null && req.BodyMaterialBackCd != 0)
        {
            conditions.AppendLine("AND body_material_back = @body_material_back_cd");
        }
        if (req.MinPrice != null && req.MinPrice != 0)
        {
            conditions.AppendLine("AND price >= @min_price");
        }
        if (req.MaxPrice != null && req.MaxPrice != 0)
        {
            conditions.AppendLine("AND price <= @max_price");
        }
        return conditions.ToString();
    }

    private string CreateOrder(GuitarSearch req)
    {
        // 基本は昇順
        return req.Order == "DESC" ? "DESC" : "ASC";
    }

    private string CreateSortTarget(GuitarSearch req, string order)
    {
        string sortResult = string.Empty;

        if (req.Sort == "maker")
        {
            sortResult = $" ORDER BY maker {order}, name ASC ";
        }
        else if (req.Sort == "name")
        {
            sortResult = $" ORDER BY name {order} ";
        }
        else if (req.Sort == "price")
        {
            sortResult = $" ORDER BY price {order}, name ASC  ";
        }
        else
        {
            sortResult = $" ORDER BY name ASC ";
        }
        return sortResult;
    }
}
