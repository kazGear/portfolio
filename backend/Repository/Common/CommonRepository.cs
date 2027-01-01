using CSLib.Const;
using CSLib.Database;
using Repository.Common.Sql;

namespace Repository.Common;

public sealed class CommonRepository(IDatabase database)
{
    public async Task UpdateImage(string loginId, string image)
    {
        var param = new
        {
            login_id = loginId,
            image,
        };
        await database.Execute(CommonSQL.UpdateUserImage(), param);
    }

    /// <summary>
    /// コード値を取得
    /// </summary>
    public async Task<IEnumerable<CodeRow>> FetchElementCode()
        => await database.Select<CodeRow>(CommonSQL.FetchElementCode());

    public async Task<IEnumerable<CodeRow>> SelectStateCode()
    {
        IEnumerable<CodeRow> codes = await database.Select<CodeRow>(CodeSQL.SelectCode());
        return codes.Where(code => code.CodeId == CCodeType.STATE.Value);
    }
}
