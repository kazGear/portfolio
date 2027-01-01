import styled from "styled-components";
import monsterImages from "../../../lib/MonsterImages";
import { EditSkillsDTO } from "../../../types/Edit";
import CommonStrong from "../../common/CommonStrong";

const H4 = styled.h4`
    margin: 20px;
`;
const Img = styled.img`
    width: 50px;
    height: 50px;
    margin: 10px;
`;

interface ArgProps {
    monster: EditSkillsDTO;
}

const MonsterStatusBlock = ({monster}: ArgProps) => {
    return (
        <div style={{display: "flex", alignItems: "center", height: "60px"}}>
            <H4>{monster.monsterId}</H4>
            <Img src={monsterImages(monster.monsterId)} alt={monster.monsterName} />
            <H4><CommonStrong>{monster.monsterName}</CommonStrong></H4>
            <H4>HP：{monster.hp}</H4>
            <H4>攻撃力：{monster.monsterAttack}</H4>
            <H4>速さ：{monster.speed}</H4>
            <H4>弱点：{monster.weekName}</H4>
        </div>
    );
}

export default MonsterStatusBlock;