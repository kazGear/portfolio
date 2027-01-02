namespace Repository.User
{
    public class UserRow
    {
        public string LoginId { get; set; } = string.Empty;

        public string Password { get; set; } = null!;

        public int FailedLoginCnt { get; set; }

        public bool IsLoginDisabled { get; set; }

        public string DispName { get; set; } = null!;

        public string DispShortName { get; set; } = null!;

        public int Role { get; set; }

        public string RoleName { get; set; } = null!;

        public int Cash { get; set; }

        public int Wins { get; set; }

        public int WinsGetCash { get; set; }

        public int Losses { get; set; }

        public int BankruptcyCnt { get; set; }

        public int LossesLostCash { get; set; }

        public string UserImage { get; set; } = null!;

        public string Token { get; set; } = null!;
    }
}
