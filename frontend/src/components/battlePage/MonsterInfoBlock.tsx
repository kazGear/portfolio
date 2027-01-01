import styled from "styled-components";
import { COLORS, DAMAGE_VIEW, STATE_NAME } from "../../lib/Constants";
import { useEffect, useState } from "react";
import { MetaDataDTO, MonsterDTO } from "../../types/MonsterBattle";

const MonsterInfoFrame = styled.div`
    border: solid 4px ${COLORS.BORDER};
    margin-bottom: 10px;
    border-radius: 10px;
    height: 70px;
    font-size: 15px;
    color: ${props => props.color};
    background: rgba(255, 255, 255, 0.8);
`;
const Table = styled.table`
    width: 100%;
    height: 100%;
`;
const TdStatus = styled.td`
    white-space: nowrap;
    max-width: 105px;
    text-overflow: ellipsis;
    overflow: hidden;
`;

interface ArgProps {
    monster: MonsterDTO;
    shortLog: MetaDataDTO[];
}

const MonsterInfoBlock = ({monster, shortLog}: ArgProps) => {
    const [hp, setHp] = useState(monster.hp);
    const [status, setStatus] = useState([""]);

    useEffect(() => {
        for (const log of shortLog) {
            // HP更新
            if (   log.targetMonsterId === monster.monsterId
                && log.impactPoint !== 0
            ) {
                setTimeout(() => {
                    setHp(log.beforeHp - log.impactPoint)
                }, DAMAGE_VIEW.DAMAGE_END);
            }
            // 状態異常付与
            if (   log.targetMonsterId === monster.monsterId
                && log.enableState
            ) {
                status.push(log.stateName)
                setStatus([...status]);
            }
            // 状態異常解除
            if (   log.targetMonsterId === monster.monsterId
                && log.disableState
            ) {
                const filterd: string[] = status.filter(e => e !== log.stateName);
                setStatus([...filterd]);
            }
        }
        // 戦闘不能
        if (hp <= 0) setStatus([STATE_NAME.LOSER]);
    }, [shortLog]);

    // 状態表示
    const infoColor = hp <= 0 ? STATE_NAME.LOSER : "";

    return (
        <MonsterInfoFrame
            color={infoColor === STATE_NAME.LOSER ? COLORS.LOSER_FONT
                                                  : COLORS.MAIN_FONT}>
            {
                monster.hp !== undefined ? (
                <Table>
                    <thead>
                        <tr>
                            <td colSpan={2}>{monster.monsterName}</td>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td>HP : </td><td>{hp <= 0 ? 0 : hp} / {monster.maxHp}</td>
                        </tr>
                        <tr>
                            <td>状態 : </td><TdStatus>{status.join(" ")}</TdStatus>
                        </tr>
                    </tbody>
                </Table>
                ) : (
                    <p>Loading ...</p>
                )
            }
        </MonsterInfoFrame>
    );
}

export default MonsterInfoBlock;