export interface UserDTO {
    loginId: string;
    loginPass: string;
    failedLoginCnt: number;
    isLoginDisabled: boolean;
    dispName: string;
    dispShortName: string;
    role: number;
    roleName: string;
    cash: number;
    wins: number;
    winsGetCash: number;
    losses: number;
    bankruptcyCnt: number;
    lossesLostCash: number;
    userImage: string;
    token: string;
}