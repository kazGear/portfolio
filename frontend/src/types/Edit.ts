export interface EditMonsterDTO {
    monsterId: string;
    monsterName: string;
    monsterType: number;
    monsterTypeName: string;
    hp: number;
    attack: number;
    speed: number;
    week: number;
    weekName: string;
    // 変更後パラメータ
    afterName: string | undefined;
    afterHp: number | undefined;
    afterAttack: number | undefined;
    afterSpeed: number | undefined;
    afterWeek: number |  undefined;
    isChanged: boolean;
}

export interface EditSkillsDTO {
    // モンスターステータス
    itemId: string;
    monsterId: string;
    monsterName: string;
    hp: number;
    monsterAttack: number;
    speed: number;
    weekName: string;
    mySkillId: string;
    skillId: string;
    skillName: string;
    skillAttack: number;
    skillElementName: string;
    isChanged: boolean;

    // 各スキル
    mySkillIds: string[];
    skillIds: string[];
    skillNames: string[];
    skillAttacks: number[];
    skillElementNames: string[];
}

export interface AllSkillDTO {
    skillId: string;
    skillName: string;
    skillTypeName: string;
    elementName: string;
    attack: number;
}