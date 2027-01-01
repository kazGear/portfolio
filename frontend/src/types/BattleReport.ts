export interface MonsterTypeDTO {
    monsterTypeId: number;
    monsterTypeName: string;
}

export interface MonsterReportDTO {
    monsterId: string;
    monsterName: string;
    battleCount: number;
    wins: number;
    winRate: string;
}

export interface BattleReportDTO {
    battleId: number;
    battleEndDate: Date;
    battleEndDateStr: string;
    battleEndTime: string;
    battleEndTimeStr: string;
    serial: number;
    monsterId: string;
    monsterName: string;
    isWin: boolean;
}