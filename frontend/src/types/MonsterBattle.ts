export interface MetaDataDTO {
    targetMonsterId: string;
    beforeHp: number;
    impactPoint: number;
    stateName: string;
    enableState: boolean;
    disableState: boolean;
    skillId: string;
    effectTime: number;
    message: string;
    isStop: boolean;
    isDodge: boolean;
    allLoser: boolean;
    existWinner: boolean;
    winnerMonsterId: string;
    winnerMonsterName: string;
}

export interface MonsterDTO {
    monsterId: string;
    monsterName: string;
    monsterType: number;
    hp: number;
    maxHp: number;
    attack: number;
    defaultAttack: number;
    speed: number;
    defaultSpeed: number;
    dodge: number;
    defaultDodge: number;
    week: number;
    skills: SkillDTO[];
    status: StateDTO[];
    betScore: number;
    betRate: number;
}

export interface BattleResults {
    monsters: MonsterDTO[];
    battleLog: MetaDataDTO[];
}

export interface SkillDTO {
    skillId: string;
    skillName: string;
    skillType: number;
    elementType: number;
    stateType: number;
    targetType: number;
    attack: number;
    weight: number;
    defaultCritical: bigint;
    critical: bigint;
    effectTime: number;
    remarks?: string;
}

export interface StateDTO {
    codeId: string;
    stateType: number;
    name: string;
    shortName: string;
    cancelRate: number;
    activate: boolean;
}